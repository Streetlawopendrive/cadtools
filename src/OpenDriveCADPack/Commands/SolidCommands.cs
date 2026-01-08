using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Solid manipulation commands - Slice, Shell, Thicken.
/// </summary>
public class SolidCommands
{
    /// <summary>
    /// ODSLICE - Slice a solid with a plane defined by 3 points.
    /// </summary>
    [CommandMethod("ODSLICE")]
    public void CmdSlice()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solid
        var selOpts = new PromptEntityOptions("\nSelect 3D solid to slice: ");
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);
        if (selRes.Status != PromptStatus.OK) return;

        // Get 3 points for the slicing plane
        ed.WriteMessage("\nDefine slicing plane with 3 points:");

        var pt1Opts = new PromptPointOptions("\nSpecify first point on plane: ");
        var pt1Res = ed.GetPoint(pt1Opts);
        if (pt1Res.Status != PromptStatus.OK) return;

        var pt2Opts = new PromptPointOptions("\nSpecify second point on plane: ");
        pt2Opts.BasePoint = pt1Res.Value;
        pt2Opts.UseBasePoint = true;
        var pt2Res = ed.GetPoint(pt2Opts);
        if (pt2Res.Status != PromptStatus.OK) return;

        var pt3Opts = new PromptPointOptions("\nSpecify third point on plane: ");
        pt3Opts.BasePoint = pt1Res.Value;
        pt3Opts.UseBasePoint = true;
        var pt3Res = ed.GetPoint(pt3Opts);
        if (pt3Res.Status != PromptStatus.OK) return;

        // Ask which side to keep
        var sideOpts = new PromptKeywordOptions("\nKeep which side [Both/specify point on side to keep]: ", "Both");
        sideOpts.AllowNone = true;
        var sideRes = ed.GetKeywords(sideOpts);

        bool keepBoth = sideRes.Status == PromptStatus.OK && sideRes.StringResult == "Both";

        Point3d? keepPoint = null;
        if (!keepBoth)
        {
            var keepOpts = new PromptPointOptions("\nSpecify point on side to keep: ");
            var keepRes = ed.GetPoint(keepOpts);
            if (keepRes.Status == PromptStatus.OK)
            {
                keepPoint = keepRes.Value;
            }
        }

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var solid = (Solid3d)tr.GetObject(selRes.ObjectId, OpenMode.ForWrite);
                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Create plane from 3 points
                var plane = new Plane(pt1Res.Value, pt2Res.Value, pt3Res.Value);

                if (keepBoth)
                {
                    // Clone and slice both halves
                    var clone = (Solid3d)solid.Clone();
                    btr.AppendEntity(clone);
                    tr.AddNewlyCreatedDBObject(clone, true);

                    // Slice original (keep positive side)
                    solid.Slice(plane, true);
                    // Slice clone (keep negative side)
                    clone.Slice(plane, false);

                    ed.WriteMessage("\nSolid sliced into 2 parts.");
                }
                else if (keepPoint.HasValue)
                {
                    // Determine which side to keep based on point
                    var normal = plane.Normal;
                    var toPoint = keepPoint.Value - pt1Res.Value;
                    bool keepPositive = normal.DotProduct(toPoint.GetAsVector()) > 0;

                    solid.Slice(plane, keepPositive);
                    ed.WriteMessage("\nSolid sliced. One side removed.");
                }
                else
                {
                    solid.Slice(plane, true);
                    ed.WriteMessage("\nSolid sliced (positive side kept).");
                }

                tr.Commit();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nSlice failed: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// ODSHELL - Shell a solid (hollow it out).
    /// Uses OffsetBody to create a shell with uniform thickness.
    /// </summary>
    [CommandMethod("ODSHELL")]
    public void CmdShell()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solid
        var selOpts = new PromptEntityOptions("\nSelect 3D solid to shell: ");
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);
        if (selRes.Status != PromptStatus.OK) return;

        // Get shell thickness (negative = inward)
        var thkOpts = new PromptDoubleOptions("\nSpecify shell thickness (negative for inward): ") { DefaultValue = -5 };
        var thkRes = ed.GetDouble(thkOpts);
        if (thkRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var solid = (Solid3d)tr.GetObject(selRes.ObjectId, OpenMode.ForWrite);

                // OffsetBody creates an offset surface/shell
                // For a true shell, we need to subtract the offset from original
                // Using command string for more reliable shelling
                doc.SendStringToExecute($"SOLIDEDIT B S {thkRes.Value}  ", true, false, false);

                tr.Commit();
                ed.WriteMessage($"\nShell operation initiated with thickness {thkRes.Value}");
                ed.WriteMessage("\nSelect faces to remove from shell, then press Enter.");
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nShell failed: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// ODTHICKEN - Thicken a surface to create a solid.
    /// </summary>
    [CommandMethod("ODTHICKEN")]
    public void CmdThicken()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        // Get thickness
        var thkOpts = new PromptDoubleOptions("\nSpecify thickness: ") { DefaultValue = 10, AllowZero = false };
        var thkRes = ed.GetDouble(thkOpts);
        if (thkRes.Status != PromptStatus.OK) return;

        // Use native THICKEN command
        doc.SendStringToExecute($"THICKEN {thkRes.Value} ", true, false, false);
        ed.WriteMessage("\nSelect surface to thicken...");
    }

    /// <summary>
    /// ODIMPRINT - Imprint geometry onto a solid face.
    /// </summary>
    [CommandMethod("ODIMPRINT")]
    public void CmdImprint()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solid
        var selOpts = new PromptEntityOptions("\nSelect 3D solid to imprint on: ");
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);
        if (selRes.Status != PromptStatus.OK) return;

        // Select entity to imprint
        var impOpts = new PromptEntityOptions("\nSelect object to imprint (must touch solid face): ");
        var impRes = ed.GetEntity(impOpts);
        if (impRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var solid = (Solid3d)tr.GetObject(selRes.ObjectId, OpenMode.ForWrite);
                var imprintEnt = (Entity)tr.GetObject(impRes.ObjectId, OpenMode.ForRead);

                solid.Imprint(imprintEnt);

                tr.Commit();
                ed.WriteMessage("\nImprint successful.");
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nImprint failed: {ex.Message}");
                ed.WriteMessage("\nThe object must intersect or touch a face of the solid.");
            }
        }
    }
}
