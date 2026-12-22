using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public class PlyExporter : IShellExporter
{
    public string FormatName => "ply";

    public void Export(IReadOnlyList<Triangle> triangles, string outputPath)
    {
        var ci = CultureInfo.InvariantCulture;
        int vertexCount = triangles.Count * 3;
        int faceCount = triangles.Count;

        // UTF8Encoding(false) убирает BOM-символ
        using var sw = new StreamWriter(outputPath, false, new UTF8Encoding(false));

        // Заголовок PLY
        sw.WriteLine("ply");
        sw.WriteLine("format ascii 1.0");
        sw.WriteLine($"element vertex {vertexCount}");
        sw.WriteLine("property float x");
        sw.WriteLine("property float y");
        sw.WriteLine("property float z");
        sw.WriteLine("property float nx");
        sw.WriteLine("property float ny");
        sw.WriteLine("property float nz");
        sw.WriteLine($"element face {faceCount}");
        sw.WriteLine("property list uchar int vertex_indices");
        sw.WriteLine("end_header");

        // Вершины (x y z nx ny nz)
        for (int i = 0; i < triangles.Count; i++)
        {
            var t = triangles[i];
            WriteVertex(sw, t.V1, t.Normal, ci);
            WriteVertex(sw, t.V2, t.Normal, ci);
            WriteVertex(sw, t.V3, t.Normal, ci);
        }

        // Грани (3 v1 v2 v3)
        for (int i = 0; i < triangles.Count; i++)
        {
            int v1 = i * 3;
            int v2 = i * 3 + 1;
            int v3 = i * 3 + 2;
            sw.WriteLine($"3 {v1} {v2} {v3}");
        }
    }

    private void WriteVertex(StreamWriter sw, Vertex v, Normal n, CultureInfo ci)
    {
        // F6 — 6 знаков после запятой
        sw.WriteLine($"{v.X.ToString("F6", ci)} {v.Y.ToString("F6", ci)} {v.Z.ToString("F6", ci)} " +
                     $"{n.X.ToString("F6", ci)} {n.Y.ToString("F6", ci)} {n.Z.ToString("F6", ci)}");
    }
}