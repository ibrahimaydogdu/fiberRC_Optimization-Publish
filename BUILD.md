# Build instructions

## Requirements
* Windows (the programs are .NET Framework 4.7.2 console applications; ETABS tools are x64 and need ETABS).
* .NET SDK 8 or newer **or** Visual Studio 2022/2026 with the VB.NET workload. (Packaging check: .NET SDK 10.0.401 on Windows Server 2025; `dotnet build` resolves the .NET Framework 4.7.2 reference assemblies from NuGet.)
* NuGet access on first build (restores `MathNet.Numerics 5.0.0`, `System.ValueTuple 4.5.0`).
* For `src/EtabsTools/*`: ETABS v22 installed at `C:\Program Files\Computers and Structures\ETABS 22\` (`ETABSv1.dll`). Adjust the `HintPath` in the `.vbproj` if installed elsewhere. These projects are build-checked here but were not re-run during packaging.

## Solution
`fiberRC_Optimization.sln` contains all projects. Individual projects:

```
dotnet build src/Ex1Runner/Ex1Runner.vbproj  -c Release -o out/ex1
dotnet build src/Ex2Runner/Ex2Runner.vbproj  -c Release -o out/ex2
dotnet build src/Ex3Runner/Ex3Runner.vbproj  -c Release -o out/ex3
```

Project references are relative (`FemCore`, `RcCore`, `FemRcModel`, `Ex2Model`, `Ex3Model`); no pre-built DLL is needed.
Note: `-o` with several projects in one command writes into the same folder; build one runner per output folder, as above.

## Unit tests (console programs; exit code = number of failed checks for Ex3)
```
dotnet build src/FemCore.Tests/FemCore.Tests.vbproj    -c Release -o out/t_femcore    && out/t_femcore/FemCore.Tests.exe
dotnet build src/RcCore.Tests/RcCore.Tests.vbproj      -c Release -o out/t_rccore     && dotnet out/t_rccore/RcCore.Tests.dll
dotnet build src/FemRcModel.Tests/FemRcModel.Tests.vbproj -c Release -o out/t_femrc   && out/t_femrc/FemRcModel.Tests.exe
dotnet build src/Ex2Model.Tests/Ex2Model.Tests.vbproj  -c Release -o out/t_ex2        && out/t_ex2/Ex2Model.Tests.exe
dotnet build src/Ex3Model.Tests/Ex3Model.Tests.vbproj  -c Release -o out/t_ex3        && out/t_ex3/Ex3Model.Tests.exe
```
`RcCore.Tests` targets `net8.0` (use `DOTNET_ROLL_FORWARD=Major` if only a newer runtime is installed).

Result observed at packaging time (published sources, synthetic fibre table): FemCore 16/16, RcCore 59/59, FemRcModel 105/105, Ex2Model 127/127, Ex3Model 178/178 passed (0 failed).
Fibre-dependent paper values are printed as `INFO` lines and not asserted; `T22` (Ex3) prints the SHA-256 of the rebuilt DLLs next to the frozen paper binaries (they differ, see `PROVENANCE.md`).

## Plain-scenario smoke runs
See `scripts/run_plain_example.sh` (Example 1 and Example 2, 100 FE, fibre-free). Fibre runs need your own fibre table (README.md).
