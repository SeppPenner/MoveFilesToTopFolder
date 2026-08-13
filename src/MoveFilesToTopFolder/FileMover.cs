// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileMover.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   Moves all files matching a search pattern from a directory tree into one target folder.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder;

/// <summary>
/// Moves all files matching a search pattern from a directory tree into one target folder.
/// </summary>
public class FileMover
{
    /// <summary>
    /// The writer that gets the progress and the error messages.
    /// </summary>
    private readonly TextWriter logWriter;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileMover"/> class.
    /// </summary>
    /// <param name="logWriter">The writer that gets the progress and the error messages.</param>
    public FileMover(TextWriter logWriter)
    {
        this.logWriter = logWriter;
    }

    /// <summary>
    /// Moves all files matching the search pattern from the source directory and all its
    /// subdirectories into the target directory. The target directory is created if it is missing
    /// and it is left out while the tree is walked, so that files that already arrived there are
    /// not touched again.
    /// </summary>
    /// <param name="sourceDirectory">The source directory.</param>
    /// <param name="targetDirectory">The target directory.</param>
    /// <param name="searchPattern">The search pattern, for example <c>*.mp3</c>.</param>
    /// <returns>The <see cref="MoveResult"/> of the run. The method itself does not throw, every
    /// error ends up in one of its counters and in the log.</returns>
    public MoveResult MoveFiles(string sourceDirectory, string targetDirectory, string searchPattern)
    {
        var result = new MoveResult();

        try
        {
            var fullSourceDirectory = Path.GetFullPath(sourceDirectory);
            var fullTargetDirectory = Path.GetFullPath(targetDirectory);
            Directory.CreateDirectory(fullTargetDirectory);
            this.MoveDirectory(fullSourceDirectory, fullTargetDirectory, searchPattern, result);
        }
        catch (Exception ex)
        {
            result.FailedDirectories++;
            this.logWriter.WriteLine($"Failed to start the run: {ex.Message}");
        }

        return result;
    }

    /// <summary>
    /// Moves the matching files of one directory and then walks into its subdirectories. Errors of
    /// the directory itself are caught here, so that one unreadable directory does not stop the
    /// whole run.
    /// </summary>
    /// <param name="sourceDirectory">The source directory, as a full path.</param>
    /// <param name="targetDirectory">The target directory, as a full path.</param>
    /// <param name="searchPattern">The search pattern.</param>
    /// <param name="result">The result that is counted up.</param>
    private void MoveDirectory(string sourceDirectory, string targetDirectory, string searchPattern, MoveResult result)
    {
        if (IsSameDirectory(sourceDirectory, targetDirectory))
        {
            return;
        }

        try
        {
            this.MoveFilesOfDirectory(sourceDirectory, targetDirectory, searchPattern, result);

            foreach (var subDirectory in Directory.GetDirectories(sourceDirectory))
            {
                this.MoveDirectory(subDirectory, targetDirectory, searchPattern, result);
            }
        }
        catch (Exception ex)
        {
            result.FailedDirectories++;
            this.logWriter.WriteLine($"Failed to read the directory {sourceDirectory}: {ex.Message}");
        }
    }

    /// <summary>
    /// Moves the matching files of one directory. Every file is moved on its own, a file that fails
    /// does not take the remaining files of the directory with it.
    /// </summary>
    /// <param name="sourceDirectory">The source directory, as a full path.</param>
    /// <param name="targetDirectory">The target directory, as a full path.</param>
    /// <param name="searchPattern">The search pattern.</param>
    /// <param name="result">The result that is counted up.</param>
    private void MoveFilesOfDirectory(string sourceDirectory, string targetDirectory, string searchPattern, MoveResult result)
    {
        foreach (var file in Directory.GetFiles(sourceDirectory, searchPattern))
        {
            try
            {
                var targetFile = GetFreeTargetFileName(targetDirectory, file);
                this.logWriter.WriteLine($"Moving file from {file} to {targetFile}.");
                File.Move(file, targetFile);
                result.MovedFiles++;
            }
            catch (Exception ex)
            {
                result.FailedFiles++;
                this.logWriter.WriteLine($"Failed to move the file {file}: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Gets a file name in the target directory that is not taken yet. The file keeps its name if
    /// it is free, otherwise a counter is appended in front of the extension, so
    /// <c>Song.mp3</c> becomes <c>Song (2).mp3</c>, then <c>Song (3).mp3</c> and so on.
    /// </summary>
    /// <param name="targetDirectory">The target directory, as a full path.</param>
    /// <param name="sourceFile">The file that is about to be moved.</param>
    /// <returns>The full path of a file that does not exist yet.</returns>
    /// <exception cref="IOException">Thrown if no free file name was found at all.</exception>
    private static string GetFreeTargetFileName(string targetDirectory, string sourceFile)
    {
        var fileName = Path.GetFileName(sourceFile);
        var targetFile = Path.Combine(targetDirectory, fileName);

        if (!File.Exists(targetFile))
        {
            return targetFile;
        }

        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);

        for (var counter = 2; counter < int.MaxValue; counter++)
        {
            targetFile = Path.Combine(targetDirectory, $"{fileNameWithoutExtension} ({counter}){extension}");

            if (!File.Exists(targetFile))
            {
                return targetFile;
            }
        }

        throw new IOException($"No free file name was found for the file {sourceFile}.");
    }

    /// <summary>
    /// Checks whether two paths point at the same directory. The comparison ignores the case,
    /// which matches the Windows file system this program is written for.
    /// </summary>
    /// <param name="first">The first directory, as a full path.</param>
    /// <param name="second">The second directory, as a full path.</param>
    /// <returns><c>true</c> if both paths point at the same directory, <c>false</c> otherwise.</returns>
    private static bool IsSameDirectory(string first, string second)
    {
        return string.Equals(
            Path.TrimEndingDirectorySeparator(first),
            Path.TrimEndingDirectorySeparator(second),
            StringComparison.OrdinalIgnoreCase);
    }
}
