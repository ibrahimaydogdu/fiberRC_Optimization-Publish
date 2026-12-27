# Licence decision pending (repository owner)

The licence is to be chosen by the repository owner before the first public push. This file does not grant any licence.

Suggestion (not applied): **MIT** is a permissive, short licence commonly used for research code; it requires keeping the copyright notice.
Alternatives: Apache-2.0 (explicit patent grant), GPL-3.0 (copyleft). Whatever is chosen, replace `LICENSE` with the full official text
and fill in the copyright holder(s) and year; do not paste a modified text.

Points to decide together with the licence:
* The fibre table is intentionally not published (confidential manufacturer data); the licence of the code does not cover that data.
* `data/public/unit_prices_2026_csidb.csv` reproduces unit prices from an official price list; check the publisher's re-use terms (not verified here).
* `data/public/conforti2013_S2/` contains inputs transcribed from a published paper; cite Conforti et al. (2013).
* Third-party NuGet packages keep their own licences (MathNet.Numerics: MIT; System.ValueTuple: MIT).
