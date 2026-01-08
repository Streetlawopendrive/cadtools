using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;

namespace OpenDriveCADPack.Commands;

/// <summary>
/// Core commands for OpenDriveCADPack - UI and display settings.
/// </summary>
public class CoreCommands
{
    /// <summary>
    /// ODCAD - Display help and available commands.
    /// </summary>
    [CommandMethod("ODCAD")]
    public void CmdHelp()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        ed.WriteMessage("\n");
        ed.WriteMessage("\n╔════════════════════════════════════════════════════════════════════╗");
        ed.WriteMessage("\n║             OpenDriveCADPack v2.0 - Fusion 360-Style Tools         ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  CORE COMMANDS                                                     ║");
        ed.WriteMessage("\n║    ODCAD       - This help menu                                    ║");
        ed.WriteMessage("\n║    ODCLASSIC   - Classic UI (Menu bar + no Ribbon)                 ║");
        ed.WriteMessage("\n║    OD3DHI      - High-quality 3D display                           ║");
        ed.WriteMessage("\n║    OD3DLO      - Performance 3D display                            ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  QUICK PRIMITIVES (with editable grips)                            ║");
        ed.WriteMessage("\n║    ODBOX       - Create box (L×W×H)                                ║");
        ed.WriteMessage("\n║    ODCYL       - Create cylinder                                   ║");
        ed.WriteMessage("\n║    ODSPHERE    - Create sphere                                     ║");
        ed.WriteMessage("\n║    ODCONE      - Create cone                                       ║");
        ed.WriteMessage("\n║    ODWEDGE     - Create wedge                                      ║");
        ed.WriteMessage("\n║    ODTORUS     - Create torus                                      ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  BOOLEAN OPERATIONS                                                ║");
        ed.WriteMessage("\n║    ODBOOL      - Boolean wizard (choose operation)                 ║");
        ed.WriteMessage("\n║    ODUNION     - Quick union                                       ║");
        ed.WriteMessage("\n║    ODSUBTRACT  - Quick subtract (A - B)                            ║");
        ed.WriteMessage("\n║    ODINTERSECT - Quick intersection                                ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  EDGE OPERATIONS (One-click all edges)                             ║");
        ed.WriteMessage("\n║    ODFILLETALL - Fillet all edges                                  ║");
        ed.WriteMessage("\n║    ODCHAMFERALL- Chamfer all edges                                 ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  SOLID MANIPULATION                                                ║");
        ed.WriteMessage("\n║    ODSLICE     - Slice solid with plane                            ║");
        ed.WriteMessage("\n║    ODSHELL     - Shell solid (hollow out)                          ║");
        ed.WriteMessage("\n║    ODTHICKEN   - Thicken surface to solid                          ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  ANALYSIS                                                          ║");
        ed.WriteMessage("\n║    ODANALYZE   - Full mass properties report                       ║");
        ed.WriteMessage("\n║    ODVOLUME    - Quick volume calculation                          ║");
        ed.WriteMessage("\n║    ODCOG       - Show center of gravity                            ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  EXPORT                                                            ║");
        ed.WriteMessage("\n║    ODSTL       - Export to STL                                     ║");
        ed.WriteMessage("\n║    ODOBJ       - Export to OBJ                                     ║");
        ed.WriteMessage("\n╠════════════════════════════════════════════════════════════════════╣");
        ed.WriteMessage("\n║  3D ARRAYS                                                         ║");
        ed.WriteMessage("\n║    ODPOLARARRAY3D  - Polar array around axis                       ║");
        ed.WriteMessage("\n║    ODRECTARRAY3D   - 3D rectangular array                          ║");
        ed.WriteMessage("\n╚════════════════════════════════════════════════════════════════════╝");
        ed.WriteMessage("\n");
    }

    /// <summary>
    /// ODCLASSIC - Enable classic AutoCAD interface.
    /// </summary>
    [CommandMethod("ODCLASSIC")]
    public void CmdClassic()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        ed.WriteMessage("\nEnabling classic UI...");
        doc.SendStringToExecute("MENUBAR 1 ", true, false, false);
        doc.SendStringToExecute("RIBBONCLOSE ", true, false, false);
        ed.WriteMessage("\nClassic UI enabled: MENUBAR=1, Ribbon closed.");
    }

    /// <summary>
    /// OD3DHI - Set high-quality 3D display settings.
    /// </summary>
    [CommandMethod("OD3DHI")]
    public void Cmd3DHigh()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        ed.WriteMessage("\nSetting high-quality 3D display...");

        Application.SetSystemVariable("ISOLINES", 16);
        Application.SetSystemVariable("FACETRES", 10);
        Application.SetSystemVariable("VIEWRES", 2000);
        Application.SetSystemVariable("DISPSILH", 1);

        ed.WriteMessage("\n3D Display: HIGH QUALITY");
        ed.WriteMessage("\n  ISOLINES = 16");
        ed.WriteMessage("\n  FACETRES = 10");
        ed.WriteMessage("\n  VIEWRES  = 2000");
        ed.WriteMessage("\n  DISPSILH = 1 (ON)");
        ed.WriteMessage("\n");
    }

    /// <summary>
    /// OD3DLO - Set performance 3D display settings.
    /// </summary>
    [CommandMethod("OD3DLO")]
    public void Cmd3DLow()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc == null) return;

        var ed = doc.Editor;

        ed.WriteMessage("\nSetting performance 3D display...");

        Application.SetSystemVariable("ISOLINES", 4);
        Application.SetSystemVariable("FACETRES", 2);
        Application.SetSystemVariable("VIEWRES", 500);
        Application.SetSystemVariable("DISPSILH", 0);

        ed.WriteMessage("\n3D Display: PERFORMANCE MODE");
        ed.WriteMessage("\n  ISOLINES = 4");
        ed.WriteMessage("\n  FACETRES = 2");
        ed.WriteMessage("\n  VIEWRES  = 500");
        ed.WriteMessage("\n  DISPSILH = 0 (OFF)");
        ed.WriteMessage("\n");
    }
}
