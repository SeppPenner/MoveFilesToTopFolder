// --------------------------------------------------------------------------------------------------------------------
// <copyright file="Program.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The main program.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder;

/// <summary>
/// The main program.
/// </summary>
public class Program
{
    /// <summary>
    /// The main method.
    /// </summary>
    /// <param name="args">
    /// The command line arguments, positional: the source directory, the target directory and the
    /// search pattern. An argument that is missing or empty falls back to its default value.
    /// </param>
    public static void Main(string[] args)
    {
        var arguments = MoveArguments.Parse(args);
        Console.WriteLine($"Moving all {arguments.SearchPattern} files from {arguments.SourceDirectory} to {arguments.TargetDirectory}.");

        var fileMover = new FileMover(Console.Out);
        var result = fileMover.MoveFiles(arguments.SourceDirectory, arguments.TargetDirectory, arguments.SearchPattern);

        Console.WriteLine($"Moved {result.MovedFiles} file(s), {result.FailedFiles} file(s) and {result.FailedDirectories} directory/directories failed.");
        Console.Write("Finished, exit with enter");
        Console.Read();
    }
}
