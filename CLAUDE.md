# Project rules for Claude

## What this is

MoveFilesToTopFolder is a small console application that walks a directory tree and moves every
`*.mp3` file it finds into one flat target folder. It is a code example, it is **not** published as
a NuGet package and it has no installer: no `GeneratePackageOnBuild`, no push script, no setup
project and no `.github` folder.

One solution `src/MoveFilesToTopFolder.sln` with exactly two projects:

- `src/MoveFilesToTopFolder/MoveFilesToTopFolder.csproj`, `OutputType` `Exe`, the whole
  application.
- `src/MoveFilesToTopFolder.Tests/MoveFilesToTopFolder.Tests.csproj`, MSTest, added in version
  1.0.8.0.

Layout inside `src/MoveFilesToTopFolder`:

- `Program.cs`: nothing but the wiring. `Main` parses the arguments, hands `Console.Out` to a
  `FileMover`, prints the counters and waits for enter.
- `FileMover.cs`: the whole logic. `MoveFiles` normalizes the paths and creates the target
  directory, `MoveDirectory` walks one directory and recurses, `MoveFilesOfDirectory` moves the
  matching files of one directory, `GetFreeTargetFileName` solves name collisions and
  `IsSameDirectory` keeps the walk out of the target folder. Keep new logic in that shape, one
  small private method per step.
- `Datatypes/MoveArguments.cs`: the positional command line arguments plus their defaults and the
  parsing. `Datatypes/MoveResult.cs`: the three counters of a run.
- `GlobalUsings.cs`: all usings of the project, inside the `#pragma warning disable IDE0065` block.
  Everything else comes from `ImplicitUsings`.

Layout inside `src/MoveFilesToTopFolder.Tests`:

- `FileMoverTests.cs`: the flat move out of the subdirectories, the created target directory, the
  two file names that made version 1.0.7 throw or lose a name part, the counter suffix, the files
  that do not match the pattern, source equal to target, a target below the source, a missing
  source directory and the log output.
- `MoveArgumentsTests.cs`: the defaults, the given arguments, the arguments that were left out and
  the fallback for an empty argument. The defaults are compared against the literal values on
  purpose, so that a change to the constants shows up as a failing test.
- `GlobalUsings.cs`: all usings of the test project.

Repository root: `README.md` (the only user documentation, note the upper case spelling, the
sibling repositories use `Readme.md`), `Changelog.md`, `License.txt` (MIT), `.gitattributes`,
`.gitignore`, plus `src/.editorconfig` and `src/MoveFilesToTopFolder.sln.DotSettings`. There is no
`Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/MoveFilesToTopFolder.sln
```

```powershell
dotnet test src/MoveFilesToTopFolder.sln
```

- Single target framework `net11.0` in both projects, no multi-targeting, no `RuntimeIdentifiers`.
  The code itself uses nothing Windows specific, but the default paths (`E:\Others`, `E:\Musik`)
  are Windows paths and `FileMover` compares directories case insensitively.
- All build properties live directly in the two `.csproj` files and are duplicated there. There is
  **no** `Directory.Build.props` in this repository.
- `TreatWarningsAsErrors` is enabled, so every warning breaks the build, NuGet warnings (`NU****`)
  from restore included. A clean build reports zero warnings, keep it that way.
- `NU1803` (HTTP source usage during restore) is the one warning suppressed via `NoWarn`. Fix
  warnings instead of extending that list. `NuGetAudit` and `NuGetAuditMode=all` are on, so a
  vulnerable transitive package fails the build too.
- Versions come from GitVersion.MsBuild out of the git tags, for example `1.0.8-1` for the first
  commit after tag `1.0.7`. Never edit a version property or an assembly version by hand.
