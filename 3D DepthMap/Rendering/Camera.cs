using System.Numerics;

public class Camera
{
    public Vector3 Position { get; }
    public Vector3 Forward { get; }
    public Vector3 Right { get; }
    public Vector3 Up { get; }
    public float FovRadians { get; }
    public bool IsPerspective { get; }

    public Camera(CameraConfig cfg)
    {
        Position = ToVec3(cfg.Position);
        var target = ToVec3(cfg.Target);
        var up = ToVec3(cfg.Up);
        Forward = Vector3.Normalize(target - Position);
        Right = Vector3.Normalize(Vector3.Cross(Forward, up));
        Up = Vector3.Cross(Right, Forward);
        FovRadians = cfg.Fov * MathF.PI / 180f;
        IsPerspective = cfg.Projection == "perspective";
    }

    // Генерирует луч для пикселя (px, py) на изображении width x height
    public Ray GetRay(int px, int py, int width, int height)
    {
        float aspect = (float)width / height;
        float u = (2f * (px + 0.5f) / width - 1f) * aspect;
        float v = 1f - 2f * (py + 0.5f) / height;

        if (IsPerspective)
        {
            float scale = MathF.Tan(FovRadians * 0.5f);
            u *= scale;
            v *= scale;
            var dir = Vector3.Normalize(Forward + Right * u + Up * v);
            return new Ray(Position, dir);
        }
        else
        {
            // Ортографическая проекция
            var origin = Position + Right * u * 100f + Up * v * 100f;
            return new Ray(origin, Forward);
        }
    }

    private static Vector3 ToVec3(float[] a) => new(a[0], a[1], a[2]);
}

public readonly struct Ray
{
    public readonly Vector3 Origin;
    public readonly Vector3 Direction;
    public Ray(Vector3 origin, Vector3 direction) { Origin = origin; Direction = direction; }
    public Vector3 At(float t) => Origin + Direction * t;
}