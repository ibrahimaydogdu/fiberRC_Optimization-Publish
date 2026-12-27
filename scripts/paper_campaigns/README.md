# Paper campaign scripts (reference only)

These are the bash scripts that drove the paper campaigns. They are published to document the **exact command-line options** (FE budget, seeds,
flags). They are **not runnable as is**: they expect the frozen binary folders (`phase2_bin`, `phase3_bin`, `ex2_campaign4_bin`, ...) with SHA-256 check files,
write into a private results tree (`../../04_Results/...`) and some of them call analysis scripts from the original working tree (`../tools/`; the
analysis scripts are in `reviewer_only/analysis/`). Adapt the paths to your build output. Fibre cells (`--fibre 1`) need your own fibre table.
The helper `run_etabs_ex1_v3_vrep.sh` belongs to the ETABS verification of Example 1 and needs ETABS 22 and the (unpublished) ETABS models.
