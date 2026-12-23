using System.Collections.Generic;
using AutomaticChiselling;
public class UploadTest : IShapeGenerator
{
    public string Name => "Upload test";
    public string Description => "Test";
    public ShapeParameter[] Parameters => new ShapeParameter[0];
    public GeneratedShape Generate(Dictionary<string, object> p) { var s = GeneratedShape.Sparse(); s.FillBox(0, 0, 0, 16, 16, 16, 1); return s; }
}
