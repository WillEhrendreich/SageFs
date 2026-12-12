/// ═══════════════════════════════════════════════════════════════════════════════
/// IMMEDIATE-MODE HTML — THE TAO OF DATASTAR
/// ═══════════════════════════════════════════════════════════════════════════════
///
/// This dashboard follows the "Tao of Datastar" philosophy:
///   https://data-star.dev/essays/tao_of_datastar
///
/// CORE PRINCIPLE: The server renders the ENTIRE page from state on every push.
/// One morph. One <div id="main">. Datastar diffs the DOM.
///
/// Think of it as "immediate mode" rendering for HTML — just like a game engine
/// redraws every frame from state, we re-render every dashboard element from the
/// current Elm model on every state change. The server is the source of truth.
/// The client is a thin display layer.
///
/// WHY THIS MATTERS:
/// - No stale fragments: every push is the complete, consistent view
/// - No element-targeting bugs: we don't guess which elements changed
/// - No Datastar PatchElementsNoTargetsFound errors (we bypass element patches)
/// - Trivially correct: if the render function is right, the UI is right
/// - Version, theme, session status, output — ALL update in one atomic morph
///
/// WHAT THIS MEANS IN PRACTICE:
/// - renderMainContent: composes ALL dynamic content into <div id="main">
/// - pushState: calls renderMainContent once, sends one SSE morph
/// - renderShell: provides only the static HTML skeleton (head, scripts, CSS)
///   plus an empty <div id="main"></div> placeholder and the SSE data-init
/// - ALL state flows through the single SSE morph — never add per-element patches
///
/// DO NOT DIVERGE FROM THIS PATTERN. There is no reason to. If you think you
/// need per-element patches, you are wrong. Re-read the Tao of Datastar essay.
/// ═══════════════════════════════════════════════════════════════════════════════
module SageFs.Server.Dashboard

open System
open System.IO
open System.Net.Http
open System.Security.Cryptography
open Falco
open Falco.Markup
open Falco.Routing
open Falco.Datastar
open StarFederation.Datastar.FSharp
open Microsoft.AspNetCore.Http
open System.Text.RegularExpressions
open SageFs
open SageFs.Affordances
open SageFs.Utils
open SageFs.Server.DashboardPanelContext
open SageFs.Server.DashboardTypes
open SageFs.Server.DashboardFragments
open SageFs.Server.DashboardRequests
open SageFs.Server.CohortInspector
open SageFs.Features.FrictionSqlite
open SageFs.Server.DashboardSinks

module FalcoResponse = Falco.Response

/// p50/p99 of the eval-to-pixel latency chain (vision §3.4, §7.4), read from
/// the shared tracker for every snapshot build — cheap (a lock + a sort of
/// at most 256 floats) and rendered in the statusline.
let evalToPixelPercentiles () : float option * float option =
  EvalLatencyTrace.percentiles (EvalLatencyTrace.shared.Snapshot())

/// Dashboard CSS — loaded from embedded resource at startup.
/// Served via GET /dashboard/dashboard.css with proper caching.
let dashboardCss =
  let asm = System.Reflection.Assembly.GetExecutingAssembly()
  use stream = asm.GetManifestResourceStream("SageFs.dashboard.css")
  use reader = new StreamReader(stream)
  reader.ReadToEnd()

/// The SHA-256 (uppercase hex) of the pinned Datastar bundle bytes below. This
/// is the ENFORCED pin: DatastarBundleIntegrityTests hashes the embedded
/// resource and fails the build if it drifts from this value, so the served
/// bytes can never silently diverge from the reviewed bundle. Upgrading
/// Datastar means replacing datastar.js AND updating this constant in one
/// reviewed change — exactly "a separate, testable change."
let datastarBundleSha256 =
  "5D6B7794A50A83D82DA962AEC5E382F5AE83AC7AFBC751F903F7A9C6BD433C65"

/// Pinned Datastar client bundle — loaded from the embedded resource and
/// served by the daemon at /dashboard/datastar.js. WHY pinned + self-hosted:
/// the dashboard previously fetched starfederation/datastar@develop from a
/// CDN at runtime — a moving, unversioned branch (supply-chain + XSS
/// surface, and a version skew breaks every open dashboard tab). The bytes
/// below are the exact @develop bundle the dashboard was built against,
/// frozen in-repo; its integrity is pinned by `datastarBundleSha256` above.
let datastarBundle =
  let asm = System.Reflection.Assembly.GetExecutingAssembly()
  use stream = asm.GetManifestResourceStream("SageFs.datastar.js")
  use reader = new StreamReader(stream)
  reader.ReadToEnd()

/// JetBrains Mono (SIL OFL 1.1 — the license text ships alongside and is
/// served at /dashboard/fonts/JetBrainsMono-OFL.txt), self-hosted from
/// embedded resources and served by the daemon at /dashboard/fonts/<file>.
/// WHY: the shell loaded the face from fonts.googleapis.com — the last external
/// request a localhost tool made (offline it degraded silently, and every
/// dashboard open leaked a request to a third party). Only the weights the
/// dashboard CSS uses (400/500/600/700) ship, taken from the official
/// JetBrains/JetBrainsMono v2.304 release.
let dashboardFonts : Map<string, byte array> =
  let asm = System.Reflection.Assembly.GetExecutingAssembly()
  [ "JetBrainsMono-Regular.woff2"
    "JetBrainsMono-Medium.woff2"
    "JetBrainsMono-SemiBold.woff2"
    "JetBrainsMono-Bold.woff2"
    "JetBrainsMono-OFL.txt" ]
  |> List.map (fun file ->
    match asm.GetManifestResourceStream("SageFs.fonts." + file) with
    | null -> failwithf "Embedded dashboard font resource missing: %s" file
    | stream ->
      use stream = stream
      use bytes = new MemoryStream()
      stream.CopyTo bytes
      file, bytes.ToArray())
  |> Map.ofList

/// @font-face for every embedded weight — font-display: swap, so text renders
/// immediately in a fallback face and never blocks on the font — plus the full
/// system monospace fallback stack.
let fontFaceCss =
  let faces =
    [ 400, "Regular"; 500, "Medium"; 600, "SemiBold"; 700, "Bold" ]
    |> List.map (fun (weight, style) ->
      sprintf "@font-face{font-family:'JetBrains Mono';font-style:normal;font-weight:%d;font-display:swap;src:url('/dashboard/fonts/JetBrainsMono-%s.woff2') format('woff2')}" weight style)
    |> String.concat ""
  faces + "body{font-family:'JetBrains Mono','Fira Code','Cascadia Code','Cascadia Mono','SF Mono',Menlo,Monaco,Consolas,'Liberation Mono','DejaVu Sans Mono',ui-monospace,monospace}"

let private bindingSnapshotFromEntries
  (bindings: SageFs.Features.BindingExplorer.BindingInfo array)
  : SageFs.Features.BindingExplorer.BindingScopeSnapshot option =
  match bindings.Length with
  | 0 -> None
  | _ ->
    let bindingList = bindings |> Array.toList
    Some
      { Bindings = bindingList
        ActiveBindings = bindingList |> List.map (fun binding -> binding.Name, binding) |> Map.ofList
        ShadowedBindings = [] }

let resolveBindingsPanelSnapshot
  (sharedSnapshot: SageFs.Features.BindingExplorer.BindingScopeSnapshot option)
  (sessionBindings: SageFs.Features.BindingExplorer.BindingInfo array)
  : SageFs.Features.BindingExplorer.BindingScopeSnapshot option =
  let sessionSnapshot = bindingSnapshotFromEntries sessionBindings
  match sharedSnapshot, sessionSnapshot with
  | Some scope, Some fallback when scope.ActiveBindings.Count = 0 -> Some fallback
  | Some scope, _ -> Some scope
  | None, fallback -> fallback


/// Render keyboard shortcut help as an HTML fragment.
// ---------------------------------------------------------------------------
// Inline script blocks — named functions for testability and readability.
// Each returns an XmlNode (Elem.script) for embedding in the shell <head>/<body>.
// ---------------------------------------------------------------------------

/// Completion insertion utility — called from server-rendered dropdown items.
/// Inserts text at cursor position, replacing the partial word being typed.
let completionInsertScript () =
  Elem.script [] [ Text.raw (sprintf """
    window._insertComp = function(text, reqPos) {
      var ta = document.getElementById('%s');
      if (!ta) return;
      var pos = ta.selectionStart;
      var before = ta.value.substring(0, pos);
      var wordStart = before.search(/[a-zA-Z0-9_]*$/);
      ta.value = ta.value.substring(0, wordStart) + text + ta.value.substring(pos);
      ta.selectionStart = ta.selectionEnd = wordStart + text.length;
      ta.dispatchEvent(new Event('input'));
      document.getElementById('%s').style.display = 'none';
      ta.focus();
    };
  """ DomIds.EvalTextarea DomIds.CompletionDropdown) ]

/// The Evaluate popover takes focus when it opens, so a keystroke after the button (or key `e`) is already in the box.
let evaluatePopoverFocusScript () =
  Elem.script [] [ Text.raw (sprintf """
    document.addEventListener('toggle', function(e) {
      if (e.target.id !== '%s' || !e.target.open) return;
      var box = document.getElementById('%s');
      if (box) box.focus();
    }, true);
  """ DomIds.EvaluateSection DomIds.EvalTextarea) ]

/// Every key the dashboard binds, as data: the script below is built from it
/// and the help table is meant to be read from it.
///
/// `x`, `Delete` and `X` used to stop sessions with no confirmation, on a
/// daemon-wide selection the page never draws, and they fired from a
/// `<select>`'s type-ahead as well. They now act on the session THIS tab
/// views, ask first, and are ignored in anything the viewer types or chooses in.
module KeyBindings =
  [<RequireQualifiedAccess>]
  type Confirmation =
    | NoPrompt
    /// Asked with the browser's confirm(); `{sid}` is the session in view.
    | AskFirst of prompt: string

  [<RequireQualifiedAccess>]
  type Effect =
    /// Moves the daemon-wide session cursor (every client shares it).
    | MoveSelection of editorAction: string
    | SelectCurrent
    | SelectIndex
    | NewSession
    /// Stops the session this tab is viewing, through that card's own Stop button.
    | StopViewing
    /// Stops every session but the one this tab is viewing.
    | StopOthers
    /// Handled by another script on the page; listed so the help is complete.
    | ClientOnly

  type Binding =
    { /// The `KeyboardEvent.key` values (or, for ClientOnly, the chord) it answers to.
      Keys: string list
      /// How it is written in the help table.
      Shown: string
      Help: string
      Effect: Effect
      Confirm: Confirmation }

  /// A keystroke aimed at one of these is the viewer typing or choosing, never a command.
  let textEntryTags = [ "input"; "textarea"; "select" ]

  let private binding keys shown help effect confirm =
    { Keys = keys; Shown = shown; Help = help; Effect = effect; Confirm = confirm }

  let all : Binding list =
    [ binding [ "j"; "ArrowDown" ] "j / Down" "Move the session cursor down (shared by every client)" (Effect.MoveSelection "sessionNavDown") Confirmation.NoPrompt
      binding [ "k"; "ArrowUp" ] "k / Up" "Move the session cursor up (shared by every client)" (Effect.MoveSelection "sessionNavUp") Confirmation.NoPrompt
      binding [ "Enter" ] "Enter" "Select the session under the cursor" Effect.SelectCurrent Confirmation.NoPrompt
      binding [ "1"; "2"; "3"; "4"; "5"; "6"; "7"; "8"; "9" ] "1 to 9" "Put the session cursor on that session" Effect.SelectIndex Confirmation.NoPrompt
      binding [ "n" ] "n" "Create a session" Effect.NewSession Confirmation.NoPrompt
      binding [ "x"; "Delete" ] "x / Delete" "Stop the session this tab is viewing (asks first)" Effect.StopViewing
        (Confirmation.AskFirst "Stop session {sid}? Its REPL bindings are lost.")
      binding [ "X" ] "X" "Stop every session except the one this tab is viewing (asks first)" Effect.StopOthers
        (Confirmation.AskFirst "Stop every session except {sid}? Their REPL bindings are lost.")
      binding [ EvaluatePopover.OpenKey ] EvaluatePopover.OpenKey "Open Evaluate (a quick check; Esc closes it)" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Escape" ] "Esc" "Close the Evaluate popover" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Alt+Enter" ] "Alt+Enter" "Evaluate code" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Tab" ] "Tab" "Insert 2 spaces (in the editor)" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Ctrl+L" ] "Ctrl+L" "Clear output" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Ctrl+Tab" ] "Ctrl+Tab" "Cycle to the next session (Shift reverses)" Effect.ClientOnly Confirmation.NoPrompt
      binding [ "Ctrl+="; "Ctrl+-" ] "Ctrl+= / Ctrl+-" "Larger / smaller text" Effect.ClientOnly Confirmation.NoPrompt ]

  /// The card of the session this tab is viewing, and the buttons on the page
  /// that stop sessions (the page's own, so the click takes the same path).
  let viewingCardSelector = "[data-testid=\"session-card\"][aria-current=\"true\"]"
  let stopButtonSelector = "button[aria-label^=\"Stop —\"]"
  let stopOthersButtonSelector = "button[aria-label^=\"Stop Others\"]"

  let jsString (s: string) : string =
    "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\""

  let textEntryTagsJson : string =
    textEntryTags |> List.map jsString |> String.concat "," |> sprintf "[%s]"

  /// `{"j":["m","sessionNavDown",""], ...}`: key to (kind, argument, prompt).
  let tableJson : string =
    all
    |> List.collect (fun b ->
      let prompt =
        match b.Confirm with
        | Confirmation.NoPrompt -> ""
        | Confirmation.AskFirst p -> p
      let kind, arg =
        match b.Effect with
        | Effect.MoveSelection action -> "m", action
        | Effect.SelectCurrent -> "s", ""
        | Effect.SelectIndex -> "i", ""
        | Effect.NewSession -> "n", ""
        | Effect.StopViewing -> "x", ""
        | Effect.StopOthers -> "o", ""
        | Effect.ClientOnly -> "", ""
      match kind with
      | "" -> []
      | _ -> b.Keys |> List.map (fun key -> sprintf "%s:[%s,%s,%s]" (jsString key) (jsString kind) (jsString arg) (jsString prompt)))
    |> String.concat ","
    |> sprintf "{%s}"

/// Keyboard shortcuts, font-size adjustment, session navigation, sidebar resize.
///
/// How the handler reads (the script carries no comments: every inline byte
/// is counted against the shell's JS budget):
/// - `typing` is the viewer typing or choosing in an element (see
///   `KeyBindings.textEntryTags`), so the keystroke is theirs, not a command.
///   Keys with Ctrl, Alt or Meta held are never session commands either.
/// - Escape closes the Evaluate popover; the box's own handler claims an
///   Escape that only dismisses its completion list.
/// - Key `e` opens the Evaluate popover, which takes focus when it opens.
/// - Enter on a focused button, link or summary is that control's own
///   activation (the unseen-eval pill, every panel button), never session select.
/// - Stopping acts on the session THIS tab views and asks first; it clicks that
///   card's own Stop button (or the Stop Others button), so it takes the same
///   path as a click.
let keyboardHandlerScript () =
  Elem.script [] [ Text.raw (sprintf """
    (function() {
      function d(a,v){var b=v?{action:a,value:v}:{action:a};fetch('/api/dispatch',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(b)});}
      var BINDINGS=%s,TEXT=%s,CARD=%s,STOP=%s,OTHERS=%s;
      function typing(t){return !!t&&(TEXT.indexOf((t.tagName||'').toLowerCase())>=0||t.isContentEditable===true);}
      var sizes=[62.5,75,87.5,93.75,100,112.5,125,150],idx=3;
      document.addEventListener('keydown',function(e){
        if(e.ctrlKey&&(e.key==='='||e.key==='+')){e.preventDefault();idx=Math.min(sizes.length-1,idx+1);document.documentElement.style.setProperty('--font-size',sizes[idx]+'%%');}
        if(e.ctrlKey&&e.key==='-'){e.preventDefault();idx=Math.max(0,idx-1);document.documentElement.style.setProperty('--font-size',sizes[idx]+'%%');}
        if(e.ctrlKey&&e.key==='Tab'){e.preventDefault();d(e.shiftKey?'sessionCyclePrev':'sessionCycleNext');return;}
        if(e.key==='Escape'){var pop=document.getElementById('%s');if(pop&&pop.open){pop.open=false;return;}}
        if(typing(e.target)||e.ctrlKey||e.metaKey||e.altKey)return;
        var tag=(e.target.tagName||'').toLowerCase();
        if(e.key==='%s'){var ev=document.getElementById('%s');if(ev){e.preventDefault();ev.open=true;return;}}
        var b=Object.prototype.hasOwnProperty.call(BINDINGS,e.key)?BINDINGS[e.key]:null;
        if(!b)return;
        var k=b[0];
        if(k==='s'&&(tag==='button'||tag==='a'||tag==='summary'))return;
        e.preventDefault();
        if(k==='m'){d(b[1]);return;}
        if(k==='s'){d('sessionSelect');return;}
        if(k==='i'){d('sessionSetIndex',String(parseInt(e.key)-1));return;}
        if(k==='n'){fetch('/dashboard/session/create',{method:'POST'});return;}
        var card=document.querySelector(CARD),sid=card?card.getAttribute('data-session-id'):'';
        if(!sid)return;
        if(!confirm(b[2].replace('{sid}',sid)))return;
        var btn=k==='x'?card.querySelector(STOP):document.querySelector(OTHERS);
        if(btn)btn.click();
      });
      var h=document.getElementById('%s'),s=document.getElementById('%s');
      if(h&&s){
        var K='sagefs.sidebarWidth';
        function setW(w){document.documentElement.style.setProperty('--sidebar-width',w+'px');}
        try{var v=localStorage.getItem(K);if(v){var n=parseInt(v,10);if(n>=200&&n<=600)setW(n);}}catch(e){}
        var dragging=false,raf=null,pending=0;
        h.addEventListener('mousedown',function(e){dragging=true;e.preventDefault();});
        document.addEventListener('mousemove',function(e){
          if(!dragging)return;
          pending=Math.max(200,Math.min(600,window.innerWidth-e.clientX));
          if(!raf)raf=requestAnimationFrame(function(){setW(pending);raf=null;});
        });
        document.addEventListener('mouseup',function(){
          if(dragging){dragging=false;
            try{localStorage.setItem(K,document.documentElement.style.getPropertyValue('--sidebar-width').replace('px','').trim());}catch(e){}
          }
        });
      }
    })();
  """ KeyBindings.tableJson KeyBindings.textEntryTagsJson (KeyBindings.jsString KeyBindings.viewingCardSelector) (KeyBindings.jsString KeyBindings.stopButtonSelector) (KeyBindings.jsString KeyBindings.stopOthersButtonSelector) DomIds.EvaluateSection EvaluatePopover.OpenKey DomIds.EvaluateSection DomIds.SidebarResize DomIds.Sidebar) ]

