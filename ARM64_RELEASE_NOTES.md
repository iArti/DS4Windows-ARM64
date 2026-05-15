# DS4Windows Windows ARM64 release notes

This is an unofficial Windows on ARM64 build of DS4Windows based on
`schmaldeo/DS4Windows`.

## What changed

- Added `arm64` solution and project configurations.
- Added `win-arm64` runtime publishing support.
- Replaced platform-specific bundled `FakerInputWrapper` and `SharpOSC` managed
  DLL references with source that can compile for ARM64.
- Used `Nefarius.ViGEm.Client` from NuGet for ARM64 builds.
- Included an ARM64 native `vigemclient.dll` in the published output.
- Avoided offering unsupported FakerInput/HidHide installer paths on non-x86/x64
  architectures.

## Known notes

- Requires the .NET 8 Desktop Runtime for Windows ARM64.
- Requires an installed ViGEmBus driver with ARM64 support.
- The included `vigemclient.dll` is built from `nefarius/ViGEmClient`.
- This build was smoke tested on Windows ARM64 with basic input, ViGEmBus, and
  HidHide.

## Build command

```powershell
dotnet publish DS4Windows\DS4WinWPF.csproj -c Release -p:Platform=arm64 -o .\bin\arm64\Release\output
```
