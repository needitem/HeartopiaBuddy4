# HeartopiaBuddy4

Heartopia mod source project.

## Build

This repository does not include local game/runtime DLLs.

Place the required dependencies under:

- `local_deps/net6/`
- `local_deps/Il2CppAssemblies/`

Then run:

```powershell
dotnet build .\dumpme.csproj -c Release
```
