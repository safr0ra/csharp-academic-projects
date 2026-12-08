# Quality audit report

Audit date: 2026-12-08 (Europe/Tallinn). SDK used: **.NET SDK 7.0.410** with runtime **Microsoft.NETCore.App 7.0.20**. Target framework left as `net7.0` in every project.

## Inventory

| Check | Result |
|---|---|
| Academic projects | **14/14 present** (8 under `oop/`, 6 under `fundamentals/`) |
| Expected academic files | **69/69** after adding root `.gitignore` (was 68; missing ignore file). This audit also adds `QUALITY_AUDIT.md`. |
| Directory structure | `oop/01`–`08` and `fundamentals/01`–`06` each contain `README.md`, one `.sln`, and one project folder with `.csproj` + sources |
| `.sln` → `.csproj` refs | **14/14 OK** (Windows-style paths resolve on Linux) |
| Root README links | **14/14 OK** |
| Project README `dotnet run` paths | **14/14 OK** |
| Package / project references | None (no missing NuGet dependencies) |
| `.gitignore` | Added (was missing) |
| Sensitive data scan | No credentials, connection strings, or private keys. Demo personal codes `5000101xxxx` fail Estonian checksum and are documented as synthetic. Sample emails use `@example.com`. Academic surname `Safronova` remains only in original exam folder/namespace names. |

## Build summary

All 14 projects: **0 errors**. Warnings are nullable-reference / member-hiding diagnostics from original student code; source was not rewritten.

| Project | Build | Unique warnings | Smoke / runtime notes |
|---|---|---|---|
| oop/01-veterinary-clinic | Pass | 4 (CS8618) | **Verified** demo path (dog/cat/horse report). Ends on `Console.ReadKey`. |
| oop/02-student-list | Pass | 0 | **Verified** demo list + surname search. Synthetic IDs accepted by structural validator. |
| oop/03-inventory-expiration | Pass | 7 (CS8600) | **Verified** one-product expired sample with piped input. Full batch path **untested**. Validation loops retry forever on EOF. Unused `MyConsole.cs` (incl. Cyrillic helper) is never called from `Main`. |
| oop/04-rectangle | Pass | 2 (CS0108) | **Verified** default/parameter/constraint demos. |
| oop/05-books-and-authors | Pass | 0 | **Verified** demo runs. Known academic defects retained (see below). |
| oop/06-progressions | Pass | 0 | **Verified** arithmetic/geometric printouts. Stub `Progression.cs` (`program_7` namespace) is unused leftover; real types live in `Program.cs`. |
| oop/07-library-catalog | Pass | 21 (nullable) | Menu **starts** (incl. `StartCyrillic` / code-page registration) and `LoadFile` tolerates missing `library.txt`. Full menu/search/save path **not fully verified** (pause uses `ReadKey`). No extra NuGet package required on SDK 7.0.410. |
| oop/08-person-list | Pass | 9 (nullable) | Menu show-all **verified**. Add/remove flows **partially untested**. Hardcoded demo block is commented out. Empty stub `PersonList.cs` (`Class_PersonList` namespace) is unused; live types are in `Program.cs`. |
| fundamentals/01-arithmetic-quiz | Pass | 4 (nullable Parse) | **Verified** graded quiz with piped answers. If subtraction draws `a == b`, that iteration asks no question (academic quirk). |
| fundamentals/02-bank-deposit | Pass | 0 | **Verified** sample `5000 / 5% / 90 days` → income `67.81`. Second prompt after `< 1000` **untested**. |
| fundamentals/03-student-grades | Pass | 0 | **Verified** for `N=5` (random scores). Negative `N` would throw (unvalidated input). |
| fundamentals/04-loop-exercises | Pass | 0 | **Verified** tables + multiplication input `5`. |
| fundamentals/05-quadratic-equation | Pass | 0 | **Verified** `1, -3, 2` → roots `2, 1`. Display formats `b` without parentheses. If `a` is entered as `0` twice, computation continues and prints **NaN / ±∞** (doubles do not throw on `/ 0.0`). |
| fundamentals/06-calculator | Pass | 1 (CS8600) | **Verified** `10 Add 5` → `15`. |

### Legend

- **Verified**: exercised under this audit (build and/or redirected-stdin smoke).
- **Untested / partially**: interactive branches not fully driven; do not treat as proven failure or success.
- Redirected-stdin smokes often end with `InvalidOperationException` on `Console.ReadKey` — expected outside a real console, not counted as an application defect.

## Known academic defects (preserved, not fixed)

1. **Books and authors** — three-argument `Book` constructor allocates `Author[]` then writes properties on null slots (would NRE if used). Four-argument constructor (used by `Main`) stores shared references. `Quantity` setter assigns `price` instead of `quantity`. Invalid author gender `'s'` is coerced to `'f'` with a console message.
2. **Arithmetic quiz** — subtraction when `a == b` skips the question for that loop index.
3. **Quadratic equation** — `a == 0` is only re-prompted once; a second `0` still runs the root formulas and yields NaN/∞ (**verified**).
4. **Progressions / person list** — empty stub class files retained (`Progression.cs`, `PersonList.cs`); geometric progression with large ratio can wrap `long` (demo intentionally prints large values).
5. **Library catalog** — `FindTitle` / file load can return or dereference nulls; nullable warnings reflect that. Persistence writes `library.txt` in the process working directory.
6. **Inventory** — unused `MyConsole.cs` helper retained; active program does not call it.

### Follow-up from static review

A second-pass static review ([Static runtime risk review](bc-ea29cc65-c533-522e-916c-6bf3930b50eb)) flagged a possible missing `System.Text.Encoding.CodePages` package for library/inventory Cyrillic helpers. **Not confirmed:** both projects compile cleanly on SDK 7.0.410, and library startup (which calls `StartCyrillic`) was smoke-tested successfully. Inventory’s helper is unused. Source was left unchanged.

## What was intentionally not changed

- No modernization of language features, style, or comments.
- No TargetFramework upgrades.
- No “bugfix” rewrites of classroom exercises.
