using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class StlExporter : IShellExporter
{
    public string FormatName => "stl";

    public void Export(IReadOnlyList<Triangle> triangles, string outputPath)
    {
        var ci = CultureInfo.InvariantCulture;
        using var sw = new StreamWriter(outputPath, false, System.Text.Encoding.UTF8);
        sw.WriteLine("solid DepthMapModel");

        foreach (var tri in triangles)
        {
            sw.WriteLine($"  facet normal {tri.Normal.X.ToString(ci)} {tri.Normal.Y.ToString(ci)} {tri.Normal.Z.ToString(ci)}");
            sw.WriteLine("    outer loop");
            sw.WriteLine($"      vertex {tri.V1.X.ToString(ci)} {tri.V1.Y.ToString(ci)} {tri.V1.Z.ToString(ci)}");
            sw.WriteLine($"      vertex {tri.V2.X.ToString(ci)} {tri.V2.Y.ToString(ci)} {tri.V2.Z.ToString(ci)}");
            sw.WriteLine($"      vertex {tri.V3.X.ToString(ci)} {tri.V3.Y.ToString(ci)} {tri.V3.Z.ToString(ci)}");
            sw.WriteLine("    endloop");
            sw.WriteLine("  endfacet");
        }

        sw.WriteLine("endsolid DepthMapModel");
    }
}