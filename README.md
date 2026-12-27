# fiberRC_Optimization (publication package)

Source code for the integrated metaheuristic cost optimisation of reinforced-concrete moment frames with and without
steel-fibre-reinforced concrete (SFRC) beams, accompanying the manuscript listed under *Citation* (placeholder).

**Status of this package:** prepared for publication; the licence, the repository URL and the citation are placeholders to be
completed by the repository owner (see `LICENSE_PENDING.md`, `CITATION.cff`, `PUSH_CHECKLIST.md`).

## What is in the repository

| Path | Content |
|---|---|
| `src/FemCore` | Frame finite-element core (2D/3D, skyline solver, modal, P-delta, seismic helpers). |
| `src/RcCore` | RC section mechanics (ACI 318M-14 beam/column resistance), SFRC flexure/shear (fib Model Code 2010 rigid-plastic / linear), unit prices, penalty. |
| `src/FemRcModel` | Example 1 stack: 3D 4-storey frame problem, design checks, pre-design, optimisers **YAKO (artificial bee colony), BTO (biogeography-based optimisation), ATO (tree-seed algorithm)**, `FibreTable` (template, see below). |
| `src/Ex1Runner` | Command-line driver for Example 1 campaigns. |
| `src/Ex2Model`, `src/Ex2Runner` | Example 2: 2D multi-bay frame under gravity loads (ACI 318M-14), driver. |
| `src/Ex3Model`, `src/Ex3Runner` | Example 3: 3D frame under gravity + wind. **Work in progress: no campaign has been run with this model; included for completeness.** |
| `src/*.Tests`, `src/TestSupport` | Console unit tests (use a *synthetic* fibre table, see below). |
| `src/EtabsTools` | ETABS 22 OAPI re-analysis programs (Example 1 and Example 2) used for the independent verification. Need a licensed ETABS 22. |
| `src/S2Conforti_Tools` | Driver comparing the SFRC flexure routine with the published tests of Conforti et al. (2013). |
| `data/public` | Public data only: unit price list (Turkish Ministry of Environment, Urbanisation and Climate Change, 2026), published Conforti et al. (2013) inputs and the comparison results. |
| `scripts/` | `run_plain_example.*` (short fibre-free runs) and `paper_campaigns/` (command lines of the paper campaigns; reference only). |
| `reviewer_only/` | Run CSVs and analysis scripts for referees. **Excluded by default through `.gitignore`**, see `reviewer_only/README_REVIEWER_ONLY.md`. |

## Fibre data are NOT included

The fR1/fR3 (EN 14651) values used in the study originate from confidential manufacturer test data and **cannot be redistributed**.
`src/FemRcModel/FibreTable.vb` therefore keeps the public interface but ships an **empty table**:

* **Plain (fibre-free) scenarios run normally** (`--fibre 0`).
* **Fibre scenarios (`--fibre 1`) stop with an `InvalidOperationException`** until you supply your own EN 14651 data:
  set the environment variable `FIBRE_TABLE_CSV` to a CSV with the columns `type,fck,dose_kg_m3,fR1_MPa,fR3_MPa`
  (see the header comment of `FibreTable.vb`), or call `FibreTable.LoadFromCsv(path)`. Fibre type names are free labels
  (the code uses `TypeA` / `TypeB`; the dose catalogue is defined in `Ex1Problem.vb` / `Ex2Problem.vb`).
* The unit tests use a clearly marked synthetic linear table (`src/TestSupport/SyntheticFibre.vb`); a few paper-specific
  numerical checks that depend on the real data are reported as `INFO` and are not asserted.

## Build

See `BUILD.md`. Short version: Visual Studio 2022+ or the .NET SDK (`dotnet build`), VB.NET, target **.NET Framework 4.7.2** (`RcCore` is
`netstandard2.0`, `RcCore.Tests` is `net8.0`). NuGet: `MathNet.Numerics 5.0.0`, `System.ValueTuple 4.5.0`.
ETABS tools additionally need **ETABS v22 (OAPI, `ETABSv1.dll`)**; the default path `C:\Program Files\Computers and Structures\ETABS 22\ETABSv1.dll` is set in the `.vbproj` files.

```
dotnet build src/Ex1Runner/Ex1Runner.vbproj -c Release -o out/ex1
```

## Run a fibre-free example (Example 1, 100 function evaluations)

```
cd out/ex1
Ex1Runner.exe --method ATO --fibre 0 --runs 1 --fes 100 --fr 1.0 --out ../ex1_out --dop 1 --derive 1 --onedim 1
```

Output: one CSV per run (`ATO_plain_fr1.00_run01.csv`) with the program build identity (SHA-256 of `FemRcModel.dll`), seed, FE budget, best
design vector `x`, cost breakdown, constraint violation counts and the best-so-far history. Example 2: `scripts/run_plain_example.sh`.

Key options: `--method YAKO|BTO|ATO|ALL`, `--fibre 0|1`, `--runs N`, `--fes N` (function-evaluation budget, the same for every method),
`--seed0 S` (run *n* uses seed `S + n`; default 1000), `--dop K` (parallel runs), `--fibreprice TL/kg` (default 90),
`--fr` (fR scale factor), `--derive 1` (column reinforcement ratio derived by the evaluator), `--predesign 1 --usebox 1` (pre-design start and pool box),
`--onedim 1` (one-dimension move variant of BTO/ATO). Paper settings: 10 000 FE, 30 runs, seeds 1001-1030
(exact command lines in `scripts/paper_campaigns/`).

## Reproducibility limits (please read)

1. **Fibre results cannot be reproduced** without the confidential fR table; plain-scenario results can.
2. The paper results were produced with the frozen binaries listed in `PROVENANCE.md`. A rebuild from source is **not byte-identical** (different SHA-256),
   but the optimisation trajectory is: a 100-FE ATO run of Example 1 (seed 1001, `--derive 1 --onedim 1`) and a 100-FE ATO run of Example 2 (seed 1001, campaign-4 settings)
   reproduce the best-so-far histories of the corresponding paper runs digit for digit (checked during packaging; see `PUBLISH_SCAN_REPORT.md`). This is a
   spot check, not a full regression.
3. Results are deterministic for a given seed and FE budget on the same compiler/runtime family; parallel runs (`--dop`) use per-run private random generators.
4. ETABS-based verification needs a licensed ETABS 22; its models and outputs are not part of this package.
5. Example 3 is not part of the reported campaigns.
6. Source comments use "PL" for the project lead's decisions and "PCR-n" for numbered program change requests; the change-request log itself is not part of this package.

## Authors and citation

Manuscript authors and citation: placeholders (see `CITATION.cff`).
Unit prices: Republic of Turkey, Ministry of Environment, Urbanisation and Climate Change (2026 unit price list); exchange rate: Central Bank of the Republic of Turkey, 31.12.2025.
Conforti et al. (2013) test data are the published values of that paper.

## Licence

Not yet chosen (placeholder). See `LICENSE_PENDING.md`.
