using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Quick primitive creation commands - Fusion 360-style with editable grips.
/// All solids created with RecordHistory=true for grip editing.
/// </summary>
public class PrimitiveCommands
{
    /// <summary>
    /// ODBOX - Create a box with specified dimensions at picked point.
    /// </summary>
    [CommandMethod("ODBOX")]
    public void CmdBox()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Get insertion point
        var ptOpts = new PromptPointOptions("\nSpecify center point of box: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        // Get dimensions
        var lenOpts = new PromptDoubleOptions("\nSpecify length [X]: ") { DefaultValue = 100, AllowNegative = false, AllowZero = false };
        var lenRes = ed.GetDouble(lenOpts);
        if (lenRes.Status != PromptStatus.OK) return;

        var widOpts = new PromptDoubleOptions("\nSpecify width [Y]: ") { DefaultValue = lenRes.Value, AllowNegative = false, AllowZero = false };
        var widRes = ed.GetDouble(widOpts);
        if (widRes.Status != PromptStatus.OK) return;

        var hgtOpts = new PromptDoubleOptions("\nSpecify height [Z]: ") { DefaultValue = lenRes.Value, AllowNegative = false, AllowZero = false };
        var hgtRes = ed.GetDouble(hgtOpts);
        if (hgtRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            solid.CreateBox(lenRes.Value, widRes.Value, hgtRes.Value);

            // Move to insertion point (box is created at origin)
            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nBox created: {lenRes.Value} × {widRes.Value} × {hgtRes.Value}");
        }
    }

    /// <summary>
    /// ODCYL - Create a cylinder with specified dimensions.
    /// </summary>
    [CommandMethod("ODCYL")]
    public void CmdCylinder()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        var ptOpts = new PromptPointOptions("\nSpecify center point of cylinder base: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        var radOpts = new PromptDoubleOptions("\nSpecify radius: ") { DefaultValue = 50, AllowNegative = false, AllowZero = false };
        var radRes = ed.GetDouble(radOpts);
        if (radRes.Status != PromptStatus.OK) return;

        var hgtOpts = new PromptDoubleOptions("\nSpecify height: ") { DefaultValue = 100, AllowNegative = false, AllowZero = false };
        var hgtRes = ed.GetDouble(hgtOpts);
        if (hgtRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            // CreateFrustum with equal radii creates a cylinder
            solid.CreateFrustum(hgtRes.Value, radRes.Value, radRes.Value, radRes.Value);

            // Move to insertion point
            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nCylinder created: radius={radRes.Value}, height={hgtRes.Value}");
        }
    }

    /// <summary>
    /// ODSPHERE - Create a sphere with specified radius.
    /// </summary>
    [CommandMethod("ODSPHERE")]
    public void CmdSphere()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        var ptOpts = new PromptPointOptions("\nSpecify center point of sphere: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        var radOpts = new PromptDoubleOptions("\nSpecify radius: ") { DefaultValue = 50, AllowNegative = false, AllowZero = false };
        var radRes = ed.GetDouble(radOpts);
        if (radRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            solid.CreateSphere(radRes.Value);

            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nSphere created: radius={radRes.Value}");
        }
    }

    /// <summary>
    /// ODCONE - Create a cone with specified dimensions.
    /// </summary>
    [CommandMethod("ODCONE")]
    public void CmdCone()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        var ptOpts = new PromptPointOptions("\nSpecify center point of cone base: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        var rad1Opts = new PromptDoubleOptions("\nSpecify base radius: ") { DefaultValue = 50, AllowNegative = false, AllowZero = false };
        var rad1Res = ed.GetDouble(rad1Opts);
        if (rad1Res.Status != PromptStatus.OK) return;

        var rad2Opts = new PromptDoubleOptions("\nSpecify top radius [0 for point]: ") { DefaultValue = 0, AllowNegative = false, AllowZero = true };
        var rad2Res = ed.GetDouble(rad2Opts);
        if (rad2Res.Status != PromptStatus.OK) return;

        var hgtOpts = new PromptDoubleOptions("\nSpecify height: ") { DefaultValue = 100, AllowNegative = false, AllowZero = false };
        var hgtRes = ed.GetDouble(hgtOpts);
        if (hgtRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            solid.CreateFrustum(hgtRes.Value, rad1Res.Value, rad1Res.Value, rad2Res.Value);

            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nCone created: base radius={rad1Res.Value}, top radius={rad2Res.Value}, height={hgtRes.Value}");
        }
    }

    /// <summary>
    /// ODWEDGE - Create a wedge with specified dimensions.
    /// </summary>
    [CommandMethod("ODWEDGE")]
    public void CmdWedge()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        var ptOpts = new PromptPointOptions("\nSpecify center point of wedge: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        var lenOpts = new PromptDoubleOptions("\nSpecify length [X]: ") { DefaultValue = 100, AllowNegative = false, AllowZero = false };
        var lenRes = ed.GetDouble(lenOpts);
        if (lenRes.Status != PromptStatus.OK) return;

        var widOpts = new PromptDoubleOptions("\nSpecify width [Y]: ") { DefaultValue = lenRes.Value, AllowNegative = false, AllowZero = false };
        var widRes = ed.GetDouble(widOpts);
        if (widRes.Status != PromptStatus.OK) return;

        var hgtOpts = new PromptDoubleOptions("\nSpecify height [Z]: ") { DefaultValue = lenRes.Value, AllowNegative = false, AllowZero = false };
        var hgtRes = ed.GetDouble(hgtOpts);
        if (hgtRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            solid.CreateWedge(lenRes.Value, widRes.Value, hgtRes.Value);

            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nWedge created: {lenRes.Value} × {widRes.Value} × {hgtRes.Value}");
        }
    }

    /// <summary>
    /// ODTORUS - Create a torus with specified dimensions.
    /// </summary>
    [CommandMethod("ODTORUS")]
    public void CmdTorus()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        var ptOpts = new PromptPointOptions("\nSpecify center point of torus: ");
        var ptRes = ed.GetPoint(ptOpts);
        if (ptRes.Status != PromptStatus.OK) return;

        var majOpts = new PromptDoubleOptions("\nSpecify major radius (to tube center): ") { DefaultValue = 100, AllowNegative = false, AllowZero = false };
        var majRes = ed.GetDouble(majOpts);
        if (majRes.Status != PromptStatus.OK) return;

        var minOpts = new PromptDoubleOptions("\nSpecify minor radius (tube radius): ") { DefaultValue = 25, AllowNegative = false, AllowZero = false };
        var minRes = ed.GetDouble(minOpts);
        if (minRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

            var solid = new Solid3d();
            solid.RecordHistory = true;
            solid.CreateTorus(majRes.Value, minRes.Value);

            solid.TransformBy(Matrix3d.Displacement(ptRes.Value.GetAsVector()));

            btr.AppendEntity(solid);
            tr.AddNewlyCreatedDBObject(solid, true);
            tr.Commit();

            ed.WriteMessage($"\nTorus created: major radius={majRes.Value}, minor radius={minRes.Value}");
        }
    }
}
