# OpenDriveCADPack v2.0

**Fusion 360-Style 3D Modeling Tools for AutoCAD 2026**

Built with **.NET 8** and packaged as an **ApplicationPlugins .bundle** for automatic loading. Brings advanced 3D modeling capabilities to AutoCAD with 28 commands.

## Requirements

- **AutoCAD 2026** (64-bit)
- **.NET 8 SDK** ([download](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Windows 11** (build/test environment)

## Quick Start

```powershell
# Build the plugin
.\tools\build.ps1

# Install to AutoCAD
.\tools\install.ps1

# Run AutoCAD with startup script
.\tools\run-acad.ps1

# One-shot update (git pull + build + install)
.\tools\pull-build-install.ps1
```

## Commands (28 Total)

### Core Commands
| Command | Description |
|---------|-------------|
| `ODCAD` | Display help with all commands |
| `ODCLASSIC` | Classic UI (MENUBAR + close Ribbon) |
| `OD3DHI` | High-quality 3D display |
| `OD3DLO` | Performance 3D display |

### Quick Primitives (with editable grips)
| Command | Description |
|---------|-------------|
| `ODBOX` | Create box with L×W×H |
| `ODCYL` | Create cylinder |
| `ODSPHERE` | Create sphere |
| `ODCONE` | Create cone |
| `ODWEDGE` | Create wedge |
| `ODTORUS` | Create torus |

### Boolean Operations
| Command | Description |
|---------|-------------|
| `ODBOOL` | Interactive boolean wizard |
| `ODUNION` | Quick union of solids |
| `ODSUBTRACT` | Quick subtract (A - B) |
| `ODINTERSECT` | Quick intersection |

### Edge Operations (One-click all edges)
| Command | Description |
|---------|-------------|
| `ODFILLETALL` | Fillet all edges with uniform radius |
| `ODCHAMFERALL` | Chamfer all edges with uniform distance |

### Solid Manipulation
| Command | Description |
|---------|-------------|
| `ODSLICE` | Slice solid with 3-point plane |
| `ODSHELL` | Shell solid (hollow out) |
| `ODTHICKEN` | Thicken surface to solid |
| `ODIMPRINT` | Imprint geometry on face |

### Analysis
| Command | Description |
|---------|-------------|
| `ODANALYZE` | Full mass properties report |
| `ODVOLUME` | Quick volume calculation |
| `ODCOG` | Show center of gravity with marker |

### Export
| Command | Description |
|---------|-------------|
| `ODSTL` | Export to STL (binary/ascii) |
| `ODOBJ` | Export to OBJ format |

### 3D Arrays
| Command | Description |
|---------|-------------|
| `ODPOLARARRAY3D` | Polar array around axis |
| `ODRECTARRAY3D` | 3D rectangular array (X×Y×Z) |

## 3D Display Settings

**OD3DHI** (High Quality):
- ISOLINES = 16
- FACETRES = 10
- VIEWRES = 2000
- DISPSILH = 1

**OD3DLO** (Performance):
- ISOLINES = 4
- FACETRES = 2
- VIEWRES = 500
- DISPSILH = 0

## Trusted Locations

If AutoCAD blocks loading due to `SECURELOAD`, add the plugin path to Trusted Locations:

1. In AutoCAD, type `OPTIONS`
2. Go to **Files** tab
3. Expand **Trusted Locations**
4. Add: `%APPDATA%\Autodesk\ApplicationPlugins`

## Workflow

This repo is designed for a dual-boot development setup:

| Machine | OS | Purpose |
|---------|-----|---------|
| 3950x NVMe #1 | Ubuntu 24.04 | Claude Code CLI with parallel subagents |
| 3950x NVMe #2 | Windows 11 | AutoCAD 2026 production work |
| i7-8700 | Windows 11 | Plugin lab (via Jump Desktop) |

### Development Flow

1. **Ubuntu**: Write code with Claude Code CLI
2. **Windows (i7-8700)**: `git pull`, build, test plugin
3. **Windows (3950x)**: Install stable `.bundle` for production

## Project Structure

```
OpenDriveCADPack/
├── README.md
├── .gitignore
├── bundle/
│   └── OpenDriveCADPack.bundle/
│       ├── PackageContents.xml
│       └── Contents/
│           ├── OpenDriveCADPack.dll    (copied by build)
│           └── scripts/
│               └── startup.scr
├── src/
│   └── OpenDriveCADPack/
│       ├── OpenDriveCADPack.csproj
│       ├── EntryPoint.cs
│       ├── Commands/
│       │   ├── CoreCommands.cs
│       │   ├── PrimitiveCommands.cs
│       │   ├── BooleanCommands.cs
│       │   ├── EdgeCommands.cs
│       │   ├── SolidCommands.cs
│       │   ├── AnalysisCommands.cs
│       │   ├── ExportCommands.cs
│       │   └── ArrayCommands.cs
│       └── Helpers/
│           ├── BrepHelper.cs
│           └── SelectionHelper.cs
└── tools/
    ├── build.ps1
    ├── install.ps1
    ├── uninstall.ps1
    ├── run-acad.ps1
    └── pull-build-install.ps1
```

## Manual Build

```powershell
cd src\OpenDriveCADPack
dotnet build -c Release
```

The DLL is automatically copied to `bundle/OpenDriveCADPack.bundle/Contents/` after build.

## Uninstall

```powershell
.\tools\uninstall.ps1
```

## API Reference

This plugin uses the AutoCAD .NET API with these key features:
- **Solid3d** for all primitive creation and manipulation
- **RecordHistory** for editable grips on created solids
- **BooleanOperation** for union/subtract/intersect
- **Brep API** for edge/face traversal (fillet/chamfer all)
- **MassProperties** for volume and centroid analysis

## License

Internal use - Open Drive project.
