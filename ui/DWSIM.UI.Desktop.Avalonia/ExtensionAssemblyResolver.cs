using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace DWSIM.UI.Desktop.Avalonia;

/// <summary>
/// Finds an assembly that one extension needs from another extension folder. The application loads the
/// extensions before the property packages, so an extension built on a property package (the asphaltene
/// tools, which need the asphaltene package in ppacks) would fail to load its types without it. The
/// folders are the ones the application loads from: extenders, unitops, ppacks and plugins beside the
/// executable, one level up, and in the configuration folder, plus DWSIM_EXTENDERS_DIR when it is set.
/// </summary>
internal static class ExtensionAssemblyResolver
{
    private static readonly string[] FolderNames = { "extenders", "unitops", "ppacks", "plugins" };
    private static bool _installed;
    private static List<string>? _folders;

    public static void Install()
    {
        if (_installed) return;
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        _installed = true;
    }

    private static Assembly? Resolve(object? sender, ResolveEventArgs args)
    {
        var name = new AssemblyName(args.Name).Name;
        if (string.IsNullOrEmpty(name)) return null;

        // an assembly already loaded from one of the folders (Assembly.LoadFrom) is reused
        foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
            if (string.Equals(loaded.GetName().Name, name, StringComparison.OrdinalIgnoreCase)) return loaded;

        foreach (var dir in Folders())
        {
            var path = Path.Combine(dir, name + ".dll");
            if (!File.Exists(path)) continue;
            try { return Assembly.LoadFrom(path); }
            catch { }
        }
        return null;
    }

    private static List<string> Folders()
    {
        if (_folders != null) return _folders;

        var folders = new List<string>();
        var overridden = Environment.GetEnvironmentVariable("DWSIM_EXTENDERS_DIR");
        if (!string.IsNullOrEmpty(overridden)) folders.Add(overridden);

        var exeDir = Path.GetDirectoryName(typeof(ExtensionAssemblyResolver).Assembly.Location) ?? AppContext.BaseDirectory;
        var roots = new List<string> { exeDir };
        var parent = Directory.GetParent(exeDir)?.FullName;
        if (parent != null) roots.Add(parent);
        try { roots.Add(GlobalSettings.Settings.GetConfigFileDir()); }
        catch { }

        foreach (var root in roots)
            foreach (var folder in FolderNames)
            {
                var dir = Path.Combine(root, folder);
                if (Directory.Exists(dir) && !folders.Contains(dir)) folders.Add(dir);
            }

        _folders = folders;
        return folders;
    }
}
