# .NET Framework 4.8 to .NET 10 Upgrade Plan

## Overview

**Target**: LoginApp Windows Forms desktop application
**Scope**: Single project, ~2,051 LOC, Classic Windows Forms

### Selected Strategy
**All-At-Once** — All projects upgraded simultaneously in a single operation.
**Rationale**: Single Windows Forms desktop project, no dependency graph to manage, straightforward upgrade with SDK-style conversion required.

## Tasks

### 01-prerequisites: Verify SDK and toolchain compatibility

Validate that the .NET 10 SDK is installed and verify that global.json files (if present) are compatible with the .NET 10 upgrade. Check for any SDK version constraints chính might block the upgrade.

This is a preparatory step to ensure the development environment is ready before making any project changes.

**Done when**: .NET 10 SDK installation confirmed, global.json compatibility verified (or no global.json conflicts detected), toolchain ready for upgrade work

---

### 02-sdk-conversion: Convert LoginApp to SDK-style project format

Convert the LoginApp.csproj from legacy .NET Framework project format to modern SDK-style format while keeping the current net48 target framework. This is a prerequisite for upgrading to .NET 10, as modern .NET requires SDK-style projects.

The conversion will:
- Replace verbose legacy csproj XML with concise SDK-style format
- Migrate packages.config to PackageReference format (if present)
- Enable Windows Desktop support for Windows Forms
- Remove unnecessary project file boilerplate

Assessment shows the project uses Classic Windows Forms (not SDK-style), so this conversion is required before the TFM upgrade.

**Done when**: Project file converted to SDK-style format, still targeting net48, solution builds successfully on current framework, all package references migrated to PackageReference format

---

### 03-upgrade-tfm-and-packages: Upgrade target framework and packages

Update the project's target framework from net48 to net10.0-windows (Windows Desktop support required for Windows Forms). Update all package references to versions compatible with .NET 10, including:
- Newtonsoft.Json: 13.0.3 → 13.0.4
- Add System.Drawing.Common package for GDI+ graphics support (per upgrade options)

Windows Forms requires net10.0-windows TFM to access Windows Desktop APIs. The assessment identified 2,633 API compatibility issues (2,292 binary incompatible, 341 source incompatible), primarily from Windows Forms and System.Drawing APIs. These will be addressed by targeting the correct TFM and adding the required packages.

**Done when**: Project targets net10.0-windows, all packages updated to .NET 10-compatible versions, System.Drawing.Common package added, solution restores successfully

---

### 04-fix-code-issues: Resolve API compatibility issues

Address code compatibility issues identified in the assessment. The assessment found:
- 2,292 binary incompatible APIs (primarily Windows Forms controls and properties)
- 341 source incompatible APIs (primarily System.Drawing graphics types)
- 322 legacy Windows Forms controls issues (StatusBar, DataGrid, ContextMenu removed in .NET Core)
- 2 legacy configuration system references (app.config)

Key areas to address:
- Windows Forms control references (Button, Label, TextBox, DataGridView, etc.) - most are binary incompatible but have direct equivalents in .NET 10
- System.Drawing types (Font, FontStyle, GraphicsUnit) - source incompatible, require recompilation
- Legacy controls - replace with modern alternatives (ToolStrip, MenuStrip, ContextMenuStrip, DataGridView)
- Configuration system - migrate from app.config to appsettings.json using Microsoft.Extensions.Configuration (per upgrade options)

**Done when**: Solution builds with zero errors, all API compatibility issues resolved, legacy controls replaced or removed, configuration migrated to JSON if applicable

---

### 05-final-validation: Build and test the upgraded solution

Perform a complete solution build and run all available tests to verify the upgrade succeeded. Document any remaining recommendations or deferred modernizations for future work.

This is the final checkpoint to ensure the Windows Forms application runs correctly on .NET 10 before considering the upgrade complete.

**Done when**: Solution builds with zero errors and zero warnings, all tests pass (if tests exist), application launches and core workflows verified functional, deferred modernizations (if any) documented
