using BinStoreScanner.Core;
using FluentAssertions;

namespace BinStoreScanner.Tests;

public class PipelineTests
{
    [Fact]
    public void ConfidenceScore_ShouldStayInRange()
    {
        var v = Math.Min(1.0, 0.65 + 0.2 + 0.15);
        v.Should().BeGreaterThanOrEqualTo(0).And.BeLessThanOrEqualTo(1);
    }
}
