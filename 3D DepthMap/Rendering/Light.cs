using System.Numerics;

public class Light
{
    public Vector3 Direction { get; }  // направление   источнику (нормализованное)
    public Vector3 Color { get; }
    public float Intensity { get; }
    public float Ambient { get; }

    public Light(LightConfig cfg)
    {
        var d = new Vector3(cfg.Direction[0], cfg.Direction[1], cfg.Direction[2]);
        Direction = Vector3.Normalize(d);
        Color = new Vector3(cfg.Color[0], cfg.Color[1], cfg.Color[2]);
        Intensity = cfg.Intensity;
        Ambient = cfg.Ambient;
    }
}