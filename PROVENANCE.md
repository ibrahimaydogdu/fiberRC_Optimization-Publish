# Provenance of the published sources

Source folder paths of the private working tree are deliberately omitted. Names below are the folder names inside `src/`.

## Frozen binaries used for the paper campaigns (SHA-256)

| Binary | SHA-256 | Frozen / built | Used for |
|---|---|---|---|
| `FemCore.dll` | `8da9dfd2e9d6f74e992c0ccbf4dbc5b742500ba1876725623db4503a11c9c0c8` | 2026-11-09 (phase 3 set) | all examples |
| `RcCore.dll` | `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef` | 2026-11-09 | all examples, Conforti comparison |
| `FemRcModel.dll` (phase 3) | `c1a95951560715777d137be63ebf313102f69dd6e772265eb42ff850b228f5a9` | 2026-11-09 | Example 1 phases 3, 3b, 3c; Example 2 and 3 reference |
| `FemRcModel.dll` (phase 2) | `a2b418c286945c1d4e4139884ae05de0650aadf9be947261e4c1972c9984875b` | 2026-11-04 | Example 1 phase 2 (see note 1) |
| `Ex1Runner.exe` (phase 3) | `5be1f2f5dfe64fa43fe34aed4016160cde71f6594c68b4233288634b089319dd` | 2026-11-09 | Example 1 driver |
| `Ex2Model.dll` | `f7207d660edbf8f1542d2671bc0b9b33ee72d2ba83bc9f21cb122fcf23c666bb` | 2026-11-19 | Example 2 campaign 4 |
| `Ex2Runner.exe` | `0108d7d224820f6f118639df4585b2a4d696c187eedcd0ba74191276c89d2a78` | 2026-11-19 | Example 2 driver |
| `MathNet.Numerics.dll` | `85cbaa2c0a37b8d5517c33930027be26c53df056abc89bf6e7718693720ba254` | NuGet 5.0.0 | all |
| `System.ValueTuple.dll` | `ad95c2b972a0bdd45513e26813ecd397b9cc557e66e9fe26ce5633a695c41d1a` | NuGet | all |

The frozen DLLs embed the confidential fibre table and are therefore **not** distributed. The hashes are listed so that run CSVs (which print the build identity of `FemRcModel.dll`) can be traced.

## Source folder to frozen binary

| `src/` folder | Origin (working-tree name) | Corresponds to | Evidence |
|---|---|---|---|
| `FemCore`, `RcCore`, `FemRcModel`, `Ex1Runner` | `FemCore`, `RcCore`, `FemRcModel`, `Ex1Runner` | phase 3 set above | last source modification (2026-10-30 / 10-29 / 2026-11-09 08:34 / 11-09 08:34) precedes the binary timestamp 2026-11-09 08:36; behavioural check below |
| `Ex2Model`, `Ex2Runner` | `ex2_work/Ex2Model`, `ex2_work/Ex2Runner` | campaign-4 set | last source modification 2026-11-19 08:06 precedes binary 08:07; behavioural check below |
| `Ex3Model`, `Ex3Runner` | `Ex3ModelT3` (renamed `Ex3Model`), `Ex3RunnerT` (project reference repointed to the T3 model) | **not frozen** (development state of 2026-11-23: wind + torsion variant T3, 182 unit tests in the working tree) | no campaign run with it |
| `EtabsTools/EtabsEx2V3` | `EtabsEx2_V3` | Example 2 ETABS re-analysis (campaign-4 binaries) | file references to frozen DLLs replaced by project references |
| `EtabsTools/EtabsEx1V3`, `EtabsTools/FemRcModelFix` | `EtabsEx1_V3fix`, `Ex1ShearFix/FemRcModelFix` | Example 1 ETABS re-analysis used a *variant* of the Example 1 model (`FemRcModelFix`: shear-fix analysis copy) built against the earlier V3-frozen core DLLs | see note 2 |
| `S2Conforti_Tools/*` | `S2Conforti`, `S2Conforti_fr` | Conforti et al. (2013) comparison drivers (use `RcCore`) | file references to the frozen `RcCore.dll` replaced by a project reference |
| `*.Tests` | `FemCore.Tests`, `RcCore.Tests`, `FemRcModel.Tests`, `Ex2Model.Tests`, `Ex3ModelT3.Tests` | unit tests | modified for publication (synthetic fibre table, see below) |

