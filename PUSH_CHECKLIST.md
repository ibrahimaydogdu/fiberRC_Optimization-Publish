# Push checklist (repository owner / Gemini)

Do these in order before the first `git add` / `git push` of this folder. The packaging agent did **not** run any git command.

1. [ ] **Licence**: choose it (see `LICENSE_PENDING.md`), replace `LICENSE` with the official text, fill `CITATION.cff` (authors, title, DOI, repository URL, licence).
2. [ ] **README.md**: read once; add the manuscript reference when available; confirm author/affiliation wording.
3. [ ] **Fibre-data scan** (must print nothing outside `reviewer_only/` and `PUBLISH_SCAN_REPORT.md`):
   ```
   grep -rniE "dramix|bekaert|becart|venkateshwaran|\b[45]D\b|2[.,]7.*3[.,]3.*3[.,]8|3[.,]1.*3[.,]6.*4[.,]1|CMOD_test|supplier|manufacturer|65/60" --include=* . 
   ```
   (`1.4D`-type load-combination strings such as "1.4D" are expected hits for `\b4D\b` only if the pattern is loosened; the shipped sources have none for the strict pattern.) Also check `data/public` and `analysis`-style folders.
4. [ ] **Personal data scan**: e-mail addresses, `C:\Users\`, `OneDrive`, `Google Drive`/`My Drive`, IP addresses, licence keys, student/person names in comments. `PUBLISH_SCAN_REPORT.md` lists the patterns used and the result.
5. [ ] **`reviewer_only/` decision**: it is excluded by `.gitignore` (last block). For a *public* repository keep that line and delete the folder from the working copy before any `git add -f`. For a *private referee* repository remove the line and push; **delete the folder (and rewrite history if it was ever committed to a public repo) before general publication**. Lifted fibre-scenario costs depend on the confidential fR table.
6. [ ] **Binary check**: `git status` must show no `*.dll`, `*.exe`, `bin/`, `obj/`, `*.edb`, `*.mat` (DLLs embed nothing here, but the frozen paper DLLs embed the fibre table and must never be added).
7. [ ] **Unit prices**: `data/public/unit_prices_2026_csidb.csv` reproduces an official ministry price list; confirm the publisher's re-use terms (not verified by the packaging agent), or replace by a citation-only note.
8. [ ] **Conforti et al. (2013) data**: confirm that quoting the 12 beam inputs (Tables 1/3/6) is acceptable for the journal's copyright; cite the paper.
9. [ ] **Build once more** from a clean clone: `dotnet build fiberRC_Optimization.sln -c Release` (or each runner, see `BUILD.md`) and run `scripts/run_plain_example.sh`.
10. [ ] **Open items to decide** (see the packaging report): Example 3 inclusion (work in progress), `EtabsTools` inclusion, Turkish-language reports inside `data/public/conforti2013_S2/`, the legacy `4D`/`5D` labels inside the referee CSVs.
