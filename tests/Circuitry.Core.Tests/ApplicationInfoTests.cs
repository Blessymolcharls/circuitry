using System.Reflection;
using Xunit;

namespace Circuitry.Core.Tests;

public class ApplicationInfoTests
{
    [Fact]
    public void ProjectIdentityMatchesTheNameAndTagline()
    {
        Assert.Equal("Circuitry", ApplicationInfo.Name);
        Assert.Equal("Design. Connect. Simulate.", ApplicationInfo.Tagline);
    }

    [Fact]
    public void StatusIdentifiesTheCurrentDevelopmentPhase()
    {
        Assert.StartsWith("Phase 2 - Digital logic engine", ApplicationInfo.Status);
        Assert.Contains("in development", ApplicationInfo.Status);
    }

    [Fact]
    public void VersionMatchesTheConfiguredVersionIncludingAnyPrereleaseLabel()
    {
        var expectedVersion = typeof(ApplicationInfoTests).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .Single(attribute => attribute.Key == "ExpectedVersion").Value;

        Assert.Equal(expectedVersion, ApplicationInfo.Version);
    }

    [Fact]
    public void VersionIsASingleValueWithoutSourceRevisionOrWhitespace()
    {
        Assert.Matches(@"^\d+\.\d+\.\d+(-[a-zA-Z0-9.-]+)?\z", ApplicationInfo.Version);
    }
}
