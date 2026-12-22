// Core/StlExporter.cs
// SRP: только экспорт из memory (контейнера) в файл
public class StlExporter
{
    public void Export(List<Triangle> triangles, string outputPath)
    {
        // InvariantCulture Ч чтобы точки, а не зап€тые
        var ci = System.Globalization.CultureInfo.InvariantCulture;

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