using System;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

public class CanvasWindow : GameWindow
{
    private readonly byte[] _pixels;
    private readonly int _width, _height;
    private int _texture;
    private int _shader;
    private int _vao, _vbo;

    public CanvasWindow(byte[] pixels, int width, int height)
        : base(GameWindowSettings.Default, new NativeWindowSettings
        {
            ClientSize = new Vector2i(width, height),
            Title = "ЛР4 — Ray Tracer (ESC — выход)",
            API = ContextAPI.OpenGL,
            Profile = ContextProfile.Core,
            APIVersion = new Version(3, 3),
            Flags = ContextFlags.ForwardCompatible
        })
    {
        _pixels = pixels;
        _width = width;
        _height = height;
    }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.1f, 0.1f, 0.1f, 1.0f);
        VSync = VSyncMode.On;

        // Создаем шейдер
        int vs = CompileShader(ShaderType.VertexShader, @"#version 330
            layout(location = 0) in vec2 aPos;
            layout(location = 1) in vec2 aTexCoord;
            out vec2 TexCoord;
            void main() {
                gl_Position = vec4(aPos, 0.0, 1.0);
                TexCoord = aTexCoord;
            }");

        int fs = CompileShader(ShaderType.FragmentShader, @"#version 330
            in vec2 TexCoord;
            uniform sampler2D tex;
            out vec4 FragColor;
            void main() {
                FragColor = texture(tex, TexCoord);
            }");

        _shader = GL.CreateProgram();
        GL.AttachShader(_shader, vs);
        GL.AttachShader(_shader, fs);
        GL.LinkProgram(_shader);
        GL.DeleteShader(vs);
        GL.DeleteShader(fs);

        // Создаем VBO с вершинами и текстурными координатами
        float[] vertices = {
            // Позиции (x, y)    // Текстурные координаты (u, v)
            -1.0f, -1.0f,        0.0f, 0.0f,   // Нижний левый
             1.0f, -1.0f,        1.0f, 0.0f,   // Нижний правый
             1.0f,  1.0f,        1.0f, 1.0f,   // Верхний правый
            -1.0f, -1.0f,        0.0f, 0.0f,   // Нижний левый
             1.0f,  1.0f,        1.0f, 1.0f,   // Верхний правый
            -1.0f,  1.0f,        0.0f, 1.0f    // Верхний левый
        };

        _vao = GL.GenVertexArray();
        GL.BindVertexArray(_vao);

        _vbo = GL.GenBuffer();
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices, BufferUsageHint.StaticDraw);

        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 0);

        GL.EnableVertexAttribArray(1);
        GL.VertexAttribPointer(1, 2, VertexAttribPointerType.Float, false, 4 * sizeof(float), 2 * sizeof(float));

        GL.BindVertexArray(0);

        // Загружаем текстуру
        _texture = GL.GenTexture();
        GL.BindTexture(TextureTarget.Texture2D, _texture);

        unsafe
        {
            fixed (byte* ptr = _pixels)
            {
                GL.TexImage2D(
                    TextureTarget.Texture2D,
                    0,
                    PixelInternalFormat.Rgb,
                    _width,
                    _height,
                    0,
                    PixelFormat.Rgb,
                    PixelType.UnsignedByte,
                    (IntPtr)ptr);
            }
        }

        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMinFilter, (int)TextureMinFilter.Nearest);
        GL.TexParameter(TextureTarget.Texture2D, TextureParameterName.TextureMagFilter, (int)TextureMagFilter.Nearest);
        GL.BindTexture(TextureTarget.Texture2D, 0);

        Console.WriteLine($"[Canvas] Окно создано: {_width}x{_height}, текстура загружена");
    }

    private static int CompileShader(ShaderType type, string source)
    {
        int id = GL.CreateShader(type);
        GL.ShaderSource(id, source);
        GL.CompileShader(id);
        GL.GetShader(id, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0)
        {
            string log = GL.GetShaderInfoLog(id);
            GL.DeleteShader(id);
            throw new Exception($"Ошибка компиляции шейдера {type}:\n{log}");
        }
        return id;
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        GL.UseProgram(_shader);
        GL.ActiveTexture(TextureUnit.Texture0);
        GL.BindTexture(TextureTarget.Texture2D, _texture);
        GL.Uniform1(GL.GetUniformLocation(_shader, "tex"), 0);

        GL.BindVertexArray(_vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 6);
        GL.BindVertexArray(0);

        SwapBuffers();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Key == Keys.Escape) Close();
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        GL.DeleteTexture(_texture);
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
        GL.DeleteProgram(_shader);
    }
}