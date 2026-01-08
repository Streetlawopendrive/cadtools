using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using System.Collections.Generic;

namespace OpenDriveCADPack.Helpers;

/// <summary>
/// Helper methods for entity selection.
/// </summary>
public static class SelectionHelper
{
    /// <summary>
    /// Prompt user to select one or more 3D solids.
    /// </summary>
    public static ObjectId[] SelectSolids(Editor ed, string message = "\nSelect 3D solid(s): ")
    {
        var selOpts = new PromptSelectionOptions { MessageForAdding = message };
        var selFilter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "3DSOLID") });
        var selRes = ed.GetSelection(selOpts, selFilter);

        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0)
            return System.Array.Empty<ObjectId>();

        return selRes.Value.GetObjectIds();
    }

    /// <summary>
    /// Prompt user to select a single 3D solid.
    /// </summary>
    public static ObjectId SelectSingleSolid(Editor ed, string message = "\nSelect 3D solid: ")
    {
        var selOpts = new PromptEntityOptions(message);
        selOpts.SetRejectMessage("\nMust be a 3D solid.");
        selOpts.AddAllowedClass(typeof(Solid3d), true);
        var selRes = ed.GetEntity(selOpts);

        return selRes.Status == PromptStatus.OK ? selRes.ObjectId : ObjectId.Null;
    }

    /// <summary>
    /// Prompt user to select any entities.
    /// </summary>
    public static ObjectId[] SelectEntities(Editor ed, string message = "\nSelect object(s): ")
    {
        var selOpts = new PromptSelectionOptions { MessageForAdding = message };
        var selRes = ed.GetSelection(selOpts);

        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0)
            return System.Array.Empty<ObjectId>();

        return selRes.Value.GetObjectIds();
    }

    /// <summary>
    /// Get all 3D solids in the current model space.
    /// </summary>
    public static List<ObjectId> GetAllSolids(Database db)
    {
        var solids = new List<ObjectId>();

        using (var tr = db.TransactionManager.StartOpenCloseTransaction())
        {
            var bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            var btr = (BlockTableRecord)tr.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead);

            foreach (var id in btr)
            {
                var ent = tr.GetObject(id, OpenMode.ForRead) as Entity;
                if (ent is Solid3d)
                {
                    solids.Add(id);
                }
            }
        }

        return solids;
    }
}
