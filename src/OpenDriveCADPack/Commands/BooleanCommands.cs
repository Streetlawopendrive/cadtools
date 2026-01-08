using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Boolean operation commands - Union, Subtract, Intersect.
/// </summary>
public class BooleanCommands
{
    /// <summary>
    /// ODBOOL - Interactive boolean wizard with operation selection.
    /// </summary>
    [CommandMethod("ODBOOL")]
    public void CmdBooleanWizard()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        // Choose operation
        var opOpts = new PromptKeywordOptions("\nSelect boolean operation [Union/Subtract/Intersect]: ", "Union Subtract Intersect");
        opOpts.AllowNone = false;
        var opRes = ed.GetKeywords(opOpts);
        if (opRes.Status != PromptStatus.OK) return;

        BooleanOperationType opType = opRes.StringResult switch
        {
            "Union" => BooleanOperationType.BoolUnite,
            "Subtract" => BooleanOperationType.BoolSubtract,
            "Intersect" => BooleanOperationType.BoolIntersect,
            _ => BooleanOperationType.BoolUnite
        };

        PerformBoolean(opType);
    }

    /// <summary>
    /// ODUNION - Quick union of selected solids.
    /// </summary>
    [CommandMethod("ODUNION")]
    public void CmdUnion()
    {
        PerformBoolean(BooleanOperationType.BoolUnite);
    }

    /// <summary>
    /// ODSUBTRACT - Quick subtract (first solid minus others).
    /// </summary>
    [CommandMethod("ODSUBTRACT")]
    public void CmdSubtract()
    {
        PerformBoolean(BooleanOperationType.BoolSubtract);
    }

    /// <summary>
    /// ODINTERSECT - Quick intersection of selected solids.
    /// </summary>
    [CommandMethod("ODINTERSECT")]
    public void CmdIntersect()
    {
        PerformBoolean(BooleanOperationType.BoolIntersect);
    }

    private void PerformBoolean(BooleanOperationType opType)
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var db = doc.Database;
        var ed = doc.Editor;

        string opName = opType switch
        {
            BooleanOperationType.BoolUnite => "Union",
            BooleanOperationType.BoolSubtract => "Subtract",
            BooleanOperationType.BoolIntersect => "Intersect",
            _ => "Boolean"
        };

        // Select first solid (or all for union/intersect)
        var selOpts = new PromptSelectionOptions();
        selOpts.MessageForAdding = opType == BooleanOperationType.BoolSubtract
            ? "\nSelect solid to subtract FROM: "
            : $"\nSelect solids for {opName}: ";

        var selFilter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "3DSOLID") });
        var selRes = ed.GetSelection(selOpts, selFilter);
        if (selRes.Status != PromptStatus.OK || selRes.Value.Count == 0) return;

        var primaryIds = selRes.Value.GetObjectIds();

        ObjectId[]? secondaryIds = null;
        if (opType == BooleanOperationType.BoolSubtract)
        {
            var sel2Opts = new PromptSelectionOptions { MessageForAdding = "\nSelect solids to SUBTRACT: " };
            var sel2Res = ed.GetSelection(sel2Opts, selFilter);
            if (sel2Res.Status != PromptStatus.OK || sel2Res.Value.Count == 0) return;
            secondaryIds = sel2Res.Value.GetObjectIds();
        }

        using (var tr = db.TransactionManager.StartTransaction())
        {
            try
            {
                if (opType == BooleanOperationType.BoolSubtract && secondaryIds != null)
                {
                    // Subtract: first selection minus second selection
                    var primarySolid = (Solid3d)tr.GetObject(primaryIds[0], OpenMode.ForWrite);

                    foreach (var secId in secondaryIds)
                    {
                        var secondarySolid = (Solid3d)tr.GetObject(secId, OpenMode.ForWrite);
                        primarySolid.BooleanOperation(BooleanOperationType.BoolSubtract, secondarySolid);
                    }

                    ed.WriteMessage($"\nSubtract complete. {secondaryIds.Length} solid(s) subtracted.");
                }
                else
                {
                    // Union or Intersect: combine all selected
                    if (primaryIds.Length < 2)
                    {
                        ed.WriteMessage($"\n{opName} requires at least 2 solids.");
                        return;
                    }

                    var firstSolid = (Solid3d)tr.GetObject(primaryIds[0], OpenMode.ForWrite);

                    for (int i = 1; i < primaryIds.Length; i++)
                    {
                        var otherSolid = (Solid3d)tr.GetObject(primaryIds[i], OpenMode.ForWrite);
                        firstSolid.BooleanOperation(opType, otherSolid);
                    }

                    ed.WriteMessage($"\n{opName} complete. {primaryIds.Length} solids combined.");
                }

                tr.Commit();
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nBoolean operation failed: {ex.Message}");
            }
        }
    }
}
