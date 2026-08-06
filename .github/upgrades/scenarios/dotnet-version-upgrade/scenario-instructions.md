# .NET Framework 4.8 to .NET 10 Upgrade

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0

## Upgrade Options
- **Upgrade Strategy**: All-at-Once
- **Project Approach**: In-place
- **Windows Native APIs**: System.Drawing.Common package
- **Unsupported API Handling**: Fix during upgrade
- **Configuration Migration**: Migrate to appsettings.json

## Strategy
**Selected**: All-at-Once
**Rationale**: Single Windows Forms project with no dependency graph to manage

### Execution Constraints
- Single atomic upgrade — all projects updated together in one pass
- SDK-style conversion completes before TFM upgrade (separate tasks)
- Validate full solution build after upgrade
- All work done in one commit at completion (per commit strategy)

## Source Control
- **Source Branch**: translation_and_tidying
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: Single Commit at End
- **Branch Sync**: Auto (Merge)
