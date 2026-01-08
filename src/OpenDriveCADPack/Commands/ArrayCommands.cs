using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using System;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// 3D Array commands - Polar and Rectangular arrays in 3D space.
/// </summary>
public class ArrayCommands
{
    /// <summary>
    /// ODPOLARARRAY3D - Create a polar array of objects around an axis.
    /// </summary>
    [CommandMethod("ODPOLARARRAY3D")]
    public void CmdPolarArray3D()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select objects
        var selOpts = new PromptSelectionOptions { MessageForAdding = "\nSelect objects for polar array: " };
        var selRes = ed.GetSelection(selOpts);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        // Get axis base point
        var pt1Opts = new PromptPointOptions("\nSpecify axis base point: ");
        var pt1Res = ed.GetPoint(pt1Opts);
        if (pt1Res.Status != PromptStatus.OK) return;

        // Get axis direction point
        var pt2Opts = new PromptPointOptions("\nSpecify axis direction point: ");
        pt2Opts.BasePoint = pt1Res.Value;
        pt2Opts.UseBasePoint = true;
        var pt2Res = ed.GetPoint(pt2Opts);
        if (pt2Res.Status != PromptStatus.OK) return;

        // Get number of items
        var numOpts = new PromptIntegerOptions("\nEnter number of items: ") { DefaultValue = 6, LowerLimit = 2, UpperLimit = 360 };
        var numRes = ed.GetInteger(numOpts);
        if (numRes.Status != PromptStatus.OK) return;

        // Get fill angle
        var angOpts = new PromptDoubleOptions("\nEnter fill angle (degrees) [360 for full]: ") { DefaultValue = 360 };
        var angRes = ed.GetDouble(angOpts);
        if (angRes.Status != PromptStatus.OK) return;

        double fillAngleRad = angRes.Value * Math.PI / 180.0;
        double stepAngle = fillAngleRad / numRes.Value;

        // Calculate axis
        var axisVector = (pt2Res.Value - pt1Res.Value).GetNormal();

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            int created = 0;

            foreach (var id in selRes.Value.GetObjectIds())
            {
                var ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (ent == null) continue;

                // Create copies at each position (skip first, original stays)
                for (int i = 1; i < numRes.Value; i++)
                {
                    var clone = ent.Clone() as Entity;
                    if (clone == null) continue;

                    double angle = stepAngle * i;
                    var rotation = Matrix3d.Rotation(angle, axisVector, pt1Res.Value);
                    clone.TransformBy(rotation);

                    btr.AppendEntity(clone);
                    tr.AddNewlyCreatedDBObject(clone, true);
                    created++;
                }
            }

            tr.Commit();

            ed.WriteMessage($"\nPolar array created: {created} new objects around axis.");
            ed.WriteMessage($"\n  Axis: {pt1Res.Value} -> {pt2Res.Value}");
            ed.WriteMessage($"\n  Items: {numRes.Value} (including original)");
            ed.WriteMessage($"\n  Fill angle: {angRes.Value}°");
        }
    }

    /// <summary>
    /// ODRECTARRAY3D - Create a 3D rectangular array (X×Y×Z).
    /// </summary>
    [CommandMethod("ODRECTARRAY3D")]
    public void CmdRectArray3D()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select objects
        var selOpts = new PromptSelectionOptions { MessageForAdding = "\nSelect objects for 3D rectangular array: " };
        var selRes = ed.GetSelection(selOpts);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        // Get array counts
        var xOpts = new PromptIntegerOptions("\nEnter number of columns (X): ") { DefaultValue = 3, LowerLimit = 1, UpperLimit = 100 };
        var xRes = ed.GetInteger(xOpts);
        if (xRes.Status != PromptStatus.OK) return;

        var yOpts = new PromptIntegerOptions("\nEnter number of rows (Y): ") { DefaultValue = 3, LowerLimit = 1, UpperLimit = 100 };
        var yRes = ed.GetInteger(yOpts);
        if (yRes.Status != PromptStatus.OK) return;

        var zOpts = new PromptIntegerOptions("\nEnter number of levels (Z): ") { DefaultValue = 1, LowerLimit = 1, UpperLimit = 100 };
        var zRes = ed.GetInteger(zOpts);
        if (zRes.Status != PromptStatus.OK) return;

        // Get spacing
        var dxOpts = new PromptDoubleOptions("\nEnter column spacing (X): ") { DefaultValue = 100 };
        var dxRes = ed.GetDouble(dxOpts);
        if (dxRes.Status != PromptStatus.OK) return;

        var dyOpts = new PromptDoubleOptions("\nEnter row spacing (Y): ") { DefaultValue = dxRes.Value };
        var dyRes = ed.GetDouble(dyOpts);
        if (dyRes.Status != PromptStatus.OK) return;

        var dzOpts = new PromptDoubleOptions("\nEnter level spacing (Z): ") { DefaultValue = dxRes.Value };
        var dzRes = ed.GetDouble(dzOpts);
        if (dzRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            int created = 0;

            foreach (var id in selRes.Value.GetObjectIds())
            {
                var ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (ent == null) continue;

                for (int ix = 0; ix < xRes.Value; ix++)
                {
                    for (int iy = 0; iy < yRes.Value; iy++)
                    {
                        for (int iz = 0; iz < zRes.Value; iz++)
                        {
                            // Skip the original position (0,0,0)
                            if (ix == 0 && iy == 0 && iz == 0) continue;

                            var clone = ent.Clone() as Entity;
                            if (clone == null) continue;

                            var displacement = new Vector3d(
                                ix * dxRes.Value,
                                iy * dyRes.Value,
                                iz * dzRes.Value);

                            clone.TransformBy(Matrix3d.Displacement(displacement));

                            btr.AppendEntity(clone);
                            tr.AddNewlyCreatedDBObject(clone, true);
                            created++;
                        }
                    }
                }
            }

            tr.Commit();

            int totalItems = xRes.Value * yRes.Value * zRes.Value;
            ed.WriteMessage($"\n3D rectangular array created: {created} new objects.");
            ed.WriteMessage($"\n  Grid: {xRes.Value} × {yRes.Value} × {zRes.Value} = {totalItems} positions");
            ed.WriteMessage($"\n  Spacing: X={dxRes.Value}, Y={dyRes.Value}, Z={dzRes.Value}");
        }
    }
}
