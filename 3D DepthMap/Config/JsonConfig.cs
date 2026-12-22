using System.Text.Json;
using System.Text.Json.Serialization;

public class JsonConfig
{
    [JsonPropertyName("input")]
    public InputConfig Input { get; set; } = new();

    [JsonPropertyName("output")]
    public OutputConfig Output { get; set; } = new();

    [JsonPropertyName("reflection_model")]
    public ReflectionModelConfig ReflectionModel { get; set; } = new();

    [JsonPropertyName("light")]
    public LightConfig Light { get; set; } = new();

    [JsonPropertyName("camera")]
    public CameraConfig Camera { get; set; } = new();

    public static JsonConfig Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<JsonConfig>(json)
               ?? throw new InvalidDataException("Не удалось прочитать JSON");
    }
}

public class InputConfig
{
    [JsonPropertyName("file_name")] public string FileName { get; set; } = "DepthMap_11.dat";
}

public class OutputConfig
{
    [JsonPropertyName("file_name")] public string FileName { get; set; } = "result.bmp";
    [JsonPropertyName("width")] public int Width { get; set; } = 640;
    [JsonPropertyName("height")] public int Height { get; set; } = 480;
    [JsonPropertyName("format")] public string Format { get; set; } = "stl"; // stl | obj | ply
}

public class ReflectionModelConfig
{
    [JsonPropertyName("type")] public string Type { get; set; } = "phong"; // lambert | phong | oren-nayar
    [JsonPropertyName("ka")] public float Ka { get; set; } = 0.1f;
    [JsonPropertyName("kd")] public float Kd { get; set; } = 0.7f;
    [JsonPropertyName("ks")] public float Ks { get; set; } = 0.4f;
    [JsonPropertyName("shininess")] public float Shininess { get; set; } = 32f;
    [JsonPropertyName("roughness")] public float Roughness { get; set; } = 0.5f; // для Орена-Найара
}

public class LightConfig
{
    [JsonPropertyName("direction")] public float[] Direction { get; set; } = new[] { 0.5f, 0.8f, 1.0f };
    [JsonPropertyName("intensity")] public float Intensity { get; set; } = 1.0f;
    [JsonPropertyName("color")] public float[] Color { get; set; } = new[] { 1.0f, 1.0f, 1.0f };
    [JsonPropertyName("ambient")] public float Ambient { get; set; } = 0.15f;
}

public class CameraConfig
{
    [JsonPropertyName("position")] public float[] Position { get; set; } = new[] { 0f, 0f, 300f };
    [JsonPropertyName("target")] public float[] Target { get; set; } = new[] { 0f, 0f, 0f };
    [JsonPropertyName("up")] public float[] Up { get; set; } = new[] { 0f, 1f, 0f };
    [JsonPropertyName("fov")] public float Fov { get; set; } = 45f;
    [JsonPropertyName("projection")] public string Projection { get; set; } = "perspective"; // perspective | orthographic
}