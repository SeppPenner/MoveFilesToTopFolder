// --------------------------------------------------------------------------------------------------------------------
// <copyright file="MoveResult.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The result of a move run.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace MoveFilesToTopFolder.Datatypes;

/// <summary>
/// The result of a move run.
/// </summary>
public class MoveResult
{
    /// <summary>
    /// Gets or sets the number of files that were moved.
    /// </summary>
    public int MovedFiles { get; set; }

    /// <summary>
    /// Gets or sets the number of files that could not be moved.
    /// </summary>
    public int FailedFiles { get; set; }

    /// <summary>
    /// Gets or sets the number of directories that could not be read.
    /// </summary>
    public int FailedDirectories { get; set; }
}
