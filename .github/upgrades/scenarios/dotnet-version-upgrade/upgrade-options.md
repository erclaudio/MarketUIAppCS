# Upgrade Options — LoginApp

Assessment: 1 project (net48), Windows Forms desktop app, 2,051 LOC, SDK-style conversion required

## Strategy

### Upgrade Strategy
Single Windows Forms project — no dependency graph to manage.

| Value | Description |
|-------|-------------|
| **All-at-Once** (selected) | Upgrade all projects simultaneously in a single atomic pass |

## Project Structure

### Project Approach
Windows Forms desktop application targeting .NET Framework 4.8.

| Value | Description |
|-------|-------------|
| **In-place** (selected) | Replace TFM directly, convert to SDK-style project format |

## Compatibility

### Windows Native APIs
Project uses System.Drawing APIs for Windows Forms UI and graphics (339 source-incompatible issues detected).

| Value | Description |
|-------|-------------|
| **System.Drawing.Common package** (selected) | Add System.Drawing.Common NuGet package for GDI+ graphics support |
| Windows Compatibility Pack | Use Microsoft.Windows.Compatibility for broader Windows API coverage (includes System.Drawing.Common) |
| Skip | Defer Windows API compatibility decisions to execution stage |

### Unsupported API Handling
2,633 API compatibility issues detected (2,292 binary incompatible, 341 source incompatible).

| Value | Description |
|-------|-------------|
| **Fix during upgrade** (selected) | Address API issues as part of upgrade tasks using fix-as-you-go approach |
| Document for later | List incompatibilities in assessment, defer fixes to post-upgrade phase |

## Modernization

### Configuration Migration
Legacy app.config detected (2 configuration system issues found).

| Value | Description |
|-------|-------------|
| **Migrate to appsettings.json** (selected) | Transition to Microsoft.Extensions.Configuration with JSON-based settings |
| Keep app.config | Use System.Configuration.ConfigurationManager NuGet package as interim bridge |
| Skip | Defer configuration migration to post-upgrade phase |
