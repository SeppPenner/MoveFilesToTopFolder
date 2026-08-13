// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileMoverTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="FileMover" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder.Tests;

/// <summary>
/// A class to test the <see cref="FileMover"/> class.
/// </summary>
[TestClass]
public class FileMoverTests
{
    /// <summary>
    /// The search pattern used in all tests.
    /// </summary>
    private const string SearchPattern = "*.mp3";

    /// <summary>
    /// The directory of the running test, it holds the source and the target directory.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    /// The source directory of the running test.
    /// </summary>
    private string sourceDirectory = string.Empty;

    /// <summary>
    /// The target directory of the running test. It is deliberately not created here, the
    /// <see cref="FileMover"/> is supposed to do that itself.
    /// </summary>
    private string targetDirectory = string.Empty;

    /// <summary>
    /// The writer that collects the messages of the running test.
    /// </summary>
    private StringWriter logWriter = new();

    /// <summary>
    /// Creates an empty directory outside of the repository for the files of the running test.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = Path.Combine(Path.GetTempPath(), $"MoveFilesToTopFolder_{Guid.NewGuid():N}");
        this.sourceDirectory = Path.Combine(this.testDirectory, "source");
        this.targetDirectory = Path.Combine(this.testDirectory, "target");
        this.logWriter = new StringWriter();
        Directory.CreateDirectory(this.sourceDirectory);
    }

    /// <summary>
    /// Removes the directory of the finished test.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        this.logWriter.Dispose();

        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    /// Checks whether the files of all subdirectories end up flat in the target directory.
    /// </summary>
    [TestMethod]
    public void MoveFilesMovesTheFilesOfAllSubdirectoriesIntoTheTargetDirectory()
    {
        this.CreateSourceFile(Path.Combine("A", "First.mp3"));
        this.CreateSourceFile(Path.Combine("A", "B", "Second.mp3"));
        this.CreateSourceFile("Third.mp3");

        var result = this.MoveFiles();

        Assert.AreEqual(3, result.MovedFiles, "All three files should have been moved.");
        Assert.AreEqual(0, result.FailedFiles, "No file should have failed.");
        Assert.AreEqual(0, result.FailedDirectories, "No directory should have failed.");
        CollectionAssert.AreEquivalent(
            new[] { "First.mp3", "Second.mp3", "Third.mp3" },
            this.GetTargetFileNames(),
            "The target directory should hold all files without their folder structure.");
        Assert.AreEqual(0, Directory.GetFiles(this.sourceDirectory, SearchPattern, SearchOption.AllDirectories).Length, "The files should be gone from the source directory.");
    }

    /// <summary>
    /// Checks whether a missing target directory is created instead of failing the first move.
    /// </summary>
    [TestMethod]
    public void MoveFilesCreatesTheMissingTargetDirectory()
    {
        this.CreateSourceFile("First.mp3");
        Assert.IsFalse(Directory.Exists(this.targetDirectory), "The target directory must not exist before the run.");

        var result = this.MoveFiles();

        Assert.IsTrue(Directory.Exists(this.targetDirectory), "The target directory should have been created.");
        Assert.AreEqual(1, result.MovedFiles, "The file should have been moved.");
    }

    /// <summary>
    /// Checks whether a file name without a hyphen is moved. Up to version 1.0.7 the collision
    /// handling split the name at the hyphen and threw an <see cref="IndexOutOfRangeException"/>
    /// for such a name.
    /// </summary>
    [TestMethod]
    public void MoveFilesMovesAFileNameWithoutAHyphen()
    {
        this.CreateTargetFile("NoHyphenHere.mp3");
        this.CreateSourceFile("NoHyphenHere.mp3");

        var result = this.MoveFiles();

        Assert.AreEqual(1, result.MovedFiles, "The file should have been moved.");
        Assert.AreEqual(0, result.FailedFiles, "The file should not have failed.");
        CollectionAssert.AreEquivalent(
            new[] { "NoHyphenHere.mp3", "NoHyphenHere (2).mp3" },
            this.GetTargetFileNames(),
            "The file should have been moved next to the existing one.");
    }

    /// <summary>
    /// Checks whether a file name with several hyphens keeps its whole name. Up to version 1.0.7
    /// the collision handling dropped everything after the second hyphen, the extension included.
    /// </summary>
    [TestMethod]
    public void MoveFilesKeepsTheWholeNameOfAFileWithSeveralHyphens()
    {
        this.CreateTargetFile("A-B-C - Title.mp3");
        this.CreateSourceFile("A-B-C - Title.mp3");

        this.MoveFiles();

        CollectionAssert.AreEquivalent(
            new[] { "A-B-C - Title.mp3", "A-B-C - Title (2).mp3" },
            this.GetTargetFileNames(),
            "The whole name and the extension should have been kept.");
    }

    /// <summary>
    /// Checks whether the counter is appended in front of the extension and whether the file that
    /// is already in the target directory stays untouched.
    /// </summary>
    [TestMethod]
    public void MoveFilesAppendsACounterToAnExistingFileName()
    {
        this.CreateTargetFile("Artist - Song.mp3", "target");
        this.CreateSourceFile("Artist - Song.mp3", "source");

        this.MoveFiles();

        Assert.AreEqual("target", File.ReadAllText(Path.Combine(this.targetDirectory, "Artist - Song.mp3")), "The file that was already there should not have been overwritten.");
        Assert.AreEqual("source", File.ReadAllText(Path.Combine(this.targetDirectory, "Artist - Song (2).mp3")), "The moved file should have been written next to it.");
    }

    /// <summary>
    /// Checks whether the counter counts up for every further file of the same name.
    /// </summary>
    [TestMethod]
    public void MoveFilesCountsUpTheCounterForEveryFurtherFileOfThatName()
    {
        this.CreateSourceFile("Song.mp3");
        this.CreateSourceFile(Path.Combine("A", "Song.mp3"));
        this.CreateSourceFile(Path.Combine("B", "Song.mp3"));

        var result = this.MoveFiles();

        Assert.AreEqual(3, result.MovedFiles, "All three files should have been moved.");
        CollectionAssert.AreEquivalent(
            new[] { "Song.mp3", "Song (2).mp3", "Song (3).mp3" },
            this.GetTargetFileNames(),
            "Every further file of that name should have got the next counter.");
    }

    /// <summary>
    /// Checks whether files that do not match the search pattern stay where they are.
    /// </summary>
    [TestMethod]
    public void MoveFilesLeavesFilesThatDoNotMatchTheSearchPatternInPlace()
    {
        this.CreateSourceFile("Song.mp3");
        this.CreateSourceFile("Notes.txt");

        var result = this.MoveFiles();

        Assert.AreEqual(1, result.MovedFiles, "Only the matching file should have been moved.");
        CollectionAssert.AreEquivalent(new[] { "Song.mp3" }, this.GetTargetFileNames(), "Only the matching file should be in the target directory.");
        Assert.IsTrue(File.Exists(Path.Combine(this.sourceDirectory, "Notes.txt")), "The file that does not match should have stayed in the source directory.");
    }

    /// <summary>
    /// Checks whether a run with the source directory as target directory does nothing at all
    /// instead of renaming every file to its counter name.
    /// </summary>
    [TestMethod]
    public void MoveFilesDoesNothingWhenTheSourceDirectoryIsTheTargetDirectory()
    {
        this.CreateSourceFile("Song.mp3");

        var fileMover = new FileMover(this.logWriter);
        var result = fileMover.MoveFiles(this.sourceDirectory, this.sourceDirectory, SearchPattern);

        Assert.AreEqual(0, result.MovedFiles, "No file should have been moved.");
        Assert.AreEqual(0, result.FailedFiles, "No file should have failed.");
        CollectionAssert.AreEquivalent(
            new[] { "Song.mp3" },
            Directory.GetFiles(this.sourceDirectory).Select(file => Path.GetFileName(file)).ToArray(),
            "The file should have kept its name.");
    }

    /// <summary>
    /// Checks whether a target directory below the source directory is left out of the walk, so
    /// that the files that already arrived there are not moved onto themselves.
    /// </summary>
    [TestMethod]
    public void MoveFilesSkipsTheTargetDirectoryInsideTheSourceDirectory()
    {
        var innerTarget = Path.Combine(this.sourceDirectory, "target");
        Directory.CreateDirectory(innerTarget);
        File.WriteAllText(Path.Combine(innerTarget, "Already.mp3"), "already");
        this.CreateSourceFile("First.mp3");
        this.CreateSourceFile(Path.Combine("A", "Second.mp3"));

        var fileMover = new FileMover(this.logWriter);
        var result = fileMover.MoveFiles(this.sourceDirectory, innerTarget, SearchPattern);

        Assert.AreEqual(2, result.MovedFiles, "Only the two files outside of the target directory should have been moved.");
        Assert.AreEqual(0, result.FailedFiles, "No file should have failed.");
        CollectionAssert.AreEquivalent(
            new[] { "Already.mp3", "First.mp3", "Second.mp3" },
            Directory.GetFiles(innerTarget).Select(file => Path.GetFileName(file)).ToArray(),
            "The file that was already in the target directory should have kept its name.");
    }

    /// <summary>
    /// Checks whether a missing source directory is reported through the counters instead of
    /// throwing.
    /// </summary>
    [TestMethod]
    public void MoveFilesReportsAMissingSourceDirectoryWithoutThrowing()
    {
        var missingDirectory = Path.Combine(this.testDirectory, "doesNotExist");
        var fileMover = new FileMover(this.logWriter);

        var result = fileMover.MoveFiles(missingDirectory, this.targetDirectory, SearchPattern);

        Assert.AreEqual(0, result.MovedFiles, "No file should have been moved.");
        Assert.AreEqual(1, result.FailedDirectories, "The missing directory should have been counted.");
        StringAssert.Contains(this.logWriter.ToString(), missingDirectory, "The missing directory should show up in the log.");
    }

    /// <summary>
    /// Checks whether every moved file shows up in the log writer that was handed in.
    /// </summary>
    [TestMethod]
    public void MoveFilesWritesAMessageForEveryMovedFile()
    {
        this.CreateSourceFile("First.mp3");
        this.CreateSourceFile("Second.mp3");

        this.MoveFiles();

        var log = this.logWriter.ToString();
        StringAssert.Contains(log, "First.mp3", "The first file should show up in the log.");
        StringAssert.Contains(log, "Second.mp3", "The second file should show up in the log.");
    }

    /// <summary>
    /// Runs the <see cref="FileMover"/> with the directories of the running test.
    /// </summary>
    /// <returns>The <see cref="MoveResult"/> of the run.</returns>
    private MoveResult MoveFiles()
    {
        var fileMover = new FileMover(this.logWriter);
        return fileMover.MoveFiles(this.sourceDirectory, this.targetDirectory, SearchPattern);
    }

    /// <summary>
    /// Creates a file below the source directory, including the directories it needs.
    /// </summary>
    /// <param name="relativePath">The path of the file, relative to the source directory.</param>
    /// <param name="content">The content of the file.</param>
    private void CreateSourceFile(string relativePath, string content = "test")
    {
        var fileName = Path.Combine(this.sourceDirectory, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fileName)!);
        File.WriteAllText(fileName, content);
    }

    /// <summary>
    /// Creates a file in the target directory, including the target directory itself.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content of the file.</param>
    private void CreateTargetFile(string fileName, string content = "test")
    {
        Directory.CreateDirectory(this.targetDirectory);
        File.WriteAllText(Path.Combine(this.targetDirectory, fileName), content);
    }

    /// <summary>
    /// Gets the names of the files in the target directory.
    /// </summary>
    /// <returns>The file names without their path.</returns>
    private string[] GetTargetFileNames()
    {
        return Directory.GetFiles(this.targetDirectory).Select(file => Path.GetFileName(file)).ToArray();
    }
}
