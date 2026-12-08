// PROVE the stdio bridge self-heals across repeated daemon restarts.
//
// The claim being tested: `sagefs mcp` owns the MCP handshake itself, so a client talking
// to it over stdio never holds a session id that a daemon restart can orphan.
//
// If true, each daemon killed mid-conversation costs one failed tool call and the NEXT one
// succeeds — with no human reload, for as many restarts as we care to throw at it. If false,
// every call after the first restart fails the same way the HTTP transport does.
//
// The test runs a real stdio client against `sagefs mcp`, holds ONE live client process across
// N daemon restarts, and records the status of the calls around each of them.

open System
open System.Diagnostics
open System.IO
open System.Text
open System.Threading

// The repo the bridge runs against. Located at RUNTIME rather than hardcoded, so the repo works
// wherever it is checked out.
// Locate the repo at RUNTIME, walking up from this script's own location until we
// find the solution file. A build-time constant would bake in the directory the
// script was COMPILED, which is not where it RUNS.
let repoRoot =
  let rec walk (dir: string) (depth: int) : string =
    if depth > 24 then "" else
    let full =
      try
        let f = Path.GetFullPath dir
        let r = Path.GetPathRoot f
        if f = r then f else Path.TrimEndingDirectorySeparator f
      with _ -> dir
    if File.Exists(Path.Combine(full, "SageFs.slnx")) then full
    else
      let parent = Path.GetDirectoryName full
      if String.IsNullOrEmpty parent || parent = full then ""
      else walk parent (depth + 1)
  // Start from the directory this script lives in. A build-time constant only names where it was
  // built, so the walk up to SageFs.slnx is what locates the repo where the code actually runs.
  let start =
    try Path.GetDirectoryName __SOURCE_DIRECTORY__ with _ -> "."
  walk start 0
let repo =
  if repoRoot = "" then
    failwith "Could not locate the SageFs repository (no SageFs.slnx found walking up from this script)."
  else repoRoot

// ── which daemon and which bridge ────────────────────────────────────────────
// This proof KILLS the daemon it targets, once per cycle, so it has no safe default: the port must be
// named, either by --port or by SAGEFS_MCP_PORT. Point it at a throwaway daemon you started yourself
// (sagefs --mcp-port <n> --ttl 15m) with --bridge-dll <built SageFs.dll> to prove a build from this
// tree, and never at the daemon someone is working against.
let scriptArgs = fsi.CommandLineArgs |> Array.skip 1
let argValue (name: string) =
  scriptArgs |> Array.pairwise |> Array.tryPick (fun (k, v) -> if k = name then Some v else None)
let port =
  match argValue "--port" with
  | Some p -> int p
  | None ->
    match Environment.GetEnvironmentVariable "SAGEFS_MCP_PORT" with
    | null | "" ->
      printfn "refusing to run: this proof kills the daemon it targets. Pass --port <n> (or set SAGEFS_MCP_PORT) for a throwaway daemon."
      exit 64
    | p -> int p
let bridgeDll = argValue "--bridge-dll"
printfn "0. proving against daemon port %d with %s" port (bridgeDll |> Option.defaultValue "the installed `sagefs mcp`")

/// Every line the bridge writes to stdout, read by ONE long-lived thread (started in `startBridge`).
/// A per-call `ReadLine` task that times out would stay blocked on the stream and consume the NEXT
/// call's answer, so a slow call would silently shift every answer after it by one.
let lines = new System.Collections.Concurrent.BlockingCollection<string>()

