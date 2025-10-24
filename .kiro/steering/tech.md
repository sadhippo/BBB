# Technology Stack

## Framework & Platform
- **Engine**: MonoGame 3.8.* (Cross-platform .NET game framework)
- **Language**: C# (.NET 8.0)
- **Platform**: Windows Desktop (DesktopGL)
- **Graphics**: 2D sprite-based rendering with virtual resolution system

## Project Configuration
- **Target Framework**: net8.0
- **Output Type**: WinExe (Windows executable)
- **Roll Forward**: Major (allows newer .NET versions)

## Key Dependencies
```xml
<PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.*" />
<PackageReference Include="MonoGame.Content.Builder.Task" Version="3.8.*" />
```

## Resolution System
- **Virtual Resolution**: 1024x768 (internal game rendering)
- **Window Resolution**: 1920x1080 (actual window size)
- **Scaling**: Uniform scaling with letterboxing for consistent gameplay
- **Configuration**: Centralized in `GameConfig.cs` class

## Content Pipeline
- **Content Root**: `Content/` directory
- **Asset Processing**: MonoGame Content Builder (.mgcb files)
- **Fonts**: SpriteFont format (DefaultFont.spritefont, LargeFont.spritefont)
- **Textures**: PNG format, organized by category (player/, enemy/, bubbles/, etc.)

## Common Development Commands
```bash
# Build project
dotnet build

# Run project
dotnet run

# Restore tools (MonoGame content builder)
dotnet tool restore

# Clean build artifacts
dotnet clean
```

## Performance Considerations
- **Target**: 60 FPS gameplay
- **Bubble Limit**: Performance-conscious bubble management
- **Texture Management**: Shared textures via TextureManager class
- **Memory**: Efficient object pooling for certain projectile types and effects