/// Render the dashboard HTML shell with pre-rendered initial content.
/// Providing initialContent eliminates the loading-screen flash — the browser
/// receives a complete first paint without needing an SSE round-trip first.
/// `clientId` identifies THIS page's SSE stream so the backend can retarget
/// it when the viewing-session signal changes; `initialSessionId` is the
/// server-side default for the signal (first available session, or empty for
/// the picker). There is NO session query parameter anywhere — the dashboard
/// is driven entirely by the `viewingSessionId` signal synced with the backend.
let renderShellOf (shell: ShellInputs) =
  let version, clientId, initialSessionId, defaultWorkingDir, initialContent, notice =
    shell.ShellVersion, shell.ShellClientId, shell.ShellInitialSessionId, shell.ShellDefaultWorkingDir, shell.ShellContent, shell.ShellNotice
  Elem.html [ Attr.lang "en" ] [
    Elem.head [] [
      yield! pageHeadMetas
      Elem.title [] [ Text.raw "SageFs Dashboard" ]
      // Inline λ favicon (base64 SVG data URI), the header's own mark, and
      // makes no external request, so the browser tab stops 404-ing on
      // /favicon.ico (roast UX-8). base64 (not raw SVG) so attribute encoding
      // can't mangle the data URI.
      Elem.link [ Attr.rel "icon"; Attr.type' "image/svg+xml"; Attr.href "data:image/svg+xml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAxMDAgMTAwIj48dGV4dCB5PSIuODVlbSIgZm9udC1zaXplPSI5MCIgZm9udC1mYW1pbHk9InNhbnMtc2VyaWYiIGZpbGw9IiM3YWEyZjciPs67PC90ZXh0Pjwvc3ZnPg==" ]
      // Self-hosted pinned Datastar bundle (see `datastarBundle`) — never
      // fetch a moving CDN branch at runtime.
      Elem.script [ Attr.type' "module"; Attr.src "/dashboard/datastar.js" ] []
      Elem.link [ Attr.rel "stylesheet"; Attr.href "/dashboard/dashboard.css" ]
      // Self-hosted JetBrains Mono (see `dashboardFonts`) — after the
      // stylesheet so its full fallback stack wins; the dashboard makes no
      // external network requests.
      Elem.style [] [ Text.raw fontFaceCss ]
    ]
    // The ceiling goes on BODY, not on the signals div beside it: that div and #main are siblings,
    // so a custom property set there never reaches .live-dock and the drag would silently do nothing
    // (measured: rootDiv read 198px while the dock still resolved min(30vh, 18rem)). Body is the
    // common ancestor of both.
    Elem.body [ Ds.safariStreamingFix; Attr.create "data-connected" "true"; Ds.attr' ("style", sprintf "'--dock-max-height:' + $%s" Signals.DockHeight) ] [
      Elem.div [ Ds.onInit (DashboardConnection.streamGet (sprintf "/dashboard/stream/%s" (Uri.EscapeDataString clientId))); Ds.onInit (sprintf "try{var v=localStorage.getItem('sagefs.dockHeight');if(v)$%s=v}catch(e){}" Signals.DockHeight); Sink.signal Signals.DockHeight (UserText.ofString Signals.DockHeightDefault); Ds.signal (Signals.DockResizing, false); Ds.onInit (sprintf "try{var v=localStorage.getItem('sagefs.paneLayout');if(v)$%s=v}catch(e){}" SageFs.Server.DockPaneLayout.PaneLayoutSignal); Sink.signal SageFs.Server.DockPaneLayout.PaneLayoutSignal (UserText.ofString "stacked"); Ds.onInit (sprintf "try{var v=localStorage.getItem('sagefs.paneSplit');if(v)$%s=v}catch(e){}" SageFs.Server.DockPaneLayout.PaneSplit); Sink.signal SageFs.Server.DockPaneLayout.PaneSplit (UserText.ofString "13rem"); Ds.signal (SageFs.Server.DockPaneLayout.PaneResizing, false); Ds.signal (Signals.HelpVisible, false); Ds.signal (Signals.SidebarOpen, true); Ds.signal (Signals.Connected, true); Sink.signal Signals.ViewingSessionId (UserText.ofString initialSessionId); Sink.signal Signals.ClientId (UserText.ofString clientId); Ds.signal (Signals.Code, ""); Sink.signal Signals.NewSessionDir (UserText.ofString defaultWorkingDir); Ds.signal (Signals.ManualProjects, ""); Ds.signal (Signals.Theme, ""); Ds.signal (Signals.CursorPos, "0"); Ds.signal (Signals.TestFilter, "all"); Ds.signal (Signals.BindingsPanelOpen, true); Ds.signal (Signals.FrictionEndpoint, ""); Ds.signal (Signals.FrictionToken, ""); Ds.signal (Signals.FrictionEdits, "{}"); Ds.signal (Signals.FrictionSending, false); Ds.signal (Signals.AlarmBannerOpen, false); Ds.signal (Signals.FailureNarrativesOpen, false); Ds.signal (Signals.FilmstripOpen, false); Ds.signal (Signals.DiagnosticsOpen, false); Ds.signal (Signals.EvaluateSectionOpen, false); Ds.signal (Signals.PerfStatsOpen, false); Ds.signal (Signals.NewSessionOpen, false); Sink.signal NewSessionDialog.NewSessionNames.TargetSignal (UserText.ofString (NewSessionDialog.TargetKind.key NewSessionDialog.TargetKind.LoadProjects)); Ds.signal (NewSessionDialog.NewSessionNames.ProjectsSignal, Array.empty<string>); Sink.signal NewSessionDialog.NewSessionNames.WorkflowSignal (UserText.ofString (NewSessionDialog.WorkflowChoice.key NewSessionDialog.WorkflowChoice.defaultChoice));Ds.signal (Signals.HotReloadFilesOpen, false); Ds.signal (Signals.FrictionPanelOpen, false); Ds.signal (Signals.FrictionHistoryOpen, false); Ds.signal (Signals.SessionContextOpen, false); Ds.signal (Signals.SessionContextAssembliesOpen, false); Ds.signal (Signals.SessionContextNamespacesOpen, false); Ds.signal (Signals.SessionContextFailedOpensOpen, true); Ds.signal (Signals.SessionContextTimingOpen, false); Ds.signal (Signals.SessionContextFilesOpen, false); Ds.signal (Signals.ShadowedBindingsOpen, false); Ds.signal (Signals.CohortPanelOpen, false); Ds.signal (Signals.HygienePanelOpen, false); Ds.signal (Signals.CohortMatrixTextOpen, false); Ds.signal (Signals.CohortTerritoryTextOpen, false); Ds.signal (Signals.CohortViewingSeq, "");
                // Chat-style output following (see `OutputFollow`). The browser's
                // own state lives here, outside #main, so no morph resets it;
                // the server's feed signals are seeded here too and then
                // re-rendered onto #output-panel by every push.
                Ds.signal (Signals.OutputPinned, true); Ds.signal (Signals.OutputSeenEvals, 0); Ds.signal (Signals.OutputFollowSession, ""); Ds.signal (Signals.OutputScrollTop, 0); Ds.signal (Signals.OutputScrollHeight, 0);
                Ds.signal (Signals.OutputFeedSession, ""); Ds.signal (Signals.OutputFeedEvals, 0); Ds.signal (Signals.OutputFeedRev, 0) ] []
      // What the page believes about the daemon, and the two banners that say it. See `DashboardConnection`.
      Elem.div (DashboardConnection.monitorAttributes version) []
      // The browser's own clock, which every "up 5m" / "last: 3m ago" label counts against. Out here
      // so no morph of #main can reset it; the server renders only the moments (see `ElapsedClock`).
      Elem.div ElapsedClock.attributes []
      DashboardConnection.hardBanner ()
      DashboardConnection.softBanner ()
      // The dock's own signals (filter, pins, the pane pin), declared once out here so no morph can reset them.
      Elem.div LiveBindingsDock.DockSignals.initial []
      Elem.div [ Attr.id DomIds.Main ] [ initialContent ]
      // A notice for the first paint (`renderLanding` says why it fell back). Out here beside #main, so the stream's morph of
      // #main does not wipe it and the person can read it and dismiss it.
      notice
      // Polite announcement of unseen evals. Out here in the shell rather than
      // next to the pill, because a morph rewrites text inside #main and a
      // live region would re-announce on every push.
      Elem.div [ Attr.class' "sr-only"; Attr.create "role" "status"; Attr.create "aria-live" "polite"; Attr.create "aria-atomic" "true"; Ds.text OutputFollow.announceExpr ] []
      completionInsertScript ()
      evaluatePopoverFocusScript ()
      LiveBindingsDock.flashScript ()
      keyboardHandlerScript ()
    ]
  ]

/// The shell with no notice.
let renderShell (version: string) (clientId: string) (initialSessionId: string) (defaultWorkingDir: string) (initialContent: XmlNode) =
  renderShellOf
    { ShellVersion = version
      ShellClientId = clientId
      ShellInitialSessionId = initialSessionId
      ShellDefaultWorkingDir = defaultWorkingDir
      ShellContent = initialContent
      ShellNotice = Text.raw "" }

/// Every session the sidebar lists, in registry order, as typed cards (never
/// re-parsed from the TUI's text) with the per-session enrichments each card
/// renders: tests, coverage, bindings, agent presence.
///
/// Takes the session list as a parameter (rather than fetching it) so a
/// caller that already has a fresh list — the SSE push loop fetches one
/// every tick to reconcile the viewed session — never pays for a second,
/// redundant `GetAllSessions` read building the sidebar cards.
///
/// `viewedContext` carries the currently-viewed session's id and its
/// already-fetched `WarmupContext` (when the caller has one in hand), reused
/// to compute that ONE card's real `SessionHealth` verdict for free. Every
/// other card classifies with `warmup = None` rather than pay a worker HTTP
/// round trip per session per push — see `liveSessionCards`'s doc comment.
///
/// `teardowns` is what the daemon is taking down at this moment (`TeardownRegistry`). Each listed session in it
/// gets a card that says so, so the POST that asked for a stop and every stream push after it draw the same card.
/// A session in `teardowns` that the list no longer carries has nothing to draw and is left out.
/// Per-session workflow labels, built from the same SessionInfos as the cards.
let private workflowLabelsOf (sessions: WorkerProtocol.SessionInfo list) : Map<string, string> =
  sessions |> List.map (fun s -> WorkerProtocol.SessionId.value s.Id, s.Workflow |> WorkflowTypes.SessionWorkflow.label) |> Map.ofList

let buildSessionCardsFrom
  (q: DashboardQueries)
  (teardowns: Map<WorkerProtocol.SessionId, TeardownRegistry.Teardown>)
  (viewedContext: (WorkerProtocol.SessionId * WarmupContext option) option)
  (sessions: WorkerProtocol.SessionInfo list)
  : ParsedSession list =
  let warmupContextFor sid =
    match viewedContext with
    | Some (viewedId, ctx) when viewedId = sid -> ctx
    | _ -> None
  // The source is read for the viewed session (its warmup report is in hand) and for a session mid-rebuild (which answers
  // without reading the disk). Any other card says it was not read, rather than reading a worker per card per push.
  let sourceFor (card: ParsedSession) : CardSource =
    match sessions |> List.tryFind (fun s -> s.Id = card.Id) with
    | None -> CardSource.NotReadOnThisCard
    | Some info ->
      match viewedContext, info.Rebuild with
      | Some (viewedId, _), _ when viewedId = card.Id -> CardSource.Read (SourceStateProbe.ofSession info (SourceStateProbe.WarmupReading.ofFetch (warmupContextFor card.Id)))
      | _, LastRebuild.Latest (RebuildOutcome.InProgress _) -> CardSource.Read (SourceStateProbe.ofSession info SourceStateProbe.WarmupReading.NotReported)
      | _ -> CardSource.NotReadOnThisCard
  liveSessionCards DateTime.UtcNow q.GetStatusMsg (q.GetSessionEvalCounts ()) warmupContextFor sessions
  |> List.map (fun card ->
    { card with
        Teardown = TeardownRegistry.TeardownState.ofLookup teardowns card.Id
        Source = sourceFor card
        TestSummary = q.GetSessionTestSummary card.Id
        CoverageSummary = q.GetSessionCoverageSummary card.Id
        TestTreemapEntries = q.GetSessionTestTreemap card.Id
        CoverageTreemap = q.GetSessionCoverageTreemap card.Id
        BindingEntries = q.GetSessionBindings card.Id
        AgentBadges = q.GetSessionAgentBadges card.Id
        GuidanceCssClass = q.GetSessionGuidanceCss card.Id
        SelfHostStaleness = q.GetSessionSelfHostStaleness card.Id })

/// Standalone entry point for callers that do not already have a fresh
/// session list in hand — fetches once, then delegates to `buildSessionCardsFrom`.
/// No viewed session is known here, so every card classifies conservatively
/// (`warmup = None`).
let buildSessionCards (q: DashboardQueries) (infra: DashboardInfra) : System.Threading.Tasks.Task<ParsedSession list> =
  task {
    let! sessions = q.GetAllSessions ()
    return buildSessionCardsFrom q (infra.Teardowns.Current ()) None sessions
  }

/// What the viewed session's Ready is worth, from the viewed card: its own source reading (the push loop reads the viewed
/// session's source, and a card whose source was not read says so) and the freshness the registry holds. A session that has
/// no card (the registry no longer lists it) is judged by its state alone, which never reads as a plain Ready.
let viewedReadiness (state: SessionState) (viewed: WorkerProtocol.SessionId) (cards: ParsedSession list) : Readiness =
  match cards |> List.tryFind (fun card -> card.Id = viewed) with
  | Some card ->
    let source =
      match card.Source with
      | CardSource.Read read -> read
      | CardSource.NotReadOnThisCard -> SourceState.Unknown UnknownReason.NotAssessed
    Readiness.decide state source card.Freshness
  | None -> Readiness.ofStateAlone state

/// What can be done about the viewed session's build, from the viewed card's own source reading: the same decision
/// (`CardSource.remedy`) the card's button reads, so the live bindings pane's note and the card's button appear together. A session
/// with no card has nothing to offer.
let viewedRemedy (viewed: WorkerProtocol.SessionId) (cards: ParsedSession list) : Remedy =
  match cards |> List.tryFind (fun card -> card.Id = viewed) with
  | Some card -> CardSource.remedy card.Source
  | None -> Remedy.NothingToDo

let private buildOutputPanelsFrom
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (sessions: WorkerProtocol.SessionInfo list)
  (sessionId: WorkerProtocol.SessionId)
  (sessionState: SessionState)
  (warmupProgress: string)
  (wCtx: WarmupContext option)
  : System.Threading.Tasks.Task<XmlNode * XmlNode * XmlNode * ParsedSession list> =
  task {
    let! previous = q.GetPreviousSessions ()
    // Cards and header are one reading of the viewed session.
    let cards, creating = buildSessionCardsFrom q (infra.Teardowns.Current ()) (Some (sessionId, wCtx)) sessions, q.IsCreatingSession ()
    let sessionsPanel = renderSessionsForSessionWithLabels (WorkerProtocol.SessionId.value sessionId) cards creating (workflowLabelsOf sessions)
    let sessionPicker =
      match cards.IsEmpty && not creating with
      // This is a rare defensive fallback (a specific session was requested
      // but zero live sessions exist), not the primary "no session" landing
      // — that's buildNoSessionSnapshotWithSessions below, which threads the
      // real per-connection sort choice. No clientId is available here, so
      // this path always renders the default order.
      | true -> renderSessionPicker previous
      | false -> renderSessionPickerEmpty
    // Build a meaningful placeholder so the output panel always shows SOMETHING
    // when the session exists but hasn't produced eval output yet.
    let emptyPlaceholder =
      match warmupProgress.Length > 0 with
      | true -> sprintf "%s %s" (Glyphs.text Glyph.Busy) warmupProgress
      | false ->
        match sessionState with
        | SessionState.Ready -> "Ready — type code in the evaluator below, or use the MCP tools"
        | SessionState.Uninitialized
        | SessionState.WarmingUp
        | SessionState.Evaluating
        | SessionState.Faulted -> SessionState.label sessionState
    let evalsFinished = q.GetSessionEvalCounts () |> Map.tryFind sessionId |> Option.defaultValue 0
    let computeResult () =
      // Per-session regions use the caller's immutable viewing session,
      // never the Elm runtime's global active session.
      match q.GetElmRegionsForSession sessionId with
      | Some regions ->
        let outputRegion = regions |> List.tryFind (fun r -> r.Id = "output")
        // DIAGNOSTIC: log output region content length
        outputRegion |> Option.iter (fun r ->
          Log.info "[buildOutputPanels] outputRegion.Content.Length=%d sessionId=%s" r.Content.Length (WorkerProtocol.SessionId.value sessionId))
        let outNode =
          match outputRegion with
          | Some r ->
            let lines = parseOutputLines r.Content
            match lines.IsEmpty with
            | true -> renderOutputForSession (WorkerProtocol.SessionId.value sessionId) evalsFinished lines emptyPlaceholder
            | false -> renderOutputForSession (WorkerProtocol.SessionId.value sessionId) evalsFinished lines "No output yet"
          | None -> renderOutputForSession (WorkerProtocol.SessionId.value sessionId) evalsFinished [] emptyPlaceholder
        (outNode, sessionsPanel, sessionPicker, cards)
      | None ->
        (renderOutputForSession (WorkerProtocol.SessionId.value sessionId) evalsFinished [] emptyPlaceholder, sessionsPanel, sessionPicker, cards)
    return computeResult ()
  }

let resolveViewingSession
  (requestedSession: string option)
  (sessions: WorkerProtocol.SessionInfo list)
  : WorkerProtocol.SessionId option =
  let requested =
    requestedSession
    |> Option.bind (WorkerProtocol.SessionId.validate >> Result.toOption)
    |> Option.filter (fun sessionId -> sessions |> List.exists (fun session -> session.Id = sessionId))
  requested

/// How a dashboard action went, in the three tones the viewer is told in.
[<RequireQualifiedAccess>]
type ActionOutcome =
  /// Under way, or nothing to do.
  | Info of string
  | Success of string
  | Failure of string

/// Where a session action says how it went.
///
/// Those actions used to write to `#eval-result`, which sits inside the
/// Evaluate popover, a `<details>` that is closed until the viewer presses λ or
/// `e`. A Run App that failed to build, a Purge that errored, a project switch
/// that could not load: nothing on screen changed and nothing was said.
///
/// The notice is appended to `<body>`. That is outside every `<details>`, and
/// outside `#main`, which the stream re-renders and would wipe it. Each new
/// notice removes the one before it, and it has a dismiss button.
module ActionResult =
  /// Where the notice is attached. A Datastar selector, not an id.
  let [<Literal>] Selector = "body"
  let [<Literal>] CssClass = "action-result"

  let private replacePrevious =
    sprintf "document.querySelectorAll('.%s').forEach(function(n){if(n!==el)n.remove()})" CssClass

  let private dismiss = sprintf "el.closest('.%s').remove()" CssClass

  // Clear a toast after a few seconds; the dismiss button still works sooner.
  // It is feedback, not a fixture — it must not cover the card or its buttons.
  let private autoDismiss =
    "setTimeout(function(){var n=el.closest('." + CssClass + "');if(n)n.remove()},4000)"

  let private placement =
    "position:fixed;bottom:2.25rem;right:1rem;max-width:min(42rem,calc(100vw - 2rem));z-index:200;"
    + "display:flex;gap:0.5rem;align-items:flex-start;padding:0.4rem 0.6rem;"
    + "background:var(--bg-default);border:1px solid var(--border-normal);box-shadow:0 2px 8px rgba(0,0,0,0.35);"

  let render (outcome: ActionOutcome) : XmlNode =
    let role, tone, text =
      match outcome with
      | ActionOutcome.Info t -> "status", "output-info", t
      | ActionOutcome.Success t -> "status", "output-result", t
      | ActionOutcome.Failure t -> "alert", "output-error", t
    Elem.div
      [ Attr.class' CssClass
        Attr.style placement
        Sink.attr "role" (UserText.ofString role)
        testid "action-result"
        Ds.onInit replacePrevious
        Ds.onInit autoDismiss ]
      [ Elem.pre
          [ Attr.class' (sprintf "output-line %s" tone)
            Attr.style "margin:0;white-space:pre-wrap;flex:1;" ]
          [ textEnc text ]
        Elem.button
          [ Attr.class' "session-btn"
            Attr.style "width:auto;padding:0 6px;"
            Attr.create "aria-label" "Dismiss this message"
            Attr.create "title" "Dismiss"
            Sink.onClick dismiss ]
          [ Text.raw "×" ] ]

  /// Say how an action went, in a place the viewer can see.
  let patch (ctx: HttpContext) (outcome: ActionOutcome) : Threading.Tasks.Task =
    Falco.Datastar.Response.sseStringElementsOptions
      ctx
      { StarFederation.Datastar.FSharp.PatchElementsOptions.Defaults with
          Selector = ValueSome Selector
          PatchMode = StarFederation.Datastar.FSharp.ElementPatchMode.Append }
      (renderNode (render outcome))

/// How many render pushes in a row have failed on one dashboard connection.
[<RequireQualifiedAccess>]
type PushStreak =
  | Healthy
  | Failing of count: int * lastReason: string

/// What a push result asks the stream to do about it.
[<RequireQualifiedAccess>]
type PushEffect =
  | NoEffect
  /// The first failure of a streak: log it at Warn, once.
  | LogStreakStart of reason: string
  /// The second in a row: the page says it failed to render.
  | ShowNotice of reason: string
  /// The first push that worked after a notice was shown: say it is back.
  | ClearNotice

/// A failing `pushState` used to be logged at Debug and dropped while the
/// heartbeat kept the page "connected": the content froze with no banner and
/// nothing in a default log. One failure is a blip and is only logged; the
/// second in a row means the page is stale, and says so.
module PushStreak =
  /// Failures in a row before the page is told.
  let [<Literal>] NoticeAfter = 2

  let healthy : PushStreak = PushStreak.Healthy

  let failed (streak: PushStreak) (reason: string) : PushStreak * PushEffect =
    match streak with
    | PushStreak.Healthy -> PushStreak.Failing (1, reason), PushEffect.LogStreakStart reason
    | PushStreak.Failing (count, _) ->
      let next = count + 1
      match next with
      | NoticeAfter -> PushStreak.Failing (next, reason), PushEffect.ShowNotice reason
      | _ -> PushStreak.Failing (next, reason), PushEffect.NoEffect

  let succeeded (streak: PushStreak) : PushStreak * PushEffect =
    match streak with
    | PushStreak.Healthy -> PushStreak.Healthy, PushEffect.NoEffect
    | PushStreak.Failing (count, _) when count >= NoticeAfter -> PushStreak.Healthy, PushEffect.ClearNotice
    | PushStreak.Failing _ -> PushStreak.Healthy, PushEffect.NoEffect

  let noticeText (reason: string) : string = sprintf "dashboard failed to render: %s" reason

/// What a dashboard stream should view on its next push. A session can die
/// outside this page's own teardown path — an MCP stop, a worker crash,
/// another client — so every push reconciles against the sessions that exist.
[<RequireQualifiedAccess>]
type ViewingDecision =
  /// The viewed session is still live.
  | Keep of WorkerProtocol.SessionId
  /// The viewed session is gone; view the first live session instead.
  | SwitchTo of WorkerProtocol.SessionId
  /// Nothing is selected, or nothing is left to view.
  | ShowPicker

/// A live session is any that is not Stopped (a Stopped worker is gone). The
/// first live session is the default the dashboard shows when nothing specific
/// is selected — the picker is for "no sessions to show", never a landing
/// state to sit on while a live session exists.
let firstLiveSession (sessions: WorkerProtocol.SessionInfo list) : WorkerProtocol.SessionId option =
  sessions
  |> List.filter (fun s -> s.Status <> WorkerProtocol.SessionLifecycleStatus.Stopped)
  |> List.tryHead
  |> Option.map (fun s -> s.Id)

/// Pure viewing reconciliation: keep a live viewed session; otherwise — whether
/// nothing is selected or the selected session has died — default to the first
/// live session, and show the picker ONLY when there are zero live sessions.
/// A newly-created session must therefore appear in the output panel on the
/// next push, not leave the tab sitting on the picker (the picker exists for
/// the empty-daemon case alone).
let reconcileViewing
  (current: WorkerProtocol.SessionId option)
  (sessions: WorkerProtocol.SessionInfo list)
  : ViewingDecision =
  let live = sessions |> List.filter (fun s -> s.Status <> WorkerProtocol.SessionLifecycleStatus.Stopped)
  match current with
  | Some sid when live |> List.exists (fun s -> s.Id = sid) -> ViewingDecision.Keep sid
  | _ ->
    match live with
    | first :: _ -> ViewingDecision.SwitchTo first.Id
    | [] -> ViewingDecision.ShowPicker

/// Whether a daemon state change can alter the worker-fetched panels (eval
/// stats, hot-reload state, warmup context), so the push must re-fetch them
/// instead of reusing the TTL cache — reusing it across a real change would
/// render identical HTML and wrongly suppress the morph.
let invalidatesWorkerData (change: SseEvent) =
  match change with
  | SseEvent.ModelChanged _
  | SseEvent.HotReloadChanged _
  | SseEvent.ReloadReported _
  | SseEvent.FileReloaded _
  | SseEvent.WarmupProgress _
  | SseEvent.SessionReady _
  | SseEvent.SessionSwitched _
  | SseEvent.SessionFaulted _ -> true
  | SseEvent.SessionProgress
  | SseEvent.SystemAlarm _
  // The cohort panel reads the owner's published frame on every push; no
  // worker data is involved.
  | SseEvent.CohortChanged _ -> false
  // The dashboard's own stateChangedEvent stream only ever carries "state"
  // channel cases (DaemonMode.fs triggers exactly the nine cases above) —
  // the "session" channel cases below are pushed on a separate broadcast
  // (McpServer's SessionEventBroadcast) and never reach this match today.
  // Kept exhaustive rather than a wildcard so a future rewire that DID
  // route one of these through this stream is forced to decide, here,
  // whether it invalidates the worker-fetched panels.
  | SseEvent.WarmupContextSnapshot _
  | SseEvent.HotReloadSnapshot _
  | SseEvent.HotReloadFileToggled _
  | SseEvent.SessionActivated _
  | SseEvent.SessionCreated _
  | SseEvent.SessionStopped _
  | SseEvent.WorkflowSwitching _
  | SseEvent.WorkflowSwitched _
  | SseEvent.SessionHealthChanged _ -> false

/// Whether a coalesced burst of stream commands asked this connection to view
/// another session.
[<RequireQualifiedAccess>]
type BurstRetarget =
  | NoRetarget
  /// View this session (None = the picker) — the last retarget in the burst.
  | RetargetTo of WorkerProtocol.SessionId option

/// Whether a coalesced burst of stream commands asked this connection to
/// change its cohort time-scrubber target (§6.5, Phase 2 item 16) — the
/// `BurstRetarget` pattern applied to `SetCohortViewingSeq`.
[<RequireQualifiedAccess>]
type BurstCohortViewingSeq =
  | NoChange
  /// Set the viewed seq to this (the last such command in the burst) —
  /// `None` moves this tab back to live.
  | SetTo of int64<SageFs.Measures.ledgerSeq> option

/// One push's worth of coalesced stream commands. A burst of state changes is
/// rendered once, but a retarget arriving inside the burst is never dropped:
/// the browser has already moved its viewing-session signal, and a lost
/// retarget leaves the stream re-rendering the old session over the switch.
/// Same reasoning applies to a cohort-scrub retarget arriving mid-burst.
type StreamBurst = { Retarget: BurstRetarget; WorkerInvalidated: bool; CohortViewingSeq: BurstCohortViewingSeq }

module StreamBurst =
  let empty = { Retarget = BurstRetarget.NoRetarget; WorkerInvalidated = false; CohortViewingSeq = BurstCohortViewingSeq.NoChange }

  let add (burst: StreamBurst) (command: DashboardStreamCommand) =
    match command with
    | DashboardStreamCommand.RetargetView target ->
      { burst with Retarget = BurstRetarget.RetargetTo target }
    | DashboardStreamCommand.StateChange change ->
      { burst with WorkerInvalidated = burst.WorkerInvalidated || invalidatesWorkerData change }
    | DashboardStreamCommand.SetCohortViewingSeq seqOpt ->
      { burst with CohortViewingSeq = BurstCohortViewingSeq.SetTo seqOpt }

  let ofCommands (commands: DashboardStreamCommand list) =
    commands |> List.fold add empty

/// Per-connection render-skip guard (roast-6 Finding #10). The no-change
/// suppression above (`lastPushedMain`) already stops an unchanged tick from
/// SENDING a morph, but it decides that only AFTER paying for the expensive
/// part: `renderMainContent snap |> renderNode` composes the whole page's
/// XmlNode tree and serializes it to an HTML string on every single tick,
/// even when nothing this connection would show actually changed. Building
/// the DashboardSnapshot itself is comparatively cheap (the worker-fetched
/// panels are already TTL-cached above) — the render+string-materialization
/// step is the cost this guard exists to skip.
///
/// A monotonic version tracks the content this connection last rendered.
/// Equal `'Snapshot` values — literally the same data `renderMainContent`
/// would otherwise re-walk — are Skip: `renderMainContent`/`renderNode`
/// never run for that tick, and no HTML string is ever materialized. Any
/// genuine difference (including the very first tick, which has nothing to
/// compare against) is Render, with the version bumped by exactly one.
[<RequireQualifiedAccess>]
module SnapshotRenderGuard =
  /// Monotonic version tag for the content a connection last rendered.
  /// Starts at 0 and only ever increases — bumped exactly once per tick
  /// whose snapshot content actually differs from what was last rendered.
  /// The case is private (mirroring WorkerProtocol.SessionId): a case named
  /// the same as its type is ambiguous to qualify from outside this module
  /// (`X.SnapshotVersion.next` can resolve to the constructor, not the
  /// companion module), so callers go through `initial`/`next` and compare
  /// versions with plain `=`/`>=` — never by unwrapping the int64.
  type SnapshotVersion = private SnapshotVersion of int64

  module SnapshotVersion =
    let initial = SnapshotVersion 0L
    let next (SnapshotVersion v) = SnapshotVersion (v + 1L)

  /// One connection's render memory: the last snapshot it actually rendered,
  /// and the version that content was assigned. `LastRendered = None` means
  /// this connection has never rendered — so the first tick always renders.
  type RenderMemory<'Snapshot> = {
    LastRendered: 'Snapshot option
    Version: SnapshotVersion
  }

  module RenderMemory =
    let initial<'Snapshot> : RenderMemory<'Snapshot> =
      { LastRendered = None; Version = SnapshotVersion.initial }

  [<RequireQualifiedAccess>]
  type Decision<'Snapshot> =
    /// Content changed (or this is the first tick) — render, send, and
    /// remember this as the connection's new RenderMemory.
    | Render of RenderMemory<'Snapshot>
    /// Content is identical to what this connection already rendered —
    /// skip renderMainContent/renderNode/send entirely for this tick.
    | Skip

  /// Pure decision — never touches renderMainContent/renderNode/IO. Equal
  /// `'Snapshot` values (F#'s structural equality, over the exact data the
  /// renderer would otherwise walk) are Skip; anything else is Render with
  /// the version bumped by exactly one past what this connection last saw.
  let decide (memory: RenderMemory<'Snapshot>) (candidate: 'Snapshot) : Decision<'Snapshot> =
    match memory.LastRendered with
    | Some last when last = candidate -> Decision.Skip
    | _ ->
      Decision.Render { LastRendered = Some candidate; Version = SnapshotVersion.next memory.Version }

/// How a batch of telemetry writes ended, with the value each signal last LANDED at on this connection.
[<RequireQualifiedAccess>]
type TelemetrySendResult =
  /// Every due sample was written.
  | Sent of lastSent: Map<string, int>
  /// A write threw. The samples before it landed and are recorded; it and the ones after it are not, so the next
  /// heartbeat tries them again.
  | WriteFailed of lastSent: Map<string, int> * error: exn

/// Whether this connection has already said that its telemetry is failing. A failing patch repeats on every
/// heartbeat, so it is said once per connection.
[<RequireQualifiedAccess>]
type TelemetryFailureLog =
  | NotYetSaid
  | AlreadySaid

/// Which telemetry samples a connection still has to send, and the order that keeps its record honest: a value is
/// remembered only after the write that carried it returned.
module TelemetrySend =
  /// The samples whose value differs from what this connection last landed (or that it never sent).
  let unsent (lastSent: Map<string, int>) (samples: TelemetrySample list) : TelemetrySample list =
    samples
    |> List.filter (fun sample ->
      match Map.tryFind sample.Signal lastSent with
      | Some sent -> sent <> sample.Megabytes
      | None -> true)

  /// Writes each due sample in turn and records it only once its write returned. The first write that throws ends
  /// the batch and is handed back, so the caller can report it; nothing after it is marked sent.
  let sendUnsent
    (write: TelemetrySample -> System.Threading.Tasks.Task)
    (lastSent: Map<string, int>)
    (samples: TelemetrySample list)
    : System.Threading.Tasks.Task<TelemetrySendResult> =
    task {
      let mutable landed = lastSent
      let mutable failure : exn voption = ValueNone
      for sample in unsent lastSent samples do
        match failure with
        | ValueSome _ -> ()
        | ValueNone ->
          try
            do! write sample
            landed <- Map.add sample.Signal sample.Megabytes landed
          with ex -> failure <- ValueSome ex
      return
        match failure with
        | ValueSome error -> TelemetrySendResult.WriteFailed (landed, error)
        | ValueNone -> TelemetrySendResult.Sent landed
    }

/// Read the page client id from a signals JSON body; empty when absent.
let private clientIdFromSignals (doc: System.Text.Json.JsonDocument) =
  match doc.RootElement.TryGetProperty(Signals.ClientId) with
  | true, p -> p.GetString()
  | _ -> ""

/// Retarget a specific browser's SSE stream to a viewing session — the
/// signal-driven counterpart of session selection (there is no URL query
/// parameter). The stream re-renders the appropriate output pane and confirms
/// the signal; if the stream has not connected yet the POST's own patch still
/// applies and the stream picks the target up on connect via its default.
let private retargetStream
  (infra: DashboardInfra)
  (clientId: string)
  (sessionId: WorkerProtocol.SessionId option)
  : unit =
  match clientId with
  | "" -> ()
  | id ->
    match infra.ConnectionChannels.TryGetValue id with
    | true, ch ->
      try ch.Post(DashboardStreamCommand.RetargetView sessionId)
      with :? ObjectDisposedException -> ()
    | _ -> ()

/// Adaptive live-bindings subscription for one browser connection. The
/// callback never writes to the SSE response directly — it posts a
/// ModelChanged state-change through the connection's channel so a full
/// #main morph is serialized and cannot interleave with other writes.
/// Module-scope (not nested in the stream handler) so the mailbox loop and
/// the initial/RetargetView paths share the same logic without forward-
/// reference ordering problems.
let private subscribeLiveBindings
  (infra: DashboardInfra)
  (clientId: string)
  (liveBindingsSub: (IDisposable option) ref)
  (sessionId: WorkerProtocol.SessionId)
  : unit =
  liveBindingsSub.Value |> Option.iter (fun d -> d.Dispose())
  let sidStr = WorkerProtocol.SessionId.value sessionId
  liveBindingsSub.Value <-
    infra.LiveBindingsAdaptive
    |> Option.bind (fun store ->
        Some (SageFs.Features.LiveBindingsAdaptive.subscribe store sidStr (fun _ ->
          match infra.ConnectionChannels.TryGetValue clientId with
          | true, ch ->
            try ch.Post(DashboardStreamCommand.StateChange (ModelChanged (0, 0)))
            with :? ObjectDisposedException -> ()
          | _ -> ())))

/// The time-scrubber's push-gate wiring (§6.5, Phase 2 item 16): overrides
/// an already-built `DashboardSnapshot`'s `CohortPanel` with the scrubbed
/// view when THIS connection is not live, using
/// `Features.CohortScrubber.resolveViewedFrame` (the pure gate — see its
/// own doc comment for why a set viewing seq can never resolve back to the
/// live frame). Applied post-hoc to the snapshot rather than by widening
/// `buildDashboardSnapshotWithSessions`/`buildNoSessionSnapshotWithSessions`'s
/// signatures: those functions build the daemon's SHARED state and have no
/// notion of "this one connection" — only the SSE stream loop does.
///
/// Composing this BEFORE `SnapshotRenderGuard.decide` (both call sites, in
/// `pushState`) is what makes scrubbing pin the view: `frameAtSeq` replays
/// a FIXED prefix of an append-only ledger, so its output — and therefore
/// this override's output — never changes from tick to tick while the
/// viewed seq stays the same, even though `pushState` reruns every push.
/// The rest of the page (output, sessions, friction, …) still updates live
/// for this tab; only the cohort section is pinned, in keeping with the
/// single-fat-morph doctrine (`Dashboard.fs`'s header comment) — no new SSE
/// channel, no per-panel fragment renderer.
///
/// The lanes panel is truncated with the SAME `ledgerThroughSeq` clamp
/// `frameAtSeq` uses internally, so the lane view (which reads the ledger
/// directly, not the frame — see `renderCohortLanesPanel`'s doc comment)
/// agrees with the matrix/territory view about what "as of this seq" means.
let private applyCohortViewing
  (infra: DashboardInfra)
  (viewingSeq: int64<SageFs.Measures.ledgerSeq> option)
  (snap: DashboardSnapshot)
  : DashboardSnapshot =
  let ledger = infra.ReadCohortLedger ()
  let latest = Features.CohortScrubber.latestSeq ledger
  let scrubControl = renderCohortScrubControl viewingSeq latest
  match Features.CohortScrubber.resolveViewedFrame ledger [||] (infra.ReadCohortFrame ()) viewingSeq with
  | Features.CohortScrubber.ViewedFrame.Live _ ->
    if snap.SessionId = "" then snap
    else { snap with CohortPanel = Elem.div [] [ scrubControl; snap.CohortPanel ] }
  | Features.CohortScrubber.ViewedFrame.Scrubbed(frame, seq) ->
    let prefixLedger = Features.CohortScrubber.ledgerThroughSeq ledger seq
    { snap with
        CohortPanel =
          Elem.div [] [
            scrubControl
            renderCohortPanel frame
            renderCohortLanesPanel prefixLedger
          ] }

/// How many pages' choices are held before the oldest is evicted. A daemon that
/// runs for weeks sees far more page loads than that, and only recent pages can
/// still be connected.
[<Literal>]
let private pageChoiceCapacity = 4096

/// This page's "Resume Previous" sort choice, keyed by page client id
/// — the same per-tab convention as `currentSessionOpt`/`ConnectionChannels`
/// (a sort choice belongs to one browser tab, never a daemon global). Unlike
/// the cohort scrubber's per-tab state, this needs no push-loop command: the
/// stream loop already knows its own `clientId` and can read this shared
/// dictionary directly on its next tick, so a change made by the POST
/// handler below is picked up naturally without a forced re-render — the
/// POST's own response morph already shows it immediately.
///
/// NOT removed when the connection closes. Datastar reconnects to the same URL
/// after any drop, and the new connection can start before the old one's cleanup
/// runs, so a cleanup that removed it deleted the choice the reconnect needed.
/// It belongs to the page, so `PageChoices` has no remove and is bounded instead.
let private previousSessionSortByClient = PageChoices<PreviousSessionSort>(pageChoiceCapacity)

/// This tab's friction opt-in (`/dashboard?panels=friction`), keyed by page
/// client id like the sort choice above: the GET records it and the stream reads
/// it on every push, for as long as the page lives (see the note above on why a
/// closing connection must not clear it). A tab that never asked gets the
/// default layout, which has no friction panel.
let private frictionOptInByClient = PageChoices<FrictionPanelOptIn>(pageChoiceCapacity)

/// Whether this tab asked for the friction panel. Read before the snapshot is built, so a tab that did not ask
/// never pays for the panel's SQLite read and signal pass.
let private frictionOptInFor (clientId: string) : FrictionPanelOptIn =
  match clientId with
  | null | "" -> FrictionPanelOptIn.NotOptedIn
  | id -> frictionOptInByClient.Find(id, FrictionPanelOptIn.NotOptedIn)

/// Everything panel visibility needs, read fresh on every push, so the
/// panels follow the session: switch to Hot Reload and its panel appears on
/// the next morph, a cohort's last member leaves and the cohort panel goes.
let private panelFactsFor
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (viewed: WorkerProtocol.SessionId option)
  (clientId: string)
  : PanelFacts =
  { Viewed =
      match viewed with
      | None -> ViewedSession.NoSession
      | Some sid -> ViewedSession.Viewing(q.GetSessionWorkflow sid, q.GetLiveTestActivity (WorkerProtocol.SessionId.value sid))
    Cohort = PanelFacts.cohortPresence (infra.ReadCohortFrame ())
    Friction = frictionOptInFor clientId
    // Code is checked once a session is in view; with none in view there is nothing that could have been checked.
    Diagnostics =
      match viewed with
      | None -> DiagnosticsCheck.NotChecked
      | Some _ -> DiagnosticsCheck.Checked (q.GetCurrentDiagnostics () |> List.length)
    Alarms = infra.SystemAlarmBuffer.Value |> List.length
    FailingTests =
      match viewed with
      | None -> 0
      | Some sid -> (FailureNarrativesPanelView.fromNarratives (q.GetFailureNarratives sid)).TotalFailureCount }

/// Where the movable panels sit, for every page of this daemon: the saved layouts of its data directory (`PaneLayoutStore`). Read on
/// every push (one stat while the file is unchanged), edited by the Panels menu's route, which then pushes every open page.
let paneLayouts = lazy (PaneLayoutStore.Store DaemonState.SageFsDir)

/// The layout a page is drawn with: the viewed session's workflow picks it, and the same facts that decided each panel's presence
/// say what each placed panel has to say on the menu.
let paneLayoutViewFor
  (q: DashboardQueries)
  (viewed: WorkerProtocol.SessionId option)
  (facts: PanelFacts)
  : PaneMenuView.PaneLayoutView =
  let workflow =
    match viewed with
    | None -> LayoutWorkflow.NoSession
    | Some sid -> PaneLayoutStore.ofSessionWorkflow (q.GetSessionWorkflow sid)
  PaneMenuView.PaneLayoutView.ofRead workflow (paneLayouts.Value.Read()) facts

/// The Live Bindings view this session shows: its workflow's axes, resolved across the global settings and the app's own
/// `.SageFs/settings.json` (the session's working directory is "this app"). A session with no working directory has only the
/// global layer.
let private liveBindingsViewPaths (workingDir: string) : SageFs.ConfigPaths = LiveBindingsWatch.pathsFor workingDir

let private liveBindingsResolved (workflow: WorkflowTypes.SessionWorkflow) (workingDir: string) (tab: SageFs.WatchTab) : SageFs.ResolvedView =
  SageFs.SettingsCatalog.viewForTab (liveBindingsViewPaths workingDir) (SageFs.ViewWorkflow.ofSessionWorkflow workflow) tab

/// What each page chose for the Live Bindings pane, keyed by page client id: the tab it has open (the tab-bar click posts it) and how it
/// shows each row (the picker posts it), read on every push for as long as the page lives. One owner with one lock, and an absent page reads
/// the default: a page that reloads has a new client id and starts on All with every row as it is. The page's `liveTab` signal says the same
/// tab, so what the page hides at once and what the server draws for it agree.
let pages = PageState.PageStore(PageState.PageCapacity)

/// What a page chose for how the Live Bindings pane looks.
let private pageLookOf (clientId: string) : PageState.PageLook = pages.Look clientId

/// Whether a build reads the worker or reuses what a stream kept of its last answers (`DashboardWorkerCache`).
[<RequireQualifiedAccess>]
type WorkerAnswers =
  | Fetch
  | Reuse of DashboardWorkerCache

/// What `buildDashboardSnapshotWithSessions` needs, by name: the queries and infrastructure it reads through, the session in view and the
/// one before it (to tell a switch), the working directory and theme the stream last saw, what the stream kept of the worker's answers, the
/// session list the caller already fetched, the friction panel's opt-in, and what the page chose for the Live Bindings pane.
type SnapshotInput =
  { Queries: DashboardQueries
    Infra: DashboardInfra
    CurrentSessionId: WorkerProtocol.SessionId
    LastSessionId: WorkerProtocol.SessionId
    LastWorkingDir: string
    LastThemeName: string
    Answers: WorkerAnswers
    Sessions: WorkerProtocol.SessionInfo list
    FrictionOptIn: FrictionPanelOptIn
    Look: PageState.PageLook }

/// What a build made: the snapshot, the session it ended up viewing, the theme it resolved, and what it read from the worker.
type SnapshotBuilt =
  { Snapshot: DashboardSnapshot
    SessionId: WorkerProtocol.SessionId
    ThemeName: string
    /// What the build read from the worker, for a stream to keep between ticks.
    Worker: DashboardWorkerCache }

/// Build a complete DashboardSnapshot from the current daemon state.
/// Independent of any HTTP/SSE context — called from both the initial GET render
/// and each SSE push. Returns the snapshot, the resolved session ID, and the
/// resolved theme name so the caller can update its tracking state.
///
/// `cachedWorkerData` lets an SSE stream reuse recent worker-fetched values
/// (eval stats / hot-reload state / warmup context) across high-frequency
/// ticks: the three fetches are the expensive per-push cost (worker HTTP
/// round-trips), and the render-diff guard means reusing a cache can never
/// SEND stale HTML — it only makes unchanged ticks cheaper. When None, all
/// three are fetched fresh (the initial GET render and cold pushes).
///
/// `sessions` is likewise a parameter rather than an internal fetch: the SSE
/// push loop already fetches the session list once per tick (to reconcile
/// the viewed session before rendering) and must not pay for a second
/// `GetAllSessions` read just to build the sidebar cards.
let buildDashboardSnapshotWithSessions (input: SnapshotInput) : System.Threading.Tasks.Task<SnapshotBuilt> =
  task {
    let q = input.Queries
    let infra = input.Infra
    let currentSessionId = input.CurrentSessionId
    let lastSessionId = input.LastSessionId
    let lastWorkingDir = input.LastWorkingDir
    let lastThemeName = input.LastThemeName
    let cachedWorkerData =
      match input.Answers with
      | WorkerAnswers.Reuse cache -> Some cache
      | WorkerAnswers.Fetch -> None
    let sessions = input.Sessions
    let frictionOptIn = input.FrictionOptIn
    let look = input.Look
    let tab = look.Tab
    let sessionId = currentSessionId
    let sid = WorkerProtocol.SessionId.value sessionId
    let lastSid = WorkerProtocol.SessionId.value lastSessionId
    let state = q.GetSessionState sessionId
    let workingDir = q.GetSessionWorkingDir sessionId
    let statsTask =
      match cachedWorkerData with
      | Some cache when cache.SessionId = sessionId -> System.Threading.Tasks.Task.FromResult cache.EvalStats
      | _ -> q.GetEvalStats sessionId
    let hrTask =
      match cachedWorkerData with
      | Some cache when cache.SessionId = sessionId -> System.Threading.Tasks.Task.FromResult cache.HotReloadState
      | _ -> q.GetHotReloadState sessionId
    let wCtxTask =
      match cachedWorkerData with
      | Some cache when cache.SessionId = sessionId -> System.Threading.Tasks.Task.FromResult cache.WarmupContext
      | _ -> q.GetWarmupContext sessionId
    let! stats = statsTask
    let! hrState = hrTask
    let! wCtx = wCtxTask
    let timelineStats = q.GetEvalTimeline()
    let evalStatsView = EvalStatsView.fromStats stats timelineStats
    let daemonHealth = q.GetDaemonHealth()
    // The one true, user-meaningful usability verdict for the VIEWED session
    // (SessionHealth.classify) — computed from the same facts get_fsi_status
    // and /api/sessions use, reusing the wCtx already fetched above for the
    // session-context panel so this costs no extra worker round trip. Never
    // hidden behind the ⊕ disclosure: Degraded/Failed render inline, right
    // under the process-liveness health bar (sagefs-ux-roast.md §1, §1.4 —
    // "the fix that reached no human").
    let viewedHealth =
      match sessions |> List.tryFind (fun s -> s.Id = sessionId) with
      | Some info ->
        SessionHealth.ofSession info wCtx
        |> SilentHost.healthOf (WorkerProtocol.SessionId.value info.Id) info.Status
      | None -> SessionHealth.Starting
    let failureNarrativesPanel =
      let pairs = q.GetFailureNarratives sessionId
      renderFailureNarratives (FailureNarrativesPanelView.fromNarratives pairs)
    let diagnosticsPanel = renderCurrentDiagnostics (q.GetCurrentDiagnostics())
    // Filmstrip panel removed from the UI (pushed the UI down for low-value
    // per-eval history); don't spend the per-push GetFilmstripEntries work.
    let themeName =
      match resolveThemePush infra.SessionThemes sid workingDir lastSid lastWorkingDir lastThemeName with
      | Some name -> name
      | None -> lastThemeName
    let connectionLabel =
      match infra.ConnectionTracker with
      | Some tracker ->
        let counts = tracker.GetAllCounts()
        let parts =
          [ match counts.Browsers > 0 with | true -> sprintf "%d browser%s" counts.Browsers (match counts.Browsers with | 1 -> "" | _ -> "s") | false -> ()
            match counts.McpAgents > 0 with | true -> sprintf "%d agent%s" counts.McpAgents (match counts.McpAgents with | 1 -> "" | _ -> "s") | false -> ()
            match counts.Terminals > 0 with | true -> sprintf "%d terminal%s" counts.Terminals (match counts.Terminals with | 1 -> "" | _ -> "s") | false -> () ]
        match parts.IsEmpty with
        | true -> Some (sprintf "%d connected" tracker.TotalCount)
        | false -> Some (String.Join(" · ", parts))
      | None -> None
    let hrPanel =
      match sid.Length > 0 with
      | true ->
        match hrState with
        | Some hr -> renderHotReloadPanelFull sid hr.files hr.watchedCount hr.kept hr.reflection
        | None -> renderHotReloadEmpty EmptyBecause.HotReloadStateUnanswered
      | false -> renderHotReloadEmpty EmptyBecause.NoSessionInView
    let scPanel =
      match sid.Length > 0 with
      | true ->
        match wCtx with
        | Some ctx' ->
          let fileStatuses =
            match hrState with
            | Some hr ->
              hr.files |> List.map (fun f ->
                let readiness =
                  ctx'.NamespacesOpened
                  |> List.exists (fun b -> f.path.EndsWith(b.Name, StringComparison.OrdinalIgnoreCase))
                  |> fun loaded -> match loaded with | true -> FileReadiness.Loaded | false -> FileReadiness.NotLoaded
                { Path = f.path; Readiness = readiness; LastLoadedAt = None; IsWatched = f.watched })
            | None -> []
          renderSessionContextPanel
            { SessionId = sid
              ProjectNames = []
              WorkingDir = q.GetSessionWorkingDir sessionId
              Status = SessionState.label (q.GetSessionState sessionId)
              Warmup = ctx'
              FileStatuses = fileStatuses
              Workflow = WorkflowTypes.SessionWorkflow.Interactive
              AutoOpenNamespaces = DirectoryConfig.autoOpenNamespacesForDirectory (q.GetSessionWorkingDir sessionId) }
        | None -> renderSessionContextEmpty EmptyBecause.WarmupNotReported
      | false -> renderSessionContextEmpty EmptyBecause.NoSessionInView
    // The cards come first: the header badge, the daemon health bar, the card and the live bindings pane's note all read the
    // viewed card's own reading, so they are built from it and cannot differ by a poll.
    let warmupProgress = q.GetWarmupProgress sessionId
    let! outputPanel, sessionsPanel, sessionPicker, cards = buildOutputPanelsFrom q infra sessions sessionId state warmupProgress wCtx
    // What the viewed session's Ready is worth, read from the viewed card's own source reading and the registry's freshness:
    // the header badge, the daemon health bar and the card all say this one thing.
    let readiness = viewedReadiness state sessionId cards
    // The one decision about what can be done: the card's button and the live bindings pane's note read it.
    let remedy = viewedRemedy sessionId cards
    // The header counts finished evals the way the viewed card does. The worker's own tally and the Elm model's differ by an
    // eval in flight, and two surfaces reading two tallies printed "13 evals" beside "evals: 12" for one session.
    let evalStatsView = HeaderEvals.agreeWithCard sessionId cards evalStatsView
    // The bottom dock. The live watch window takes priority; the text-parsed panel stands in for a session that has
    // not produced a live snapshot yet. DockPanes decides which of the two (or the reason line) is drawn.
    let bindingsSource =
      match q.GetLiveBindings sessionId with
      | Some view -> LiveBindingsDock.BindingsSource.ofWalked view
      | None ->
        LiveBindingsDock.BindingsSource.ofPrinted (
          resolveBindingsPanelSnapshot (q.GetBindingScopeSnapshot ()) (q.GetSessionBindings sessionId))
    // What the session's files say about each walked row: its persistence state and the knob it allows.
    let! tweakView =
      match bindingsSource with
      | LiveBindingsDock.WalkedBindings walked ->
        let files =
          match hrState with
          | Some hr -> Ok(hr.files |> List.map (fun f -> f.path, f.watched))
          | None -> Error "the session's worker did not list its project files"
        let reload =
          sessions
          |> List.tryFind (fun s -> s.Id = sessionId)
          |> Option.map (fun s -> s.Reload)
          |> Option.defaultValue SessionReload.NoReloadYet
        q.GetTweakView sessionId workingDir files walked.Snapshot reload
      | LiveBindingsDock.PrintedBindings _
      | LiveBindingsDock.NothingBound -> System.Threading.Tasks.Task.FromResult SageFs.Features.Tweak.BindingTweak.TweakView.none
    let bindingsPanel =
      let session =
        match sid.Length > 0 with
        | true -> DockPanes.SessionInView
        | false -> DockPanes.NoSessionInView
      let sessionWorkflow = q.GetSessionWorkflow sessionId
      let resolved = liveBindingsResolved sessionWorkflow workingDir tab
      // The view button and panel exist for a session whose view they would change.
      let controls =
        match session with
        | DockPanes.SessionInView ->
          let viewControls = LiveBindingsViewPanel.renderFor (WorkerProtocol.SessionId.value sessionId) (SageFs.ViewWorkflow.ofSessionWorkflow sessionWorkflow) tab resolved
          // The Watch tab's list is read from the same layers as the view, and answered from the values this push already holds.
          let mode, walk =
            match bindingsSource with
            | LiveBindingsDock.WalkedBindings walked -> SageFs.ValueWalk.toWalkMode walked.Notes.Mode, Some walked.Snapshot
            | LiveBindingsDock.PrintedBindings _
            | LiveBindingsDock.NothingBound -> SageFs.Features.LiveValueTree.WalkMode.Safe, None
          // What moved since the comparison point the loop took when it last settled green. Drawing only reads it.
          let sinceGreen =
            match walk with
            | Some snapshot -> LiveBindingsSinceGreen.said (q.GetSinceGreen (WorkerProtocol.SessionId.value sessionId)) snapshot
            | None -> LiveBindingsViewPanel.GreenSaid.NoGreenSettleYet
          Some { viewControls with Watch = LiveBindingsWatch.partsFor (WorkerProtocol.SessionId.value sessionId) (liveBindingsViewPaths workingDir) mode walk; Formats = look.Formats; Freshness = LiveBindingsViewPanel.LoopSaid.ofActivity (q.GetLiveTestActivity (WorkerProtocol.SessionId.value sessionId)) (q.GetBufferStanding (WorkerProtocol.SessionId.value sessionId)); SinceGreen = sinceGreen }
        | DockPanes.NoSessionInView -> None
      LiveBindingsDock.renderDockWithRemedy
        (RebuildRemedy.paneNote remedy)
        resolved.View
        controls
        tweakView
        session
        (WorkerProtocol.SessionId.value sessionId)
        bindingsSource
        (q.GetAppOutput sessionId)
    let liveTestingPanel = renderLiveTestingPanel (q.GetLiveTestActivity (WorkerProtocol.SessionId.value sessionId))
    let alarmPanel = renderAlarmBanner (infra.SystemAlarmBuffer.Value)
    // The viewed session's verdict used to be computed and discarded; render it under the tabline.
    let daemonHealthPanel = renderSessionHealthLine viewedHealth
    // Friction review panel — local store only. Built server-side so the
    // client never assembles raw telemetry. The read is synchronous SQLite;
    // an SSE stream reuses its last-built panel within the worker-data TTL
    // (the view only changes via friction-tool events that arrive through
    // their own push path, and the render-diff guard prevents stale sends).
    // The decision comes first: a tab that did not ask for the panel gets no read at all. Measured on a store at its
    // 5000-row cap, the build took about 35 to 55 ms per snapshot, and `PanelVisibility.apply` threw it away.
    let frictionPanelTask =
      match PanelContext.frictionPresence frictionOptIn, cachedWorkerData with
      | (PanelPresence.Hidden _ | PanelPresence.Quiet _), _ ->
        System.Threading.Tasks.Task.FromResult (Elem.div [ Attr.id DomIds.FrictionPanel ] [])
      | PanelPresence.Shown, Some cache ->
        match cache.FrictionPanel with
        | Some panel -> System.Threading.Tasks.Task.FromResult panel
        | None -> System.Threading.Tasks.Task.FromResult (Elem.div [ Attr.id DomIds.FrictionPanel ] [])
      | PanelPresence.Shown, None ->
        task {
          let! frictionStore = q.GetFrictionStore () |> Async.AwaitTask
          match frictionStore with
          | None -> return Elem.div [ Attr.id DomIds.FrictionPanel ] []
          | Some store ->
            let! reportResult = SageFs.Features.McpFrictionRecorder.Recorder.reportDirect store None
            let historyResult = store.ListSentReports ()
            match reportResult, historyResult with
            | Ok bundle, Ok history ->
              // Brief B8: thread the ObservedSignals bundle B7 already
              // computed (reportDirect ran ObservedFriction.detectAll once)
              // straight into the view — this is the single required
              // one-argument addition at this call site; no other logic
              // here changes.
              let view = SageFs.Features.FrictionReviewView.build bundle.Report bundle.ObservedSignals history
              return renderFrictionPanel view
            | _ -> return Elem.div [ Attr.id DomIds.FrictionPanel ] []
        }
    let! frictionPanel = frictionPanelTask
    let evalToPixelP50Ms, evalToPixelP99Ms = evalToPixelPercentiles ()
    // Wait-free (D4): dereferences the published frame pointer, no IO, no
    // mailbox round-trip — cheap enough to call on every push. The lane
    // view (§6.5) is rendered as a sibling, not folded into
    // renderCohortPanel itself — see renderCohortLanesPanel's doc comment.
    let cohortPanel =
      Elem.div [] [
        renderCohortPanelFor (infra.ReadHolderSilence ()) DateTime.UtcNow (infra.ReadCohortFrame ())
        renderCohortLanesPanel (infra.ReadCohortLedger ())
        renderTrunkPanel (infra.ReadTrunk ())
      ]
    // What the header says about the viewed session: the card's own display status (its colour, and the reason when it
    // faulted) beside the daemon's coarse state words. A session the list does not hold falls back to the state alone.
    let inView =
      let display =
        sessions
        |> List.tryFind (fun s -> s.Id = sessionId)
        |> Option.map (SessionDisplay.displayStatus DateTime.UtcNow)
        |> Option.defaultValue (SessionDisplayStatus.ofSessionState state)
      SessionInView.InPlay(state, display, readiness)
    let snap : DashboardSnapshot = {
              Version = infra.Version
              InView = inView
              SessionId = sid
              WorkingDir = workingDir
              WarmupProgress = warmupProgress
              WorkflowLabel = q.GetSessionWorkflow sessionId |> WorkflowTypes.SessionWorkflow.label
              EvalStats = evalStatsView
              AlarmPanel = alarmPanel
              DaemonHealth = daemonHealthPanel
              FailureNarrativesPanel = failureNarrativesPanel
              DiagnosticsPanel = diagnosticsPanel
              FilmstripPanel = Elem.div [] []
              ThemeName = themeName
              ConnectionLabel = connectionLabel
              HotReloadPanel = hrPanel
              LiveTestingPanel = liveTestingPanel
              SessionContextPanel = scPanel
              OutputPanel = outputPanel
              SessionsPanel = sessionsPanel
              SessionPicker = sessionPicker
              ThemePicker = renderThemePicker themeName
              ThemeVars = renderThemeVars themeName
              BindingsPanel = bindingsPanel
              FrictionPanel = frictionPanel
              CohortPanel = cohortPanel
              HygienePanel = renderHygienePanel (HygieneService.viewFor workingDir)
              ActiveProject = q.GetSessionActiveProject sessionId
              ProjectRoles = q.GetSessionProjectRoles sessionId
              App = q.GetSessionApp sessionId
              EvalToPixelP50Ms = evalToPixelP50Ms
              EvalToPixelP99Ms = evalToPixelP99Ms
            }
    return { Snapshot = snap; SessionId = sessionId; ThemeName = themeName; Worker = { SessionId = sessionId; EvalStats = stats; HotReloadState = hrState; WarmupContext = wCtx; FrictionPanel = Some frictionPanel } }
  }

/// Standalone entry point for callers that do not already have a fresh session list in hand (tests, one-off callers): it fetches the
/// list once, whatever `input.Sessions` holds, and builds with it.
let buildDashboardSnapshot (input: SnapshotInput) : System.Threading.Tasks.Task<SnapshotBuilt> =
  task {
    let! sessions = input.Queries.GetAllSessions ()
    return! buildDashboardSnapshotWithSessions { input with Sessions = sessions }
  }

/// Build the full-shell dashboard snapshot for the "no session in play" state:
/// the complete dashboard chrome (header, daemon health, sidebar Sessions panel,
/// New Session panel, statusline) renders ALWAYS — only the main-area content
/// differs. With no session to view, the main area shows the session picker
/// (with Resume Previous) instead of a session's output.
///
/// This is the same full shell `buildDashboardSnapshot` produces for a session;
/// session-dependent panels use their empty variants. It must NEVER render a
/// bare picker fragment — an empty #main outside this shell is what caused the
/// 0.6.460 blank screen (PatchElementsNoTargetsFound), and a bare-picker page
/// is what hid the Sessions sidebar in 0.6.470.
///
/// `sessions` is a parameter rather than an internal fetch for the same
/// reason as `buildDashboardSnapshotWithSessions`: the SSE push loop already
/// fetched a fresh list this tick to reconcile the viewed session, and must
/// not pay for a second `GetAllSessions` read to build the sidebar cards.
///
/// `previousSort` is this CONNECTION's chosen "Resume Previous" order —
/// read by the caller from `previousSessionSortByClient` (keyed by page
/// client id, same convention as `currentSessionOpt`/`ConnectionChannels`),
/// never a daemon global, so one tab's sort choice can never leak into
/// another tab's picker. `buildNoSessionSnapshotWithSessions` below is the
/// Recent-default compat entry point for callers with no such choice.
let buildNoSessionSnapshotWithSessionsSorted
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (sessions: WorkerProtocol.SessionInfo list)
  (previousSort: PreviousSessionSort)
  : System.Threading.Tasks.Task<DashboardSnapshot> =
  task {
    let! previous = q.GetPreviousSessions ()
    // The sidebar MUST list the live sessions (so a session created while
    // viewing the picker is clickable without a page reload), mirroring the
    // enrichment buildOutputPanelsFrom applies to the session view's sidebar.
    // The same typed cards the session view lists (Stopped filtered out).
    // No session is in play here, so there is nothing to classify — every
    // card is best-effort (warmup = None), same as buildSessionCards.
    let liveRows = buildSessionCardsFrom q (infra.Teardowns.Current ()) None sessions
    let daemonHealth = q.GetDaemonHealth()
    // The daemon-health bar is gone from the dashboard — the Settings page keeps its own view.
    let daemonHealthPanel = Elem.div [] []
    // No session in view, so no session's failures to show.
    let failureNarrativesPanel =
      renderFailureNarratives (FailureNarrativesPanelView.fromNarratives [])
    let diagnosticsPanel = renderCurrentDiagnostics (q.GetCurrentDiagnostics())
    // Filmstrip panel removed from the UI (pushed the UI down for low-value
    // per-eval history); don't spend the per-push GetFilmstripEntries work.
    let connectionLabel =
      match infra.ConnectionTracker with
      | Some tracker ->
        let counts = tracker.GetAllCounts()
        let parts =
          [ match counts.Browsers > 0 with | true -> sprintf "%d browser%s" counts.Browsers (match counts.Browsers with | 1 -> "" | _ -> "s") | false -> ()
            match counts.McpAgents > 0 with | true -> sprintf "%d agent%s" counts.McpAgents (match counts.McpAgents with | 1 -> "" | _ -> "s") | false -> ()
            match counts.Terminals > 0 with | true -> sprintf "%d terminal%s" counts.Terminals (match counts.Terminals with | 1 -> "" | _ -> "s") | false -> () ]
        match parts.IsEmpty with
        | true -> Some (sprintf "%d connected" tracker.TotalCount)
        | false -> Some (String.Join(" · ", parts))
      | None -> None
    // No session in view: the activity across every live session's tests. An empty id names the
    // primary session's cycle alone, which reads off while another session is running tests, so
    // each live session is asked by its own id and the answers are rolled up.
    let liveTestingPanel =
      liveRows
      |> List.map (fun card -> q.GetLiveTestActivity (WorkerProtocol.SessionId.value card.Id))
      |> LiveTestViewReads.rollUpActivity
      |> renderLiveTestingPanel
    let evalToPixelP50Ms, evalToPixelP99Ms = evalToPixelPercentiles ()
    let snap : DashboardSnapshot = {
      Version = infra.Version
      InView = SessionInView.NoSessionInPlay
      SessionId = ""
      WorkingDir = ""
      WarmupProgress = ""
      WorkflowLabel = "Interactive"
      EvalStats = { Count = 0; AvgMs = Timeouts.notRun.TotalMilliseconds; MinMs = Timeouts.notRun.TotalMilliseconds; MaxMs = Timeouts.notRun.TotalMilliseconds; Sparkline = ""; P50Ms = None; P95Ms = None }
      AlarmPanel = renderAlarmBanner (infra.SystemAlarmBuffer.Value)
      DaemonHealth = daemonHealthPanel
      FailureNarrativesPanel = failureNarrativesPanel
      DiagnosticsPanel = diagnosticsPanel
      FilmstripPanel = Elem.div [] []
      ThemeName = defaultThemeName
      ConnectionLabel = connectionLabel
      HotReloadPanel = renderHotReloadEmpty EmptyBecause.NoSessionInView
      LiveTestingPanel = liveTestingPanel
      SessionContextPanel = renderSessionContextEmpty EmptyBecause.NoSessionInView
      OutputPanel = renderOutputForSession "" 0 [] "No session in play — create or resume one to start."
      SessionsPanel = renderSessionsForSession "" liveRows false
      // The picker always shows in the no-session state (it is the "no session
      // in play" landing — Quick Start / Open Directory / Resume Previous),
      // while the sidebar lists the live sessions so any of them is one click
      // away. It stays visible even when sessions exist but none is selected.
      SessionPicker = renderSessionPickerSorted previousSort previous
      ThemePicker = renderThemePicker defaultThemeName
      ThemeVars = renderThemeVars defaultThemeName
      BindingsPanel = LiveBindingsDock.renderDock DockPanes.NoSessionInView "" LiveBindingsDock.NothingBound
      FrictionPanel = Elem.div [ Attr.id DomIds.FrictionPanel ] []
      // Cohort panel: only rendered when a session is selected (cohort data is
      // daemon-scoped and irrelevant without a session to scope it against).
      CohortPanel = Elem.div [] []
      // No session in view: the repository of the first live session, so the panel is there from the landing too.
      HygienePanel =
        renderHygienePanel (
          HygieneService.viewFor (
            match firstLiveSession sessions with
            | Some sid -> q.GetSessionWorkingDir sid
            | None -> ""))
      ActiveProject = None
      ProjectRoles = []
      App = AppRun.AppRunState.NotRunning
      EvalToPixelP50Ms = evalToPixelP50Ms
      EvalToPixelP99Ms = evalToPixelP99Ms
    }
    return snap
  }

/// Compat entry point for callers with no per-connection "Resume Previous"
/// sort choice to thread through — defaults to `Recent`. The live push loop
/// and teardown-to-picker path, which DO have a connection's remembered
/// choice, call `buildNoSessionSnapshotWithSessionsSorted` directly.
let buildNoSessionSnapshotWithSessions
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (sessions: WorkerProtocol.SessionInfo list)
  : System.Threading.Tasks.Task<DashboardSnapshot> =
  buildNoSessionSnapshotWithSessionsSorted q infra sessions PreviousSessionSort.Recent

/// Standalone entry point for callers that do not already have a fresh
/// session list in hand — fetches once, then delegates to
/// `buildNoSessionSnapshotWithSessions`. Only called from the initial GET
/// render, which always mints a brand-new client id (no prior sort choice
/// can exist for it yet), so it always renders the default order.
let buildNoSessionSnapshot
  (q: DashboardQueries)
  (infra: DashboardInfra)
  : System.Threading.Tasks.Task<DashboardSnapshot> =
  task {
    let! sessions = q.GetAllSessions ()
    return! buildNoSessionSnapshotWithSessions q infra sessions
  }

/// Create the SSE stream handler that pushes Elm state to the browser.
let createStreamHandler
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (clientId: string)
  : HttpHandler =
  fun ctx -> task {
    SageFs.Instrumentation.sseConnectionsActive.Add(1L)
    Response.sseStartResponse ctx |> ignore

    // The viewing session for this connection is driven by the browser's
    // `viewingSessionId` signal, NOT a URL query parameter. It starts at the
    // same server-side default as the initial render (first available session,
    // or the picker when none exist) and is re-targeted whenever the signal
    // changes via dashboard POST handlers (RetargetView on this channel).
    let! sessions = q.GetAllSessions ()
    // Default to the first LIVE session (mirrors the initial GET); reconcileViewing
    // re-checks on every push, so a session created later still gets picked up.
    let defaultViewingSession = firstLiveSession sessions
    let mutable currentSessionOpt = defaultViewingSession
    // The time-scrubber's per-tab `Viewing` (§6.5, Phase 2 item 16): `None`
    // (the default) means this tab renders the live cohort frame; `Some seq`
    // means it has scrubbed to that past ledger seq. Independent of session
    // retargeting — the cohort is daemon-scoped, not session-scoped (D4), so
    // switching the viewed SESSION never resets a scrub, and scrubbing never
    // affects any other connection's `currentCohortViewingSeq`.
    let mutable currentCohortViewingSeq : int64<SageFs.Measures.ledgerSeq> option = None
    let currentSessionStr = currentSessionOpt |> Option.map WorkerProtocol.SessionId.value |> Option.defaultValue ""
    infra.ConnectionTracker |> Option.iter (fun t -> t.Register(clientId, Browser, currentSessionStr))
    // A dashboard tab is a member too (sagefs-multiagent-vision.md §4.1):
    // record it in the SAME ActivityTracker instance MCP occupancy reads
    // (DaemonMode.fs threads one shared Tracker into both McpContext and
    // DashboardInfra), keyed by MemberId.Browser so it can never collide
    // with — or be evicted by — an MCP connection's identity.
    infra.ActivityTracker
    |> Option.iter (fun tracker ->
      AgentActivityTracker.recordToolCall
        tracker (MemberTable.MemberId.display (MemberTable.MemberId.Browser clientId))
        currentSessionStr None None DateTime.UtcNow)
    let mutable lastSessionId = currentSessionOpt |> Option.defaultValue (WorkerProtocol.SessionId.newId ())
    let mutable lastWorkingDir = ""
    let mutable lastThemeName = defaultThemeName
    // No-change suppression: the last #main HTML actually sent on this stream.
    // pushState renders the full snapshot on every tick (state reads are cheap),
    // but the SSE morph only fires when the rendered HTML differs — a poll tick
    // with nothing changed sends zero payload bytes instead of a full fat morph.
    let mutable lastPushedMain = ""
    // Disconnect-indicator heartbeat (todo-dashboard-disconnect-indicator.md):
    // the last time this connection patched `DashboardConnection.HeartbeatSignal`.
    // Gates `sendHeartbeatIfDue` below to the named `Timeouts.dashboardHeartbeat`
    // cadence, independent of render/state-change traffic — the whole point is
    // that it fires even on a tick the no-change guard suppresses.
    let mutable lastHeartbeatAt = DateTime.MinValue
    // The telemetry value (MB) this connection last patched, by signal name: a value that has not moved
    // is not sent again. See `sendTelemetryIfChanged`.
    let mutable lastTelemetry : Map<string, int> = Map.empty
    let mutable telemetryFailureLog = TelemetryFailureLog.NotYetSaid
    // Render-skip guard (roast-6 Finding #10): renderMainContent/renderNode
    // are the expensive part of a tick — a snapshot structurally identical
    // to the one this connection last rendered never reaches them at all.
    // See SnapshotRenderGuard above for why this is safe alongside the
    // byte-compare (`lastPushedMain`) guard, which stays as a cheap,
    // independent safety net right before the send.
    // The panel layout is part of what a tick draws, so it is part of what the guard compares: a layout edit with an unchanged
    // snapshot must still render.
    let mutable renderMemory : SnapshotRenderGuard.RenderMemory<DashboardSnapshot * PaneMenuView.PaneLayoutView> = SnapshotRenderGuard.RenderMemory.initial
    // Worker-data cache: the three worker HTTP fetches (eval stats, hot-reload
    // state, warmup context) are the dominant per-push cost. In poll mode
    // (StateChanged = None) pushState fires every second; reusing the last
    // fetch for up to `workerDataTtlMs` keeps unchanged ticks cheap. The
    // render-diff guard below means a reused cache can never SEND stale HTML —
    // a tick whose rendered output differs still morphs. Real worker changes
    // also arrive as state events in the wired (event) mode; there the push is
    // event-driven and the TTL is short enough that the change is reflected on
    // the next push after the event.
    let workerDataTtlMs = int Timeouts.dashboardWorkerDataTtl.TotalMilliseconds
    let mutable lastWorkerFetch = DateTime.MinValue
    let mutable workerCache : DashboardWorkerCache option = None
    let tryGetFreshWorkerCache (sessionId: WorkerProtocol.SessionId) =
      match workerCache with
      | Some cache when cache.SessionId = sessionId ->
        match (DateTime.UtcNow - lastWorkerFetch).TotalMilliseconds < float workerDataTtlMs with
        | true -> Some cache
        | false -> None
      | _ -> None

    // Adaptive live-bindings subscription for the viewed session. Never write
    // directly to the SSE response from its callback: eval completion can fire
    // it concurrently with the Elm ModelChanged event, so all writes go
    // through pushAgent and a full #main morph is never interleaved.
    let liveBindingsSub : (IDisposable option) ref = ref None

    /// Point this connection at another session (or the picker when None):
    /// every cached artifact is stale and the live-bindings watch follows.
    let retargetTo (sidOpt: WorkerProtocol.SessionId option) =
      currentSessionOpt <- sidOpt
      workerCache <- None
      lastWorkerFetch <- DateTime.MinValue
      lastSessionId <- currentSessionOpt |> Option.defaultValue (WorkerProtocol.SessionId.newId ())
      lastWorkingDir <- ""
      liveBindingsSub.Value |> Option.iter (fun d -> d.Dispose())
      liveBindingsSub.Value <- None
      currentSessionOpt |> Option.iter (subscribeLiveBindings infra clientId liveBindingsSub)

    /// Patches `DashboardConnection.HeartbeatSignal` to "now" when at least
    /// `Timeouts.dashboardHeartbeat` has elapsed since the last patch — the
    /// server half of the disconnect-indicator mechanism
    /// (todo-dashboard-disconnect-indicator.md). Called from every mailbox
    /// loop iteration (busy or idle) so the cadence holds regardless of
    /// state-change traffic or the no-change render guard: a tick that
    /// renders nothing still proves the daemon is alive on the wire.
    /// Patches the telemetry signals (`TelemetrySignals`: the daemon's and each worker's memory) whose value
    /// moved since this connection last sent them. These numbers change with no change of state, so they
    /// ride the heartbeat as signal patches instead of going into the HTML, where each one made the whole
    /// `#main` push. The first call sends every value; a quiet one sends nothing.
    let sendTelemetryIfChanged () = task {
      let! sessions = q.GetAllSessions ()
      let daemonRssBytes =
        use proc = Diagnostics.Process.GetCurrentProcess()
        proc.WorkingSet64
      let write (sample: TelemetrySample) : System.Threading.Tasks.Task =
        Response.ssePatchSignal ctx (SignalPath.sp sample.Signal) sample.Megabytes
      // A value is remembered only after its patch was written, so a patch that failed is tried again.
      let! result = TelemetrySend.sendUnsent write lastTelemetry (telemetryOf daemonRssBytes tryGetWorkerRssBytes sessions)
      match result with
      | TelemetrySendResult.Sent landed -> lastTelemetry <- landed
      | TelemetrySendResult.WriteFailed (landed, error) ->
        lastTelemetry <- landed
        // Hand the failure to the heartbeat's handler, which knows a closed connection from a real fault.
        System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw()
    }

    let sendHeartbeatIfDue () = task {
      let now = DateTime.UtcNow
      match now - lastHeartbeatAt >= Timeouts.dashboardHeartbeat with
      | false -> ()
      | true ->
        lastHeartbeatAt <- now
        try
          do! Response.ssePatchSignal ctx (SignalPath.sp DashboardConnection.HeartbeatSignal) (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
          // Which build is talking: a tab served by another build reloads onto this one (`DashboardConnection.versionChangeEffectExpr`).
          do! Response.ssePatchSignal ctx (SignalPath.sp DashboardConnection.DaemonVersionSignal) infra.Version
          do! sendTelemetryIfChanged ()
        with
        | :? System.IO.IOException -> ()
        | :? ObjectDisposedException -> ()
        | :? OperationCanceledException -> ()
        | :? System.ArgumentOutOfRangeException -> ()
        | :? System.InvalidOperationException -> ()
        // Telemetry is best-effort: a failed read of the session list must not end the stream's loop.
        // A fault that is not a closed connection leaves the memory readout blank, so it is said at Warn, once per
        // connection: it would repeat on every heartbeat.
        | ex ->
          match telemetryFailureLog with
          | TelemetryFailureLog.AlreadySaid -> ()
          | TelemetryFailureLog.NotYetSaid ->
            telemetryFailureLog <- TelemetryFailureLog.AlreadySaid
            Log.warn "[Dashboard SSE] heartbeat telemetry failed, the memory readout may be blank on this connection: %s" ex.Message
    }

    let pushState () = task {
      // A viewed session that died outside this page's teardown path must not
      // keep rendering as a dead "Uninitialized" header: reconcile first.
      let! liveSessions = q.GetAllSessions ()
      match reconcileViewing currentSessionOpt liveSessions with
      | ViewingDecision.Keep _ -> ()
      | ViewingDecision.SwitchTo sid ->
        retargetTo (Some sid)
        do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value sid)
      | ViewingDecision.ShowPicker ->
        match currentSessionOpt with
        | Some _ -> retargetTo None
        | None -> ()
      match currentSessionOpt with
      | None ->
        // No session in play — push the FULL shell with the picker in the
        // main area (only when it actually changed). This mirrors the initial
        // GET render: the sidebar Sessions panel and chrome stay visible, and
        // the no-change guard compares like-for-like full-shell HTML.
        // liveSessions was already fetched above for reconciliation — reuse
        // it here instead of paying for a second GetAllSessions read.
        // This connection's own "Resume Previous" sort choice, if it has
        // ever made one — defaults to Recent for a tab that hasn't.
        let previousSort = previousSessionSortByClient.Find(clientId, PreviousSessionSort.Recent)
        let! snapRaw = buildNoSessionSnapshotWithSessionsSorted q infra liveSessions previousSort
        let facts = panelFactsFor q infra None clientId
        let snap =
          applyCohortViewing infra currentCohortViewingSeq snapRaw
          |> PanelVisibility.apply facts
          |> DashboardNewSession.apply clientId
        let layoutView = paneLayoutViewFor q None facts
        match SnapshotRenderGuard.decide renderMemory (snap, layoutView) with
        | SnapshotRenderGuard.Decision.Skip -> () // unchanged tick — renderMainContent/renderNode never run
        | SnapshotRenderGuard.Decision.Render newMemory ->
          renderMemory <- newMemory
          // Render once: the node built here is reused for the patch below
          // instead of calling renderMainContent a second time.
          let mainNode = renderMainContentIn layoutView snap
          let mainHtml = renderNode mainNode
          match mainHtml = lastPushedMain with
          | true -> () // no-change tick — nothing to send
          | false ->
            lastPushedMain <- mainHtml
            do! ssePatchNode ctx mainNode
            // Eval-to-pixel latency chain, stage 5/5: the morph reached the wire.
            EvalLatencyTrace.shared.StampMorphWritten()
            do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) ""
      | Some sessionId ->
      let cached = tryGetFreshWorkerCache sessionId
      // liveSessions was already fetched above for reconciliation — reuse it
      // here instead of paying for a second GetAllSessions read.
      let! built =
        buildDashboardSnapshotWithSessions
          { Queries = q
            Infra = infra
            CurrentSessionId = sessionId
            LastSessionId = lastSessionId
            LastWorkingDir = lastWorkingDir
            LastThemeName = lastThemeName
            Answers = (match cached with | Some cache -> WorkerAnswers.Reuse cache | None -> WorkerAnswers.Fetch)
            Sessions = liveSessions
            FrictionOptIn = frictionOptInFor clientId
            Look = pageLookOf clientId }
      let snapRaw, newSessionId, newThemeName = built.Snapshot, built.SessionId, built.ThemeName
      let facts = panelFactsFor q infra (Some newSessionId) clientId
      let snap =
        applyCohortViewing infra currentCohortViewingSeq snapRaw
        |> PanelVisibility.apply facts
        |> DashboardNewSession.apply clientId
      let layoutView = paneLayoutViewFor q (Some newSessionId) facts
      match cached with
      | None ->
        // This push performed the expensive fetches — record them so the next
        // ticks within the TTL window reuse them.
        workerCache <- Some built.Worker
        lastWorkerFetch <- DateTime.UtcNow
      | Some _ -> ()
      let sessionChanged = newSessionId <> lastSessionId
      // Patch the theme signal on session switch (always), or when the
      // resolved theme name changed. This keeps the picker in sync with
      // the server's source of truth.
      let themeChanged = newThemeName <> lastThemeName
      let shouldPatchTheme = sessionChanged || themeChanged
      // Only log when something actually changed. Without this guard the log
      // floods with one entry per SSE poll (each poll pushes a snapshot even
      // when nothing changed), drowning out the signal.
      match shouldPatchTheme with
      | true ->
        Log.info "[pushState] cur=%s last=%s newTheme=%s lastTheme=%s sessionChanged=%b themeChanged=%b"
          (WorkerProtocol.SessionId.value sessionId) (WorkerProtocol.SessionId.value lastSessionId) newThemeName lastThemeName sessionChanged themeChanged
      | false -> ()
      lastSessionId <- newSessionId
      lastWorkingDir <- q.GetSessionWorkingDir newSessionId
      lastThemeName <- newThemeName
      // When the active session changes OR the resolved theme name differs
      // from the last theme the server pushed, patch the theme signal so
      // Datastar's data-bind-theme on the <select> stays in sync with the
      // server-rendered <option selected>.
      match shouldPatchTheme with
      | true -> do! Response.ssePatchSignal ctx (SignalPath.sp Signals.Theme) newThemeName
      | false -> ()
      // Keep the browser's viewing-session signal synced with the backend:
      // if the server resolved this connection to a different session than the
      // one that was requested (e.g. the requested session vanished), echo the
      // canonical id back so the picker/sidebar highlight never disagrees.
      if sessionChanged then
        do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value newSessionId)
      // Render only when the snapshot actually changed for THIS connection
      // (SnapshotRenderGuard): renderMainContent/renderNode never run for a
      // tick whose content is identical to what was last rendered here.
      match SnapshotRenderGuard.decide renderMemory (snap, layoutView) with
      | SnapshotRenderGuard.Decision.Skip -> () // unchanged tick — renderMainContent/renderNode never run
      | SnapshotRenderGuard.Decision.Render newMemory ->
        renderMemory <- newMemory
        // Render once, morph only on change: identical snapshots (timer poll
        // ticks with no state movement) send zero payload bytes. The node
        // built here is reused for the patch below instead of calling
        // renderMainContent a second time.
        let mainNode = renderMainContentIn layoutView snap
        let mainHtml = renderNode mainNode
        match mainHtml = lastPushedMain with
        | true -> () // no-change tick — nothing to send
        | false ->
          // DIAGNOSTIC: log when SSE stream sends a changed snapshot
          Log.info "[pushState] sending changed mainHtml.Length=%d sessionId=%s" mainHtml.Length (WorkerProtocol.SessionId.value sessionId)
          lastPushedMain <- mainHtml
          do! ssePatchNode ctx mainNode
          // Eval-to-pixel latency chain, stage 5/5: the morph reached the wire.
          EvalLatencyTrace.shared.StampMorphWritten()
    }

    // The push channel THIS connection registered, so its cleanup removes only
    // that one. A reconnect registers a new channel under the same client id, and
    // the old connection's cleanup can run after it: removing by id alone would
    // delete the newer connection's channel and leave it unable to receive pushes.
    let ownChannel = ref (Unchecked.defaultof<MailboxProcessor<DashboardStreamCommand>>)
    // Consecutive failing pushes on THIS connection (see `PushStreak`).
    let pushStreak = ref PushStreak.healthy
    try
      // Push initial state (catch all exceptions — don't let a transient failure kill the stream)
      try
        do! pushState ()
      with
      | :? OperationCanceledException -> ()
      | :? System.IO.IOException -> ()
      | :? ObjectDisposedException -> ()
      | ex ->
        Log.error "[Dashboard SSE] Initial pushState failed: %s\n%s" ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")

      let tcs = Threading.Tasks.TaskCompletionSource()
      use _ct = ctx.RequestAborted.Register(fun () -> tcs.TrySetResult() |> ignore)
      // Serialize SSE writes via MailboxProcessor — no locks, no mutable state.
      // Render-on-first-change with natural back-pressure (roast-6 Phase 0
      // item 1 / vision §3.4, §7.4): NO fixed coalesce delay. A lone state
      // change is rendered the moment it's dequeued; a burst that arrived
      // before dequeue is drained and folded into that one render. If MORE
      // changes queued up while the render was running, the queue is
      // non-empty the instant pushState returns — drain and render again
      // immediately instead of waiting for the next mailbox receive. This
      // still collapses a steady burst into one render per render-duration
      // (never one render per message), while a single isolated change pays
      // zero added latency (the old code always slept 100ms first).
      // Heartbeat: when idle >15s, sends `: keepalive\n\n` SSE comment to prevent
      // proxy/browser timeouts. Integrated into the actor loop to avoid concurrent writes.
      let pushAgent = MailboxProcessor<DashboardStreamCommand>.Start((fun inbox ->
        let renderBurst (seed: StreamBurst) = async {
          let mutable burst = seed
          while inbox.CurrentQueueLength > 0 do
            let! drained = inbox.Receive()
            burst <- StreamBurst.add burst drained
          match burst.Retarget with
          | BurstRetarget.RetargetTo target -> retargetTo target
          | BurstRetarget.NoRetarget -> ()
          match burst.CohortViewingSeq with
          | BurstCohortViewingSeq.SetTo seqOpt -> currentCohortViewingSeq <- seqOpt
          | BurstCohortViewingSeq.NoChange -> ()
          if burst.WorkerInvalidated then
            lastWorkerFetch <- DateTime.MinValue
          // The page says so when it keeps failing to render: the heartbeat
          // below keeps it "connected" whatever the pushes do.
          let say (outcome: ActionOutcome) = async {
            try do! ActionResult.patch ctx outcome |> Async.AwaitTask
            with _ -> ()
          }
          let record (apply: PushStreak -> PushStreak * PushEffect) = async {
            let next, effect = apply pushStreak.Value
            pushStreak.Value <- next
            match effect with
            | PushEffect.NoEffect -> ()
            | PushEffect.LogStreakStart reason ->
              Log.warn "[Dashboard SSE] pushState failed (later failures in this streak are not logged): %s" reason
            | PushEffect.ShowNotice reason -> do! say (ActionOutcome.Failure (PushStreak.noticeText reason))
            | PushEffect.ClearNotice -> do! say (ActionOutcome.Success "Dashboard rendering recovered.")
          }
          try
            do! pushState () |> Async.AwaitTask
            do! record PushStreak.succeeded
          with
          | :? System.IO.IOException -> ()
          | :? ObjectDisposedException -> ()
          | :? OperationCanceledException -> ()
          | :? System.ArgumentOutOfRangeException -> ()
          | :? System.InvalidOperationException -> ()
          | ex -> do! record (fun streak -> PushStreak.failed streak ex.Message)
        }
        let rec loop () = async {
          // Disconnect-indicator heartbeat: checked on every iteration
          // (busy or idle) so it fires on the named `dashboardHeartbeat`
          // cadence regardless of how much other mailbox traffic there is —
          // a burst of state-change ticks that all render nothing (no-change
          // guard) must not starve it. The idle-timeout below is bounded by
          // the same constant, so a fully quiet connection re-enters this
          // loop often enough to keep the cadence during idle periods too.
          do! sendHeartbeatIfDue () |> Async.AwaitTask
          let! msg = inbox.TryReceive(int Timeouts.dashboardHeartbeat.TotalMilliseconds)
          match msg with
          | None ->
            // Idle timeout — send SSE keepalive comment. Bounded by
            // `Timeouts.dashboardHeartbeat` (stays well under Kestrel's
            // default keep-alive timeout regardless of its configured
            // value). The write is wrapped to swallow connection-closed
            // exceptions so the loop survives transient client disconnects
            // (Datastar will reconnect via its own retry).
            try
              if not ctx.RequestAborted.IsCancellationRequested then
                let bytes = System.Text.Encoding.UTF8.GetBytes(": keepalive\n\n")
                do! ctx.Response.Body.AsyncWrite(bytes, 0, bytes.Length)
                do! ctx.Response.Body.FlushAsync() |> Async.AwaitTask
            with
            | :? System.IO.IOException -> ()
            | :? ObjectDisposedException -> ()
            | :? OperationCanceledException -> ()
            | :? System.ArgumentOutOfRangeException -> ()
            | :? System.InvalidOperationException -> ()
            | _ -> ()
            // If the client cancelled, exit the loop. The MailboxProcessor
            // was started with ctx.RequestAborted so it's also being torn
            // down, but exiting explicitly lets the handler return cleanly.
            match ctx.RequestAborted.IsCancellationRequested with
            | true -> ()
            | false -> return! loop ()
          | Some (DashboardStreamCommand.RetargetView sidOpt) ->
            // Signal-driven session retarget: a dashboard POST changed the
            // browser's viewing-session signal, so this connection must now
            // push the newly-selected session (or the picker when None).
            retargetTo sidOpt
            try
              do! pushState () |> Async.AwaitTask
            with
            | :? System.IO.IOException -> ()
            | :? ObjectDisposedException -> ()
            | :? OperationCanceledException -> ()
            | :? System.ArgumentOutOfRangeException -> ()
            | :? System.InvalidOperationException -> ()
            | ex -> Log.debug "[Dashboard SSE] pushState after retarget failed: %s" ex.Message
            return! loop ()
          | Some (DashboardStreamCommand.SetCohortViewingSeq seqOpt) ->
            // Signal-driven cohort scrub retarget (§6.5, Phase 2 item 16):
            // this connection's OWN viewed seq changed. Only this
            // connection's next `pushState` is affected — every other tab's
            // mailbox never sees this message at all.
            currentCohortViewingSeq <- seqOpt
            try
              do! pushState () |> Async.AwaitTask
            with
            | :? System.IO.IOException -> ()
            | :? ObjectDisposedException -> ()
            | :? OperationCanceledException -> ()
            | :? System.ArgumentOutOfRangeException -> ()
            | :? System.InvalidOperationException -> ()
            | ex -> Log.debug "[Dashboard SSE] pushState after cohort scrub failed: %s" ex.Message
            return! loop ()
          | Some (DashboardStreamCommand.StateChange change) ->
            // Eval-to-pixel latency chain, stage 4/5 (vision §3.4, §7.4):
            // the push agent dequeued a state-change notification.
            EvalLatencyTrace.shared.StampPushReceived()
            do! renderBurst (StreamBurst.add StreamBurst.empty (DashboardStreamCommand.StateChange change))
            // Back-pressure: a burst that queued up WHILE the render above
            // was running must not wait for the next TryReceive — render it
            // now. Repeats until a render leaves the queue empty.
            while inbox.CurrentQueueLength > 0 do
              do! renderBurst StreamBurst.empty
            return! loop ()
        }
        loop ()), ctx.RequestAborted)
      infra.ConnectionChannels.[clientId] <- pushAgent
      ownChannel.Value <- pushAgent
      use _sub = infra.StateChanged.Subscribe(fun change ->
        try pushAgent.Post(DashboardStreamCommand.StateChange change)
        with :? ObjectDisposedException -> ())
      // Initial live-bindings subscription — unless the first push already
      // retargeted (and so subscribed) while reconciling a dead session.
      match liveBindingsSub.Value with
      | None -> currentSessionOpt |> Option.iter (subscribeLiveBindings infra clientId liveBindingsSub)
      | Some _ -> ()
      do! tcs.Task
    finally
      // Whichever mode the stream ran in, its live-bindings watch ends with it.
      liveBindingsSub.Value |> Option.iter (fun d -> d.Dispose())
      SageFs.Instrumentation.sseConnectionsActive.Add(-1L)
      infra.ConnectionTracker |> Option.iter (fun t -> t.Unregister(clientId))
      infra.ActivityTracker
      |> Option.iter (fun tracker ->
        AgentActivityTracker.forget tracker (MemberTable.MemberId.display (MemberTable.MemberId.Browser clientId)))
      match isNull (box ownChannel.Value) with
      | true -> ()
      | false -> infra.ConnectionChannels.TryRemove(Collections.Generic.KeyValuePair(clientId, ownChannel.Value)) |> ignore
  }

