using Circuitry.Core;

switch (args)
{
    case []:
        Console.WriteLine(ApplicationInfo.Name);
        Console.WriteLine(ApplicationInfo.Tagline);
        Console.WriteLine($"Version: {ApplicationInfo.Version}");
        Console.WriteLine($"Status: {ApplicationInfo.Status}");
        return 0;

    case ["--help"]:
        Console.WriteLine($"""
            Usage: {ApplicationInfo.Name}.CLI [--help | --version]

            With no arguments, show the project overview and development status.
              --help       Show this help.
              --version    Print the application version.
            """);
        return 0;

    case ["--version"]:
        Console.WriteLine(ApplicationInfo.Version);
        return 0;

    default:
        Console.Error.WriteLine("Unsupported command or arguments. Run with --help for usage.");
        return 2;
}
