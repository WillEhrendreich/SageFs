/// Tier-promotion correctness for real detours (issue #149 follow-up).
///
/// A detour lands on tier-0 code. Tiered compilation then recompiles the
/// method at tier 1, and the detour survives only if the compile-method hook
/// re-patches the new code (MonoMod ManagedDetour.OnMethodCompiled). The
/// contributor's arm64 report: a detour made before call counting is lost at
/// tier-up (10/10), a detour made during counting survives with the shipped
/// register-9 stub pattern and is lost with register 10 (3/3).
///
/// Measured on x86_64 Linux (2026-12-15): after a detour, 100k further calls
/// do not replace the patched code address. The x64 patch jump overwrites
/// the tier-0 prologue where call counting lives, so promotion never fires
/// through the patched entry; on arm64 counting lives in the separate
/// precode stub, counting continues past the patch, promotion fires, and
/// survival depends on the hook re-patching the tier-1 code. These tests
/// therefore pin the behavioral contract at every stage on this
/// architecture; the arm64 promotion-loss reproduction belongs to the
/// contributor's MonoMod fixes and an arm64 runner.
module SageFs.Tests.TierPromotionTests

open System
open System.Reflection
open System.Runtime.CompilerServices
open Expecto
open Expecto.Flip
open SageFs.Middleware.HotReloadCore

let private logger : SageFs.Utils.ILogger =
  { new SageFs.Utils.ILogger with
      member _.LogInfo _ = ()
      member _.LogDebug _ = ()
      member _.LogWarning _ = ()
      member _.LogError _ = () }

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private beforeOld (x: int) : string = "old-before:" + string x

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private beforeNew (x: int) : string = "new-before:" + string x

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private duringOld (x: int) : string = "old-during:" + string x

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private duringNew (x: int) : string = "new-during:" + string x

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private afterOld (x: int) : string = "old-after:" + string x

[<MethodImpl(MethodImplOptions.NoInlining)>]
let private afterNew (x: int) : string = "new-after:" + string x

type private TierMarker = { Dummy: int }

let private methodOf (name: string) : Method =
  let t = typeof<TierMarker>.DeclaringType
  { MethodInfo = t.GetMethod(name, BindingFlags.Static ||| BindingFlags.NonPublic ||| BindingFlags.Public)
    FullName = "TierPromotionTests." + name }

/// Call far past any call-count threshold, so tier-0 counting completes and
/// tier-1 promotion has happened by the time this returns.
let private callMany (f: int -> string) : unit =
  for i in 1..100000 do
    f i |> ignore



let private detour (oldName: string) (newName: string) : DetourApplied * CanaryEvidence =
  detourMethodObserved logger (methodOf oldName).MethodInfo (methodOf newName).MethodInfo

[<Tests>]
let tierPromotionTests =
  testList "tier promotion does not silently invalidate a detour" [

    testCase "WHY — a detour made before the method is ever called survives tier promotion" <| fun _ ->
      // Nothing has called beforeOld in this process yet: detour first.
      let applied, evidence = detour "beforeOld" "beforeNew"
      applied |> Expect.equal "detour applied" DetourApplied.Redirected
      evidence |> Expect.equal "canary confirmed the redirect" CanaryEvidence.Confirmed
      beforeOld 1 |> Expect.equal "new body runs" "new-before:1"
      callMany beforeOld
      beforeOld 2
      |> Expect.equal "still the new body after promotion-scale call volume" "new-before:2"

    testCase "WHY — a detour made during call counting survives tier promotion" <| fun _ ->
      for i in 1..5 do
        duringOld i |> ignore
      let applied, evidence = detour "duringOld" "duringNew"
      applied |> Expect.equal "detour applied" DetourApplied.Redirected
      evidence |> Expect.equal "canary confirmed the redirect" CanaryEvidence.Confirmed
      duringOld 1 |> Expect.equal "new body runs" "new-during:1"
      callMany duringOld
      duringOld 2
      |> Expect.equal "still the new body after promotion-scale call volume" "new-during:2"

    testCase "WHY — a detour made after promotion survives further calls" <| fun _ ->
      callMany afterOld
      let applied, evidence = detour "afterOld" "afterNew"
      applied |> Expect.equal "detour applied" DetourApplied.Redirected
      evidence |> Expect.equal "canary confirmed the redirect" CanaryEvidence.Confirmed
      afterOld 1 |> Expect.equal "new body runs" "new-after:1"
      callMany afterOld
      afterOld 2
      |> Expect.equal "still the new body after promotion-scale call volume" "new-after:2"
  ]
