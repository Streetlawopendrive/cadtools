using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Analysis commands - Mass properties, volume, center of gravity.
/// </summary>
public class AnalysisCommands
{
    /// <summary>
    /// ODANALYZE - Full mass properties report for a solid.
    /// </summary>
    [CommandMethod("ODANALYZE")]
    public void CmdAnalyze()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solid
        var selOpts = new PromptEntityOptions("\nSelect 3D solid to analyze: ");
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);
        if (selRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var solid = (Solid3d)tr.GetObject(selRes.ObjectId, OpenMode.ForRead);
                var massProps = solid.MassProperties;

                ed.WriteMessage("\n");
                ed.WriteMessage("\n╔════════════════════════════════════════════════════════════╗");
                ed.WriteMessage("\n║              SOLID MASS PROPERTIES REPORT                  ║");
                ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
                ed.WriteMessage($"\n║  Volume:         {massProps.Volume,20:F4} cubic units       ║");
                ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
                ed.WriteMessage("\n║  CENTROID (Center of Gravity):                             ║");
                ed.WriteMessage($"\n║    X: {massProps.Centroid.X,15:F4}                              ║");
                ed.WriteMessage($"\n║    Y: {massProps.Centroid.Y,15:F4}                              ║");
                ed.WriteMessage($"\n║    Z: {massProps.Centroid.Z,15:F4}                              ║");
                ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
                ed.WriteMessage("\n║  MOMENTS OF INERTIA (about centroid):                      ║");
                ed.WriteMessage($"\n║    Ixx: {massProps.MomentsOfInertia.X,14:F4}                        ║");
                ed.WriteMessage($"\n║    Iyy: {massProps.MomentsOfInertia.Y,14:F4}                        ║");
                ed.WriteMessage($"\n║    Izz: {massProps.MomentsOfInertia.Z,14:F4}                        ║");
                ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
                ed.WriteMessage("\n║  PRINCIPAL MOMENTS:                                        ║");
                ed.WriteMessage($"\n║    I1: {massProps.PrincipalMoments.X,15:F4}                        ║");
                ed.WriteMessage($"\n║    I2: {massProps.PrincipalMoments.Y,15:F4}                        ║");
                ed.WriteMessage($"\n║    I3: {massProps.PrincipalMoments.Z,15:F4}                        ║");
                ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
                ed.WriteMessage("\n║  RADII OF GYRATION:                                        ║");
                ed.WriteMessage($"\n║    Kx: {massProps.RadiiOfGyration.X,15:F4}                        ║");
                ed.WriteMessage($"\n║    Ky: {massProps.RadiiOfGyration.Y,15:F4}                        ║");
                ed.WriteMessage($"\n║    Kz: {massProps.RadiiOfGyration.Z,15:F4}                        ║");
                ed.WriteMessage("\n╚════════════════════════════════════════════════════════════╝");
                ed.WriteMessage("\n");

                tr.Commit();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nAnalysis failed: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// ODVOLUME - Quick volume calculation for selected solids.
    /// </summary>
    [CommandMethod("ODVOLUME")]
    public void CmdVolume()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solids
        var selOpts = new PromptSelectionOptions { MessageForAdding = "\nSelect 3D solid(s) to calculate volume: " };
        var selFilter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "3DSOLID") });
        var selRes = ed.GetSelection(selOpts, selFilter);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            double totalVolume = 0;
            int count = 0;

            foreach (var id in selRes.Value.GetObjectIds())
            {
                try
                {
                    var solid = (Solid3d)tr.GetObject(id, OpenMode.ForRead);
                    var volume = solid.MassProperties.Volume;
                    totalVolume += volume;
                    count++;

                    if (selRes.Value.Count > 1)
                    {
                        ed.WriteMessage($"\n  Solid {count}: {volume:F4} cubic units");
                    }
                }
                catch { }
            }

            ed.WriteMessage("\n");
            ed.WriteMessage($"\n═══════════════════════════════════════");
            ed.WriteMessage($"\n  Total Volume: {totalVolume:F4} cubic units");
            ed.WriteMessage($"\n  Solids counted: {count}");
            ed.WriteMessage($"\n═══════════════════════════════════════");
            ed.WriteMessage("\n");

            tr.Commit();
        }
    }

    /// <summary>
    /// ODCOG - Show center of gravity with a visual marker.
    /// </summary>
    [CommandMethod("ODCOG")]
    public void CmdCenterOfGravity()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        // Select solid
        var selOpts = new PromptEntityOptions("\nSelect 3D solid to find center of gravity: ");
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);
        if (selRes.Status != PromptStatus.OK) return;

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                var solid = (Solid3d)tr.GetObject(selRes.ObjectId, OpenMode.ForRead);
                var centroid = solid.MassProperties.Centroid;

                var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForWrite);

                // Create a small sphere at the centroid as a marker
                var markerSize = 5.0; // Could be based on solid size

                var marker = new Solid3d();
                marker.CreateSphere(markerSize);
                marker.TransformBy(Matrix3d.Displacement(centroid.GetAsVector()));
                marker.ColorIndex = 1; // Red

                btr.AppendEntity(marker);
                tr.AddNewlyCreatedDBObject(marker, true);

                // Also create crosshairs
                var lineLen = markerSize * 3;
                var lines = new Line[]
                {
                    new Line(centroid - new Vector3d(lineLen, 0, 0), centroid + new Vector3d(lineLen, 0, 0)),
                    new Line(centroid - new Vector3d(0, lineLen, 0), centroid + new Vector3d(0, lineLen, 0)),
                    new Line(centroid - new Vector3d(0, 0, lineLen), centroid + new Vector3d(0, 0, lineLen))
                };

                foreach (var line in lines)
                {
                    line.ColorIndex = 1; // Red
                    btr.AppendEntity(line);
                    tr.AddNewlyCreatedDBObject(line, true);
                }

                tr.Commit();

                ed.WriteMessage("\n");
                ed.WriteMessage($"\n═══════════════════════════════════════");
                ed.WriteMessage($"\n  CENTER OF GRAVITY");
                ed.WriteMessage($"\n  X: {centroid.X:F4}");
                ed.WriteMessage($"\n  Y: {centroid.Y:F4}");
                ed.WriteMessage($"\n  Z: {centroid.Z:F4}");
                ed.WriteMessage($"\n═══════════════════════════════════════");
                ed.WriteMessage("\n  (Red marker placed at centroid)");
                ed.WriteMessage("\n");
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nCOG calculation failed: {ex.Message}");
            }
        }
    }
}