/// Create the eval POST handler.
let createEvalHandler
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (evalCode: WorkerProtocol.SessionId -> string -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let code =
        match doc.RootElement.TryGetProperty("code") with
        | true, prop -> prop.GetString()
        | _ -> ""
      let sessionIdStr =
        match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
        | true, prop -> prop.GetString()
        | _ -> ""
      match EvalRequest.decide { Code = code; ViewingSessionId = sessionIdStr } with
      | Result.Error refusal ->
        // The code signal is left alone: the box keeps what the person typed, and the page says why nothing ran.
        Response.sseStartResponse ctx |> ignore
        do! ActionResult.patch ctx (ActionOutcome.Failure(EvalRefusal.describe refusal))
      | Result.Ok(sessionId, codeWithTerminator) ->
        let! result = evalCode sessionId codeWithTerminator
        Response.sseStartResponse ctx |> ignore
        do! Response.ssePatchSignal ctx (SignalPath.sp "code") ""
        // The action response owns this interaction. Render the freshly
        // committed snapshot here so Datastar cannot drop an overlapping
        // long-lived stream morph while this POST is still resolving.
        let! built =
          buildDashboardSnapshot
            { Queries = q
              Infra = infra
              CurrentSessionId = sessionId
              LastSessionId = sessionId
              LastWorkingDir = q.GetSessionWorkingDir sessionId
              LastThemeName = defaultThemeName
              Answers = WorkerAnswers.Fetch
              Sessions = []
              FrictionOptIn = frictionOptInFor (clientIdFromSignals doc)
              Look = pageLookOf (clientIdFromSignals doc) }
        let snapRaw = built.Snapshot
        // Same panel visibility the stream uses, so this morph and the next
        // stream push agree on which panels exist.
        let facts = panelFactsFor q infra (Some sessionId) (clientIdFromSignals doc)
        let snap =
          PanelVisibility.apply facts snapRaw
          |> DashboardNewSession.apply (clientIdFromSignals doc)
        // DIAGNOSTIC: log output panel HTML to verify content is present.
        // Render once — the node built here is reused for the patch below.
        let mainNode = renderMainContentIn (paneLayoutViewFor q (Some sessionId) facts) snap
        let mainHtml = renderNode mainNode
        Log.info "[eval-POST] mainHtml.Length=%d sessionId=%s" mainHtml.Length (WorkerProtocol.SessionId.value sessionId)
        do! ssePatchNode ctx mainNode
        let displayResult, cssClass =
          match result with
          | Ok msg -> msg, "output-line output-result"
          | Error err ->
            err
              .Replace("FSharp.Compiler.Interactive.Shell+FsiCompilationException: ", "")
              .Replace("Evaluation failed: ", Glyphs.lead Glyph.Warn),
            "output-line output-error"
        do! ssePatchNode ctx (evalResultShown cssClass displayResult)
    with
    | :? RequestTooLargeException -> ()  // 413 already written by readSignalsJsonSized
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }
let createEvalFileHandler
  (getSessionWorkingDir: WorkerProtocol.SessionId -> string)
  (evalCode: WorkerProtocol.SessionId -> string -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      // W5(R7): 1 MB size cap — eval-file was sending full file content without limit.
      do! checkBodySize ctx
      use reader = new StreamReader(ctx.Request.Body)
      let! body = reader.ReadToEndAsync()
      use doc = System.Text.Json.JsonDocument.Parse(body)
      let filePath =
        match doc.RootElement.TryGetProperty("path") with
        | true, prop -> prop.GetString()
        | _ -> ""
      let sessionIdStr =
        match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
        | true, prop -> prop.GetString()
        | _ -> ""
      match WorkerProtocol.SessionId.validate sessionIdStr with
      | Error _ ->
        ctx.Response.StatusCode <- 400
        do! ctx.Response.WriteAsJsonAsync({| error = "Invalid session ID" |})
      | Ok sessionId ->
        // W1: Canonicalize and confirm the requested file is inside the session's working directory.
        // This prevents path traversal attacks like {"path":"C:/Users/.ssh/id_rsa"}.
        // W1(R7): Use ResolveLinkTarget(returnFinalTarget=true) to handle directory symlinks too.
        // W1(R8): Hoist canonical before isContained check so the SAME value is used for both
        //         the containment check and the actual read (eliminates TOCTOU/invariant violation).
        let workingDir = getSessionWorkingDir sessionId
        let resolveRealPath (p: string) : string =
          let full = Path.GetFullPath p
          let fsi : System.IO.FileSystemInfo =
            match Directory.Exists(full) with
            | true -> DirectoryInfo(full) :> System.IO.FileSystemInfo
            | false -> FileInfo(full) :> System.IO.FileSystemInfo
          match fsi.ResolveLinkTarget(returnFinalTarget = true) with
          | null -> full
          | resolved -> resolved.FullName
        let canonical = resolveRealPath filePath
        let canonicalDir = resolveRealPath workingDir
        let isContained =
          not (String.IsNullOrWhiteSpace filePath || String.IsNullOrWhiteSpace workingDir)
          && (canonical.StartsWith(
                canonicalDir + string Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase)
              || canonical.Equals(canonicalDir, StringComparison.OrdinalIgnoreCase))
        match isContained && File.Exists canonical with
        | false ->
          ctx.Response.StatusCode <- 403
          do! ctx.Response.WriteAsJsonAsync({| success = false; error = "File not found or outside session working directory" |})
        | true ->
          let! code = File.ReadAllTextAsync(canonical)
          let codeWithTerminator =
            let trimmed = code.TrimEnd()
            match trimmed.EndsWith(";;") with
            | true -> code
            | false -> sprintf "%s;;" trimmed
          let! result = evalCode sessionId codeWithTerminator
          match result with
          | Ok msg -> do! ctx.Response.WriteAsJsonAsync({| success = true; result = msg |})
          | Error err ->
            ctx.Response.StatusCode <- 422
            do! ctx.Response.WriteAsJsonAsync({| success = false; error = err |})
    with
    | :? RequestTooLargeException -> ()  // 413 already written
    | ex ->
      ctx.Response.StatusCode <- 500
      let details = SageFs.SageFsError.toJson (SageFs.SageFsError.Unexpected ex)
      do! ctx.Response.WriteAsJsonAsync(
            {| success = false
               error = SageFs.SageFsError.describe (SageFs.SageFsError.Unexpected ex)
               errorDetails = details |})
  }
