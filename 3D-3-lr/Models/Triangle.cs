// Models/Triangle.cs Ч это и есть "point polygon"
public class Triangle
{
    public Vertex V1 { get; }
    public Vertex V2 { get; }
    public Vertex V3 { get; }
    public Normal Normal { get; }

    public Triangle(Vertex v1, Vertex v2, Vertex v3, Normal normal)
    {
        V1 = v1; V2 = v2; V3 = v3;
        Normal = normal;
    }
}