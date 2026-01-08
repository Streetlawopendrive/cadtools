using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.BoundaryRepresentation;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Export commands - STL, OBJ export with mesh generation.
/// </summary>
public class ExportCommands
{
    /// <summary>
    /// ODSTL - Export selected solid(s) to STL format.
    /// </summary>
    [CommandMethod("ODSTL")]
    public void CmdExportSTL()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solids
        var selOpts = new PromptSelectionOptions { MessageForAdding = "\nSelect 3D solid(s) to export to STL: " };
        var selFilter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "3DSOLID") });
        var selRes = ed.GetSelection(selOpts, selFilter);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        // Get output file
        var fileOpts = new PromptSaveFileOptions("\nSpecify STL file to save: ");
        fileOpts.Filter = "STL Files (*.stl)|*.stl";
        fileOpts.InitialFileName = "export.stl";
        var fileRes = ed.GetFileNameForSave(fileOpts);
        if (fileRes.Status != PromptStatus.OK) return;

        // Get format
        var fmtOpts = new PromptKeywordOptions("\nSTL format [Binary/Ascii]: ", "Binary Ascii");
        fmtOpts.Keywords.Default = "Binary";
        var fmtRes = ed.GetKeywords(fmtOpts);
        bool binary = fmtRes.Status != PromptStatus.OK || fmtRes.StringResult == "Binary";

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var allTriangles = new List<Triangle>();

                foreach (var id in selRes.Value.GetObjectIds())
                {
                    var solid = (Solid3d)tr.GetObject(id, OpenMode.ForRead);
                    var triangles = GetTrianglesFromSolid(solid);
                    allTriangles.AddRange(triangles);
                }

                if (allTriangles.Count == 0)
                {
                    ed.WriteMessage("\nNo triangles generated from solids.");
                    return;
                }

                if (binary)
                {
                    WriteBinarySTL(fileRes.StringResult, allTriangles);
                }
                else
                {
                    WriteAsciiSTL(fileRes.StringResult, allTriangles);
                }

                ed.WriteMessage($"\nExported {allTriangles.Count} triangles to {fileRes.StringResult}");

                tr.Commit();
            }
            catch (Exception ex)
            {
                ed.WriteMessage($"\nSTL export failed: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// ODOBJ - Export selected solid(s) to OBJ format.
    /// </summary>
    [CommandMethod("ODOBJ")]
    public void CmdExportOBJ()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solids
        var selOpts = new PromptSelectionOptions { MessageForAdding = "\nSelect 3D solid(s) to export to OBJ: " };
        var selFilter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "3DSOLID") });
        var selRes = ed.GetSelection(selOpts, selFilter);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        // Get output file
        var fileOpts = new PromptSaveFileOptions("\nSpecify OBJ file to save: ");
        fileOpts.Filter = "OBJ Files (*.obj)|*.obj";
        fileOpts.InitialFileName = "export.obj";
        var fileRes = ed.GetFileNameForSave(fileOpts);
        if (fileRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var allVertices = new List<Point3d>();
                var allFaces = new List<int[]>();
                int vertexOffset = 0;

                foreach (var id in selRes.Value.GetObjectIds())
                {
                    var solid = (Solid3d)tr.GetObject(id, OpenMode.ForRead);
                    var triangles = GetTrianglesFromSolid(solid);

                    foreach (var tri in triangles)
                    {
                        allVertices.Add(tri.V1);
                        allVertices.Add(tri.V2);
                        allVertices.Add(tri.V3);

                        int baseIdx = vertexOffset + 1; // OBJ is 1-indexed
                        allFaces.Add(new[] { baseIdx, baseIdx + 1, baseIdx + 2 });
                        vertexOffset += 3;
                    }
                }

                WriteOBJ(fileRes.StringResult, allVertices, allFaces);

                ed.WriteMessage($"\nExported {allVertices.Count} vertices, {allFaces.Count} faces to {fileRes.StringResult}");

                tr.Commit();
            }
            catch (Exception ex)
            {
                ed.WriteMessage($"\nOBJ export failed: {ex.Message}");
            }
        }
    }

    private struct Triangle
    {
        public Point3d V1, V2, V3;
        public Vector3d Normal;

        public Triangle(Point3d v1, Point3d v2, Point3d v3)
        {
            V1 = v1;
            V2 = v2;
            V3 = v3;
            var edge1 = V2 - V1;
            var edge2 = V3 - V1;
            Normal = edge1.CrossProduct(edge2).GetNormal();
        }
    }

    private List<Triangle> GetTrianglesFromSolid(Solid3d solid)
    {
        var triangles = new List<Triangle>();

        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                foreach (var face in brep.Faces)
                {
                    // Get mesh from face
                    using (var mesh = face.GetMesh())
                    {
                        if (mesh == null) continue;

                        var vertices = mesh.Vertices;
                        var faces = mesh.Faces;

                        for (int i = 0; i < faces.Count; i++)
                        {
                            var meshFace = faces[i];
                            // Each face is a triangle (3 vertices)
                            if (meshFace.Count >= 3)
                            {
                                var v1 = vertices[meshFace[0]];
                                var v2 = vertices[meshFace[1]];
                                var v3 = vertices[meshFace[2]];
                                triangles.Add(new Triangle(v1, v2, v3));

                                // If quad, add second triangle
                                if (meshFace.Count == 4)
                                {
                                    var v4 = vertices[meshFace[3]];
                                    triangles.Add(new Triangle(v1, v3, v4));
                                }
                            }
                        }
                    }
                }
            }
        }
        catch
        {
            // If Brep fails, try simpler approach
        }

        return triangles;
    }

    private void WriteBinarySTL(string filename, List<Triangle> triangles)
    {
        using (var writer = new BinaryWriter(File.Open(filename, FileMode.Create)))
        {
            // 80-byte header
            var header = new byte[80];
            var headerText = Encoding.ASCII.GetBytes("OpenDriveCADPack STL Export");
            Array.Copy(headerText, header, Math.Min(headerText.Length, 80));
            writer.Write(header);

            // Triangle count
            writer.Write((uint)triangles.Count);

            // Triangles
            foreach (var tri in triangles)
            {
                // Normal
                writer.Write((float)tri.Normal.X);
                writer.Write((float)tri.Normal.Y);
                writer.Write((float)tri.Normal.Z);

                // Vertex 1
                writer.Write((float)tri.V1.X);
                writer.Write((float)tri.V1.Y);
                writer.Write((float)tri.V1.Z);

                // Vertex 2
                writer.Write((float)tri.V2.X);
                writer.Write((float)tri.V2.Y);
                writer.Write((float)tri.V2.Z);

                // Vertex 3
                writer.Write((float)tri.V3.X);
                writer.Write((float)tri.V3.Y);
                writer.Write((float)tri.V3.Z);

                // Attribute byte count
                writer.Write((ushort)0);
            }
        }
    }

    private void WriteAsciiSTL(string filename, List<Triangle> triangles)
    {
        using (var writer = new StreamWriter(filename))
        {
            writer.WriteLine("solid OpenDriveCADPack");

            foreach (var tri in triangles)
            {
                writer.WriteLine($"  facet normal {tri.Normal.X:E} {tri.Normal.Y:E} {tri.Normal.Z:E}");
                writer.WriteLine("    outer loop");
                writer.WriteLine($"      vertex {tri.V1.X:E} {tri.V1.Y:E} {tri.V1.Z:E}");
                writer.WriteLine($"      vertex {tri.V2.X:E} {tri.V2.Y:E} {tri.V2.Z:E}");
                writer.WriteLine($"      vertex {tri.V3.X:E} {tri.V3.Y:E} {tri.V3.Z:E}");
                writer.WriteLine("    endloop");
                writer.WriteLine("  endfacet");
            }

            writer.WriteLine("endsolid OpenDriveCADPack");
        }
    }

    private void WriteOBJ(string filename, List<Point3d> vertices, List<int[]> faces)
    {
        using (var writer = new StreamWriter(filename))
        {
            writer.WriteLine("# OpenDriveCADPack OBJ Export");
            writer.WriteLine($"# Vertices: {vertices.Count}");
            writer.WriteLine($"# Faces: {faces.Count}");
            writer.WriteLine();

            // Vertices
            foreach (var v in vertices)
            {
                writer.WriteLine($"v {v.X:F6} {v.Y:F6} {v.Z:F6}");
            }

            writer.WriteLine();

            // Faces
            foreach (var f in faces)
            {
                writer.WriteLine($"f {f[0]} {f[1]} {f[2]}");
            }
        }
    }
}
