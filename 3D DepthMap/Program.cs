using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;

class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        string configPath = args.Length > 0 ? args[0] : "config.json";

        try
        {
            var sw = Stopwatch.StartNew();

            // 1. Читаем конфигурацию
            var cfg = JsonConfig.Load(configPath);
            Console.WriteLine($"[1] Конфиг загружен: модель={cfg.ReflectionModel.Type}, " +
                              $"выход={cfg.Output.Width}x{cfg.Output.Height}");

            // 2. Читаем карту глубины
            byte[] raw = new FileReader().ReadToMemory(cfg.Input.FileName);
            DepthMap dm = DepthMap.FromMemory(raw);
            Console.WriteLine($"[2] Карта глубины: {dm.Width}x{dm.Height} ({sw.ElapsedMilliseconds} мс)");

            // 3. Строим меш
            List<Triangle> mesh = new MeshBuilder().BuildFromDepthMap(dm);
            Console.WriteLine($"[3] Треугольников: {mesh.Count} ({sw.ElapsedMilliseconds} мс)");

            if (mesh.Count == 0) throw new InvalidOperationException("Меш пуст");

            // 4. Настраиваем сцену
            var camera = new Camera(cfg.Camera);
            var light = new Light(cfg.Light);
            Vector3 baseColor = new Vector3(0.85f, 0.82f, 0.75f);
            var model = ReflectionModelFactory.Create(cfg.ReflectionModel, cfg.Light.Ambient, baseColor);

            // 5. Рендерим попиксельно
            Console.WriteLine($"[4] Рендеринг ({cfg.ReflectionModel.Type})...");
            var tracer = new RayTracer(mesh);
            byte[] pixels = tracer.Render(camera, light, model, cfg.Output.Width, cfg.Output.Height);
            Console.WriteLine($"[4] Отрендерено за {sw.ElapsedMilliseconds} мс");

            // 6. Сохраняем в BMP
            BmpWriter.Write(cfg.Output.FileName, pixels, cfg.Output.Width, cfg.Output.Height);
            Console.WriteLine($"[5] BMP сохранён: {System.IO.Path.GetFullPath(cfg.Output.FileName)}");

            // 7. Экспорт оболочки в выбранный формат
            string shellFileName = Path.GetFileNameWithoutExtension(cfg.Output.FileName) + "." + cfg.Output.Format;
            var exporter = ShellExporterFactory.Create(cfg.Output.Format);
            exporter.Export(mesh, shellFileName); // mesh — исходный, не нормализованный!
            Console.WriteLine($"[6] Оболочка экспортирована: {Path.GetFullPath(shellFileName)} (формат {cfg.Output.Format})");

            // 8. Показываем на экране
            using var canvas = new CanvasWindow(pixels, cfg.Output.Width, cfg.Output.Height);
            canvas.Run();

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