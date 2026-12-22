// Models/Vertex.cs
// На входе и выходе double (8 байт) — как просил препод
public struct Vertex
{
    public double X { get; }
    public double Y { get; }
    public double Z { get; }

    public Vertex(double x, double y, double z)
    {
        X = x; Y = y; Z = z;
    }
}
