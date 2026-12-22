using System;
using System.Numerics;

public interface IReflectionModel
{
    Vector3 Shade(Vector3 normal, Vector3 viewDir, Vector3 lightDir, Vector3 lightColor, float intensity);
}

// === 1. Модель Ламберта (диффузное отражение) ===
public class LambertModel : IReflectionModel
{
    private readonly float _kd;
    private readonly float _ka;
    private readonly float _ambient;
    private readonly Vector3 _baseColor;

    public LambertModel(ReflectionModelConfig cfg, float ambient, Vector3 baseColor)
    {
        _kd = cfg.Kd; _ka = cfg.Ka; _ambient = ambient; _baseColor = baseColor;
    }

    public Vector3 Shade(Vector3 n, Vector3 v, Vector3 l, Vector3 lc, float intensity)
    {
        float ndotl = MathF.Max(0, Vector3.Dot(n, l));
        var diffuse = _baseColor * _kd * lc * intensity * ndotl;
        var ambient = _baseColor * _ka * _ambient;
        return ambient + diffuse;
    }
}

// === 2. Модель Фонга (диффузное + зеркальное) ===
public class PhongModel : IReflectionModel
{
    private readonly float _kd, _ks, _ka, _ambient, _shininess;
    private readonly Vector3 _baseColor;

    public PhongModel(ReflectionModelConfig cfg, float ambient, Vector3 baseColor)
    {
        _kd = cfg.Kd; _ks = cfg.Ks; _ka = cfg.Ka;
        _ambient = ambient; _shininess = cfg.Shininess; _baseColor = baseColor;
    }

    public Vector3 Shade(Vector3 n, Vector3 v, Vector3 l, Vector3 lc, float intensity)
    {
        float ndotl = MathF.Max(0, Vector3.Dot(n, l));
        // R = 2(N·L)N - L (отражённый луч)
        var r = 2f * ndotl * n - l;
        float rdotv = MathF.Max(0, Vector3.Dot(r, v));
        float specular = MathF.Pow(rdotv, _shininess);

        var ambient = _baseColor * _ka * _ambient;
        var diffuse = _baseColor * _kd * lc * intensity * ndotl;
        var spec = lc * _ks * intensity * specular;
        return ambient + diffuse + spec;
    }
}

// === 3. Модель Орена-Найара (шероховатое диффузное) ===
public class OrenNayarModel : IReflectionModel
{
    private readonly float _kd, _ka, _ambient;
    private readonly float _a, _b; // коэффициенты от шероховатости
    private readonly Vector3 _baseColor;

    public OrenNayarModel(ReflectionModelConfig cfg, float ambient, Vector3 baseColor)
    {
        _kd = cfg.Kd; _ka = cfg.Ka; _ambient = ambient; _baseColor = baseColor;
        float sigma = cfg.Roughness; // в радианах
        float sigma2 = sigma * sigma;
        _a = 1f - 0.5f * sigma2 / (sigma2 + 0.33f);
        _b = 0.45f * sigma2 / (sigma2 + 0.09f);
    }

    public Vector3 Shade(Vector3 n, Vector3 v, Vector3 l, Vector3 lc, float intensity)
    {
        float ndotl = MathF.Max(0, Vector3.Dot(n, l));
        float ndotv = MathF.Max(0, Vector3.Dot(n, v));

        if (ndotl <= 0) return _baseColor * _ka * _ambient;

        // Углы θ_i и θ_r
        float thetaI = MathF.Acos(MathF.Min(1, ndotl));
        float thetaR = MathF.Acos(MathF.Min(1, ndotv));

        float alpha = MathF.Max(thetaI, thetaR);
        float beta = MathF.Min(thetaI, thetaR);

        // Азимутальная разница — проецируем L и V на плоскость, перпендикулярную N
        var vProj = Vector3.Normalize(v - n * ndotv);
        var lProj = Vector3.Normalize(l - n * ndotl);
        float cosPhiDiff = MathF.Max(0, Vector3.Dot(vProj, lProj));

        float sinAlpha = MathF.Sin(alpha);
        float tanBeta = MathF.Tan(beta);

        float factor = _a + _b * cosPhiDiff * sinAlpha * tanBeta;
        var diffuse = _baseColor * _kd * lc * intensity * ndotl * factor / MathF.PI;
        var ambient = _baseColor * _ka * _ambient;
        return ambient + diffuse;
    }
}

public static class ReflectionModelFactory
{
    public static IReflectionModel Create(ReflectionModelConfig cfg, float ambient, Vector3 baseColor)
    {
        return cfg.Type.ToLowerInvariant() switch
        {
            "lambert" => new LambertModel(cfg, ambient, baseColor),
            "phong" => new PhongModel(cfg, ambient, baseColor),
            "oren-nayar" or "orennayar" => new OrenNayarModel(cfg, ambient, baseColor),
            _ => throw new ArgumentException($"Неизвестная модель: {cfg.Type}")
        };
    }
}