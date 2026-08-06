# 03-upgrade-tfm-and-packages: Upgrade target framework and packages

Update the project's target framework from net48 to net10.0-windows (Windows Desktop support required for Windows Forms). Update all package references to versions compatible with .NET 10, including:
- Newtonsoft.Json: 13.0.3 → 13.0.4
- Add System.Drawing.Common package for GDI+ graphics support (per upgrade options)

Windows Forms requires net10.0-windows TFM to access Windows Desktop APIs. The assessment identified 2,633 API compatibility issues (2,292 binary incompatible, 341 source incompatible), primarily from Windows Forms and System.Drawing APIs. These will be addressed by targeting the correct TFM and adding the required packages.

**Done when**: Project targets net10.0-windows, all packages updated to .NET 10-compatible versions, System.Drawing.Common package added, solution restores successfully
