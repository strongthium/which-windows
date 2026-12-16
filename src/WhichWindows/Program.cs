using System.Runtime.InteropServices;
using Strongthium.WhichWindows;

const string Usage = """
    which-windows [drive, folder or file] [options]

    Says which Windows a setup USB drive, DVD or mounted ISO installs: every edition on it, with its version,
    build, language and date. With no drive named, it looks at every drive.

      E:                      a drive
      D:\Win11\sources        a folder with an install.wim or install.esd in it
      install.esd             one install.wim, install.esd, install.swm or boot.wim

      --json                  everything found, as JSON
      --sample                show a made-up drive, as it would be shown
      --about                 who makes this, and whether there's a newer version (GitHub is asked)
      --update                install the newer version, if there is one: it asks first, unless --yes is given
    """;

Updater.Tidy();

var targets = new List<string>();
var json = false;
var sample = false;
var about = false;
var update = false;
var yes = false;
foreach (var arg in args)
{
    switch (arg)
    {
        case "--help" or "-h" or "/?":
            Console.WriteLine(Usage);
            return 0;
        case "--json": json = true; break;
        case "--sample": sample = true; break;
        case "--about": about = true; break;
        case "--update": update = true; break;
        case "--yes" or "-y": yes = true; break;
        default:
            if (arg.StartsWith("--", StringComparison.Ordinal))
            {
                Console.Error.WriteLine($"Unknown option: {arg}");
                Console.Error.WriteLine(Usage);
                return 2;
            }
            targets.Add(arg);
            break;
    }
}

if (update) return await AboutCommand.UpdateAsync(yes);
if (about) return await AboutCommand.AboutAsync(yes);

var code = 0;
List<MediaReport> reports;
if (sample)
{
    reports = [Sample.Drive()];
}
else if (targets.Count == 0)
{
    reports = Media.FindAll();
    if (reports.Count == 0) code = 1;
    if (reports.Count == 0 && !json)
    {
        Console.WriteLine("There's no Windows setup on any drive here. Plug in the USB drive, or name a drive or a file:");
        Console.WriteLine("  which-windows E:");
        Console.WriteLine("An ISO needs mounting first: open it in Explorer, and it gets a drive letter of its own.");
    }
}
else
{
    reports = [];
    foreach (var target in targets)
    {
        try
        {
            reports.Add(Media.Inspect(target));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            Console.Error.WriteLine(exception.Message);
            code = 1;
        }
    }
    if (reports.Any(report => !report.Found)) code = 1;
}

if (json) Console.WriteLine(Report.ToJson(reports));
else if (reports.Count > 0) Console.Write(Report.ToText(reports));

// Started from Explorer, by a double-click, the window would close before it could be read.
if (!json && !Console.IsOutputRedirected && !Console.IsInputRedirected && Native.OwnsConsole())
{
    Console.WriteLine();
    Console.Write("Press any key to close.");
    Console.ReadKey(intercept: true);
}
return code;

internal static partial class Native
{
    [DllImport("kernel32.dll")]
    private static extern uint GetConsoleProcessList(uint[] processes, uint count);

    /// <summary>Whether this program is the only one in its console, which is so when it wasn't started from one.</summary>
    public static bool OwnsConsole()
    {
        try
        {
            return GetConsoleProcessList(new uint[4], 4) == 1;
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException)
        {
            return false;
        }
    }
}