## Changes made for publication (the only differences to the working tree)

1. `FibreTable.vb` (both copies): measured table, firm name and data-sheet comments removed; empty table, CSV loader, explicit exception for fibre doses > 0.
2. Fibre type labels `4D` / `5D` renamed to `TypeA` / `TypeB` in all sources and tests; the label strings in the *run CSVs* of the paper are unchanged (legacy labels, see `reviewer_only/README_REVIEWER_ONLY.md`).
3. Author-decision initials in comments replaced by `PL` (project lead).
4. `.vbproj` files: pre-built DLL file references replaced by project/NuGet references; project folders flattened under `src/`; `Ex3ModelT3`/`Ex3RunnerT` renamed.
5. Tests: `SyntheticFibre.Install()` added; four value checks that depend on the real fibre data or on the frozen-DLL hashes (Example 2 `T23`, `T27`; Example 3 `T22`) are printed as `INFO` instead of asserted; F10 expectations use the synthetic values.
6. One comment listing the measured dose ranges was removed from `Ex2Problem.vb`.
No algorithmic code, constants (other than the fibre table), price set, section/material catalogues or constraint definitions were changed.

## Behavioural check source to frozen binary (packaging time)

Clean build of the published sources (.NET SDK 10.0.401, Release) -> new hashes (e.g. `FemRcModel.dll` a307f347..., differs from the frozen `c1a95951...`, as expected for a recompilation).

* Example 1: `Ex1Runner --method ATO --fibre 0 --runs 1 --fes 100 --dop 1 --derive 1 --onedim 1` (seed 1001): best-so-far history entries at FE 1, 3, 9, 11 = 8387399.81, 4766937.63, 4686056.26, 1910343.78 = the first four entries of the history of the corresponding phase-2 run (`ATO_plain_fr1.00_run01`, 10 000 FE, plain arm A) digit for digit.
* Example 2: `Ex2Runner --method ATO --fibre 0 --runs 1 --fes 100 --seed0 1000 --groups 9 --shearformat delta --qcheck 1 --patterned 1 --beamaxial 1 --flexcheck 1 --deflcheck 1 --deflpattern 1` : history entries at FE 1, 6, 8, 33, 34 = 1408590.55, 1342428.70, 349511.28, 313720.83, 294717.78 = the campaign-4 run `EX2_ATO_plain_g9_fr1.00_fp90_run01` (entries up to FE 34; the next paper entry at FE 106 is beyond the 100-FE budget) digit for digit.

Not done: a full bit-for-bit regression of whole 10 000-FE campaigns; fibre scenarios (data unavailable).

## Notes
1. The phase-2 `FemRcModel.dll` (a2b418c2...) differs from phase 3 (c1a95951...); the source of the phase-2 build is not separately preserved in this package (the published `FemRcModel` is the phase-3 source; the phase-2 to phase-3 difference was examined in the private regression records, included for referees as `reviewer_only/Ex1/regression_phase2_phase3`).
2. The ETABS verification of Example 1 was run with the V3 analysis copy; its core DLLs were an earlier freeze than phase 3. The published `FemRcModelFix` project is therefore pointed at the current `FemCore`/`RcCore` sources and is provided for code inspection; it was build-checked, not re-run.
3. Build date of the packaged copy: 2026-12-01 (packaging); compiler: .NET SDK 10.0.401 (VB 17), `net472`/`netstandard2.0`.
