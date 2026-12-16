# Cards625

Cards625 is a .NET 7 desktop flashcard and quiz app.

## Project boundaries

- `Cards625.Core` owns card and category models, storage interfaces and implementations, and EF Core SQLite persistence. Keep Avalonia dependencies in the desktop project.
- `Cards625.Avalonia` owns AXAML views, ReactiveUI view models, dialogs, and desktop services. For views resolved by `ViewLocator`, mirror the namespace and class name under `Views` and `ViewModels` (e.g. `QuizView` and `QuizViewModel`).
- Register services in `App.RegisterDependencies`. The `ViewModelBase` constructor injects nonpublic instance fields marked with `[Inject]` by exact registered type.
- For schema changes, add an EF Core migration in `Cards625.Core/Migrations` and review the model snapshot. Startup applies pending migrations to `cards625.db` beside the executable. Use a disposable database when checking migrations.

## Verification

Run from the repository root with a .NET SDK that supports `net7.0`.

- `dotnet build Cards625.sln` restores and builds both projects.
- `dotnet run --project Cards625.Avalonia` starts the desktop app and requires the .NET 7 runtime.
