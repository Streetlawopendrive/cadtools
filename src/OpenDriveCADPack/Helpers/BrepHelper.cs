using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.BoundaryRepresentation;
using System;
using System.Collections.Generic;

namespace OpenDriveCADPack.Helpers;

/// <summary>
/// Helper methods for Brep (Boundary Representation) API operations.
/// Used for traversing solid edges, faces, and vertices.
/// </summary>
public static class BrepHelper
{
    /// <summary>
    /// Get all edge subentity IDs from a solid.
    /// </summary>
    public static SubentityId[] GetAllEdges(Solid3d solid)
    {
        var edges = new List<SubentityId>();

        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                foreach (var edge in brep.Edges)
                {
                    edges.Add(edge.SubentityPath.SubentId);
                }
            }
        }
        catch
        {
            // Brep traversal failed
        }

        return edges.ToArray();
    }

    /// <summary>
    /// Get all face subentity IDs from a solid.
    /// </summary>
    public static SubentityId[] GetAllFaces(Solid3d solid)
    {
        var faces = new List<SubentityId>();

        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                foreach (var face in brep.Faces)
                {
                    faces.Add(face.SubentityPath.SubentId);
                }
            }
        }
        catch
        {
            // Brep traversal failed
        }

        return faces.ToArray();
    }

    /// <summary>
    /// Get the number of edges on a solid.
    /// </summary>
    public static int GetEdgeCount(Solid3d solid)
    {
        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                int count = 0;
                foreach (var _ in brep.Edges) count++;
                return count;
            }
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Get the number of faces on a solid.
    /// </summary>
    public static int GetFaceCount(Solid3d solid)
    {
        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                int count = 0;
                foreach (var _ in brep.Faces) count++;
                return count;
            }
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Get mesh triangles from a solid using Brep API.
    /// </summary>
    public static List<(Point3d V1, Point3d V2, Point3d V3)> GetTriangles(Solid3d solid)
    {
        var triangles = new List<(Point3d, Point3d, Point3d)>();

        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                foreach (var face in brep.Faces)
                {
                    using (var mesh = face.GetMesh())
                    {
                        if (mesh == null) continue;

                        var vertices = mesh.Vertices;
                        var faces = mesh.Faces;

                        for (int i = 0; i < faces.Count; i++)
                        {
                            var meshFace = faces[i];
                            if (meshFace.Count >= 3)
                            {
                                triangles.Add((vertices[meshFace[0]], vertices[meshFace[1]], vertices[meshFace[2]]));

                                if (meshFace.Count == 4)
                                {
                                    triangles.Add((vertices[meshFace[0]], vertices[meshFace[2]], vertices[meshFace[3]]));
                                }
                            }
                        }
                    }
                }
            }
        }
        catch
        {
            // Mesh generation failed
        }

        return triangles;
    }

    /// <summary>
    /// Calculate surface area of a solid.
    /// </summary>
    public static double GetSurfaceArea(Solid3d solid)
    {
        double area = 0;

        try
        {
            var fullPath = new FullSubentityPath(
                new ObjectId[] { solid.ObjectId },
                new SubentityId(SubentityType.Null, IntPtr.Zero));

            using (var brep = new Brep(fullPath))
            {
                foreach (var face in brep.Faces)
                {
                    area += face.GetArea();
                }
            }
        }
        catch
        {
            // Area calculation failed
        }

        return area;
    }
}
