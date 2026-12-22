using System.Collections.Generic;

public interface IShellExporter
{
    string FormatName { get; }
    void Export(IReadOnlyList<Triangle> triangles, string outputPath);
}

public static class ShellExporterFactory
{
    public static IShellExporter Create(string format)
    {
        return format.ToLowerInvariant() switch
        {
            "stl" => new StlExporter(),
            "obj" => new ObjExporter(),
            "ply" => new PlyExporter(),
            _ => throw new ArgumentException($"Неизвестный формат экспорта: {format}. Поддерживаются: stl, obj, ply")
        };
    }
}