using System.Reflection;

namespace Circuitry.Core;

/// <summary>Identifies this build without depending on a particular user interface.</summary>
public static class ApplicationInfo
{
    public const string Name = "Circuitry";
    public const string Tagline = "Design. Connect. Simulate.";
    public const string Status = "Phase 2 - Digital logic engine (in development)";

    // The SDK can append a source revision after '+'. Keep the prerelease label.
    public static string Version { get; } = typeof(ApplicationInfo).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
        .InformationalVersion.Split('+', 2)[0]
        ?? throw new InvalidOperationException("The build is missing its application version.");
}
