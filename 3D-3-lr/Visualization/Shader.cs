using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

public sealed class Shader : IDisposable
{
    public int Handle { get; }

    public Shader(string vertexSource, string fragmentSource)
    {
        // ƒиагностика
        Console.WriteLine($"[OpenGL] Version: {GL.GetString(StringName.Version)}");
        Console.WriteLine($"[OpenGL] GLSL: {GL.GetString(StringName.ShadingLanguageVersion)}");

        int vertex = Compile(ShaderType.VertexShader, vertexSource);
        int fragment = Compile(ShaderType.FragmentShader, fragmentSource);

        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vertex);
        GL.AttachShader(Handle, fragment);

        // явно прив€зываем атрибуты к location 0 и 1 (на случай, если layout не сработает)
        GL.BindAttribLocation(Handle, 0, "aPosition");
        GL.BindAttribLocation(Handle, 1, "aNormal");

        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int linked);
        if (linked == 0)
            throw new InvalidOperationException("ќшибка линковки шейдера: " + GL.GetProgramInfoLog(Handle));

        GL.DetachShader(Handle, vertex);
        GL.DetachShader(Handle, fragment);
        GL.DeleteShader(vertex);
        GL.DeleteShader(fragment);
    }

    private static int Compile(ShaderType type, string source)
    {
        int id = GL.CreateShader(type);
        GL.ShaderSource(id, source);
        GL.CompileShader(id);

        GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0)
        {
            string log = GL.GetShaderInfoLog(id);
            GL.DeleteShader(id);
            throw new InvalidOperationException($"ќшибка компил€ции {type}:\n{log}");
        }

        return id;
    }

    public void Use() => GL.UseProgram(Handle);

    public void SetMatrix4(string name, Matrix4 value)
        => GL.UniformMatrix4(GL.GetUniformLocation(Handle, name), false, ref value);

    public void SetVector3(string name, Vector3 value)
        => GL.Uniform3(GL.GetUniformLocation(Handle, name), ref value);

    public void Dispose() => GL.DeleteProgram(Handle);
}