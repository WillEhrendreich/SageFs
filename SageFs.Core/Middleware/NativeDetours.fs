/// The code level of the detour library: MonoMod's internal `PlatformTriple`, reached by reflection the way
/// `detourMethod` reaches `PatchTools`. A shared generic body cannot go through `PatchTools.DetourMethod`,
/// which wraps the replacement in a glue method that drops the hidden argument the stub needs.
module SageFs.Middleware.NativeDetours

open System
open System.Reflection
open HarmonyLib

let private triple =
  lazy (typeof<Harmony>.Assembly.GetTypes() |> Array.find (fun t -> t.Name = "PlatformTriple"))

let private current =
  lazy (triple.Value.GetProperty("Current", BindingFlags.Public ||| BindingFlags.Static).GetValue null)

let private kept = Collections.Generic.List<obj>()

/// Where the compiled body of `m` starts (the code, not a stub that jumps to it).
let bodyOf (m: MethodBase) : nativeint =
  triple.Value.GetMethod("GetNativeMethodBody").Invoke(current.Value, [| box m |]) :?> nativeint

/// Jump from the start of the code at `source` to the code at `target`.
let create (source: nativeint) (target: nativeint) : unit =
  let detour = triple.Value.GetMethod("CreateNativeDetour").Invoke(current.Value, [| box source; box target; box -1; box 0n |])
  // A detour is undone when it is disposed, and nothing here ever undoes one.
  lock kept (fun () -> kept.Add detour)
