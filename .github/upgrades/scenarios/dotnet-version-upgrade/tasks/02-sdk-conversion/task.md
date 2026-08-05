# 02-sdk-conversion: Convert LoginApp to SDK-style project format

Convert the LoginApp.csproj from legacy .NET Framework project format to modern SDK-style format while keeping the current net48 target framework. This is a prerequisite for upgrading to .NET 10, as modern .NET requires SDK-style projects.

The conversion will:
- Replace verbose legacy csproj XML with concise SDK-style format
- Migrate packages.config to PackageReference format (if present)
- Enable Windows Desktop support for Windows Forms
- Remove unnecessary project file boilerplate

Assessment shows the project uses Classic Windows Forms (not SDK-style), so this conversion is required before the TFM upgrade.

**Done when**: Project file converted to SDK-style format, still targeting net48, solution builds successfully on current framework, all package references migrated to PackageReference format