let createCompletionsHandler
  (getCompletions: WorkerProtocol.SessionId -> string -> int -> Threading.Tasks.Task<Features.AutoCompletion.CompletionItem list>)
  : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let code =
        match doc.RootElement.TryGetProperty(Signals.Code) with
        | true, prop -> prop.GetString()
        | _ -> ""
      let cursorPos =
        match doc.RootElement.TryGetProperty(Signals.CursorPos) with
        | true, prop ->
          match prop.ValueKind with
          | System.Text.Json.JsonValueKind.Number -> prop.GetInt32()
          | System.Text.Json.JsonValueKind.String ->
            match System.Int32.TryParse(prop.GetString()) with
            | true, v -> v
            | false, _ -> -1
          | _ -> -1
        | _ -> -1
      let sessionIdStr =
        match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
        | true, prop -> prop.GetString()
        | _ -> ""
      Response.sseStartResponse ctx |> ignore
      match String.IsNullOrWhiteSpace code || cursorPos < 0 with
      | true ->
        do! ssePatchNode ctx (renderCompletionDropdown [] 0)
      | false ->
        match WorkerProtocol.SessionId.validate sessionIdStr with
        | Error _ ->
          do! ssePatchNode ctx (renderCompletionDropdown [] 0)
        | Ok sessionId ->
          let! items = getCompletions sessionId code cursorPos
          do! ssePatchNode ctx (renderCompletionDropdown items cursorPos)
    with
    | :? RequestTooLargeException -> ()
    | ex ->
      ctx.Response.StatusCode <- 500
      let details = SageFs.SageFsError.toJson (SageFs.SageFsError.Unexpected ex)
      do! ctx.Response.WriteAsJsonAsync(
            {| success = false
               error = SageFs.SageFsError.describe (SageFs.SageFsError.Unexpected ex)
               errorDetails = details |})
  }

