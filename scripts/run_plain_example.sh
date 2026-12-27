#!/bin/bash
# Fibre-free smoke runs (100 function evaluations, one run each). Run from the repository root after:
#   dotnet build src/Ex1Runner/Ex1Runner.vbproj -c Release -o out/ex1
#   dotnet build src/Ex2Runner/Ex2Runner.vbproj -c Release -o out/ex2
set -e
mkdir -p out/ex1_run out/ex2_run
# Example 1 (3D, 4 storeys), ATO, derived column reinforcement ratio, one-dimension move variant (as in the paper Phase 2/3 arm A)
( cd out/ex1 && ./Ex1Runner.exe --method ATO --fibre 0 --runs 1 --fes 100 --fr 1.0 --out ../ex1_run --dop 1 --derive 1 --onedim 1 )
# Example 2 (2D, 9 groups), ATO, campaign-4 settings
( cd out/ex2 && ./Ex2Runner.exe --method ATO --fibre 0 --runs 1 --fes 100 --fr 1.0 --seed0 1000 --groups 9 --shearformat delta \
    --qcheck 1 --patterned 1 --beamaxial 1 --flexcheck 1 --deflcheck 1 --deflpattern 1 --dop 1 --out ../ex2_run )
echo "done: out/ex1_run, out/ex2_run"
