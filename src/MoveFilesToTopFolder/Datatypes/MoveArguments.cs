// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MoveArguments.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The command line arguments of the program.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder.Datatypes;

/// <summary>
/// The command line arguments of the program.
/// </summary>
public class MoveArguments
{
    /// <summary>
    /// The source directory that is used when the first argument is missing or empty.
    /// </summary>
    public const string DefaultSourceDirectory = @"E:\Others";

    /// <summary>
    /// The target directory that is used when the second argument is missing or empty.
    /// </summary>
    public const string DefaultTargetDirectory = @"E:\Musik";

    /// <summary>
    /// The search pattern that is used when the third argument is missing or empty.
    /// </summary>
    public const string DefaultSearchPattern = "*.mp3";

    /// <summary>
    /// Gets the source directory.
    /// </summary>
    public string SourceDirectory { get; init; } = DefaultSourceDirectory;

    /// <summary>
    /// Gets the target directory.
    /// </summary>
    public string TargetDirectory { get; init; } = DefaultTargetDirectory;

    /// <summary>
    /// Gets the search pattern.
    /// </summary>
    public string SearchPattern { get; init; } = DefaultSearchPattern;

    /// <summary>
    /// Parses the command line arguments. They are positional, an argument that is missing or empty
    /// falls back to its default value.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <returns>The parsed <see cref="MoveArguments"/>.</returns>
    public static MoveArguments Parse(string[] args)
    {
        return new MoveArguments
        {
            SourceDirectory = GetArgument(args, 0, DefaultSourceDirectory),
            TargetDirectory = GetArgument(args, 1, DefaultTargetDirectory),
            SearchPattern = GetArgument(args, 2, DefaultSearchPattern)
        };
    }

    /// <summary>
    /// Gets the argument at the given position or the default value if it is missing or empty.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <param name="index">The position of the argument.</param>
    /// <param name="defaultValue">The value that is used if the argument is missing or empty.</param>
    /// <returns>The value of the argument or the default value.</returns>
    private static string GetArgument(string[] args, int index, string defaultValue)
    {
        if (index >= args.Length)
        {
            return defaultValue;
        }

        var value = args[index];
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value;
    }
}
