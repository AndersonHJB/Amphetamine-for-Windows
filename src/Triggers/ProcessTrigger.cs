using System.Diagnostics;

namespace Amphetamine.Triggers;

/// <summary>Active while any of the configured processes is running.</summary>
internal sealed class ProcessTrigger : ITrigger
{
    private readonly string[] _names;

    public ProcessTrigger(IEnumerable<string> processNames)
    {
        _names = processNames
            .Select(n => n.Trim())
            .Where(n => n.Length > 0)
            .Select(StripExe)
            .ToArray();
    }

    public string Name => "指定程序运行时";

    public bool IsSatisfied()
    {
        foreach (var name in _names)
        {
            Process[] procs;
            try
            {
                procs = Process.GetProcessesByName(name);
            }
            catch
            {
                continue;
            }

            try
            {
                if (procs.Length > 0) return true;
            }
            finally
            {
                foreach (var p in procs) p.Dispose();
            }
        }
        return false;
    }

    private static string StripExe(string name) =>
        name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? name[..^4] : name;
}
