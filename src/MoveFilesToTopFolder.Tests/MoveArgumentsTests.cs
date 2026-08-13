// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MoveArgumentsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="MoveArguments" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder.Tests;

/// <summary>
/// A class to test the <see cref="MoveArguments"/> class.
/// </summary>
[TestClass]
public class MoveArgumentsTests
{
    /// <summary>
    /// Checks whether a run without arguments keeps the values that were hard coded up to version
    /// 1.0.7.
    /// </summary>
    [TestMethod]
    public void ParseWithoutArgumentsReturnsTheDefaults()
    {
        var arguments = MoveArguments.Parse([]);

        Assert.AreEqual(@"E:\Others", arguments.SourceDirectory, "The default source directory should not have changed.");
        Assert.AreEqual(@"E:\Musik", arguments.TargetDirectory, "The default target directory should not have changed.");
        Assert.AreEqual("*.mp3", arguments.SearchPattern, "The default search pattern should not have changed.");
    }

    /// <summary>
    /// Checks whether all three arguments are taken in their order.
    /// </summary>
    [TestMethod]
    public void ParseUsesTheGivenArguments()
    {
        var arguments = MoveArguments.Parse([@"C:\Source", @"C:\Target", "*.flac"]);

        Assert.AreEqual(@"C:\Source", arguments.SourceDirectory, "The first argument should be the source directory.");
        Assert.AreEqual(@"C:\Target", arguments.TargetDirectory, "The second argument should be the target directory.");
        Assert.AreEqual("*.flac", arguments.SearchPattern, "The third argument should be the search pattern.");
    }

    /// <summary>
    /// Checks whether the arguments that were left out keep their default value.
    /// </summary>
    [TestMethod]
    public void ParseUsesTheDefaultsForTheArgumentsThatAreMissing()
    {
        var arguments = MoveArguments.Parse([@"C:\Source"]);

        Assert.AreEqual(@"C:\Source", arguments.SourceDirectory, "The given argument should have been used.");
        Assert.AreEqual(MoveArguments.DefaultTargetDirectory, arguments.TargetDirectory, "The missing target directory should be the default.");
        Assert.AreEqual(MoveArguments.DefaultSearchPattern, arguments.SearchPattern, "The missing search pattern should be the default.");
    }

    /// <summary>
    /// Checks whether an argument that is empty or only whitespace falls back to its default,
    /// which is what makes it possible to set only the third argument.
    /// </summary>
    [TestMethod]
    public void ParseFallsBackToTheDefaultForAnEmptyArgument()
    {
        var arguments = MoveArguments.Parse(["", "   ", "*.flac"]);

        Assert.AreEqual(MoveArguments.DefaultSourceDirectory, arguments.SourceDirectory, "The empty source directory should be the default.");
        Assert.AreEqual(MoveArguments.DefaultTargetDirectory, arguments.TargetDirectory, "The whitespace target directory should be the default.");
        Assert.AreEqual("*.flac", arguments.SearchPattern, "The given search pattern should have been used.");
    }
}
