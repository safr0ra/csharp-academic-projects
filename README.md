# C# Academic Projects

Selected university coursework in C# from 2025–2026, covering programming fundamentals and object-oriented programming. This repository includes original coursework and classroom exercises; it is not a collection of production applications.

## Projects

| Project | Topics |
|---|---|
| [Veterinary clinic](oop/01-veterinary-clinic/) | Inheritance, virtual methods, overriding, polymorphic animal array and type-specific reporting. |
| [Student list](oop/02-student-list/) | Inheritance, collections, surname search and structural personal-code validation (not a full checksum validator). |
| [Inventory and expiration](oop/03-inventory-expiration/) | Abstract classes, products and batches, input validation and expiration dates. |
| [Rectangle](oop/04-rectangle/) | Abstract figure, constructors, properties, area calculation and overriding. |
| [Books and authors](oop/05-books-and-authors/) | Classroom composition exercise with arrays of authors and overloaded constructors. |
| [Arithmetic and geometric progressions](oop/06-progressions/) | Inheritance and arithmetic/geometric progression examples. |
| [Library catalog](oop/07-library-catalog/) | Collections, catalog search, sorting and text-file persistence. |
| [Person list](oop/08-person-list/) | Collections and a console menu for adding, listing and removing records. |
| [Arithmetic quiz](fundamentals/01-arithmetic-quiz/) | Random arithmetic questions, answer checking and grading. |
| [Bank deposit exercise](fundamentals/02-bank-deposit/) | Conditional logic and deposit interest calculations. |
| [Student grades](fundamentals/03-student-grades/) | Arrays, grade calculation and summary counts. |
| [Loop exercises](fundamentals/04-loop-exercises/) | Currency conversion tables, function values, summation and multiplication tables. |
| [Quadratic equation](fundamentals/05-quadratic-equation/) | Discriminant and quadratic equation roots. |
| [Simple calculator](fundamentals/06-calculator/) | Early console calculator exercise. |

## Run locally

The original projects target .NET 7 (`net7.0`). Use a compatible SDK and runtime in an interactive terminal. **.NET 7 reached end of support on 14 May 2024** and is no longer serviced by Microsoft; the original target is retained for academic fidelity and is not recommended for production. Open the individual solution in an IDE or run, for example:

```bash
dotnet run --project "oop/01-veterinary-clinic/Exam_N23_Safronova_Arina/Exam_N23_Safronova_Arina.csproj"
```

## Repository notes

- Each exercise has its own project and solution where supplied.
- Original source is retained except for anonymized sample records, example email domains, and a small set of confirmed functional fixes documented in [QUALITY_AUDIT.md](QUALITY_AUDIT.md). Some classroom exercises may still contain unfinished logic or intentional teaching quirks.
- Blank templates, duplicate root-level files, build artifacts and local IDE files are omitted.
- Student identifiers are synthetic demonstration values, not valid national identity codes.
- All 14 projects compile successfully with .NET SDK 7.0.410 (`net7.0` target unchanged). See [QUALITY_AUDIT.md](QUALITY_AUDIT.md) for per-project build warnings, smoke-test notes and known academic defects.
- Interactive menu flows were only partially exercised under redirected stdin; use a real terminal for full runtime checks.
- Some exercises and comments use Russian.