- Restore needs nuget.org. Private feeds configured globally on the machine break the restore in
  two ways: a feed that answers 404 for public packages fails with `NU1301`, and a feed that is not
  reachable at all fails the audit with `NU1900` ("Fehler beim Abrufen von
  Paketsicherheitsrisikodaten"), which `TreatWarningsAsErrors` turns into an error. In both cases
  build with an explicit source:
  `dotnet build src/MoveFilesToTopFolder.sln --source https://api.nuget.org/v3/index.json`.
- Tests are MSTest, in the single test project `src/MoveFilesToTopFolder.Tests`, which follows the
  same package set as the sibling repositories: `Microsoft.NET.Test.Sdk`, `MSTest.TestAdapter`,
  `MSTest.TestFramework`, `coverlet.collector` and `GitVersion.MsBuild`. `dotnet test` runs 15
  tests, they need no network and no fixture outside the repository. Each test creates its own
  directory below `Path.GetTempPath()` and deletes it afterwards, so a test run leaves the working
  tree untouched. Never claim a test run happened without running it.
- `dotnet test` does not accept `--source`, it hands the switch to MSBuild, which stops with
  `MSB1001: Unbekannter Schalter`. When the source has to be given, build first and then run
  `dotnet test src/MoveFilesToTopFolder.sln -c Release --no-build`.
- Beyond the tests, a behaviour change is verified by running the executable against a throwaway
  directory tree, for example below `Path.GetTempPath()`, and by looking at where the files ended
  up. The program ends with `Console.Read()`, so an unattended run blocks until it gets input,
  redirect stdin when starting it from a script.

## Code conventions

Follow the surrounding code, it is consistent throughout every file:

- File header comment block with `<copyright file="..." company="Hämmer Electronics">` and a
  `<summary>`, then the file-scoped namespace.
- XML doc comments on every type and every member, private members included, no exceptions.
- `Nullable`, `ImplicitUsings` and `LangVersion latest` are enabled.
- New `using` directives go into `GlobalUsings.cs`, inside the existing
  `#pragma warning disable IDE0065` block, never at the top of a file. The editorconfig requires
  usings inside the namespace (`csharp_using_directive_placement=inside_namespace:warning`), which
  global usings cannot satisfy, that is what the pragma is for. Do not add other pragmas. The
  comment text in that block is German because Visual Studio generated it, leave it alone.
- Fields, properties, methods and events are always accessed with `this.` qualification
  (`dotnet_style_qualification_for_*` at severity `warning`). Only the instance members of
  `FileMover` are affected, everything else in the project is `static`.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The arguments are positional and the defaults are the old hard coded paths.** `MoveFilesToTopFolder.exe [source] [target] [pattern]`,
  the defaults are the constants in `MoveArguments`: `E:\Others`, `E:\Musik` and `*.mp3`. An
  argument that is missing or only whitespace falls back to its default, so a run without any
  argument behaves exactly like every version up to 1.0.7. There is no `--help`, no named option
  and no validation, an unusable path simply fails at the file system and is counted.
- **The program moves, it does not copy.** Up to 1.0.7 the method was called `CopyFiles` and said
  "Copying file from", while it called `File.Move` all along. The name and the message were
  corrected in 1.0.8, the behaviour was always a move.
- **The collision suffix changed in 1.0.8.** Up to 1.0.7 an existing target file made the name be
  rebuilt from `Path.GetFileName(file).Split('-')` as `fileParts[0] + " (2)-" + fileParts[1]`,
  which threw on a name without `-`, dropped everything after a second `-` including the extension
  and threw again once the `(2)` file existed. Now the counter goes in front of the extension:
  `Song.mp3`, `Song (2).mp3`, `Song (3).mp3`. Files that an older version renamed are not touched
  again, they keep their old name.
- **`MoveFiles` does not throw.** Every error lands in a counter of the `MoveResult` and in the log
  writer. One unreadable file only costs that file, one unreadable directory only costs that
  directory and its subtree, the rest of the run continues. That is deliberate, callers judge a run
  by the counters, not by an exception.
- **Source and target are compared case insensitively.** `IsSameDirectory` uses
  `StringComparison.OrdinalIgnoreCase`, which is right on Windows, the system this program is
  written for. The walk skips the target directory, so a target below the source is not descended
  into, and a run with source equal to target does nothing at all instead of renaming every file to
  `(2)`.
- **The target directory is created.** `MoveFiles` calls `Directory.CreateDirectory`, a missing
  target folder is not an error.
- **AppVeyor badge without CI in the repository.** `README.md` links an AppVeyor build that is
  configured outside of this repository. There is no pipeline file here.
- **`src/MoveFilesToTopFolder.sln.DotSettings`** is tracked and holds nothing but a ReSharper user
  dictionary (`H_00E4mmer`, `Musik`). Leave it alone.
- **`.gitattributes` is the Visual Studio template**, every rule below `* text=auto` is commented
  out. A binary file that must not be normalized needs its own rule.

## Releasing

1. Make the change.
2. Add an entry at the top of `Changelog.md` in the existing format:
   `* **Version 1.0.8.0 (2026-08-13)** : Short description.`
3. Commit that.
4. Tag the commit with the plain version number, no `v` prefix (`1.0.8`, `1.0.7`, ...). The existing
   tags are lightweight tags, create new ones the same way.
5. Push the commits and the tag.

The version in the `Changelog.md` has four parts (`1.0.8.0`), the tag has three (`1.0.8`).
GitVersion turns the tag into the assembly version, so an untagged commit produces something like
`1.0.8-1+Branch.master.Sha...`. There is no installer to build and no package to push, so the
release ends with the push.

## Git

- **Never amend a commit.** No `git commit --amend`, not for a typo in the message, not to add a
  forgotten file, not even when the commit is still local. Write a follow-up commit instead. The
  release versions come from tags on exact commits, an amended commit leaves its tag pointing at a
  commit that no longer exists in the branch.

## Writing style

- Commit messages are written **in English only**: short, precise subject line, explanatory body
  when needed.
- Code comments and comments in project files such as `.csproj` are **always English**, regardless
  of the language used in the conversation.
- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments nor
  documentation. Use a regular hyphen, comma, colon, parentheses or a separate sentence.
- German texts (documentation, chat replies) always use real umlauts and ß, never ASCII
  transliterations such as `ae`, `oe`, `ue` or `ss`. Identifiers, file names and configuration keys
  stay unchanged where umlauts are technically undesirable.
