using SateAIs.Core.Api;
using SateAIs.Core.Wording;
using Xunit;

namespace SateAIs.Core.Tests;

/// <summary>A planned stop reads the same wherever the user meets it, and is told apart from other server trouble.</summary>
public class SentencesTests
{
    private const string Unavailable = "The server is temporarily unavailable. Please try again later.";

    public static TheoryData<string, string> Operations => new()
    {
        { nameof(Sentences.ForSubmit), Unavailable },
        { nameof(Sentences.ForEstimate), Unavailable },
        { nameof(Sentences.ForResult), Unavailable },
        { nameof(Sentences.ForSync), Unavailable },
        { nameof(Sentences.ForConnectionTest), "The server is not responding. Please try again in a moment." },
    };

    private static string Say(string operation, Exception e) => operation switch
    {
        nameof(Sentences.ForSubmit) => Sentences.ForSubmit(e),
        nameof(Sentences.ForEstimate) => Sentences.ForEstimate(e),
        nameof(Sentences.ForResult) => Sentences.ForResult(e),
        nameof(Sentences.ForSync) => Sentences.ForSync(e),
        nameof(Sentences.ForConnectionTest) => Sentences.ForConnectionTest(e),
        _ => throw new ArgumentOutOfRangeException(nameof(operation)),
    };

    [Theory]
    [MemberData(nameof(Operations))]
    public void Maintenance_is_named_and_other_server_errors_are_not(string operation, string other)
    {
        Assert.Equal(
            "SateAIs is under maintenance. Please try again in about 5 minutes.",
            Say(operation, new MaintenanceException("server text", 300)));
        Assert.Equal(other, Say(operation, new ServerException(503, "SERVICE_UNAVAILABLE", "server text")));
    }

    [Fact]
    public void While_tracking_it_says_the_jobs_are_kept() =>
        Assert.Equal(
            "SateAIs is under maintenance. Please try again in about 5 minutes. Your jobs are still being tracked.",
            Sentences.ForTracking(300));
}
