// Core/DepthMap.cs
// Контейнер, хранит данные в памяти как double[,]
public class DepthMap
{
    public int Height { get; }
    public int Width { get; }
    public double[,] Data { get; }

    public DepthMap(int height, int width, double[,] data)
    {
        Height = height;
        Width = width;
        Data = data;
    }

    // Фабричный метод: создаёт DM из byte[] (memory)
    // Один поток, без дублирования
    public static DepthMap FromMemory(byte[] memory)
    {
        using var ms = new MemoryStream(memory);
        using var reader = new BinaryReader(ms);

        // Height и Width записаны как double (8 байт каждое)
        int height = (int)reader.ReadDouble(); // 480.0
        int width = (int)reader.ReadDouble();  // 640.0

        // Валидация размера
        long expectedSize = 16 + (long)height * width * 8;
        if (memory.Length != expectedSize)
            throw new InvalidDataException(
                $"Размер файла не соответствует карте глубины. Ожидалось {expectedSize}, получено {memory.Length}");

        var data = new double[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                data[y, x] = reader.ReadDouble();
            }
        }

        return new DepthMap(height, width, data);
    }
}