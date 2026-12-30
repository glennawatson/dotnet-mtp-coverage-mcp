// Copyright (c) Glenn Watson and Contributors. All rights reserved.
// Glenn Watson and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace UnitTestMcp.Core.Services;

/// <summary>Missed coverage summary for an entire solution.</summary>
/// <param name="TotalCoveredLines">Total lines covered.</param>
/// <param name="TotalCoverableLines">Total coverable lines.</param>
/// <param name="TotalCoveredBranches">Total branches covered.</param>
/// <param name="TotalBranches">Total branches.</param>
/// <param name="FileReports">Per-file missed coverage reports.</param>
[DebuggerDisplay("{TotalCoveredLines}/{TotalCoverableLines} lines")]
public sealed record SolutionMissedCoverage(
    int TotalCoveredLines,
    int TotalCoverableLines,
    int TotalCoveredBranches,
    int TotalBranches,
    IReadOnlyList<FileMissedCoverage> FileReports)
{
    /// <summary>Converts a coverage ratio to a percentage.</summary>
    private const int PercentageScale = 100;

    /// <summary>The precision used for coverage percentages.</summary>
    private const int PercentageDecimalPlaces = 2;

    /// <summary>Gets the overall line coverage percentage (0-100).</summary>
    public decimal? LineCoveragePercent =>
        TotalCoverableLines > 0 ? Math.Round((decimal)TotalCoveredLines / TotalCoverableLines * PercentageScale, PercentageDecimalPlaces) : null;

    /// <summary>Gets the overall branch coverage percentage (0-100).</summary>
    public decimal? BranchCoveragePercent =>
        TotalBranches > 0 ? Math.Round((decimal)TotalCoveredBranches / TotalBranches * PercentageScale, PercentageDecimalPlaces) : null;
}
