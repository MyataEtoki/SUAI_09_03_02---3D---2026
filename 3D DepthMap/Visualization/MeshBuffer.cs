using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

// Конвертация контейнера PointPolygon (double) в буфер вершин GPU (float).
// Делается ОДИН раз при загрузке, дальше кадр рисуется одним вызовом DrawArrays.
public sealed class MeshBuffer : IDisposable
{
    private readonly int _vao;
    private readonly int _vbo;
    private readonly int _vertexCount;

    public Vector3 Center { get; }   // центр габаритного куба модели
    public float Radius { get; }     // радиус описанной сферы

    public MeshBuffer(IReadOnlyList<Triangle> triangles)
    {
        if (triangles == null || triangles.Count == 0)
            throw new ArgumentException("Контейнер треугольников пуст — нечего визуализировать.");

        // --- 1. Границы считаем в double, чтобы не терять точность исходных данных ---
        double minX = double.MaxValue, minY = double.MaxValue, minZ = double.MaxValue;
        double maxX = double.MinValue, maxY = double.MinValue, maxZ = double.MinValue;

        void Expand(Vertex v)
        {
            if (v.X < minX) minX = v.X; if (v.X > maxX) maxX = v.X;
            if (v.Y < minY) minY = v.Y; if (v.Y > maxY) maxY = v.Y;
            if (v.Z < minZ) minZ = v.Z; if (v.Z > maxZ) maxZ = v.Z;
        }

        foreach (var t in triangles) { Expand(t.V1); Expand(t.V2); Expand(t.V3); }

        double cx = (minX + maxX) / 2.0, cy = (minY + maxY) / 2.0, cz = (minZ + maxZ) / 2.0;
        double dx = maxX - minX, dy = maxY - minY, dz = maxZ - minZ;
        double radius = 0.5 * Math.Sqrt(dx * dx + dy * dy + dz * dz);
        if (radius < 1e-12) radius = 1.0;

        Center = new Vector3((float)cx, (float)cy, (float)cz);
        Radius = (float)radius;

        // --- 2. Единственная точка потери точности double -> float: граница GPU ---
        // Формат вершины: pos(3 float) + normal(3 float) = 24 байта
        _vertexCount = triangles.Count * 3;
        float[] data = new float[_vertexCount * 6];
        int i = 0;

        void Push(Vertex v, Normal n)
        {
            data[i++] = (float)(v.X - cx);   // центрируем сразу, чтобы не гонять большие координаты
            data[i++] = (float)(v.Y - cy);
            data[i++] = (float)(v.Z - cz);
            data[i++] = (float)n.X;
            data[i++] = (float)n.Y;
            data[i++] = (float)n.Z;
        }

        foreach (var t in triangles)
        {
            Push(t.V1, t.Normal);
            Push(t.V2, t.Normal);
            Push(t.V3, t.Normal);
        }

        // --- 3. Загрузка в видеопамять ---
        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        _vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, data.Length * sizeof(float), data, BufferUsageHint.StaticDraw);

        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 0);

        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 6 * sizeof(float), 3 * sizeof(float));

        GL.BindVertexArray(0);
    }

    public void Draw()
    {
        GL.BindVertexArray(_vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, _vertexCount);
        GL.BindVertexArray(0);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
    }
}