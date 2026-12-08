# Quality audit report

Audit date: 2026-12-08 (Europe/Tallinn). Follow-up maintenance verified the same day.

SDK used: **.NET SDK 7.0.410** with runtime **Microsoft.NETCore.App 7.0.20**. Target framework left as `net7.0` in every project.

**.NET 7 reached end of support on 14 May 2024** and is no longer serviced by Microsoft. These projects keep `net7.0` only for academic fidelity.

## Inventory

| Check | Result |
|---|---|
| Academic projects | **14/14 present** (8 under `oop/`, 6 under `fundamentals/`) |
| Expected academic files | **69/69** including root `.gitignore`, plus this audit report |
| Directory structure | `oop/01`–`08` and `fundamentals/01`–`06` each contain `README.md`, one `.sln`, and one project folder with `.csproj` + sources |
| `.sln` → `.csproj` refs | **14/14 OK** |
| Root README links | **14/14 OK** |
| Project README `dotnet run` paths | **14/14 OK** |
| Package / project references | None (no missing NuGet dependencies) |
| Sensitive data | Synthetic demo personal codes and `@example.com` emails preserved; no credentials |

## Minimal corrective maintenance (2026-12-08)

Only the confirmed functional defects listed below were changed. Academic style, comments, synthetic demo data and `net7.0` were preserved.

| Defect | Change | Verification |
|---|---|---|
| Books & Authors — null slots in 3-arg `Book` ctor | Create each `Author` before copying properties | **Verified**: temporary 3-arg path printed authors; no NRE |
| Books & Authors — `Quantity` setter wrote `price` | `set { quantity = value; }` | **Verified**: set `Quantity = 42`, printed `quantity = 42`, price stayed `19.99` |
| Arithmetic quiz — equal subtraction operands skipped | Treat `a <= b` like the swapped subtraction branch | **Verified**: forced `7 - 7` asked and graded; 10 questions asked |
| Quadratic equation — `a == 0` only rechecked once | `while (a == 0)` re-prompt loop | **Verified**: `0`, `0`, then `1,-3,2` → roots `2, 1` |
| Student grades — non-positive `N` | Re-prompt while `N <= 0` | **Verified**: `0`, `-1`, then `3` proceeded |
| Inventory — EOF infinite validation loops | Exit on `ReadLine() == null` | **Verified**: immediate EOF and mid-prompt EOF exit with `Ввод завершён.`; happy path still works |

## Build summary (after fixes)

Clean rebuild of all 14 projects: **0 errors**. Remaining warnings are original nullable / member-hiding diagnostics (not “fixed away”).

| Project | Build | Reported warnings | Notes |
|---|---|---|---|
| oop/01-veterinary-clinic | Pass | 4 (CS8618) | Demo path previously verified; unchanged this pass |
| oop/02-student-list | Pass | 0 | Unchanged; synthetic IDs preserved |
| oop/03-inventory-expiration | Pass | 7 (CS8600) | EOF exit **verified**; batch entry path still **untested** |
| oop/04-rectangle | Pass | 2 (CS0108) | Unchanged |
| oop/05-books-and-authors | Pass | 0 | 3-arg ctor + `Quantity` **verified**; Main still uses 4-arg demo (shared author refs / gender coerce remain teaching quirks) |
| oop/06-progressions | Pass | 0 | Unused stub `Progression.cs` retained |
| oop/07-library-catalog | Pass | 21 (nullable) | Menu/start previously smoke-tested; full menu/save **partially untested** |
| oop/08-person-list | Pass | 9 (nullable) | Show-all previously verified; add/remove **partially untested**; unused `PersonList.cs` stub retained |
| fundamentals/01-arithmetic-quiz | Pass | 4 (nullable Parse) | Equal-operand subtraction **verified** |
| fundamentals/02-bank-deposit | Pass | 0 | Unchanged; sample calc previously verified |
| fundamentals/03-student-grades | Pass | 0 | Positive-`N` validation **verified** |
| fundamentals/04-loop-exercises | Pass | 0 | Unchanged |
| fundamentals/05-quadratic-equation | Pass | 0 | Repeated `a != 0` validation **verified** |
| fundamentals/06-calculator | Pass | 1 (CS8600) | Unchanged |

### Legend

- **Verified**: exercised under this maintenance pass (or carried forward from the earlier audit where noted).
- **Untested / partially**: interactive branches not fully driven here.
- Redirected-stdin smokes may still hit `Console.ReadKey` `InvalidOperationException` outside a real console; that is not treated as an application defect.

## Remaining known quirks (not changed)

1. **Books and authors** — Main demo still uses the four-argument constructor with shared author references; invalid gender `'s'` is coerced to `'f'`.
2. **Progressions / person list** — empty stub class files retained.
3. **Library catalog** — nullable search/load paths; CWD-relative `library.txt`.
4. **Inventory** — unused `MyConsole.cs` retained.
5. **Bank deposit / calculator / grades / quiz input** — invalid non-numeric console input can still throw from `Convert`/`Parse` helpers (interactive / untested hardening).

## What was intentionally not changed

- No modernization of language features or broad rewrites.
- No TargetFramework upgrades (`net7.0` kept despite .NET 7 EOL).
- No removal of synthetic personal data or classroom comments.