/// One JSON-RPC request over the bridge's stdin, with the answer that carries its id from stdout.
/// The bridge also writes server-initiated messages there (a list-changed notification after a
/// re-handshake, for one), so the next line is not necessarily this request's answer: reading a
/// notification as the answer would call a failed attempt a success and leave the real answer in
/// front of the next call, which then reads it as its own. Match on the id instead.
let callClient (proc: Process) (id: int) (method_: string) (paramsJson: string) : string =
  let request =
    sprintf "{\"jsonrpc\":\"2.0\",\"id\":%d,\"method\":\"%s\",\"params\":%s}\n" id method_ paramsJson
  proc.StandardInput.Write(request)
  proc.StandardInput.Flush()
  // Bounded: a hang must fail the run, not wedge it.
  let wanted = sprintf "\"id\":%d" id
  let deadline = Stopwatch.StartNew()
  let mutable answer = ""
  let mutable searching = true
  while searching do
    let remaining = 60000L - deadline.ElapsedMilliseconds
    if remaining <= 0L then searching <- false
    else
      let mutable line = ""
      match lines.TryTake(&line, int (min remaining 2000L)) with
      | true when line.Contains wanted ->
        answer <- line
        searching <- false
      | true -> () // a notification or another id's answer: keep looking, the deadline still bounds it
      | false -> () // nothing arrived yet; the loop re-checks the deadline
  answer

let startBridge () =
  let psi =
    match bridgeDll with
    | Some dll -> ProcessStartInfo("dotnet")
    | None -> ProcessStartInfo("sagefs")
  match bridgeDll with
  | Some dll -> psi.ArgumentList.Add dll
  | None -> ()
  psi.ArgumentList.Add "mcp"
  psi.ArgumentList.Add "--mcp-port"
  psi.ArgumentList.Add(string port)
  psi.WorkingDirectory <- repo
  psi.RedirectStandardInput <- true
  psi.RedirectStandardOutput <- true
  psi.RedirectStandardError <- true
  psi.UseShellExecute <- false
  let p = new Process()
  p.StartInfo <- psi
  if not (p.Start()) then failwith "could not start the bridge"
  // One reader for the bridge's whole life, feeding `lines`.
  let reader =
    Thread(
      (fun () ->
        let mutable go = true
        while go do
          let line = p.StandardOutput.ReadLine()
          if isNull line then
            go <- false
            lines.CompleteAdding()
          else lines.Add line),
      IsBackground = true)
  reader.Start()
  // The bridge logs to stderr, and a redirected-but-unread pipe fills and blocks it.
  p.ErrorDataReceived.Add(fun e -> if not (isNull e.Data) then eprintfn "[bridge] %s" e.Data)
  p.BeginErrorReadLine()
  p

let callIsOk (response: string) =
  not (String.IsNullOrWhiteSpace response) && response.Contains("\"result\"") && not (response.Contains("\"error\""))

printfn "1. starting the stdio bridge"
let bridge = startBridge()

printfn "2. initialize through the bridge (the bridge mints and keeps the session id)"
let init = callClient bridge 1 "initialize" """{"protocolVersion":"2024-11-05","capabilities":{},"clientInfo":{"name":"heal-probe","version":"1"}}"""
printfn "   initialize -> %s" (if callIsOk init then "ok" else sprintf "FAILED: %s" init)
if not (callIsOk init) then
  printfn "FAIL: the bridge could not initialize at all; nothing below is meaningful"
  exit 1

printfn "3. a real tool call BEFORE the restart"
let before = callClient bridge 2 "tools/call" """{"name":"get_daemon_status","arguments":{}}"""
printfn "   tools/call -> %s" (if callIsOk before then "ok" else sprintf "FAILED: %s" before)
if not (callIsOk before) then
  printfn "FAIL: no working baseline; a later success would prove nothing"
  exit 1

/// The pid listening on the daemon port, or None when nothing is. The shell prints text; the
/// parse to an option happens here, once, so the caller can never match a string as an option.
let findDaemonPid () : int option =
  let psi = new ProcessStartInfo("sh", sprintf "-c \"ss -ltnp 2>/dev/null | grep ':%d ' | grep -oP 'pid=\\K[0-9]+' | head -1\"" port)
  psi.RedirectStandardOutput <- true
  psi.UseShellExecute <- false
  let sh = new Process()
  sh.StartInfo <- psi
  sh.Start() |> ignore
  let found = sh.StandardOutput.ReadToEnd().Trim()
  sh.WaitForExit 10000 |> ignore
  match Int32.TryParse found with
  | true, pid when pid > 0 -> Some pid
  | _ -> None

