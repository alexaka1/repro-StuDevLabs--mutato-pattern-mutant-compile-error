# Mutato: one mutant the real compiler rejects leaves the whole project unmutated

`Generator` is a source generator that emits `Message`, `Payload` and `Store` into the namespace it reads
from `build_property.RootNamespace`. If that option is missing, it emits nothing. `Lib` exposes `RootNamespace` to
it with `CompilerVisibleProperty` and uses the generated types in `Classifier.cs`:

- `case { Data.Items: null or [] }:` in a switch statement
- `Label(await Store.GetStatusAsync(id) is Status.Done)`

`Lib.Tests` is the `xunit3` template (xUnit v3 4.0.4 on Microsoft.Testing.Platform).

Requires .NET SDK 10.0.404 (`global.json`).

```sh
dotnet test                      # 5 tests pass

# Fails: "instrumentation bailed to pass-through — mutated compile failed: …(13,18): error CS8120 …",
# "the target built UNMUTATED", exit 1
MUTATO_LOG="$PWD/mutato-wrapper.log" dnx -y dotnet-mutato@0.9.3 -- --project Lib/Lib.csproj --test-project Lib.Tests/Lib.Tests.csproj --plain --no-history
```

The rejected mutants are in `Lib/obj/mutato/Debug/net10.0/mutants/Classifier.cs`. `mutato-wrapper.log` contains both compiler errors
(CS8120 and CS8518) and `backstop: ignoring 2 pre-existing error(s) in mutated file(s)`.

Control: in `Generator/ModelGenerator.cs`, change `? value : null` to `? value : "Lib"`, delete `*/bin` and `*/obj`, and
run Mutato again. It then refuses both pattern mutants, keeps 8 mutants, and exits 0.
