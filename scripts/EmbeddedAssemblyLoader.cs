using System;
using System.IO;
using System.Reflection;

internal static class EmbeddedAssemblyLoader {
    public static void Initialize() => AppDomain.CurrentDomain.AssemblyResolve += ResolveAssembly;

    private static Assembly ResolveAssembly(object sender, ResolveEventArgs args) {
        string assemblyName = new AssemblyName(args.Name).Name;
        string resourceName = $"APGlyphs.Dependencies.{assemblyName}.dll";
        using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);

        if (stream == null)
            return null;

        using MemoryStream memory = new MemoryStream();
        stream.CopyTo(memory);
        return Assembly.Load(memory.ToArray());
    }
}