/// Wait until nothing is listening on the daemon port, so the bridge sees a real outage
/// rather than a race with a dying listener. Returns (freed, milliseconds waited).
let waitPortFree (budgetMs: int) =
  let sw = Stopwatch.StartNew()
  let mutable free = false
  while sw.ElapsedMilliseconds < int64 budgetMs && not free do
    let psi = new ProcessStartInfo("sh", sprintf "-c \"ss -ltn 2>/dev/null | grep -c ':%d '\"" port)
    psi.RedirectStandardOutput <- true
    psi.UseShellExecute <- false
    let probe = new Process()
    probe.StartInfo <- psi
    probe.Start() |> ignore
    let n = probe.StandardOutput.ReadToEnd().Trim()
    probe.WaitForExit 5000 |> ignore
    free <- n = "0"
    if not free then Thread.Sleep 500
  free, int sw.ElapsedMilliseconds

// How many times the daemon is killed under the SAME bridge process. One restart proves the
// bridge can recover; repeated restarts prove the recovery does not decay — each cycle the
// daemon comes back as a new process, so the gate must identify the incarnation and mint
// again rather than leaning on state the first restart left behind.
let cycles = 3
printfn "4. repeated daemon restarts under one live bridge (%d cycles)" cycles

// The ORIGINAL defect answered a queued request with a session-id error (HTTP 400). One
// occurrence across any cycle fails the run, no matter how often the call later succeeds.
let sessionDefects = ResizeArray<string>()
let mutable healedEverywhere = true

for cycle in 1 .. cycles do
  printfn "   cycle %d/%d:" cycle cycles
  match findDaemonPid () with
  | None ->
    printfn "     could not find the daemon pid — no restart happened, so this cycle proves nothing"
    healedEverywhere <- false
  | Some p ->
    printfn "     daemon pid %d — terminating it" p
    try (Process.GetProcessById p).Kill() |> ignore with _ -> ()
    let freed, freeMs = waitPortFree 30000
    printfn "     port %s after %dms" (if freed then "free" else "still bound") freeMs
    // The first call goes out while the daemon is down: that is the queued-request case that
    // used to come back as HTTP 400. The retry loop is the "next one succeeds" claim.
    let sw = Stopwatch.StartNew()
    let mutable answer = ""
    let mutable attempts = 0
    while sw.ElapsedMilliseconds < 90000L && not (callIsOk answer) do
      attempts <- attempts + 1
      answer <- callClient bridge (100 + cycle * 10 + attempts) "tools/call" """{"name":"get_daemon_status","arguments":{}}"""
      // The daemon's no-session answer names the header exactly: "Mcp-Session-Id header is required".
      // A search for "session id" (space) never matches it, which would make this check vacuous.
      if answer.IndexOf("Mcp-Session-Id", StringComparison.OrdinalIgnoreCase) >= 0
         || answer.IndexOf("session-id", StringComparison.OrdinalIgnoreCase) >= 0 then
        sessionDefects.Add answer
      if not (callIsOk answer) then Thread.Sleep 2000
    if callIsOk answer then
      printfn "     healed after %d attempt(s), %dms" attempts (int sw.ElapsedMilliseconds)
    else
      printfn "     FAILED to heal within 90s; last response: %s" answer
      healedEverywhere <- false

if sessionDefects.Count > 0 then
  printfn "DEFECT: a call was answered with a session-id error across a restart:"
  for d in sessionDefects do printfn "   %s" d

try bridge.StandardInput.Close() with _ -> ()
try (if not bridge.HasExited then bridge.Kill()) with _ -> ()

if not healedEverywhere || sessionDefects.Count > 0 then
  printfn "FAIL: the bridge did not survive %d daemon restarts cleanly" cycles
  exit 1
printfn "PASS: one bridge process healed across %d daemon restarts, no session-id errors" cycles
exit 0