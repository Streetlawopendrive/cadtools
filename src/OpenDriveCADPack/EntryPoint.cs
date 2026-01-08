using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;

// Register all command classes
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.CoreCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.PrimitiveCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.BooleanCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.EdgeCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.SolidCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.AnalysisCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.ExportCommands))]
[assembly: CommandClass(typeof(OpenDriveCADPack.Commands.ArrayCommands))]
[assembly: ExtensionApplication(typeof(OpenDriveCADPack.EntryPoint))]

namespace OpenDriveCADPack;

/// <summary>
/// Extension application entry point for OpenDriveCADPack.
/// Implements IExtensionApplication for AutoCAD plugin lifecycle.
/// </summary>
public class EntryPoint : IExtensionApplication
{
    public const string Version = "2.0.0";

    /// <summary>
    /// Called when the plugin is loaded into AutoCAD.
    /// </summary>
    public void Initialize()
    {
        var doc = Application.DocumentManager.MdiActiveDocument;
        if (doc != null)
        {
            var ed = doc.Editor;
            ed.WriteMessage("\n");
            ed.WriteMessage("\n╔════════════════════════════════════════════════════════════╗");
            ed.WriteMessage("\n║     OpenDriveCADPack v2.0.0 - Fusion 360-Style Tools       ║");
            ed.WriteMessage("\n╠════════════════════════════════════════════════════════════╣");
            ed.WriteMessage("\n║  28 commands for enhanced 3D modeling                      ║");
            ed.WriteMessage("\n║  Type ODCAD for full command list                          ║");
            ed.WriteMessage("\n╚════════════════════════════════════════════════════════════╝");
            ed.WriteMessage("\n");
        }
    }

    /// <summary>
    /// Called when AutoCAD is shutting down.
    /// </summary>
    public void Terminate()
    {
        // Cleanup if needed
    }
}
