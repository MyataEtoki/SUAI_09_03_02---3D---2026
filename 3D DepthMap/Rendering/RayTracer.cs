using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

public class RayTracer
{
    // Нормализованный меш (только для рендера!). Исходный контейнер не трогаем —
    // он пойдёт в экспорт STL/OBJ/PLY без изменений координат.
    private readonly List<Triangle> _triangles;
    private readonly Vector3 _bboxMin, _bboxMax;

    public RayTracer(IReadOnlyList<Triangle> triangles)
    {
        // --- 1. Габариты в double (точность исходных данных) ---
        double minX = double.MaxValue, minY = double.MaxValue, minZ = double.MaxValue;
        double maxX = double.MinValue, maxY = double.MinValue, maxZ = double.MinValue;
        void Exp(Vertex v)
        {
            if (v.X < minX) minX = v.X; if (v.X > maxX) maxX = v.X;
            if (v.Y < minY) minY = v.Y; if (v.Y > maxY) maxY = v.Y;
            if (v.Z < minZ) minZ = v.Z; if (v.Z > maxZ) maxZ = v.Z;
        }
        foreach (var t in triangles) { Exp(t.V1); Exp(t.V2); Exp(t.V3); }

        double cx = (minX + maxX) / 2.0, cy = (minY + maxY) / 2.0, cz = (minZ + maxZ) / 2.0;
        double dx = maxX - minX, dy = maxY - minY, dz = maxZ - minZ;
        double scale = 1.0 / (0.5 * Math.Sqrt(dx * dx + dy * dy + dz * dz));
        if (scale < 1e-12) scale = 1.0;

        // --- 2. Строим НОВЫЙ центрированный+масштабированный меш (double -> float один раз) ---
        _triangles = new List<Triangle>(triangles.Count);
        foreach (var t in triangles)
        {
            var v1 = new Vertex((t.V1.X - cx) * scale, (t.V1.Y - cy) * scale, (t.V1.Z - cz) * scale);
            var v2 = new Vertex((t.V2.X - cx) * scale, (t.V2.Y - cy) * scale, (t.V2.Z - cz) * scale);
            var v3 = new Vertex((t.V3.X - cx) * scale, (t.V3.Y - cy) * scale, (t.V3.Z - cz) * scale);
            // Нормаль не меняется: равномерный масштаб + параллельный перенос не влияют на направление
            _triangles.Add(new Triangle(v1, v2, v3, t.Normal));
        }

        // --- 3. Бокс в нормализованных координатах (~[-1, 1]) ---
        _bboxMin = new Vector3((float)((minX - cx) * scale), (float)((minY - cy) * scale), (float)((minZ - cz) * scale));
        _bboxMax = new Vector3((float)((maxX - cx) * scale), (float)((maxY - cy) * scale), (float)((maxZ - cz) * scale));
    }

    public byte[] Render(Camera cam, Light light, IReflectionModel model, int width, int height)
    {
        byte[] pixels = new byte[width * height * 3];
        var bgColor = new byte[] { 30, 30, 40 };

        int totalRows = height;
        int completed = 0;
        var lockObj = new object();

        Parallel.For(0, height, y =>
        {
            for (int x = 0; x < width; x++)
            {
                var ray = cam.GetRay(x, y, width, height);
                int idx = (y * width + x) * 3;

                if (IntersectScene(ray, out var n))
                {
                    var viewDir = Vector3.Normalize(-ray.Direction);
                    var color = model.Shade(n, viewDir, light.Direction, light.Color, light.Intensity);
                    pixels[idx] = Clamp(color.X);
                    pixels[idx + 1] = Clamp(color.Y);
                    pixels[idx + 2] = Clamp(color.Z);
                }
                else
                {
                    pixels[idx] = bgColor[0];
                    pixels[idx + 1] = bgColor[1];
                    pixels[idx + 2] = bgColor[2];
                }
            }

            int done = Interlocked.Increment(ref completed);
            if (done % 20 == 0 || done == totalRows)
                lock (lockObj)
                {
                    Console.SetCursorPosition(0, Console.CursorTop);
                    Console.Write($"[4] Рендеринг: {done}/{totalRows} строк ({100 * done / totalRows}%)");
                }
        });
        Console.WriteLine();
        return pixels;
    }

    private bool IntersectScene(Ray ray, out Vector3 hitNormal)
    {
        hitNormal = Vector3.Zero;
        if (!IntersectBox(ray, _bboxMin, _bboxMax, out _, out float tmax) || tmax < 0)
            return false;

        float hitT = float.MaxValue;
        bool hit = false;
        foreach (var tri in _triangles)
        {
            if (IntersectTriangle(ray, tri, out float t, out Vector3 n) && t > 0 && t < hitT)
            {
                hitT = t; hitNormal = n; hit = true;
            }
        }
        return hit;
    }

    // Мёллер–Трамбор
    private static bool IntersectTriangle(Ray ray, Triangle tri, out float t, out Vector3 normal)
    {
        t = 0; normal = Vector3.Zero;
        var v0 = new Vector3((float)tri.V1.X, (float)tri.V1.Y, (float)tri.V1.Z);
        var v1 = new Vector3((float)tri.V2.X, (float)tri.V2.Y, (float)tri.V2.Z);
        var v2 = new Vector3((float)tri.V3.X, (float)tri.V3.Y, (float)tri.V3.Z);

        var e1 = v1 - v0;
        var e2 = v2 - v0;
        var h = Vector3.Cross(ray.Direction, e2);
        float a = Vector3.Dot(e1, h);
        if (MathF.Abs(a) < 1e-7f) return false;

        float f = 1f / a;
        var s = ray.Origin - v0;
        float u = f * Vector3.Dot(s, h);
        if (u < 0 || u > 1) return false;

        var q = Vector3.Cross(s, e1);
        float v = f * Vector3.Dot(ray.Direction, q);
        if (v < 0 || u + v > 1) return false;

        t = f * Vector3.Dot(e2, q);
        if (t <= 1e-5f) return false;

        normal = Vector3.Normalize(Vector3.Cross(e1, e2));
        if (Vector3.Dot(normal, ray.Direction) > 0) normal = -normal; // двусторонняя подсветка
        return true;
    }

    private static bool IntersectBox(Ray r, Vector3 mn, Vector3 mx, out float tmin, out float tmax)
    {
        float t1 = (mn.X - r.Origin.X) / r.Direction.X;
        float t2 = (mx.X - r.Origin.X) / r.Direction.X;
        tmin = MathF.Min(t1, t2); tmax = MathF.Max(t1, t2);

        float t3 = (mn.Y - r.Origin.Y) / r.Direction.Y;
        float t4 = (mx.Y - r.Origin.Y) / r.Direction.Y;
        tmin = MathF.Max(tmin, MathF.Min(t3, t4));
        tmax = MathF.Min(tmax, MathF.Max(t3, t4));

        float t5 = (mn.Z - r.Origin.Z) / r.Direction.Z;
        float t6 = (mx.Z - r.Origin.Z) / r.Direction.Z;
        tmin = MathF.Max(tmin, MathF.Min(t5, t6));
        tmax = MathF.Min(tmax, MathF.Max(t5, t6));
        return tmax >= MathF.Max(0, tmin);
    }

    private static byte Clamp(float v) => (byte)Math.Clamp(v * 255f, 0, 255);
}