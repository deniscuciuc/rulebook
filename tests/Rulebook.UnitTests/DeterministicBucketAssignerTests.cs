using Rulebook.Features.ABTesting;

namespace Rulebook.UnitTests;

public class DeterministicBucketAssignerTests
{
    private readonly DeterministicBucketAssigner _assigner = new();

    // Fixed assignments catch changes that would move existing users between variants.
    [Theory]
    [InlineData("exp-1", "user-123", 100, 77)]
    [InlineData("exp-1", "user-456", 100, 92)]
    [InlineData("exp-2", "user-123", 100, 45)]
    [InlineData("ofertă", "ユーザー-42", 1000, 544)]
    public void AssignBucket_PreservesExistingAssignments(
        string experimentId, string subjectId, int totalBuckets, int expected)
    {
        Assert.Equal(expected, _assigner.AssignBucket(experimentId, subjectId, totalBuckets));
    }

    [Fact]
    public void AssignBucket_PreservesAssignmentsWithRentedBuffer()
    {
        Assert.Equal(42, _assigner.AssignBucket("long-id", new string('a', 128), 128));
    }

    [Fact]
    public void AssignBucket_ResultWithinRange()
    {
        for (var i = 0; i < 1000; i++)
        {
            var bucket = _assigner.AssignBucket("exp", $"user-{i}");
            Assert.InRange(bucket, 0, 99);
        }
    }

    [Fact]
    public void AssignBucket_CustomBucketCount()
    {
        var bucket = _assigner.AssignBucket("exp-1", "user-123", 10);
        Assert.InRange(bucket, 0, 9);
    }

    [Fact]
    public void AssignBucket_Distribution_IsReasonablyUniform()
    {
        var buckets = new int[100];
        const int samples = 100_000;

        for (var i = 0; i < samples; i++)
        {
            var bucket = _assigner.AssignBucket("distribution-test", $"user-{i}");
            buckets[bucket]++;
        }

        var expected = samples / 100.0;
        foreach (var count in buckets)
            // Each bucket should be within 30% of expected (generous tolerance)
            Assert.InRange(count, expected * 0.7, expected * 1.3);
    }
}