/// Create the reset POST handler. `label` names the action in every message
/// ("Reset" / "Hard Reset") so one handler serves both routes.
let createResetHandler
  (label: string)
  (resetSession: WorkerProtocol.SessionId -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      let! sessionIdResult = task {
        try
          use! doc = readSignalsJsonSized ctx
          match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
          | true, prop -> return WorkerProtocol.SessionId.validate (prop.GetString())
          | _ -> return Error "Missing viewingSessionId"
        with ex ->
          Log.warn "[Dashboard] Session ID extraction from JSON failed: %s\n%s" ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")
          return Error "Failed to parse request"
      }
      Response.sseStartResponse ctx |> ignore
      match sessionIdResult with
      | Error errMsg ->
        do! ssePatchNode ctx (evalResultError (sprintf "%s: %s" label errMsg))
      | Ok sessionId ->
        // Immediate feedback: show the in-flight state before the reset
        // itself (which can take seconds — minutes for a hard-reset
        // rebuild) resolves. Mirrors the teardown path's immediate
        // "◐ Stopping…" card swap (roast UX-8: RESET/HARD_RESET showed
        // nothing until the action itself finished).
        do! ssePatchNode ctx (evalResultInfo (sprintf "%s: in progress…" label))
        let! result = resetSession sessionId
        let msg =
          match result with
          | Ok m -> m
          | Error e -> sprintf "Failed: %s" e
        let resultHtml =
          Elem.div [ Attr.id DomIds.EvalResult ] [
            Elem.pre [ Attr.class' "output-line output-info"; Attr.style "margin-top: 0.5rem; white-space: pre-wrap;" ] [
              textEnc (sprintf "%s: %s" label msg)
            ]
          ]
        do! ssePatchNode ctx resultHtml
        // Clear stale output after reset (Bug #5)
        let clearedOutput =
          Elem.div [ Attr.id DomIds.OutputPanel ] [
            Elem.span [ Attr.class' "meta"; Attr.style "padding: 0.5rem;" ] [
              textEnc (sprintf "%s: %s" label msg)
            ]
          ]
        do! ssePatchNode ctx clearedOutput
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// The ONLY place `/dashboard/switch-workflow` makes a real network call:
/// the SAME REST route VS Code already uses (`POST
/// /api/sessions/{sid}/workflow`, `McpServer.fs`), reached over loopback on
/// the daemon's own MCP/API port (`infra.McpPort`) instead of a second,
/// independent switch implementation — one route, one implementation, for
/// every client that wants to switch a session's workflow.
let switchWorkflowViaApi
  (mcpPort: int)
  (sessionId: WorkerProtocol.SessionId)
  (target: WorkflowTypes.SessionWorkflow)
  : Threading.Tasks.Task<Result<string, string>> =
  task {
    try
      use http = new HttpClient()
      // A HotReload switch can rebuild the target project before the new
      // worker is ready — generous, matching Hard Reset's own expectations
      // (SessionBuild's kill timer) rather than a short eval-style timeout.
      http.Timeout <- Timeouts.workflowSwitchRequest
      let url = sprintf "http://127.0.0.1:%d/api/sessions/%s/workflow" mcpPort (WorkerProtocol.SessionId.value sessionId)
      let bodyJson = Json.serialize Json.standard {| workflow = WorkflowSwitch.requestValue target |}
      use req = new HttpRequestMessage(HttpMethod.Post, url)
      req.Content <- new StringContent(bodyJson, Text.Encoding.UTF8, "application/json")
      let! resp = http.SendAsync(req)
      let! body = resp.Content.ReadAsStringAsync()
      return WorkflowSwitch.parseResponse (int resp.StatusCode) body
    with ex ->
      return Error (sprintf "Could not reach the session API: %s" ex.Message)
  }

/// Create the workflow-switch POST handler. Parametrized over `getCurrentLabel`
/// and `switchWorkflow` (mirroring `createResetHandler`'s injection of
/// `resetSession`) purely for testability — a fake of each lets tests drive
/// every branch (unknown session, bad target, API success, API failure)
/// with no network and no daemon. Production wiring (`createEndpoints`)
/// supplies `switchWorkflowViaApi infra.McpPort`, the only place a real HTTP
/// call happens.
let createWorkflowSwitchHandler
  (getCurrentLabel: WorkerProtocol.SessionId -> string)
  (switchWorkflow: WorkerProtocol.SessionId -> WorkflowTypes.SessionWorkflow -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      let! sessionIdResult, targetRaw = task {
        try
          use! doc = readSignalsJsonSized ctx
          let sidResult =
            match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
            | true, prop -> WorkerProtocol.SessionId.validate (prop.GetString())
            | _ -> Error "Missing viewingSessionId"
          let target =
            match doc.RootElement.TryGetProperty(Signals.WorkflowTarget) with
            | true, prop when prop.ValueKind = Text.Json.JsonValueKind.String -> prop.GetString()
            | _ -> ""
          return sidResult, target
        with ex ->
          Log.warn "[Dashboard] workflow-switch request parse failed: %s" ex.Message
          return Error "Failed to parse request", ""
      }
      Response.sseStartResponse ctx |> ignore
      match sessionIdResult, WorkflowTypes.SessionWorkflow.tryOfString targetRaw with
      | Error errMsg, _ ->
        do! ssePatchNode ctx (evalResultError (sprintf "Workflow switch: %s" errMsg))
      | Ok _, None ->
        do! ssePatchNode ctx (evalResultError (sprintf "Workflow switch: unrecognized workflow '%s'" targetRaw))
      | Ok sessionId, Some target ->
        let currentLabel = getCurrentLabel sessionId
        let targetLabel = WorkflowTypes.SessionWorkflow.label target
        // Immediate feedback: swap the picker for a "switching…" status
        // BEFORE awaiting the restart (which can take seconds — a rebuild if
        // the worker needs one) — the teardown path's own best pattern
        // (renderTeardownCard, roast UX-8), applied here.
        do! ssePatchNode ctx (renderWorkflowSwitcherPending targetLabel sessionId)
        let! result = switchWorkflow sessionId target
        match result with
        | Ok message ->
          do! ssePatchNode ctx (renderWorkflowSwitcher targetLabel (WorkerProtocol.SessionId.value sessionId))
          do! ssePatchNode ctx (evalResultInfo message)
        | Error err ->
          // Revert to the workflow the session is ACTUALLY still running —
          // never leave the control stuck showing the failed target.
          do! ssePatchNode ctx (renderWorkflowSwitcher currentLabel (WorkerProtocol.SessionId.value sessionId))
          do! ssePatchNode ctx (evalResultError (sprintf "Workflow switch failed: %s" err))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Cancel the session's in-flight eval. Cooperative on the worker side (CTS
/// cancel + thread interrupt — see `DashboardActions.CancelEval`'s doc): this
/// genuinely stops an eval blocked on I/O or one that checks a cancellation
/// token, but it CANNOT preempt a tight synchronous CPU loop with no yield
/// point (e.g. `while true do ()`) — .NET has no safe way to abort a running
/// thread, so that case is left running until a Hard Reset kills the worker.
/// Only the eval-result slot is patched here with an immediate acknowledgement;
/// the still-pending `/dashboard/eval` request (if cancellation actually takes)
/// resolves on its own and re-renders the full snapshot, clearing $actionLoading.
let createCancelEvalHandler
  (cancelEval: WorkerProtocol.SessionId -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      let! sessionIdResult = task {
        try
          use! doc = readSignalsJsonSized ctx
          match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
          | true, prop -> return WorkerProtocol.SessionId.validate (prop.GetString())
          | _ -> return Error "Missing viewingSessionId"
        with ex ->
          Log.warn "[Dashboard] Session ID extraction from JSON failed: %s\n%s" ex.Message (ex.StackTrace |> Option.ofObj |> Option.defaultValue "")
          return Error "Failed to parse request"
      }
      Response.sseStartResponse ctx |> ignore
      match sessionIdResult with
      | Error errMsg ->
        do! ssePatchNode ctx (evalResultError (sprintf "Cancel: %s" errMsg))
      | Ok sessionId ->
        let! result = cancelEval sessionId
        match result with
        | Ok msg -> do! ssePatchNode ctx (evalResultInfo (sprintf "Cancel: %s" msg))
        | Error err -> do! ssePatchNode ctx (evalResultError (sprintf "Cancel failed: %s" err))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Create the session action handler (switch/stop).
/// If `teardown` is true (stop/dispose/purge), it:
///   - immediately replaces the session's card with "◐ Stopping session id:[id]..."
///   - clears the output + eval-result if that session is the one being viewed
///   - after the action resolves, auto-switches to the next session in the list
///     (or shows the session picker if none remain)
/// Falco's route data parses values that look numeric, so the session id
/// "8e940641" reads back as "Infinity"; session routes read the raw value.
let routeValue (key: string) (ctx: HttpContext) : string =
  match ctx.Request.RouteValues.TryGetValue key with
  | true, (:? string as value) -> value
  | _ -> ""

/// What "stop all the others" has to tell the viewer: how many stopped, and
/// for each that did not, which and why. It used to count the others it
/// ASKED to stop, whether or not the stop worked.
module StopOthersReport =
  let summarize (results: (WorkerProtocol.SessionId * Result<string, string>) list) : ActionOutcome =
    let failed =
      results
      |> List.choose (fun (id, outcome) ->
        match outcome with
        | Error reason -> Some (sprintf "%s (%s)" (WorkerProtocol.SessionId.value id) reason)
        | Ok _ -> None)
    let total = List.length results
    let stopped = total - List.length failed
    match total, failed with
    | 0, _ -> ActionOutcome.Info "No other sessions to stop."
    | _, [] -> ActionOutcome.Success (sprintf "Stopped %d other session(s)." stopped)
    | _ -> ActionOutcome.Failure (sprintf "Stopped %d of %d other session(s). Could not stop: %s" stopped total (String.concat "; " failed))

/// A route's `{id}` that is not a session id: which parameter, what arrived,
/// and what would have been accepted.
type MalformedSessionId = { Field: string; Received: string; Expected: string }

/// The `{id}` of a mutating session route. A malformed one is a 400 that names
/// the field. It used to be swapped for a fresh random id, so the action ran
/// against a session that cannot exist and the caller was never told.
module SessionIdRoute =
  let [<Literal>] Field = "id"
  let [<Literal>] Expected = "8 lowercase hex digits, for example 0a1b2c3d"

  let parse (raw: string) : Result<WorkerProtocol.SessionId, MalformedSessionId> =
    WorkerProtocol.SessionId.validate raw
    |> Result.mapError (fun _ -> { Field = Field; Received = raw; Expected = Expected })

  let describe (malformed: MalformedSessionId) : string =
    sprintf "Bad request: route parameter '%s' must be %s; received '%s'." malformed.Field malformed.Expected malformed.Received

  let refuse (malformed: MalformedSessionId) : HttpHandler =
    fun ctx -> task {
      ctx.Response.StatusCode <- StatusCodes.Status400BadRequest
      ctx.Response.ContentType <- "text/plain; charset=utf-8"
      do! ctx.Response.WriteAsync(describe malformed)
    }

  /// Run `onValid` for a well-formed id, refuse everything else.
  let handle (onValid: WorkerProtocol.SessionId -> HttpHandler) : string -> HttpHandler =
    fun raw ->
      match parse raw with
      | Ok sessionId -> onValid sessionId
      | Error malformed -> refuse malformed

/// A page's client id: 8 hex digits, minted once when the page is served.
///
/// It is a hex string, so about 1.3% of them are digits around a single `e`
/// ("2352e570") and Falco's typed route parser reads those as a float. Anything
/// that takes one from a route must use `routeValue`, never `RequestData`.
let mintClientId () : string = Guid.NewGuid().ToString("N").[..7]

/// The client id in `/dashboard/stream/{clientId}`, exactly as the page sent it.
///
/// This route used Falco's `RequestData.GetString`, which turned "2352e570" into
/// "Infinity" and "78768e24" into "7.8768E+28". The stream then ran under an id the
/// page never had: its friction opt-in (`?panels=friction`) and sort choice were
/// looked up under the wrong name and the panel it asked for vanished, and the
/// connection registered under a name no POST from that page carries, so
/// signal-driven retargets found no channel. It showed up as a browser test that
/// failed about once in four gate runs, always on a page with an unlucky id.
let streamClientId (ctx: HttpContext) : string = routeValue "clientId" ctx

let mapPostRaw (route: string) (read: HttpContext -> 'T) (handler: 'T -> HttpHandler) : HttpEndpoint =
  post route (fun ctx -> handler (read ctx) ctx)

let mapGetRaw (route: string) (read: HttpContext -> 'T) (handler: 'T -> HttpHandler) : HttpEndpoint =
  get route (fun ctx -> handler (read ctx) ctx)

// ── Phase B2: Settings panel edit/clear (server-authoritative, Ds.post + morph) ──

/// Config paths for the settings page: the global store, plus the directory of the session the page was opened for
/// as the repo layer (its `.SageFs/settings.json`). A page opened for no session has no repo layer, and the page
/// says so instead of writing into the daemon's own working directory.
let private settingsPaths (workingDir: string) : SageFs.ConfigPaths =
  SageFs.SettingsCatalog.pathsFor DaemonState.SageFsDir workingDir

/// Every setting with a row: the catalog's own, the two the session agent declares, and the three session options.
let private settingsCatalog () : SageFs.SettingDescriptor list =
  SageFs.SettingsCatalog.all
  @ [ SageFs.SessionAgent.reflectionReadModeSetting; SageFs.SessionAgent.tieredCompilationSetting ]
  @ SageFs.SessionOptionSettings.all

let private settingsRows (paths: SageFs.ConfigPaths) : SettingsPanel.SettingRow list =
  let inputs = SageFs.SettingsBootstrap.processInputs ()
  // What the last session started in this directory resolved (a `config.fsx` that won, a refused entry), said under the
  // rows it is about. A page with no directory has no session options to say anything about.
  let resolution =
    match paths.Repo with
    | SageFs.RepoRootAt directory -> SageFs.SessionOptionsRegistry.resolutionFor directory
    | SageFs.NoRepoCheckout -> None
  settingsCatalog ()
  |> List.map (fun descriptor ->
    SettingsPanel.rowFor inputs paths descriptor
    |> SettingsPanel.withNotes (SageFs.SessionOptionSettings.notesFor resolution descriptor.Key))

/// The persisted default working directory (session.defaultWorkingDirectory),
/// resolved across the config layers, used to pre-fill the New Session form.
/// Fail-safe: any resolution error yields "" (no default).
let private resolveDefaultWorkingDir () : string =
  let d = SageFs.SettingsCatalog.sessionDefaultWorkingDir
  match SageFs.SettingsCatalog.resolve (settingsPaths "") d with
  | Ok p -> d.Render p.Effective
  | Error _ -> ""

let private descriptorForSignal (sigName: string) : SageFs.SettingDescriptor option =
  settingsCatalog () |> List.tryFind (fun d -> SettingsPanel.signalName d.Key = sigName)

/// Morph the whole panel back with the given notice — the one authoritative
/// re-render after an edit (Tao of Datastar).
let private morphSettingsPanel (ctx: HttpContext) (notice: SettingsPanel.PanelNotice) (paths: SageFs.ConfigPaths) =
  task {
    Response.sseStartResponse ctx |> ignore
    do! ssePatchNode ctx (SettingsPanel.renderPanel notice paths.Repo (settingsRows paths))
  }

/// The string a signal holds in a posted signals document, or "" when it is absent.
let private settingsSignal (doc: System.Text.Json.JsonDocument) (name: string) : string =
  match doc.RootElement.TryGetProperty(name) with
  | true, prop ->
    match prop.ValueKind with
    | System.Text.Json.JsonValueKind.String -> prop.GetString()
    | _ -> prop.GetRawText()
  | _ -> ""

let createSettingsEditHandler : string -> HttpHandler =
  fun sigName ctx -> task {
    try
      match descriptorForSignal sigName with
      | None -> do! morphSettingsPanel ctx (SettingsPanel.Rejected("Unknown setting", sigName)) (settingsPaths "")
      | Some d ->
        use! doc = readSignalsJsonSized ctx
        let readSignal = settingsSignal doc
        let paths = settingsPaths (readSignal Signals.SettingsRepoDir)
        let rawValue = readSignal sigName
        let layer = SettingsPanel.layerForScope (readSignal Signals.SettingsScope) d
        let notice =
          match SageFs.SettingsCatalog.edit paths layer rawValue d with
          | Ok _ -> SettingsPanel.Applied d.Name
          | Error e -> SettingsPanel.Rejected(d.Name, SageFs.ConfigError.describe e)
        do! morphSettingsPanel ctx notice paths
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

let createSettingsClearHandler : string -> HttpHandler =
  fun sigName ctx -> task {
    try
      match descriptorForSignal sigName with
      | None -> do! morphSettingsPanel ctx (SettingsPanel.Rejected("Unknown setting", sigName)) (settingsPaths "")
      | Some d ->
        use! doc = readSignalsJsonSized ctx
        let paths = settingsPaths (settingsSignal doc Signals.SettingsRepoDir)
        let scope =
          match settingsSignal doc Signals.SettingsScope with
          | "" -> SettingsPanel.ScopeGlobal
          | chosen -> chosen
        let layer = SettingsPanel.layerForScope scope d
        let notice =
          match SageFs.SettingsCatalog.clear paths layer d with
          | Ok _ -> SettingsPanel.Applied (sprintf "%s (reset)" d.Name)
          | Error e -> SettingsPanel.Rejected(d.Name, SageFs.ConfigError.describe e)
        do! morphSettingsPanel ctx notice paths
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// The Live Bindings view panel's one route (`LiveBindingsViewPanel`): a click stages its verb, axis, value and scope in signals and
/// posts them here. The edit is parsed into closed types before anything is written, `SettingsCatalog.applyViewEdit` does the writing,
/// and one state change makes every open page redraw with the new view. A request the panel could not have sent is refused with the
/// set it should have been, never written.
let createBindingsViewHandler (q: DashboardQueries) (infra: DashboardInfra) : WorkerProtocol.SessionId -> HttpHandler =
  fun sessionId ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let signal (name: string) (kebab: string) = getSignalString doc name kebab
      let workflow = SageFs.ViewWorkflow.ofSessionWorkflow (q.GetSessionWorkflow sessionId)
      let paths = liveBindingsViewPaths (q.GetSessionWorkingDir sessionId)
      // The choice is the open tab's: the page's own tab, as the server recorded it when the tab bar was clicked.
      let tab = (pages.Look (clientIdFromSignals doc)).Tab
      let outcome =
        SageFs.ViewScope.parse (signal LiveBindingsViewPanel.ViewSignals.Scope "bv-scope")
        |> Result.bind (fun scope ->
          SageFs.ViewEdit.parseIn
            workflow
            tab
            { Verb = signal LiveBindingsViewPanel.ViewSignals.Action "bv-action"
              Setting = signal LiveBindingsViewPanel.ViewSignals.Axis "bv-axis"
              Choice = signal LiveBindingsViewPanel.ViewSignals.Value "bv-value" }
          |> Result.bind (SageFs.SettingsCatalog.applyViewEditIn paths workflow tab scope))
      match outcome with
      | Ok() ->
        Response.sseStartResponse ctx |> ignore
        infra.TriggerStateChange ()
      | Error why ->
        ctx.Response.StatusCode <- StatusCodes.Status400BadRequest
        ctx.Response.ContentType <- "text/plain; charset=utf-8"
        do! ctx.Response.WriteAsync(sprintf "The view was not changed: %s" (SageFs.ConfigError.describe why))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// The tab bar's one route: a click sets the page's `liveTab` signal and posts it here, and the server records it for that page's stream
/// (keyed by the page's client id, as the stream is) and draws the pane again, so the open tab has the view the server resolves for it.
/// A token that is not a tab is refused with the set it should have been.
let createLiveTabHandler (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let clientId = clientIdFromSignals doc
      match SageFs.WatchTab.ofToken (getSignalString doc "liveTab" "live-tab") with
      | Ok tab ->
        match clientId with
        | null | "" -> ()
        | id -> pages.SetTab(id, tab)
        Response.sseStartResponse ctx |> ignore
        infra.TriggerStateChange ()
      | Error why ->
        ctx.Response.StatusCode <- StatusCodes.Status400BadRequest
        ctx.Response.ContentType <- "text/plain; charset=utf-8"
        do! ctx.Response.WriteAsync(sprintf "The tab was not changed: %s" (SageFs.ConfigError.describe why))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Whether the stop / dispose / purge the handler asked for took effect.
[<RequireQualifiedAccess>]
type TeardownOutcome =
  | TornDown
  | TeardownFailed

/// Where a tab's view goes once a teardown has run. The view only ever moves
/// when the session being viewed is the one torn down: closing a background
/// card must not change what the viewer is reading.
[<RequireQualifiedAccess>]
type ViewAfterTeardown =
  /// Keep viewing this session; the teardown was about another one (or failed).
  | StayOn of WorkerProtocol.SessionId
  /// The tab was on the session picker (no session in play) and stays there.
  | StayOnPicker
  /// The viewed session was torn down; view this one instead.
  | MoveTo of WorkerProtocol.SessionId
  /// The viewed session was torn down and nothing else is left.
  | NoSessionLeft

module ViewAfterTeardown =
  /// The session after the torn-down one in the sidebar's order, wrapping to
  /// the first when it was the last. The order is read from `before` (the
  /// registry as it stood when the stop was asked for), because `after` may
  /// already have dropped the torn-down session and with it its position.
  let nextAfter
    (torn: WorkerProtocol.SessionId)
    (before: WorkerProtocol.SessionId list)
    (after: WorkerProtocol.SessionId list)
    : ViewAfterTeardown =
    match after |> List.filter (fun id -> id <> torn) with
    | [] -> ViewAfterTeardown.NoSessionLeft
    | remaining ->
      let following =
        match List.tryFindIndex ((=) torn) before with
        | Some idx -> List.skip (idx + 1) before @ List.take idx before
        | None -> before
      match following |> List.tryFind (fun id -> List.contains id remaining) with
      | Some next -> ViewAfterTeardown.MoveTo next
      | None -> ViewAfterTeardown.MoveTo (List.head remaining)

  /// `viewing` is this tab's viewingSessionId signal as sent ("" on the picker);
  /// `before` and `after` are the registry in sidebar order when the stop was
  /// asked for and when it finished.
  let decide
    (outcome: TeardownOutcome)
    (torn: WorkerProtocol.SessionId)
    (viewing: string)
    (before: WorkerProtocol.SessionId list)
    (after: WorkerProtocol.SessionId list)
    : ViewAfterTeardown =
    match WorkerProtocol.SessionId.validate viewing with
    | Error _ -> ViewAfterTeardown.StayOnPicker
    | Ok viewed when viewed <> torn -> ViewAfterTeardown.StayOn viewed
    | Ok viewed ->
      match outcome with
      | TeardownOutcome.TeardownFailed -> ViewAfterTeardown.StayOn viewed
      | TeardownOutcome.TornDown -> nextAfter torn before after

/// What a session action does to the session it names.
[<RequireQualifiedAccess>]
type SessionActionKind =
  /// Switch, run-app, stop-app: the session stays, and the eval form targets it afterwards.
  | Show
  /// Stop, dispose or purge: the session goes away, and says which way while it does.
  | TearDown of TeardownRegistry.Teardown

let createSessionActionHandler
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (action: WorkerProtocol.SessionId -> Threading.Tasks.Task<Result<string, string>>)
  (kind: SessionActionKind)
  : WorkerProtocol.SessionId -> HttpHandler =
  fun sessionId ctx -> task {
    try
      let sid = WorkerProtocol.SessionId.value sessionId
      // Read the signals so we know which session is currently being viewed
      // and which page (client id) owns this browser tab's SSE stream.
      let! viewingId, channelClientId =
        task {
          try
            use! doc = readSignalsJsonSized ctx
            return
              getSignalString doc Signals.ViewingSessionId "viewing-session-id",
              clientIdFromSignals doc
          with _ -> return "", ""
        }
      Response.sseStartResponse ctx |> ignore
      let isViewingStopped = viewingId = sid
      // The sidebar's order as it stands before the stop: where the next
      // session is found if the viewed one goes.
      let! sessionsBefore = q.GetAllSessions ()
      let listedBefore = sessionsBefore |> List.map (fun s -> s.Id)
      let! result =
        match kind with
        | SessionActionKind.Show -> action sessionId
        | SessionActionKind.TearDown teardown ->
          // The teardown is registered BEFORE anything is written and cleared after the action is done, however it
          // ends, so every stream push in between draws the same Stopping card this POST is about to patch.
          TeardownRegistry.during infra.Teardowns infra.TriggerStateChange sessionId teardown (fun () ->
            task {
              // Immediate feedback: swap the card for the "Stopping…" message.
              do! ssePatchNode ctx (renderTeardownCard teardown sessionId)
              if isViewingStopped then
                // Clear the output display + eval result of the session being unloaded.
                let clearedOutput =
                  Elem.div [ Attr.id DomIds.OutputPanel ] [
                    Elem.span [ Attr.class' "meta"; Attr.style "padding: 0.5rem;" ] [ Text.raw "No output yet" ]
                  ]
                do! ssePatchNode ctx clearedOutput
                do! ssePatchNode ctx (Elem.div [ Attr.id DomIds.EvalResult ] [])
              return! action sessionId
            })
      // Make this tab view `target`: retarget its stream, carry the new viewing
      // id, and sync the output, sessions panel and status badge to it.
      let showSession (target: WorkerProtocol.SessionId) = task {
        retargetStream infra channelClientId (Some target)
        do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value target)
        match q.GetElmRegionsForSession target with
        | Some regions ->
          match regions |> List.tryFind (fun r -> r.Id = "output") with
          | Some outputRegion ->
            // The panel names the session it now shows. Without the id it would be the "no session" panel until a
            // stream push replaced it, and the follow logic keys on that id and on the finished-eval count.
            let evalsFinished = q.GetSessionEvalCounts () |> Map.tryFind target |> Option.defaultValue 0
            do! ssePatchNode ctx (renderOutputForSession (WorkerProtocol.SessionId.value target) evalsFinished (parseOutputLines outputRegion.Content) "No output yet")
          | None -> ()
        | None -> ()
        // The target is the session in view from here on, so its card reads its source (the push loop does the same for the
        // viewed session) and the header badge says what that reading says, never a plain green Ready of its own.
        let! sessionsNow = q.GetAllSessions ()
        let! warmupOfTarget = q.GetWarmupContext target
        let cards = buildSessionCardsFrom q (infra.Teardowns.Current ()) (Some (target, warmupOfTarget)) sessionsNow
        do! ssePatchNode ctx (renderSessionsForSessionWithLabels (WorkerProtocol.SessionId.value target) cards (q.IsCreatingSession ()) (workflowLabelsOf sessionsNow))
        let targetState = q.GetSessionState target
        let readiness = viewedReadiness targetState target cards
        let display =
          sessionsNow
          |> List.tryFind (fun s -> s.Id = target)
          |> Option.map (SessionDisplay.displayStatus DateTime.UtcNow)
          |> Option.defaultValue (SessionDisplayStatus.ofSessionState targetState)
        let inView = SessionInView.InPlay(targetState, display, readiness)
        do! ssePatchNode ctx (
          Elem.div [ Attr.id DomIds.SessionStatus ] [
            Elem.span [ Attr.class' (sprintf "status %s" (SessionInView.badgeCssClass inView)); Attr.style "border-radius:0;" ] [ textEnc (SessionInView.badgeLabel inView) ]
          ])
        // No statusline patch: the page has no `#statusline-left` since the Ready note moved into the header, and a patch to an
        // element the page does not hold logs PatchElementsNoTargetsFound on every switch (seen in headless Chromium).
      }
      // The viewer's view is left alone: only the sessions panel needs to
      // stop listing (or start flagging) the card the action touched.
      let refreshSessionsPanel (viewing: string) = task {
        let! cards = buildSessionCards q infra
        do! ssePatchNode ctx (renderSessionsForSession viewing cards (q.IsCreatingSession ()))
      }
      match kind with
      | SessionActionKind.Show ->
        // Switch / run-app / stop-app: the eval form targets the requested session.
        do! showSession sessionId
      | SessionActionKind.TearDown _ ->
        let! after = q.GetAllSessions ()
        let outcome =
          match Result.isOk result with
          | true -> TeardownOutcome.TornDown
          | false -> TeardownOutcome.TeardownFailed
        match ViewAfterTeardown.decide outcome sessionId viewingId listedBefore (after |> List.map (fun s -> s.Id)) with
        | ViewAfterTeardown.MoveTo next -> do! showSession next
        | ViewAfterTeardown.NoSessionLeft ->
          // No sessions remain — show the session picker (with Resume Previous),
          // honoring this same connection's earlier sort choice if it made one.
          retargetStream infra channelClientId None
          let! previous = q.GetPreviousSessions ()
          let previousSort = previousSessionSortByClient.Find(channelClientId, PreviousSessionSort.Recent)
          do! ssePatchNode ctx (renderSessionPickerSorted previousSort previous)
          do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) ""
          // The sidebar too: the stopped session's card used to stay until the next stream push removed it.
          do! refreshSessionsPanel ""
        | ViewAfterTeardown.StayOn kept when kept = sessionId ->
          // The viewed session's own teardown failed: its output was cleared
          // above, so bring it back.
          do! showSession kept
        | ViewAfterTeardown.StayOn kept -> do! refreshSessionsPanel (WorkerProtocol.SessionId.value kept)
        | ViewAfterTeardown.StayOnPicker -> do! refreshSessionsPanel ""
      // Said where the viewer can see it: the Evaluate popover that
      // `#eval-result` lives in is closed unless they opened it.
      match result with
      | Ok message -> do! ActionResult.patch ctx (ActionOutcome.Success message)
      | Error reason -> do! ActionResult.patch ctx (ActionOutcome.Failure reason)
    with
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Create clear-output handler.
// ─── Workspace hygiene ─────────────────────────────────────────────────────

/// The working directory the hygiene panel is about: the one the browser is viewing, else the first live session's.
let private hygieneDirectoryFor (q: DashboardQueries) (doc: System.Text.Json.JsonDocument) : System.Threading.Tasks.Task<string> =
  task {
    let viewing = getSignalString doc Signals.ViewingSessionId "viewing-session-id"
    match WorkerProtocol.SessionId.validate viewing with
    | Ok sid -> return q.GetSessionWorkingDir sid
    | Error _ ->
      let! sessions = q.GetAllSessions ()
      match firstLiveSession sessions with
      | Some sid -> return q.GetSessionWorkingDir sid
      | None -> return ""
  }

/// What the daemon knows that a scan of the disk cannot: its sessions, who made them.
let private hygieneLiveFacts (q: DashboardQueries) (infra: DashboardInfra) : System.Threading.Tasks.Task<HygieneGather.LiveFacts> =
  task {
    let! sessions = q.GetAllSessions ()
    let pairs = sessions |> List.map (fun s -> WorkerProtocol.SessionId.value s.Id, s.WorkingDirectory)
    return HygieneService.liveFactsWith pairs infra.ActivityTracker
  }

/// `POST /dashboard/hygiene/scan`: say "scanning" at once, scan (nothing is changed), then replace the panel with
/// the dry-run plan. The panel is one node, patched in place; the next whole-page morph carries the same markup.
let createHygieneScanHandler (q: DashboardQueries) (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let! directory = hygieneDirectoryFor q doc
      Response.sseStartResponse ctx |> ignore
      match HygieneService.mainRepoOf directory with
      | None -> do! ssePatchNode ctx (renderHygienePanel HygieneService.HygieneView.NoRepository)
      | Some repo ->
        HygieneService.Cache.clearTidied repo
        let! live = hygieneLiveFacts q infra
        let scan = HygieneService.Cache.refresh (HygieneService.locationsFor repo) (fun () -> live)
        do! ssePatchNode ctx (renderHygienePanel (HygieneService.HygieneView.Scanning repo))
        try
          let! _ = scan
          ()
        with _ -> ()
        do! ssePatchNode ctx (renderHygienePanel (HygieneService.viewFor directory))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// `POST /dashboard/hygiene/tidy/{plan}`: run the safe part of the plan the panel was showing. A plan that changed
/// since is refused and the panel shows the new one. Each step looks at its target again before it acts.
let createHygieneTidyHandler (q: DashboardQueries) (infra: DashboardInfra) (planId: string) : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let! directory = hygieneDirectoryFor q doc
      Response.sseStartResponse ctx |> ignore
      match HygieneService.mainRepoOf directory with
      | None -> do! ssePatchNode ctx (renderHygienePanel HygieneService.HygieneView.NoRepository)
      | Some repo ->
        let! live = hygieneLiveFacts q infra
        let loc = HygieneService.locationsFor repo
        HygieneService.Cache.beginTidy repo
        do! ssePatchNode ctx (renderHygienePanel (HygieneService.HygieneView.Tidying repo))
        let! outcome = HygieneService.tidy loc (fun () -> live) (WorkspaceHygiene.PlanId planId)
        HygieneService.Cache.endTidy repo
        match outcome with
        | HygieneService.TidyOutcome.Tidied _ -> ()
        | HygieneService.TidyOutcome.NotConfirmed _ ->
          // The plan the panel showed is not the plan that exists: show the one that does.
          let! _ = HygieneService.Cache.refresh loc (fun () -> live)
          ()
        do! ssePatchNode ctx (renderHygienePanel (HygieneService.viewFor directory))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

let createClearOutputHandler : HttpHandler =
  fun ctx -> task {
    Response.sseStartResponse ctx |> ignore
    // A bare div would drop the follow attributes and signals.
    do! ssePatchNode ctx (renderOutputForSession "" 0 [] "No output yet")
  }

/// Result of a friction send attempt. Rendered into the dashboard so
/// the user sees success/failure inline in the friction panel.
let private frictionSendResultDom (ok: bool) (error: string) (reportId: string) =
  let statusClass = if ok then "friction-send-ok" else "friction-send-err"
  let statusText =
    if ok
    then sprintf "Sent (report id: %s)" (if reportId.Length > 0 then reportId else "?")
    else sprintf "Failed: %s" (if error.Length > 0 then error else "unknown error")
  Elem.div [ Attr.class' (sprintf "friction-send-status %s" statusClass); Attr.id DomIds.FrictionSendStatus ] [
    Elem.pre [ Attr.style "margin: 0; white-space: pre-wrap; font-size: 0.857rem;" ] [ textEnc statusText ]
  ]

/// SHA-256 of the endpoint URL, hex-encoded. We hash rather than store
/// the URL so the local SQLite friction store doesn't accumulate secrets
/// the user might rotate (e.g. rotate a Discord webhook URL).
let private frictionEndpointHash (url: string) : string =
  use sha = System.Security.Cryptography.SHA256.Create()
  let bytes = System.Text.Encoding.UTF8.GetBytes(url)
  let hash = sha.ComputeHash(bytes)
  System.Convert.ToHexString(hash).ToLowerInvariant()

/// P0 safety: validate a friction-report destination before any network I/O.
/// Absolute https only; http permitted solely to loopback (local receiver
/// development). Rejects file://, non-loopback plaintext http (the ingest
/// token would cross the wire unencrypted), and malformed URLs — so the
/// client-supplied endpoint cannot be abused as an SSRF/proxy primitive.
let isAllowedFrictionEndpoint (endpoint: string) : bool =
  match System.Uri.TryCreate(endpoint, System.UriKind.Absolute) with
  | true, uri ->
    match uri.Scheme.ToLowerInvariant() with
    | "https" -> true
    | "http" -> uri.IsLoopback
    | _ -> false
  | _ -> false

/// The body the friction receiver (`friction-receiver/src/index.ts`) reads: camelCase keys,
/// `schemaVersion` first checked. The receiver rejects a body without `schemaVersion`, so
/// the keys are not a matter of taste.
let frictionPayloadJson (outgoing: SageFs.Features.FrictionSanitize.OutgoingReport) : string =
  Json.serialize Json.camelCase outgoing

/// POST /dashboard/friction/send — server-authoritative friction send.
///
/// Privacy + integrity model:
/// - The client supplies ONLY the destination (frictionEndpoint + optional
///   frictionToken) and optional per-feedback reason edits (frictionEdits).
///   It NEVER supplies the report payload — the server builds the outgoing
///   report from the LOCAL SQLite store and sanitizes it (FrictionSanitize)
///   immediately before serialization. A buggy or malicious client cannot
///   push raw local data out; the server is the only assembly point.
/// - The destination is validated strictly (https, or http to loopback)
///   before any network I/O.
/// - The receipt is recorded only after remote acceptance AND local
///   receipt-write success.
let createFrictionSendHandler
  (q: DashboardQueries)
  : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let endpoint =
        match doc.RootElement.TryGetProperty("frictionEndpoint") with
        | true, prop -> prop.GetString()
        | _ -> ""
      let token =
        match doc.RootElement.TryGetProperty("frictionToken") with
        | true, prop -> prop.GetString()
        | _ -> ""
      let editsJson =
        match doc.RootElement.TryGetProperty("frictionEdits") with
        | true, prop when prop.ValueKind = System.Text.Json.JsonValueKind.String -> prop.GetString()
        | true, prop -> prop.GetRawText()
        | _ -> ""
      Response.sseStartResponse ctx |> ignore
      match endpoint.Length with
      | 0 ->
        do! ssePatchNode ctx (frictionSendResultDom false "missing endpoint" "")
      | _ ->
        // P0 safety: validate the destination strictly before any network I/O.
        match isAllowedFrictionEndpoint endpoint with
        | false ->
          do! ssePatchNode ctx (frictionSendResultDom false "endpoint must be an absolute https URL (http allowed only to loopback)" "")
        | true ->
          // Server-authoritative: build the report from the local store.
          let! store = q.GetFrictionStore () |> Async.AwaitTask
          match store with
          | None ->
            do! ssePatchNode ctx (frictionSendResultDom false "no local friction store is available to build the report" "")
          | Some s ->
            let! reportResult = SageFs.Features.McpFrictionRecorder.Recorder.reportDirect s None |> Async.AwaitTask
            match reportResult with
            | Error err ->
              do! ssePatchNode ctx (frictionSendResultDom false err "")
            | Ok bundle ->
              let outgoing = SageFs.Features.FrictionReviewView.buildOutgoingForSend bundle.Report editsJson
              let payloadJson = frictionPayloadJson outgoing
              let urlHash = frictionEndpointHash endpoint
              let mutable attemptError : string option = None
              let mutable reportId = ""
              try
                use http = new HttpClient()
                http.Timeout <- Timeouts.frictionReportPost
                try
                  let req = new HttpRequestMessage(HttpMethod.Post, endpoint)
                  req.Content <- new StringContent(payloadJson, System.Text.Encoding.UTF8, "application/json")
                  if token.Length > 0 then
                    req.Headers.Add("X-SageFs-Token", token)
                  let! resp = http.SendAsync(req) |> Async.AwaitTask
                  let! body = resp.Content.ReadAsStringAsync() |> Async.AwaitTask
                  if resp.IsSuccessStatusCode then
                    try
                      use respDoc = System.Text.Json.JsonDocument.Parse(body)
                      let root = respDoc.RootElement
                      reportId <-
                        match root.TryGetProperty("reportId") with
                        | true, p -> p.GetString()
                        | _ -> ""
                    with _ -> ()
                    let sentAt = System.DateTimeOffset.UtcNow
                    let sent =
                      { ReportId = if reportId.Length > 0 then reportId else System.Guid.NewGuid().ToString("N").[..12]
                        SentAtUtc = sentAt
                        SageFsVersion = SageFs.Features.FrictionTelemetryTypes.SageFsVersion.current ()
                        TotalEvents = outgoing.TotalEvents
                        TotalFeedbackItems = outgoing.TotalFeedbackItems
                        DestinationKind = "cloudflare-worker"
                        DestinationUrlHash = urlHash }
                    // P0 safety: the receipt is only "sent" after BOTH remote
                    // acceptance AND local receipt-write success.
                    match s.RecordSentReport sent with
                    | Ok () ->
                      do! ssePatchNode ctx (frictionSendResultDom true "" reportId)
                    | Error e ->
                      Log.warn "[friction] failed to record sent report locally: %s" e
                      attemptError <- Some (sprintf "worker accepted the report but recording the local receipt failed: %s" e)
                  else
                    attemptError <- Some (sprintf "worker returned %d: %s" (int resp.StatusCode) (if body.Length > 200 then body.[..200] + "..." else body))
                finally
                  http.Dispose()
              with ex ->
                attemptError <- Some ex.Message
              match attemptError with
              | Some err -> do! ssePatchNode ctx (frictionSendResultDom false err "")
              | None -> ()
    with
    | :? RequestTooLargeException -> ()
    | ex -> Log.warn "[friction] send failed: %s" ex.Message
  }

/// Create the discover-projects POST handler.
let createDiscoverHandler : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let dir = getSignalString doc "newSessionDir" "new-session-dir"
      // The Projects field's current value — the preview must reflect what
      // Create will ACTUALLY do for what the user has typed right now, not
      // just the untouched auto-detect case (roast-9 #2).
      let manualProjects = getSignalString doc "manualProjects" "manual-projects"
      Response.sseStartResponse ctx |> ignore
      match String.IsNullOrWhiteSpace dir, Directory.Exists dir with
      | true, _ ->
        do! ssePatchNode ctx (
          Elem.div [ Attr.id DomIds.DiscoveredProjects ] [
            Elem.span [ Attr.class' "output-line output-error" ] [
              Text.raw "Enter a working directory first"
            ]])
      | false, false ->
        do! ssePatchNode ctx (
          Elem.div [ Attr.id DomIds.DiscoveredProjects ] [
            Elem.span [ Attr.class' "output-line output-error" ] [
              textEnc (sprintf "Directory not found: %s — check the path for typos, or create the directory first." dir)
            ]])
      | false, true ->
        do! pushDiscoverResults ctx dir manualProjects
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Toggle a discovered project/solution path into (or out of) the New
/// Session form's Projects field — clicking a Discover result selects it
/// instead of making the user read it off the screen and retype it
/// (roast-9 #4). The path rides the query string (not a route segment): a
/// relative project path contains '/', and an encoded %2F does not round-trip
/// through ASP.NET route matching (see the set-project handler below for the
/// same lesson).
let createToggleProjectHandler : HttpHandler =
  fun ctx -> task {
    try
      let path =
        match ctx.Request.Query.TryGetValue "path" with
        | true, v -> string v
        | _ -> ""
      use! doc = readSignalsJsonSized ctx
      let current = getSignalString doc "manualProjects" "manual-projects"
      let dir = getSignalString doc "newSessionDir" "new-session-dir"
      Response.sseStartResponse ctx |> ignore
      match String.IsNullOrWhiteSpace path with
      | true -> ()
      | false ->
        let updated = toggleManualProject current path
        do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ManualProjects) updated
        // Re-state the load plan for the NEW selection. Without this the preview
        // keeps describing the auto-detect result — measured: after clicking
        // SageFs.Demos the field said "SageFs.Demos/SageFs.Demos.fsproj" while the
        // preview still read "Will load SageFs.slnx (the whole solution)", i.e. the
        // preview contradicted what Create would do, which is the exact defect the
        // plan text was added to fix.
        match String.IsNullOrWhiteSpace dir with
        | true -> ()
        | false -> do! pushDiscoverResults ctx dir updated
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Create the directory-autocomplete POST handler — morphs the datalist with
/// subdirectories matching the partial path as the user types.
let createDirSuggestHandler : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let dir = getSignalString doc "newSessionDir" "new-session-dir"
      Response.sseStartResponse ctx |> ignore
      do! ssePatchNode ctx (renderDirSuggestions (DirSuggest.suggest dir))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Create the create-session POST handler.
let createCreateSessionHandler
  (q: DashboardQueries)
  (infra: DashboardInfra)
  (createSession: SessionProjectTarget list -> string -> Threading.Tasks.Task<Result<WorkerProtocol.SessionId, string>>)
  (switchSession: WorkerProtocol.SessionId -> Threading.Tasks.Task<Result<string, string>>)
  : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let dir = getSignalString doc "newSessionDir" "new-session-dir"
      let manualProjects = getSignalString doc "manualProjects" "manual-projects"
      let channelClientId = clientIdFromSignals doc
      Response.sseStartResponse ctx |> ignore
      // Feedback patches into #discovered-projects, NOT #eval-result: that
      // node lives inside the Evaluate accordion (closed by default), so a
      // validation error patched there is real DOM the user never sees — a
      // click on Create with a blank directory used to measure as a
      // byte-identical #main, i.e. a dead button (roast-9 #1). The reactive
      // `disabled` on the button (DashboardFragments) covers the common
      // case; this is the backstop for every other rejection.
      match String.IsNullOrWhiteSpace dir, Directory.Exists dir with
      | true, _ ->
        do! ssePatchNode ctx (sessionCreateResultError "Working directory is required")
      | false, false ->
        do! ssePatchNode ctx (sessionCreateResultError (sprintf "Directory not found: %s — check the path for typos, or create the directory first." dir))
      | false, true ->
        match resolveSessionProjects dir manualProjects with
        | Error err ->
          // A named project escaped the working directory — refuse loudly
          // instead of quietly creating a session missing a project.
          do! ssePatchNode ctx (sessionCreateResultError (SageFs.SageFsError.describe err))
        | Ok projects ->
          match SessionProjectTarget.tryCreateMany projects with
          | Error reason ->
            do! ssePatchNode ctx (sessionCreateResultError (sprintf "Invalid session target: %s" reason))
          | Ok targets ->
            // Immediate feedback: show the in-flight state before the
            // 15-30s warmup resolves — mirrors the teardown path's
            // immediate "◐ Stopping…" card swap (roast UX-8: session
            // create showed nothing until warmup finished).
            let! preCards = buildSessionCards q infra
            do! ssePatchNode ctx (renderSessionsForSession "" preCards true)
            do! ssePatchNode ctx (sessionCreateResultInfo (sprintf "Creating session in %s… (warmup can take up to 30s)" dir))
            let! result = createSession targets dir
            match result with
            | Ok newSessionId ->
              // Switch to the new session so the SSE stream picks it up.
              let! _ = switchSession newSessionId
              // Push the new viewing identity so every dashboard action targets it,
              // and retarget this page's SSE stream to the new session (signal-driven
              // session selection — no URL query parameter).
              retargetStream infra channelClientId (Some newSessionId)
              do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value newSessionId)
              do! ActionResult.patch ctx (ActionOutcome.Success (sprintf "Session '%s' created. Switched to it." (WorkerProtocol.SessionId.value newSessionId)))
              // Clear the Discover slot only on SUCCESS — clearing it
              // unconditionally used to wipe out the Error branch's own
              // message the instant it was patched into the same slot.
              do! ssePatchNode ctx (Elem.div [ Attr.id DomIds.DiscoveredProjects ] [])
            | Error msg ->
              do! ssePatchNode ctx (sessionCreateResultError (sprintf "Failed: %s" msg))
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// Toggle warmup auto-open for the session's working directory and re-init the
/// session so the new setting takes effect immediately.
///
/// Disable: writes the .SageFs/config.fsx opt-out, stops the current session,
/// and re-opens a BARE session (no projects, nothing auto-loaded). No warmup
/// status is reported — the response is just "auto open disabled".
///
/// Enable: rewrites the config back to default, stops the current session, and
/// re-creates it (warmup runs with auto-open again).
let createToggleWarmupAutoOpenHandler
  (a: DashboardActions)
  (enable: bool)
  : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let dir = getSignalString doc "newSessionDir" "new-session-dir"
      let sessionId = getSignalString doc Signals.ViewingSessionId "viewing-session-id"
      let configResultNode message cssClass =
        Elem.div [ Attr.id DomIds.EvalResult ] [
          Elem.pre [ Attr.class' (sprintf "output-line %s" cssClass); Attr.style "margin-top: 0.5rem; white-space: pre-wrap;" ] [
            textEnc message
          ]
        ]
      Response.sseStartResponse ctx |> ignore
      match String.IsNullOrWhiteSpace dir, Directory.Exists dir with
      | true, _ ->
        do! ssePatchNode ctx (evalResultError "Working directory is required")
      | false, false ->
        do! ssePatchNode ctx (evalResultError (sprintf "Directory not found: %s — check the path for typos, or create the directory first." dir))
      | false, true ->
        // 1) Write the config so FUTURE sessions pick up the setting.
        let configWrite : Result<unit, string> =
          match enable with
          | false ->
            DirectoryConfig.ensureAutoOpenNamespacesOptOut dir
            |> Result.map (fun _ -> ())
          | true ->
            DirectoryConfig.ensureAutoOpenNamespacesOptIn dir
            |> Result.map (fun _ -> ())
        match configWrite with
        | Error msg ->
          do! ssePatchNode ctx (evalResultError msg)
        | Ok _ ->
          // 2) Stop the current session for this directory (if any) so the
          //    re-created session starts clean with the new setting.
          match WorkerProtocol.SessionId.validate sessionId with
          | Ok sid -> let! _ = a.StopSession sid in ()
          | Error _ -> ()
          // 3) Re-create: bare (no projects) when disabled — nothing loads and
          //    no warmup happens. With projects (auto-detected) when enabled.
          let targets =
            match enable with
            | false -> [ SessionProjectTarget.Bare ]
            | true ->
              match resolveSessionProjects dir "" with
              | Ok ps -> SessionProjectTarget.tryCreateMany (ps |> List.truncate 1) |> Result.defaultValue [ SessionProjectTarget.Bare ]
              | Error _ -> [ SessionProjectTarget.Bare ]
          let! result = DashboardActions.createInteractive a targets dir
          match result with
          | Ok newSessionId ->
            let! _ = a.SwitchSession newSessionId in ()
            do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value newSessionId)
            // 4) Concise confirmation — no warmup status spam.
            let message =
              match enable with
              | false -> "auto open disabled"
              | true -> "auto open enabled"
            do! ssePatchNode ctx (configResultNode message "output-result")
          | Error msg ->
            do! ssePatchNode ctx (evalResultError (sprintf "Failed to re-init session: %s" msg))
        do! pushDiscoverResults ctx dir ""
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// JSON SSE stream for TUI clients — pushes regions + model summary as JSON.
let createApiStateStream
  (q: DashboardQueries)
  (infra: DashboardInfra)
  : HttpHandler =
  fun ctx -> task {
    SageFs.Instrumentation.sseConnectionsActive.Add(1L)
    ctx.Response.ContentType <- "text/event-stream"
    ctx.Response.Headers.["Cache-Control"] <- Microsoft.Extensions.Primitives.StringValues "no-cache"
    ctx.Response.Headers.["Connection"] <- Microsoft.Extensions.Primitives.StringValues "keep-alive"

    // Each SSE connection tracks its own session via query param
    let! sessions = q.GetAllSessions ()
    let defaultSid = sessions |> List.tryHead |> Option.map (fun s -> WorkerProtocol.SessionId.value s.Id) |> Option.defaultValue ""
    let connSessionId =
      match ctx.Request.Query.TryGetValue("sessionId") with
      | true, v when v.Count > 0 && not (String.IsNullOrEmpty(v.[0])) -> v.[0]
      | _ -> defaultSid
    let clientId = sprintf "tui-%s" (Guid.NewGuid().ToString("N").[..7])
    infra.ConnectionTracker |> Option.iter (fun t -> t.Register(clientId, Terminal, connSessionId))

    let pushJson () = task {
      // Legacy TUI JSON stream (deprecated client). Unlike the dashboard, this
      // endpoint keys off a `?sessionId=` query param — the dashboard itself is
      // signal-driven and carries no session in its URL.
      // Use THIS connection's session (set via ?sessionId= query param),
      // not a daemon global. Each TUI/dashboard SSE connection has its own
      // sessionId, so the push reflects what THAT client is viewing.
      let activeSidStr = connSessionId
      let activeSid = WorkerProtocol.SessionId.validate activeSidStr |> Result.defaultValue (WorkerProtocol.SessionId.newId ())
      let activeDir = q.GetSessionWorkingDir activeSid
      let state = q.GetSessionState activeSid
      let! (stats : SageFs.Affordances.EvalStats) = q.GetEvalStats activeSid
      let regions =
        match q.GetElmRegionsForSession activeSid with
        | Some r ->
          r |> List.map (fun region ->
            {| id = region.Id
               content = region.Content
               cursor = region.Cursor |> Option.map (fun c -> {| line = c.Line; col = c.Col |})
               completions = region.Completions |> Option.map (fun co ->
                 {| items = co.Items; selectedIndex = co.SelectedIndex |})
               lineAnnotations =
                 region.LineAnnotations |> Array.map (fun a ->
                   {| line = a.Line
                      icon = SageFs.Features.LiveTesting.GutterIcon.toLabel a.Icon
                      tooltip = a.Tooltip |}) |})
        | None -> []
      let liveTestingStatus = q.GetLiveTestingStatus activeSid
      let! hrState = q.GetHotReloadState activeSid
      let watchedCount = hrState |> Option.map (fun hr -> hr.watchedCount) |> Option.defaultValue 0
      let testSourceLocations =
        q.GetTestSourceLocations()
        |> List.map (fun l ->
          {| testName = l.TestName; filePath = l.FilePath; startLine = l.StartLine |})
      let workflow = q.GetSessionWorkflow activeSid
      let payload =
        Json.serialize Json.standard
          {| sessionId = activeSidStr
             sessionState = SessionState.label state
             evalCount = stats.EvalCount
             avgMs = if stats.EvalCount > 0 then stats.TotalDuration.TotalMilliseconds / float stats.EvalCount else 0.0
             activeWorkingDir = activeDir
             liveTestingStatus = liveTestingStatus
             watchedCount = watchedCount
             regions = regions
             testSourceLocations = testSourceLocations
             workflowLabel = WorkflowTypes.SessionWorkflow.label workflow
             replCapability = WorkflowTypes.ReplCapability.label (WorkflowTypes.SessionWorkflow.replCapability workflow)
             hotReloadActive = WorkflowTypes.SessionWorkflow.isHotReloadActive workflow |}
      do! ctx.Response.WriteAsync(sprintf "data: %s\n\n" payload)
      do! ctx.Response.Body.FlushAsync()
    }

    try
      do! pushJson ()
      // Legacy TUI JSON stream (deprecated client, AGENTS.md) — not a Phase 0
      // target (roast-6 item 1 scopes the Datastar dashboard's push agent
      // and its fixed-delay/polling deletion). Kept minimally in sync with
      // `DashboardInfra.StateChanged` becoming non-optional.
      let tcs = Threading.Tasks.TaskCompletionSource()
      use _ct = ctx.RequestAborted.Register(fun () -> tcs.TrySetResult() |> ignore)
      // Serialize SSE writes via MailboxProcessor — matches Datastar handler pattern.
      // Coalesces rapid state changes: drain queued, throttle 100ms, drain again, push once.
      // Heartbeat: when idle >15s, sends `: keepalive\n\n` SSE comment.
      let pushAgent = MailboxProcessor.Start((fun inbox ->
        let rec loop () = async {
          let! msg = inbox.TryReceive(int Timeouts.legacyStateStreamKeepAlive.TotalMilliseconds)
          match msg with
          | None ->
            try
              let bytes = Text.Encoding.UTF8.GetBytes(": keepalive\n\n")
              do! ctx.Response.Body.AsyncWrite(bytes, 0, bytes.Length)
              do! ctx.Response.Body.FlushAsync() |> Async.AwaitTask
            with
            | :? System.IO.IOException | :? ObjectDisposedException -> ()
            | :? OperationCanceledException -> ()
            | :? System.ArgumentOutOfRangeException | :? System.InvalidOperationException -> ()
            return! loop ()
          | Some () ->
            while inbox.CurrentQueueLength > 0 do
              do! inbox.Receive()
            do! Async.Sleep (int Timeouts.legacyStateStreamCoalesce.TotalMilliseconds)
            while inbox.CurrentQueueLength > 0 do
              do! inbox.Receive()
            try
              do! pushJson () |> Async.AwaitTask
            with
            | :? System.IO.IOException | :? ObjectDisposedException -> ()
            | :? OperationCanceledException -> ()
            | :? System.ArgumentOutOfRangeException | :? System.InvalidOperationException -> ()
            | ex -> Log.debug "[dashboard] Push error: %s" ex.Message
            return! loop ()
        }
        loop ()), ctx.RequestAborted)
      use _sub = infra.StateChanged.Subscribe(fun _ ->
        try pushAgent.Post(())
        with :? ObjectDisposedException -> ())
      do! tcs.Task
    finally
      SageFs.Instrumentation.sseConnectionsActive.Add(-1L)
      infra.ConnectionTracker |> Option.iter (fun t -> t.Unregister(clientId))
  }


/// The TUI stream, with an explicit `?sessionId=` that is not a session id
/// refused as a 400 before the stream opens (it used to be read as a random id,
/// so the client got a stream of an empty session).
let createApiStateHandler
  (q: DashboardQueries)
  (infra: DashboardInfra)
  : HttpHandler =
  fun ctx ->
    let explicitSid =
      match ctx.Request.Query.TryGetValue("sessionId") with
      | true, v when v.Count > 0 -> v.[0]
      | _ -> ""
    match String.IsNullOrEmpty explicitSid with
    | true -> createApiStateStream q infra ctx
    | false ->
      match SessionIdRoute.parse explicitSid with
      | Ok _ -> createApiStateStream q infra ctx
      | Error malformed -> SessionIdRoute.refuse { malformed with Field = "sessionId" } ctx

/// POST /api/dispatch — accept EditorAction JSON and dispatch to Elm runtime.
let createApiDispatchHandler
  (dispatch: SageFsMsg -> unit)
  : HttpHandler =
  fun ctx -> task {
    // W5: 1 MB body cap — /api/dispatch was the last POST endpoint without a size limit.
    do! checkBodySize ctx
    use reader = new StreamReader(ctx.Request.Body)
    let! body = reader.ReadToEndAsync()
    try
      // The body is a flat object of strings: `action`, and `value` when the action carries one
      // (`DaemonClient.dispatchAction` leaves it out otherwise). Read as a map, so a missing
      // `value` is simply absent.
      match Json.deserialize<Collections.Generic.Dictionary<string, string>> Json.standard body with
      | Error error ->
        Log.warn "[dashboard] /api/dispatch body is not a dispatch request: %s" (JsonError.describe error)
        ctx.Response.StatusCode <- 400
        do! ctx.Response.WriteAsJsonAsync({| error = "Request failed" |})
      | Ok fields ->
        match fields.TryGetValue "action" with
        | false, _ ->
          ctx.Response.StatusCode <- 400
          do! ctx.Response.WriteAsJsonAsync({| error = "Missing action" |})
        | true, actionName ->
          let value =
            match fields.TryGetValue "value" with
            | true, v when not (isNull v) -> Some v
            | _ -> None
          let editorAction = parseEditorAction actionName value
          let appMsg = parseAppMsg actionName editorAction
          match appMsg with
          | Some msg ->
            dispatch msg
            ctx.Response.StatusCode <- 200
            do! ctx.Response.WriteAsJsonAsync({| ok = true |})
          | None ->
            ctx.Response.StatusCode <- 400
            do! ctx.Response.WriteAsJsonAsync({| error = sprintf "Unknown action: %s" actionName |})
    with
    | :? RequestTooLargeException -> ()  // 413 already written
    | ex ->
      Log.warn "[dashboard] /api/dispatch failed: %s" ex.Message
      ctx.Response.StatusCode <- 400
      do! ctx.Response.WriteAsJsonAsync({| error = "Request failed" |})
  }

/// Live-testing toggle route: dispatch the change, then push so the panel shows the
/// result. The button's in-flight indicator covers the round trip.
let createLiveTestingToggleHandler
  (dispatch: SageFsMsg -> unit)
  (triggerStateChange: unit -> unit)
  (msg: SageFsMsg)
  : HttpHandler =
  fun ctx -> task {
    dispatch msg
    triggerStateChange ()
    Response.sseStartResponse ctx |> ignore
  }

/// One control on the app-output pane: follow, pause, search or the stream filter.
///
/// WHY A POST AND NOT A CLIENT SIGNAL. `AppOutputPane.visible` is the decision and the renderer draws it,
/// so the setting has to reach the buffer the decision reads. A signal would change what the browser shows
/// while the server went on rendering something else, and the two would disagree the moment the SSE morph
/// arrived. So the control writes the setting, then triggers a state change: the next render is the one
/// that shows it, from one source.
///
/// The session comes from `Signals.ViewingSessionId`, read exactly as `set-theme` reads it, so a control
/// always acts on the session this tab is looking at and never on a daemon global. With no viewing session
/// there is nothing to act on, and the request is refused rather than silently doing nothing.
let createAppOutputControlHandler
  (q: DashboardQueries)
  (triggerStateChange: unit -> unit)
  (apply: string -> SageFs.Server.AppOutputPane.AppOutputPane -> SageFs.Server.AppOutputPane.AppOutputPane)
  : HttpHandler =
  fun ctx -> task {
    use! doc = readSignalsJsonSized ctx
    let viewingId =
      match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
      | true, prop -> prop.GetString()
      | _ -> ""

    let value =
      match ctx.Request.Query.ContainsKey "value" with
      | true -> ctx.Request.Query.["value"].ToString()
      | false -> ""

    match String.IsNullOrEmpty viewingId, WorkerProtocol.SessionId.validate viewingId with
    | true, _ -> ctx.Response.StatusCode <- 400
    | false, Error _ -> ctx.Response.StatusCode <- 400
    | false, Ok sid ->
      q.SetAppOutput sid (apply value)
      triggerStateChange ()

    Response.sseStartResponse ctx |> ignore
  }

/// Phase 2 item 16 of sagefs-multiagent-vision.md (§6.5 "the inspector") —
/// `GET /dashboard/inspect/<kind>/<id>`. A standalone request/response page
/// (never a fragment on the dashboard's SSE stream, see `CohortInspector`'s
/// module doc): fetches the same three read models `renderCohortLanesPanel`/
/// `renderCohortTerritory` already read (`infra.ReadCohortFrame`,
/// `infra.ReadCohortLedger`, `q.GetAllSessions`), then hands them to the
/// pure `CohortInspector.inspectRaw` projection. An unrecognized kind or a
/// missing id is a clean 404 page, never a 500.
let createInspectHandler (q: DashboardQueries) (infra: DashboardInfra) (segments: InspectSegments) : HttpHandler =
  fun ctx -> task {
    let! sessions = q.GetAllSessions ()
    let frame = infra.ReadCohortFrame ()
    let ledger = infra.ReadCohortLedger ()
    let model = inspectRaw segments frame ledger sessions
    match model with
    | InspectorModel.NotFound _ -> ctx.Response.StatusCode <- 404
    | InspectorModel.Found _ -> ()
    return! FalcoResponse.ofHtml (renderInspectorPage model) ctx
  }

/// `GET /dashboard/inspect` — the inspector's entity search (§6.5's "`/`
/// opens an entity search"). `?q=` is optional; an absent/blank query
/// renders the search box with no results rather than the whole cohort.
let createInspectSearchHandler (q: DashboardQueries) (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    let query =
      match ctx.Request.Query.TryGetValue "q" with
      | true, v -> v.ToString()
      | false, _ -> ""
    let! sessions = q.GetAllSessions ()
    let frame = infra.ReadCohortFrame ()
    let ledger = infra.ReadCohortLedger ()
    let results = search query frame ledger sessions
    return! FalcoResponse.ofHtml (renderSearchPage query results) ctx
  }

/// The time-scrubber's POST (§6.5, Phase 2 item 16): move THIS tab's cohort
/// view to a past ledger seq, or back to live. Per-connection, the same
/// signal-driven retarget `retargetStream`/`RetargetView` use for session
/// selection — posts `SetCohortViewingSeq` onto the client's OWN SSE
/// channel (`infra.ConnectionChannels`), so scrubbing one tab can only ever
/// reach that tab's `currentCohortViewingSeq` (see
/// `DashboardStreamCommand.SetCohortViewingSeq`'s doc comment). The actual
/// re-render happens on the persistent stream connection (the mailbox
/// loop's `SetCohortViewingSeq` arm), not on this POST's own response —
/// same division of labor as every other retarget handler in this file.
let createCohortScrubHandler (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    try
      use! doc = readSignalsJsonSized ctx
      let channelClientId = clientIdFromSignals doc
      let raw = getSignalString doc Signals.CohortViewingSeq "cohort-viewing-seq"
      let seqOpt = Features.CohortScrubber.tryParseSeq raw
      match channelClientId with
      | "" -> ()
      | id ->
        match infra.ConnectionChannels.TryGetValue id with
        | true, ch ->
          try ch.Post(DashboardStreamCommand.SetCohortViewingSeq seqOpt)
          with :? ObjectDisposedException -> ()
        | _ -> ()
      Response.sseStartResponse ctx |> ignore
    with
    | :? RequestTooLargeException -> ()
    | :? System.IO.IOException -> ()
    | :? System.ObjectDisposedException -> ()
  }

/// What a request's `Sec-Fetch-Site` header says, as a closed set. A browser sets it on every request and a page's script
/// cannot change it; a shell sends none unless its caller writes one. An extra check on the Seat route and never proof:
/// any process can send `same-origin`, so the route's proof is the one-use ticket (`SeatNonces`).
[<RequireQualifiedAccess>]
type FetchSite =
  | SameOrigin
  | SameSite
  | CrossSite
  /// A navigation the person made themselves (typing the address, a bookmark).
  | UserInitiated
  /// A value the header may not have.
  | Unrecognized of value: string
  /// The header was not sent.
  | NotSent

module FetchSite =
  let ofHeader (value: string option) : FetchSite =
    match value with
    | None -> FetchSite.NotSent
    | Some "same-origin" -> FetchSite.SameOrigin
    | Some "same-site" -> FetchSite.SameSite
    | Some "cross-site" -> FetchSite.CrossSite
    | Some "none" -> FetchSite.UserInitiated
    | Some other -> FetchSite.Unrecognized other

/// Why the dashboard's Seat route did nothing.
[<RequireQualifiedAccess>]
type SeatRequestRefusal =
  | NoMemberNamed
  /// A replacement named no holder.
  | NoHolderNamed
  | NotFromABrowser
  | Ticket of SeatNonces.NonceRefusal

module SeatRequestRefusal =
  /// The sentence the page shows. Says that nothing was done and what to do instead.
  let describe (refusal: SeatRequestRefusal) : string =
    let tail = "Reload the page and click Seat again, or run 'sagefs cohort seat' from a shell."
    match refusal with
    | SeatRequestRefusal.NoMemberNamed -> "Nothing was done: no member was named."
    | SeatRequestRefusal.NoHolderNamed -> "Nothing was done: no holder was named, so there is nobody to replace."
    | SeatRequestRefusal.NotFromABrowser ->
      sprintf "Nothing was done: the conductor seat is filled by clicking Seat on this page. %s" tail
    | SeatRequestRefusal.Ticket why ->
      sprintf "Nothing was done: %s %s" (SeatNonces.NonceRefusal.describe why) tail

/// What the Seat route lets through: a member named, the browser's header (an extra check), and a ticket this daemon issued for
/// that member's button, unused and unexpired. The ticket is spent by the presenting, right or wrong. The header alone is
/// never enough.
let seatRequestVerdict
  (tickets: SeatNonces.Store)
  (site: FetchSite)
  (memberName: string)
  (nonce: string)
  : Result<unit, SeatRequestRefusal> =
  match System.String.IsNullOrWhiteSpace memberName, site with
  | true, _ -> Result.Error SeatRequestRefusal.NoMemberNamed
  | false, FetchSite.SameOrigin -> tickets.Redeem(nonce, memberName) |> Result.mapError SeatRequestRefusal.Ticket
  | false, FetchSite.SameSite
  | false, FetchSite.CrossSite
  | false, FetchSite.UserInitiated
  | false, FetchSite.Unrecognized _
  | false, FetchSite.NotSent -> Result.Error SeatRequestRefusal.NotFromABrowser

/// What the Seat route lets through for a REPLACEMENT: a member and a holder named, the browser's header, and a ticket this
/// daemon issued for that pair's Replace button, unused and unexpired. A ticket for another pair, or for a Seat button, is
/// refused.
let replaceRequestVerdict
  (tickets: SeatNonces.Store)
  (site: FetchSite)
  (pair: SeatNonces.ReplacePair)
  (nonce: string)
  : Result<unit, SeatRequestRefusal> =
  match System.String.IsNullOrWhiteSpace pair.TargetName, System.String.IsNullOrWhiteSpace pair.HolderName with
  | true, _ -> Result.Error SeatRequestRefusal.NoMemberNamed
  | false, true -> Result.Error SeatRequestRefusal.NoHolderNamed
  | false, false -> seatRequestVerdict tickets site (SeatNonces.replaceSubject pair) nonce

/// `POST /dashboard/cohort/seat?member=<id>&nonce=<ticket>`: the cohort panel's Seat button. Runs for a request that passes
/// `seatRequestVerdict`: the ticket the page was rendered with, spent once. The origin guard in front of every route already
/// refuses another site, and the click that sent the request asked the person first. A process that can read the dashboard can
/// read a ticket out of it, so this route is no stronger than the dashboard's other open routes; what it refuses is a blind,
/// replayed or stale request. What happened, and why not when it did not, is said on the page.
/// The Panels menu's route: one edit of the saved panel layouts (`?e=<workflow>/<edit>`, `BookEdit.token`). The edit is decided by
/// `LayoutBook.writesFor` against the file as it is now, saved through the settings layer store, and then every open page is pushed,
/// so each one draws the new layout in the same morph that carries everything else. The route draws nothing of its own. A request
/// that is not an edit, or a save that fails, is said to the person who clicked.
let createPaneLayoutEditHandler (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    Response.sseStartResponse ctx |> ignore
    let text =
      match ctx.Request.Query.TryGetValue "e" with
      | true, values when values.Count > 0 -> string values.[0]
      | _ -> ""
    match BookEdit.parse text with
    | Result.Error refusal ->
      do! ActionResult.patch ctx (ActionOutcome.Failure(sprintf "Panels: %s." (LayoutRefusal.describe refusal)))
    | Result.Ok edit ->
      match paneLayouts.Value.Edit edit with
      | Result.Ok() -> infra.TriggerStateChange()
      | Result.Error why ->
        do! ActionResult.patch ctx (ActionOutcome.Failure(sprintf "The panel layout could not be saved: %s" (ConfigError.describe why)))
  }

let createCohortSeatHandler (infra: DashboardInfra) : HttpHandler =
  fun ctx -> task {
    Response.sseStartResponse ctx |> ignore
    let secFetchSite =
      match ctx.Request.Headers.TryGetValue "Sec-Fetch-Site" with
      | true, values when values.Count > 0 -> Some(string values.[0])
      | _ -> None
    let queryValue (key: string) =
      match ctx.Request.Query.TryGetValue key with
      | true, values when values.Count > 0 -> (string values.[0]).Trim()
      | _ -> ""
    let name = queryValue "member"
    let site = FetchSite.ofHeader secFetchSite
    // `replace=<holder>` makes the click a REPLACEMENT: its ticket was issued for the pair, and the seat must still be
    // that holder's when the command commits. Without it the click fills an empty seat.
    let verdict, act =
      match ctx.Request.Query.ContainsKey "replace" with
      | true ->
        let pair : SeatNonces.ReplacePair = { HolderName = queryValue "replace"; TargetName = name }
        replaceRequestVerdict SeatNonces.shared site pair (queryValue "nonce"), (fun () -> infra.ReplaceConductor pair)
      | false -> seatRequestVerdict SeatNonces.shared site name (queryValue "nonce"), (fun () -> infra.SeatConductor name)
    match verdict with
    | Result.Error refusal -> do! ActionResult.patch ctx (ActionOutcome.Failure(SeatRequestRefusal.describe refusal))
    | Result.Ok() ->
      let! outcome = act ()
      do! ActionResult.patch ctx (match outcome with Ok text -> ActionOutcome.Success text | Error text -> ActionOutcome.Failure text)
  }

/// Create all dashboard routes.
/// The page `/dashboard` serves. The page's client id, and what it asked for
/// (`?panels=friction`, the deliberate way into the friction panel the default
/// layout leaves out), are settled ONCE, before anything that can throw. The
/// stream that connects next reads that choice back under this id, so the
/// fallback below has to be the same page with the same id: it used to mint a
/// new one and record nothing, and a page that had asked for the panel lost it
/// for good whenever a worker read threw while the snapshot was built.
///
/// The viewing session is chosen by the browser's `viewingSessionId` signal,
/// which starts at a server-side default: the first LIVE session when any exist
/// (never a Stopped/dead one), otherwise empty so the picker shows. There is NO
/// session query parameter — the signal drives everything thereafter.
let renderLanding (q: DashboardQueries) (infra: DashboardInfra) (panelsQuery: string) : System.Threading.Tasks.Task<XmlNode> =
  task {
    let clientId = mintClientId ()
    frictionOptInByClient.Set(clientId, PanelFacts.frictionOptInOfQuery panelsQuery)
    // No session in play: the FULL shell with the session picker in the main
    // area (never a bare picker page: the sidebar and chrome must stay visible
    // so the user can resume/create a session). The stream's no-session push
    // morphs the same state, so this page must contain #session-picker or
    // Datastar fails it with PatchElementsNoTargetsFound.
    //
    // `notice` is empty for a page that simply has no session and says why for one that fell back: the session list read or
    // the snapshot threw, so the page opened on the picker beside a sidebar that may list the very session it failed to show.
    // Every state of this page applies the cohort view the stream applies (`applyCohortViewing`, live, since a new page is
    // never scrubbed), so the first paint and the first push agree on the cohort panel.
    let noSessionPage (notice: XmlNode) =
      task {
        let! snapRaw = buildNoSessionSnapshot q infra
        let facts = panelFactsFor q infra None clientId
        let snap =
          applyCohortViewing infra None snapRaw
          |> PanelVisibility.apply facts
          |> DashboardNewSession.apply clientId
        return
          renderShellOf
            { ShellVersion = infra.Version
              ShellClientId = clientId
              ShellInitialSessionId = ""
              ShellDefaultWorkingDir = resolveDefaultWorkingDir ()
              ShellContent = renderMainContentIn (paneLayoutViewFor q None facts) snap
              ShellNotice = notice }
      }
    try
      let! sessions = q.GetAllSessions ()
      match firstLiveSession sessions with
      | Some firstId ->
        let! built =
          buildDashboardSnapshot
            { Queries = q
              Infra = infra
              CurrentSessionId = firstId
              LastSessionId = WorkerProtocol.SessionId.newId ()
              LastWorkingDir = ""
              LastThemeName = defaultThemeName
              Answers = WorkerAnswers.Fetch
              Sessions = sessions
              FrictionOptIn = frictionOptInFor clientId
              Look = PageState.PageLook.onAll }
        let snapRaw, resolvedId = built.Snapshot, built.SessionId
        let facts = panelFactsFor q infra (Some resolvedId) clientId
        let snap =
          applyCohortViewing infra None snapRaw
          |> PanelVisibility.apply facts
          |> DashboardNewSession.apply clientId
        return renderShell infra.Version clientId (WorkerProtocol.SessionId.value resolvedId) (resolveDefaultWorkingDir ()) (renderMainContentIn (paneLayoutViewFor q (Some resolvedId) facts) snap)
      | None ->
        return! noSessionPage (Text.raw "")
    with ex ->
      Log.warn "[dashboard] the landing page could not read the session and fell back to the picker: %s" ex.Message
      return! noSessionPage (ActionResult.render (ActionOutcome.Failure(LandingFailure.sentence ex.Message)))
  }

let createEndpoints
  (q: DashboardQueries)
  (a: DashboardActions)
  (infra: DashboardInfra)
  : HttpEndpoint list =
  [
    // The `<link rel="icon">` data URI in renderShell stops most browsers
    // from ever asking, but Chromium (and others) still probe /favicon.ico
    // unconditionally as a legacy fallback — the roast measured this exact
    // 404 console error on every page load in headless Chromium despite the
    // inline icon already being in place. Serve the SAME icon bytes here
    // so that fallback probe gets a real 200 instead of a console error.
    yield get "/favicon.ico" (fun ctx -> task {
      ctx.Response.ContentType <- "image/svg+xml"
      ctx.Response.Headers.["Cache-Control"] <- Microsoft.Extensions.Primitives.StringValues "public, max-age=86400"
      do! ctx.Response.WriteAsync("""<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 100 100"><text y=".85em" font-size="90" font-family="sans-serif" fill="#7aa2f7">λ</text></svg>""")
    })
    // Static CSS — served from embedded resource. No immutable caching so
    // dashboard.css changes propagate without requiring a browser hard-refresh.
    yield get "/dashboard/dashboard.css" (fun ctx -> task {
      ctx.Response.ContentType <- "text/css; charset=utf-8"
      ctx.Response.Headers.["Cache-Control"] <- Microsoft.Extensions.Primitives.StringValues "no-cache, must-revalidate"
      do! ctx.Response.WriteAsync(dashboardCss)
    })
    // Pinned self-hosted Datastar bundle — see `datastarBundle`.
    yield get "/dashboard/datastar.js" (fun ctx -> task {
      ctx.Response.ContentType <- "application/javascript; charset=utf-8"
      ctx.Response.Headers.["Cache-Control"] <- Microsoft.Extensions.Primitives.StringValues "no-cache, must-revalidate"
      do! ctx.Response.WriteAsync(datastarBundle)
    })
    // Self-hosted JetBrains Mono + its OFL license — see `dashboardFonts`.
    // The bytes are frozen in the assembly, so they are cacheable forever.
    yield!
      dashboardFonts
      |> Map.toList
      |> List.map (fun (file, bytes) ->
        get ("/dashboard/fonts/" + file) (fun ctx -> task {
          ctx.Response.ContentType <-
            match file.EndsWith(".woff2", StringComparison.Ordinal) with
            | true -> "font/woff2"
            | false -> "text/plain; charset=utf-8"
          ctx.Response.Headers.["Cache-Control"] <- Microsoft.Extensions.Primitives.StringValues "public, max-age=31536000, immutable"
          do! ctx.Response.Body.WriteAsync(bytes, 0, bytes.Length)
        }))
    yield get "/dashboard" (fun ctx -> task {
      let! page = renderLanding q infra (string ctx.Request.Query.[PanelFacts.panelsQueryKey])
      return! FalcoResponse.ofHtml page ctx
    })
    // Stream endpoint for a specific page — the client id is a PATH segment
    // (no session query parameter): this both keys the per-connection channel
    // registry for signal-driven retargets and keeps the URL free of ?session=.
    yield mapGetRaw "/dashboard/stream/{clientId}"
      streamClientId
      (fun clientId -> createStreamHandler q infra clientId)
    // The cockpit inspector (§6.5) — a standalone GET detail page + search,
    // not a fragment on the SSE stream. Two-segment route reads via
    // `routeValue` (not Falco's numeric-sniffing route-value parser — see
    // `routeValue`'s own doc comment) so an id that looks numeric (a test
    // named "1", say) round-trips as the literal string it is.
    yield mapGetRaw "/dashboard/inspect/{kind}/{id}"
      (fun ctx -> { KindSegment = routeValue "kind" ctx; IdSegment = routeValue "id" ctx })
      (createInspectHandler q infra)
    yield get "/dashboard/inspect" (createInspectSearchHandler q infra)
    // Phase B: the runtime Settings panel, server-rendered from the resolved
    // config catalog. Global-scoped for this standalone page (the repo-override
    // layer is surfaced per-session; the resolver + store already support it).
    yield get "/dashboard/settings" (fun ctx -> task {
      // `?session=` names the session the page was opened for; its directory is the repo layer.
      let workingDir =
        match ctx.Request.Query.TryGetValue "session" with
        | true, values when values.Count > 0 ->
          match WorkerProtocol.SessionId.validate values.[0] with
          | Ok sessionId -> q.GetSessionWorkingDir sessionId
          | Error _ -> ""
        | _ -> ""
      let paths = settingsPaths workingDir
      return! FalcoResponse.ofHtml (SettingsPanel.renderPage paths.Repo (settingsRows paths)) ctx
    })
    // Edit/clear a setting: Ds.post from the panel -> SettingsCatalog -> morph
    // the whole panel back with a notice. Route param is the sanitised signal
    // name (no dots), mapped back to the descriptor.
    yield mapPostRaw "/dashboard/settings/edit/{sig}" (routeValue "sig") createSettingsEditHandler
    yield mapPostRaw "/dashboard/settings/clear/{sig}" (routeValue "sig") createSettingsClearHandler
    yield mapPostRaw "/dashboard/bindings-view/{id}" (routeValue "id") (SessionIdRoute.handle (createBindingsViewHandler q infra))
    yield post "/dashboard/live-tab" (createLiveTabHandler infra)
    yield post "/dashboard/eval" (createEvalHandler q infra a.EvalCode)
    yield post "/dashboard/eval-file" (createEvalFileHandler q.GetSessionWorkingDir a.EvalCode)
    yield post "/dashboard/completions" (createCompletionsHandler infra.GetCompletions)
    yield post "/dashboard/reset" (createResetHandler "Reset" a.ResetSession)
    yield post "/dashboard/hard-reset" (createResetHandler "Hard Reset" a.HardResetSession)
    yield post "/dashboard/cancel-eval" (createCancelEvalHandler a.CancelEval)
    // The real workflow switcher (sagefs-ux-roast.md §4.1/§4.2/§11 Island B
    // item 4): reuses the already-shipped `POST /api/sessions/{sid}/workflow`
    // over loopback rather than adding a second switch implementation.
    yield post "/dashboard/switch-workflow"
      (createWorkflowSwitchHandler
        (q.GetSessionWorkflow >> WorkflowTypes.SessionWorkflow.label)
        (switchWorkflowViaApi infra.McpPort))
    yield post "/dashboard/clear-output" createClearOutputHandler
    yield post "/dashboard/hygiene/scan" (createHygieneScanHandler q infra)
    yield mapPostRaw "/dashboard/hygiene/tidy/{plan}" (routeValue "plan") (createHygieneTidyHandler q infra)
    yield post "/dashboard/discover-projects" createDiscoverHandler
    yield post "/dashboard/toggle-project" createToggleProjectHandler
    yield post "/dashboard/dir-suggest" createDirSuggestHandler
    yield post "/dashboard/friction/send" (createFrictionSendHandler q)
    // Dismiss all system alarms — clears the shared buffer and re-triggers SSE push.
    yield post "/dashboard/dismiss-alarm" (fun ctx -> task {
      infra.SystemAlarmBuffer.Value <- []
      infra.TriggerStateChange ()
      Response.sseStartResponse ctx |> ignore
      do! ssePatchNode ctx (renderAlarmBanner [])
    })
    yield post "/dashboard/set-theme" (fun ctx -> task {
      try
        // Theme is passed in the POST body by the select's onchange handler
        // (see renderThemePicker). We also read it from the signals JSON as
        // a fallback for legacy clients that only had data-bind.
        use! doc = readSignalsJsonSized ctx
        let requested =
          match ctx.Request.Query.ContainsKey "theme" with
          | true -> ctx.Request.Query.["theme"].ToString()
          | false ->
            match doc.RootElement.TryGetProperty(Signals.Theme) with
            | true, prop -> prop.GetString()
            | _ -> ""
        // Per-client viewing session: the session the user is looking at in
        // THIS browser tab. There is NO global fallback — if the client
        // didn't send a viewing-session signal, we don't know which session
        // the picker belongs to, and we must NOT silently route to a
        // daemon global (that would let one client's choice overwrite
        // another client's project theme).
        let viewingId =
          match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
          | true, prop -> prop.GetString()
          | _ -> ""
        let rawDir =
          match String.IsNullOrEmpty viewingId with
          | false ->
            match WorkerProtocol.SessionId.validate viewingId with
            | Ok sid -> q.GetSessionWorkingDir sid
            | Error _ -> ""
          | true -> ""
        let workingDir = canonicalizeThemeKey rawDir
        match ThemePresets.known requested with
        | Error unknown ->
          ctx.Response.StatusCode <- 400
          do! ctx.Response.WriteAsJsonAsync({| error = ThemePresets.describeUnknown unknown |})
        | Ok theme ->
          Log.info "[set-theme] theme=%s viewingId=%s rawDir=%s key=%s" theme viewingId rawDir workingDir
          match workingDir.Length > 0 with
          | true ->
            infra.SessionThemes.[workingDir] <- theme
            saveThemes DaemonState.SageFsDir infra.SessionThemes
          | false -> ()
          // Respond with an SSE morph (Datastar @post expects SSE) so the page re-styles immediately.
          Response.sseStartResponse ctx |> ignore
          do! ssePatchNode ctx (renderThemeVars theme)
          do! ssePatchNode ctx (renderThemePicker theme)
          // The theme signal follows, so data-bind does not put a stale client value back over <option selected>.
          do! Response.ssePatchSignal ctx (SignalPath.sp Signals.Theme) theme
      with
      | :? RequestTooLargeException -> ()
      | ex ->
        Log.warn "[dashboard] /dashboard/set-theme failed: %s" ex.Message
        ctx.Response.StatusCode <- 400
        do! ctx.Response.WriteAsJsonAsync({| error = "Request failed" |})
    })
    // Change the "Resume Previous" list's sort order — server-authoritative,
    // same shape as /dashboard/set-theme: read the chosen key, remember it
    // for THIS connection (previousSessionSortByClient, keyed by client id —
    // never a daemon global), and morph the picker back with the new order
    // already applied and its <option selected> reflecting it. The
    // persistent SSE stream picks the same choice up on its own next tick
    // (it reads the same dictionary by its own clientId), so the order
    // survives subsequent pushes instead of resetting on the next unrelated
    // state change.
    yield post "/dashboard/session-picker/sort" (fun ctx -> task {
      try
        use! doc = readSignalsJsonSized ctx
        let sortKey =
          match ctx.Request.Query.ContainsKey "sort" with
          | true -> ctx.Request.Query.["sort"].ToString()
          | false ->
            match doc.RootElement.TryGetProperty("sort") with
            | true, prop -> prop.GetString()
            | _ -> ""
        let order = PreviousSessionSort.ofKey sortKey
        let clientId = clientIdFromSignals doc
        match clientId with
        | "" -> ()
        | id -> previousSessionSortByClient.Set(id, order)
        let! previous = q.GetPreviousSessions ()
        Response.sseStartResponse ctx |> ignore
        do! ssePatchNode ctx (renderSessionPickerSorted order previous)
        // Patch the signal so data-bind matches the server-rendered
        // <option selected>, same reasoning as set-theme.
        do! Response.ssePatchSignal ctx (SignalPath.sp Signals.PreviousSort) (PreviousSessionSort.toKey order)
      with
      | :? RequestTooLargeException -> ()
      | ex ->
        Log.warn "[dashboard] /dashboard/session-picker/sort failed: %s" ex.Message
        ctx.Response.StatusCode <- 400
        do! ctx.Response.WriteAsJsonAsync({| error = "Request failed" |})
    })
    // Create session in temp directory
    yield post "/dashboard/session/create-temp" (fun ctx -> task {
      let tempDir = Path.Combine(Path.GetTempPath(), sprintf "sagefs-%s" (Guid.NewGuid().ToString("N").[..7]))
      Directory.CreateDirectory(tempDir) |> ignore
      Response.sseStartResponse ctx |> ignore
      let! result = DashboardActions.createInteractive a [ SessionProjectTarget.Bare ] tempDir
      match result with
      | Ok sessionId ->
        a.Dispatch (SageFsMsg.Editor EditorAction.ListSessions)
        do! ActionResult.patch ctx (ActionOutcome.Success (sprintf "Session '%s' created." (WorkerProtocol.SessionId.value sessionId)))
      | Error err ->
        do! ActionResult.patch ctx (ActionOutcome.Failure err)
    })
    // Resume previous session (re-creates in same working dir)
    yield mapPostRaw "/dashboard/session/resume/{id}"
      (routeValue "id")
      (fun sessionId -> fun ctx -> task {
        let! previous = q.GetPreviousSessions ()
        let! channelClientId =
          task {
            try
              use! doc = readSignalsJsonSized ctx
              return clientIdFromSignals doc
            with _ -> return ""
          }
        match previous |> List.tryFind (fun s -> s.Id = sessionId) with
        | Some prev ->
          Response.sseStartResponse ctx |> ignore
          match SessionProjectTarget.tryCreateMany prev.Projects with
          | Error reason ->
            Log.warn "[Dashboard] Could not reopen previous session for %s: %s" prev.WorkingDir reason
            do! ActionResult.patch ctx (ActionOutcome.Failure (sprintf "Could not reopen previous session: %s" reason))
          | Ok targets ->
            let! result = DashboardActions.createInteractive a targets prev.WorkingDir
            match result with
            | Ok newSessionId ->
              a.Dispatch (SageFsMsg.Editor EditorAction.ListSessions)
              // Show and select the resumed session — patch the signal AND retarget
              // this page's SSE stream to it (signal-driven; no URL query param).
              retargetStream infra channelClientId (Some newSessionId)
              do! Response.ssePatchSignal ctx (SignalPath.sp Signals.ViewingSessionId) (WorkerProtocol.SessionId.value newSessionId)
              do! ActionResult.patch ctx (ActionOutcome.Success (sprintf "Session '%s' created." (WorkerProtocol.SessionId.value newSessionId)))
            | Error err ->
              do! ActionResult.patch ctx (ActionOutcome.Failure err)
        | None ->
          Response.sseStartResponse ctx |> ignore
          do! ActionResult.patch ctx (ActionOutcome.Failure (sprintf "Previous session '%s' not found" sessionId))
      })
    // TUI client API
    yield get "/api/state" (createApiStateHandler q infra)
    yield post "/api/dispatch" (createApiDispatchHandler a.Dispatch)
    yield post "/dashboard/cohort/scrub" (createCohortScrubHandler infra)
    yield post "/dashboard/cohort/seat" (createCohortSeatHandler infra)
    yield post "/dashboard/layout" (createPaneLayoutEditHandler infra)
    // The route scan reads these as literals; `DashboardRoutes` holds the same strings for the buttons that post to them, and a
    // test (`DashboardPanelVisibilityTests`) fails when the two disagree.
    yield post "/dashboard/live-testing/enable" (createLiveTestingToggleHandler a.Dispatch infra.TriggerStateChange SageFsMsg.EnableLiveTesting)
    yield post "/dashboard/live-testing/disable" (createLiveTestingToggleHandler a.Dispatch infra.TriggerStateChange SageFsMsg.DisableLiveTesting)
    // The app-output pane's four controls. Each writes one setting and lets the state change re-render,
    // so what is on screen is always the decision over the real buffer and never the browser's idea of it.
    yield post "/dashboard/app-output/follow"
      (createAppOutputControlHandler q infra.TriggerStateChange (fun v pane ->
        SageFs.Server.AppOutputPane.AppOutputPane.setFollowing (v = "true") pane))
    yield post "/dashboard/app-output/pause"
      (createAppOutputControlHandler q infra.TriggerStateChange (fun v pane ->
        SageFs.Server.AppOutputPane.AppOutputPane.setPaused (v = "true") pane))
    yield post "/dashboard/app-output/search"
      (createAppOutputControlHandler q infra.TriggerStateChange (fun v pane ->
        SageFs.Server.AppOutputPane.AppOutputPane.setSearch v pane))
    yield post "/dashboard/app-output/stream"
      (createAppOutputControlHandler q infra.TriggerStateChange (fun v pane ->
        let filter =
          match v with
          | "errors" -> SageFs.Server.AppOutputPane.ErrorsOnly
          | "output" -> SageFs.Server.AppOutputPane.OutputOnly
          | _ -> SageFs.Server.AppOutputPane.BothStreams
        SageFs.Server.AppOutputPane.AppOutputPane.setStreamFilter filter pane))
    yield post "/dashboard/session/create" (createCreateSessionHandler q infra (DashboardActions.createInteractive a) a.SwitchSession)
    yield! DashboardNewSession.routes q infra a
    yield post "/dashboard/config/disable-auto-open" (createToggleWarmupAutoOpenHandler a false)
    yield post "/dashboard/config/enable-auto-open" (createToggleWarmupAutoOpenHandler a true)
    yield mapPostRaw "/dashboard/session/switch/{id}"
      (routeValue "id")
      (SessionIdRoute.handle (createSessionActionHandler q infra a.SwitchSession SessionActionKind.Show))
    // Load a different project into a session. There is no in-place "swap the
    // project" in the worker — the project set is fixed when FSI starts — so this
    // is honestly a recreate: new session on the chosen project, then stop the old
    // one. The button that posts here says so (the REPL's bindings go with the old
    // worker). Project comes from the route, so it is never interpolated into markup.
    // The project rides the QUERY STRING, not a path segment: a project path
    // contains '/', and an encoded %2F inside a route parameter does not round-trip
    // through ASP.NET's route matching (observed: the request never reached the
    // handler and the SSE response died as ERR_INCOMPLETE_CHUNKED_ENCODING).
    yield mapPostRaw "/dashboard/session/set-project/{id}"
      (fun ctx ->
        let project =
          match ctx.Request.Query.TryGetValue "project" with
          | true, v -> string v
          | _ -> ""
        routeValue "id" ctx, project)
      (fun (sid, project) ->
        SessionIdRoute.handle (fun sessionId -> fun ctx -> task {
          Response.sseStartResponse ctx |> ignore
          let say (outcome: ActionOutcome) = ActionResult.patch ctx outcome
          let! sessions = q.GetAllSessions ()
          match sessions |> List.tryFind (fun s -> s.Id = sessionId) with
          | None -> do! say (ActionOutcome.Failure (sprintf "Session '%s' is no longer running." sid))
          | Some existing ->
            let dir = existing.WorkingDirectory
            // Same containment discipline as every other session-create path: a
            // project must resolve inside the session's own directory.
            match DashboardTypes.resolveSessionProjects dir project with
            | Error err -> do! say (ActionOutcome.Failure (SageFsError.describe err))
            | Ok resolved ->
              match SessionProjectTarget.tryCreateMany resolved with
              | Error reason ->
                // Never load a bare REPL in place of the project that was asked for.
                do! say (ActionOutcome.Failure (sprintf "Could not load %s: %s" project reason))
              | Ok targets ->
                do! say (ActionOutcome.Info (sprintf "Loading %s… (the previous session's REPL bindings are discarded)" project))
                let! created = DashboardActions.createInteractive a targets dir
                match created with
                | Error err -> do! say (ActionOutcome.Failure (sprintf "Could not load %s: %s" project err))
                | Ok newId ->
                  let! _ = a.StopSession sessionId
                  let! _ = a.SwitchSession newId
                  a.Dispatch (SageFsMsg.Editor EditorAction.ListSessions)
                  do! say (ActionOutcome.Success (sprintf "Session '%s' loaded %s." (WorkerProtocol.SessionId.value newId) project))
        }) sid)
    yield mapPostRaw "/dashboard/session/stop/{id}"
      (routeValue "id")
      (SessionIdRoute.handle (createSessionActionHandler q infra a.StopSession (SessionActionKind.TearDown TeardownRegistry.Teardown.Stopping)))
    yield post "/dashboard/session/stop-others" (fun ctx -> task {
      let! sessions = q.GetAllSessions ()
      // "Others" = everyone except the session THIS client is viewing.
      // Read from the per-client viewing-session signal, not a global,
      // so two tabs with different viewing sessions can independently
      // click "stop others" without interfering.
      let! doc = readSignalsJsonSized ctx
      let viewingId =
        match doc.RootElement.TryGetProperty(Signals.ViewingSessionId) with
        | true, prop -> prop.GetString()
        | _ -> ""
      Response.sseStartResponse ctx |> ignore
      match WorkerProtocol.SessionId.validate viewingId with
      | Error _ ->
        // Without a session in view there is nothing to keep, and guessing one
        // (the first in the list) would stop the session the viewer wanted.
        do! ActionResult.patch ctx (ActionOutcome.Failure "Stop others needs a session in view to keep. Open one first; nothing was stopped.")
      | Ok keepId ->
        let others =
          sessions
          |> List.filter (fun (s: WorkerProtocol.SessionInfo) -> s.Id <> keepId)
        let results = ResizeArray<WorkerProtocol.SessionId * Result<string, string>>()
        for s in others do
          let! stopped = a.StopSession s.Id
          results.Add((s.Id, stopped))
        a.Dispatch (SageFsMsg.Editor EditorAction.ListSessions)
        do! ActionResult.patch ctx (StopOthersReport.summarize (List.ofSeq results))
    })
    yield mapPostRaw "/dashboard/session/dispose/{id}"
      (routeValue "id")
      // Dispose == stop: the per-session .sagefs replay binary is gone, so
      // there is no separate "clear saved memory" step anymore (see the
      // event-sourcing story — the .sagefm manifest is the only durable state).
      (SessionIdRoute.handle (createSessionActionHandler q infra a.StopSession (SessionActionKind.TearDown TeardownRegistry.Teardown.Stopping)))
    yield mapPostRaw "/dashboard/session/purge/{id}"
      (routeValue "id")
      (SessionIdRoute.handle (createSessionActionHandler q infra a.PurgeSession (SessionActionKind.TearDown TeardownRegistry.Teardown.Purging)))
    // Run App / Stop App: the session's executable project — the only one (or
    // the active one), or a named one when the session has several.
    yield mapPostRaw "/dashboard/run-app/{id}"
      (routeValue "id")
      (SessionIdRoute.handle (createSessionActionHandler q infra (fun s -> a.RunApp s AppRun.RunRequest.DefaultTarget) SessionActionKind.Show))
    yield mapPostRaw "/dashboard/run-app/{id}/{project}"
      (fun ctx -> routeValue "id" ctx, routeValue "project" ctx)
      (fun (sid, project) ->
        SessionIdRoute.handle (createSessionActionHandler q infra (fun s -> a.RunApp s (AppRun.RunRequest.Named project)) SessionActionKind.Show) sid)
    yield mapPostRaw "/dashboard/stop-app/{id}"
      (routeValue "id")
      (SessionIdRoute.handle (createSessionActionHandler q infra a.StopApp SessionActionKind.Show))
    // Daemon info endpoint for client discovery (replaces daemon.json)
    yield get "/api/daemon-info" (fun ctx -> task {
      let startedAt =
        let proc = System.Diagnostics.Process.GetCurrentProcess()
        proc.StartTime.ToUniversalTime()
      let! sessionCount = infra.GetSessionCount()
      let data =
        DaemonInfoContract.create
          Environment.ProcessId
          infra.Version
          (startedAt.ToString("o"))
          Environment.CurrentDirectory
          infra.McpPort
          sessionCount
          (DaemonLog.currentFile ())
      do! ctx.Response.WriteAsJsonAsync(data)
    })
    // Graceful shutdown endpoint
    match a.ShutdownCallback with
    | Some shutdown ->
      yield post "/api/shutdown" (fun ctx -> task {
        do! ctx.Response.WriteAsJsonAsync({| status = "shutting_down" |})
        shutdown ()
      })
    | None -> ()
  ]
