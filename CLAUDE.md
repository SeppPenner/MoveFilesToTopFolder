# Project rules for Claude

## What this is

MoveFilesToTopFolder is a small console application that walks a directory tree and moves every
`*.mp3` file it finds into one flat target folder. It is a code example, it is **not** published as
a NuGet package and it has no installer: no `GeneratePackageOnBuild`, no push script, no setup
project and no `.github` folder.

One solution `src/MoveFilesToTopFolder.sln` with exactly one project:

- `src/MoveFilesToTopFolder/MoveFilesToTopFolder.csproj`, `OutputType` `Exe`, the whole
  application.

Layout inside `src/MoveFilesToTopFolder`:

- `Program.cs`: everything. `Main` calls `TrySearchDirectory` with the two hard coded directories,
  `TrySearchDirectory` wraps the recursion in a `try`/`catch`, `SearchFilesAndDirectories` calls
  `CopyFiles` and then `SearchDirectories`, and `SearchDirectories` recurses into every
  subdirectory. Keep new logic in that shape, one small private method per step.
- `GlobalUsings.cs`: currently only the empty `#pragma warning disable IDE0065` block, the project
  gets along with `ImplicitUsings`.

Repository root: `README.md` (the only user documentation, note the upper case spelling, the
sibling repositories use `Readme.md`), `Changelog.md`, `License.txt` (MIT), `.gitattributes`,
`.gitignore`, plus `src/.editorconfig` and `src/MoveFilesToTopFolder.sln.DotSettings`. There is no
`Updating.md`, no `HowToUse.md` and no screenshots.

## Build

```powershell
dotnet build src/MoveFilesToTopFolder.sln
```

- Single target framework `net10.0`, no multi-targeting, no `RuntimeIdentifiers`. The application
  itself uses nothing Windows specific, but the hard coded paths (`E:\Others`, `E:\Musik`) are
  Windows paths.
- All build properties live directly in `MoveFilesToTopFolder.csproj`. There is **no**
  `Directory.Build.props` in this repository.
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
- There is no test project. A behaviour change is verified by running the executable against a
  throwaway directory tree, for example below `Path.GetTempPath()`, and by looking at where the
  files ended up. Never claim a run happened without running it.
- The program ends with `Console.Read()`, so an unattended run blocks until it gets input. Redirect
  stdin when starting it from a script.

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
  (`dotnet_style_qualification_for_*` at severity `warning`). Note that everything in `Program.cs`
  is `static`, so the qualification never shows up in the current code.
- `src/.editorconfig` also enforces braces everywhere, no multiple blank lines, four spaces, CRLF,
  UTF-8, file scoped namespaces, `System` usings sorted first and `IDE0005` as warning. Analyzer
  warnings are fixed, not silenced.

## Known quirks

Do not silently "clean up" these, they are existing behaviour:

- **The directories are hard coded.** `Main` passes `E:\Others` as source and `E:\Musik` as target,
  the search pattern `*.mp3` sits in `CopyFiles`. Whoever wants other folders recompiles.
- **`@"E:\\Others"` is a verbatim string with a doubled backslash.** The path that reaches the file
  system therefore contains `E:\\Others`. Windows collapses the duplicate separator, so it works by
  accident, it is not intentional.
- **`CopyFiles` moves, it does not copy.** Both the method name and its message "Copying file from"
  say copy, the call is `File.Move`. The source file is gone afterwards.
- **The collision handling is fragile.** When the target file already exists, the name is rebuilt
  from `Path.GetFileName(file).Split('-')` as `fileParts[0] + " (2)-" + fileParts[1]`. A file name
  without a `-` throws `IndexOutOfRangeException`, a name with two `-` loses everything after the
  second one including the extension, and an already existing `(2)` file makes `File.Move` throw.
- **One bad file aborts a whole directory.** The only `try`/`catch` sits in `TrySearchDirectory`,
  around the recursion, not around the single file. An exception on one file therefore skips the
  remaining files of that directory. The recursion into the subdirectories that were already
  entered is unaffected, the walk continues elsewhere.
- **The target directory is not created.** If `E:\Musik` does not exist, the first `File.Move`
  throws `DirectoryNotFoundException`.
- **The walk does not know the target directory.** If the target folder is a subdirectory of the
  source folder, the recursion descends into it and tries to move files onto themselves.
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
