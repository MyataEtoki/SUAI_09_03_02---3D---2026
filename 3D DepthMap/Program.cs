using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        string inputPath = args.Length > 0 ? args[0] : "DepthMap_11.dat";
        string outputPath = args.Length > 1 ? args[1] : "Result.stl";

        try
        {
            var sw = Stopwatch.StartNew();

            // 1. File -> Memory (аналог fread, один проход, без потоков)
            byte[] raw = new FileReader().ReadToMemory(inputPath);
            Console.WriteLine($"[1] Считано байт: {raw.Length} ({sw.ElapsedMilliseconds} мс)");

            // 2. Memory -> DepthMap (валидация внутри, при неверных данных — сразу исключение)
            DepthMap dm = DepthMap.FromMemory(raw);
            Console.WriteLine($"[2] Карта глубины: {dm.Width}x{dm.Height} ({sw.ElapsedMilliseconds} мс)");

            // 3. DepthMap -> PointPolygon (контейнер в памяти, строится ОДИН раз)
            List<Triangle> pointPolygon = new MeshBuilder().BuildFromDepthMap(dm);
            Console.WriteLine($"[3] Треугольников: {pointPolygon.Count} ({sw.ElapsedMilliseconds} мс)");

            if (pointPolygon.Count == 0)
                throw new InvalidDataException("Оболочка пуста: все значения глубины равны нулю.");

            // 4. PointPolygon -> .stl (ASCII)
            new StlExporter().Export(pointPolygon, outputPath);
            Console.WriteLine($"[4] Экспорт: {Path.GetFullPath(outputPath)} ({sw.ElapsedMilliseconds} мс)");

            // 5. Тот же контейнер -> визуализация (повторной обработки карты нет)
            using (var viz = new OpenGLVisualizer(pointPolygon))
                viz.Run();

            return 0;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ОШИБКА: " + ex.Message);
            Console.ResetColor();
            return 1;
        }
    }
}