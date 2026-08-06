# 04-fix-code-issues: Resolve API compatibility issues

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
