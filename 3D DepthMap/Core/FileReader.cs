// Core/FileReader.cs
// Отвечает за чтение .dat в byte[] (memory)
public class FileReader
{
    public byte[] ReadToMemory(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        // Если в fread заходит что-то другое - ошибка
        // Проверяем минимальный размер: 8 (Height) + 8 (Width) + хотя бы 8 (один double)
        var fileInfo = new FileInfo(filePath);
        if (fileInfo.Length < 24)
            throw new InvalidDataException("Файл повреждён: размер меньше минимального");

        return File.ReadAllBytes(filePath);
    }
}