using System;
using System.Collections.Generic;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Common.Input;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

public sealed class OpenGLVisualizer : GameWindow
{
    // УБРАНО слово 'core' и 'layout' для совместимости с драйверами AMD
    private const string VertexSource = @"#version 330
in vec3 aPosition;
in vec3 aNormal;

uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

out vec3 vNormal;
out vec3 vFragPos;

void main()
{
    vec4 world = uModel * vec4(aPosition, 1.0);
    vFragPos = world.xyz;
    vNormal = mat3(uModel) * aNormal;
    gl_Position = uProjection * uView * world;
}";

    private const string FragmentSource = @"#version 330
in vec3 vNormal;
in vec3 vFragPos;

uniform vec3 uLightDir;
uniform vec3 uViewPos;
uniform vec3 uColor;

out vec4 FragColor;

void main()
{
    vec3 n = normalize(vNormal);
    if (!gl_FrontFacing) n = -n;

    vec3 l = normalize(uLightDir);
    float diffuse = max(dot(n, l), 0.0);

    vec3 viewDir = normalize(uViewPos - vFragPos);
    vec3 halfDir = normalize(l + viewDir);
    float specular = pow(max(dot(n, halfDir), 0.0), 32.0) * 0.25;

    vec3 color = 0.25 * uColor + 0.80 * diffuse * uColor + vec3(specular);
    FragColor = vec4(color, 1.0);
}";

    private readonly IReadOnlyList<Triangle> _triangles;
    private Shader _shader = null!;
    private MeshBuffer _mesh = null!;
    private Matrix4 _projection;

    private float _yaw = MathHelper.DegreesToRadians(35f);
    private float _pitch = MathHelper.DegreesToRadians(25f);
    private float _distance = 3.0f;
    private bool _dragging;
    private bool _wireframe;
    private bool _autoRotate;

    public OpenGLVisualizer(IReadOnlyList<Triangle> triangles)
        : base(
            GameWindowSettings.Default,
            new NativeWindowSettings
            {
                ClientSize = new Vector2i(1024, 768), // Если ошибка, замени на Size = new Vector2i(1024, 768)
                Title = "ЛР3, вариант 11 — карта глубины → STL",
                API = ContextAPI.OpenGL,
                Profile = ContextProfile.Core,
                APIVersion = new Version(3, 3),
                Flags = ContextFlags.ForwardCompatible
            })
    {
        _triangles = triangles;
    }

    protected override void OnLoad()
    {
        base.OnLoad();

        GL.ClearColor(0.12f, 0.12f, 0.16f, 1.0f);
        GL.Enable(EnableCap.DepthTest);
        VSync = VSyncMode.On;

        _shader = new Shader(VertexSource, FragmentSource);
        _mesh = new MeshBuffer(_triangles);
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
        float aspect = FramebufferSize.Y == 0 ? 1f : FramebufferSize.X / (float)FramebufferSize.Y;
        _projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.DegreesToRadians(45f), aspect, 0.01f, 100f);
    }

    protected override void OnUpdateFrame(FrameEventArgs args)
    {
        base.OnUpdateFrame(args);
        if (_autoRotate) _yaw += (float)(args.Time * 0.6);
        if (KeyboardState.IsKeyDown(Keys.Escape)) Close();
    }

    protected override void OnRenderFrame(FrameEventArgs args)
    {
        base.OnRenderFrame(args);

        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

        // Используем TriangleFace вместо устаревшего MaterialFace
        GL.PolygonMode(TriangleFace.FrontAndBack, _wireframe ? PolygonMode.Line : PolygonMode.Fill);

        Matrix4 model = Matrix4.CreateScale(1.0f / _mesh.Radius);

        Vector3 eye = new Vector3(
            _distance * MathF.Cos(_pitch) * MathF.Sin(_yaw),
            _distance * MathF.Sin(_pitch),
            _distance * MathF.Cos(_pitch) * MathF.Cos(_yaw));

        Matrix4 view = Matrix4.LookAt(eye, Vector3.Zero, Vector3.UnitY);

        _shader.Use();
        _shader.SetMatrix4("uModel", model);
        _shader.SetMatrix4("uView", view);
        _shader.SetMatrix4("uProjection", _projection);
        _shader.SetVector3("uLightDir", Vector3.Normalize(new Vector3(0.5f, 0.8f, 1.0f)));
        _shader.SetVector3("uViewPos", eye);
        _shader.SetVector3("uColor", new Vector3(0.75f, 0.78f, 0.85f));

        _mesh.Draw();
        SwapBuffers();
    }

    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButton.Left) _dragging = true;
    }

    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == MouseButton.Left) _dragging = false;
    }

    protected override void OnMouseMove(MouseMoveEventArgs e)
    {
        base.OnMouseMove(e);
        if (!_dragging) return;
        _yaw += e.DeltaX * 0.01f;
        _pitch = Math.Clamp(_pitch + e.DeltaY * 0.01f, -1.5f, 1.5f);
    }

    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        _distance = Math.Clamp(_distance - e.OffsetY * 0.25f, 0.3f, 40f);
    }

    protected override void OnKeyDown(KeyboardKeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.Key)
        {
            case Keys.W: _wireframe = !_wireframe; break;
            case Keys.Space: _autoRotate = !_autoRotate; break;
            case Keys.R:
                _yaw = MathHelper.DegreesToRadians(35f);
                _pitch = MathHelper.DegreesToRadians(25f);
                _distance = 3.0f;
                break;
        }
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        _mesh?.Dispose();
        _shader?.Dispose();
    }
}