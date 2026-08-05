# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

## Table of Contents

- [Executive Summary](#executive-Summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
  - [Binding Redirect Configuration](#binding-redirect-configuration)
- [Aggregate NuGet packages details](#aggregate-nuget-packages-details)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Projects Relationship Graph](#projects-relationship-graph)
- [Project Details](#project-details)

  - [LoginApp\LoginApp.csproj](#loginapploginappcsproj)


## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 1 | All require upgrade |
| Total NuGet Packages | 1 | All packages need upgrade |
| Total Code Files | 23 |  |
| Total Code Files with Incidents | 17 |  |
| Total Lines of Code | 2051 |  |
| Total Number of Issues | 2636 |  |
| Estimated LOC to modify | 2633+ | at least 128.4% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [LoginApp\LoginApp.csproj](#loginapploginappcsproj) | net48 | 🟡 Medium | 1 | 2633 | 0 | 2633+ | ClassicWinForms, Sdk Style = False |

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 0 | 0.0% |
| ⚠️ Incompatible | 0 | 0.0% |
| 🔄 Upgrade Recommended | 1 | 100.0% |
| ***Total NuGet Packages*** | ***1*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 2292 | High - Require code changes |
| 🟡 Source Incompatible | 341 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1506 |  |
| ***Total APIs Analyzed*** | ***4139*** |  |

## Aggregate NuGet packages details

| Package | Current Version | Suggested Version | Projects | Description |
| :--- | :---: | :---: | :--- | :--- |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | [LoginApp.csproj](#loginapploginappcsproj) | NuGet package upgrade is recommended |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms | 2292 | 87.0% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |
| GDI+ / System.Drawing | 339 | 12.9% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 322 | 12.2% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| Legacy Configuration System | 2 | 0.1% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| T:System.Windows.Forms.Button | 291 | 11.1% | Binary Incompatible |
| T:System.Windows.Forms.Label | 149 | 5.7% | Binary Incompatible |
| T:System.Windows.Forms.AnchorStyles | 89 | 3.4% | Binary Incompatible |
| T:System.Windows.Forms.GroupBox | 80 | 3.0% | Binary Incompatible |
| T:System.Windows.Forms.DataGridViewTextBoxColumn | 76 | 2.9% | Binary Incompatible |
| T:System.Windows.Forms.Panel | 73 | 2.8% | Binary Incompatible |
| T:System.Windows.Forms.TextBox | 58 | 2.2% | Binary Incompatible |
| T:System.Drawing.GraphicsUnit | 58 | 2.2% | Source Incompatible |
| T:System.Drawing.FontStyle | 58 | 2.2% | Source Incompatible |
| T:System.Drawing.Font | 58 | 2.2% | Source Incompatible |
| P:System.Windows.Forms.Control.Name | 55 | 2.1% | Binary Incompatible |
| P:System.Windows.Forms.Control.Location | 55 | 2.1% | Binary Incompatible |
| T:System.Windows.Forms.Control.ControlCollection | 54 | 2.1% | Binary Incompatible |
| P:System.Windows.Forms.Control.Controls | 54 | 2.1% | Binary Incompatible |
| T:System.Windows.Forms.FlatStyle | 54 | 2.1% | Binary Incompatible |
| M:System.Windows.Forms.Control.ControlCollection.Add(System.Windows.Forms.Control) | 50 | 1.9% | Binary Incompatible |
| P:System.Windows.Forms.Control.Size | 49 | 1.9% | Binary Incompatible |
| T:System.Windows.Forms.DataGridView | 47 | 1.8% | Binary Incompatible |
| P:System.Windows.Forms.Control.TabIndex | 47 | 1.8% | Binary Incompatible |
| T:System.Drawing.ContentAlignment | 42 | 1.6% | Source Incompatible |
| T:System.Windows.Forms.DataGridViewImageColumn | 40 | 1.5% | Binary Incompatible |
| T:System.Windows.Forms.Cursor | 34 | 1.3% | Binary Incompatible |
| F:System.Drawing.GraphicsUnit.Point | 29 | 1.1% | Source Incompatible |
| M:System.Drawing.Font.#ctor(System.String,System.Single,System.Drawing.FontStyle,System.Drawing.GraphicsUnit,System.Byte) | 29 | 1.1% | Source Incompatible |
| P:System.Windows.Forms.Control.Font | 29 | 1.1% | Binary Incompatible |
| T:System.Windows.Forms.PictureBox | 27 | 1.0% | Binary Incompatible |
| F:System.Drawing.FontStyle.Bold | 25 | 0.9% | Source Incompatible |
| P:System.Windows.Forms.Control.ForeColor | 21 | 0.8% | Binary Incompatible |
| E:System.Windows.Forms.Control.Click | 19 | 0.7% | Binary Incompatible |
| T:System.Drawing.Image | 19 | 0.7% | Source Incompatible |
| T:System.Windows.Forms.FormBorderStyle | 18 | 0.7% | Binary Incompatible |
| T:System.Windows.Forms.AutoScaleMode | 18 | 0.7% | Binary Incompatible |
| F:System.Windows.Forms.FlatStyle.Flat | 18 | 0.7% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.UseVisualStyleBackColor | 17 | 0.6% | Binary Incompatible |
| T:System.Windows.Forms.Cursors | 17 | 0.6% | Binary Incompatible |
| P:System.Windows.Forms.Cursors.Hand | 17 | 0.6% | Binary Incompatible |
| P:System.Windows.Forms.Control.Cursor | 17 | 0.6% | Binary Incompatible |
| M:System.Windows.Forms.Button.#ctor | 17 | 0.6% | Binary Incompatible |
| T:System.Windows.Forms.FlowLayoutPanel | 16 | 0.6% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.FlatStyle | 15 | 0.6% | Binary Incompatible |
| T:System.Windows.Forms.FormStartPosition | 15 | 0.6% | Binary Incompatible |
| M:System.Windows.Forms.Control.ResumeLayout(System.Boolean) | 14 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.DataGridViewColumn.ReadOnly | 14 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.DataGridViewColumn.Name | 14 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.DataGridViewColumn.HeaderText | 14 | 0.5% | Binary Incompatible |
| M:System.Windows.Forms.Control.SuspendLayout | 14 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.Text | 14 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.Image | 13 | 0.5% | Binary Incompatible |
| T:System.Windows.Forms.FlatButtonAppearance | 13 | 0.5% | Binary Incompatible |
| P:System.Windows.Forms.ButtonBase.FlatAppearance | 13 | 0.5% | Binary Incompatible |

## Projects Relationship Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>⚙️&nbsp;LoginApp.csproj</b><br/><small>net48</small>"]
    click P1 "#loginapploginappcsproj"

```

## Project Details

<a id="loginapploginappcsproj"></a>
### LoginApp\LoginApp.csproj

#### Project Info

- **Current Target Framework:** net48
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: False
- **Project Kind:** ClassicWinForms
- **Dependencies**: 0
- **Dependants**: 0
- **Number of Files**: 34
- **Number of Files with Incidents**: 17
- **Lines of Code**: 2051
- **Estimated LOC to modify**: 2633+ (at least 128.4% of the project)

#### Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["LoginApp.csproj"]
        MAIN["<b>⚙️&nbsp;LoginApp.csproj</b><br/><small>net48</small>"]
        click MAIN "#loginapploginappcsproj"
    end

```

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 2292 | High - Require code changes |
| 🟡 Source Incompatible | 341 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1506 |  |
| ***Total APIs Analyzed*** | ***4139*** |  |

#### Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Configuration System | 2 | 0.1% | Legacy XML-based configuration system (app.config/web.config) that has been replaced by a more flexible configuration model in .NET Core. The old system was rigid and XML-based. Migrate to Microsoft.Extensions.Configuration with JSON/environment variables; use System.Configuration.ConfigurationManager NuGet package as interim bridge if needed. |
| GDI+ / System.Drawing | 339 | 12.9% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms Legacy Controls | 322 | 12.2% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| Windows Forms | 2292 | 87.0% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

