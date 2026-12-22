// Core/MeshBuilder.cs
// SRP: только конвертация из DM в контейнер треугольников
// Работает с памятью, ничего не пишет на диск
public class MeshBuilder
{
    // Возвращает контейнер List<Triangle> — point polygon в memory
    public List<Triangle> BuildFromDepthMap(DepthMap dm)
    {
        var triangles = new List<Triangle>();

        for (int y = 0; y < dm.Height - 1; y++)
        {
            for (int x = 0; x < dm.Width - 1; x++)
            {
                double d00 = dm.Data[y, x];
                double d10 = dm.Data[y, x + 1];
                double d01 = dm.Data[y + 1, x];
                double d11 = dm.Data[y + 1, x + 1];

                // Значение 0 — область, не соответствующая объекту
                if (d00 == 0 || d10 == 0 || d01 == 0 || d11 == 0)
                    continue;

                // Вершины (x, y, depth). Y инвертируем для корректной ориентации
                var v1 = new Vertex(x, -y, d00);
                var v2 = new Vertex(x + 1, -y, d10);
                var v3 = new Vertex(x, -(y + 1), d01);
                var v4 = new Vertex(x + 1, -(y + 1), d11);

                // Два треугольника на ячейку (point polygon)
                triangles.Add(CreateTriangle(v1, v2, v3));
                triangles.Add(CreateTriangle(v2, v4, v3));
            }
        }

        return triangles;
    }

    private Triangle CreateTriangle(Vertex v1, Vertex v2, Vertex v3)
    {
        // Векторное произведение для расчёта нормали
        double ax = v2.X - v1.X, ay = v2.Y - v1.Y, az = v2.Z - v1.Z;
        double bx = v3.X - v1.X, by = v3.Y - v1.Y, bz = v3.Z - v1.Z;

        double nx = ay * bz - az * by;
        double ny = az * bx - ax * bz;
        double nz = ax * by - ay * bx;

        // Нормализация
        double len = Math.Sqrt(nx * nx + ny * ny + nz * nz);
        if (len > 0)
        {
            nx /= len; ny /= len; nz /= len;
        }

        return new Triangle(v1, v2, v3, new Normal(nx, ny, nz));
    }
}