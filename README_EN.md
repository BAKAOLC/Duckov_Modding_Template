**Language**: **English** | [中文](README.md)

# Escape from Duckov Modding Template

## Template Overview

This is a template project for developing **Escape from Duckov** game mods based on the **Harmony** framework. The template has pre-configured most commonly used references and dependencies. Users only need to modify some configurations to start developing their own mods.

## Template Purpose

- Develop Escape from Duckov mods that require the Harmony framework
- Pre-configured common references and dependencies
- Provides standardized mod loading and initialization flow
- Integrated logging system and Harmony patch loading mechanism

## Project Structure

```
Duckov_Modding_Template/
├── Duckov_ModPreloader/      # Mod preloader project
│   ├── Duckov_ModPreloader.csproj
│   ├── Constant.cs           # Mod constants configuration
│   ├── HarmonyLoader.cs      # Harmony loader
│   ├── ModBehaviour.cs       # Mod behavior base class
│   ├── ModLoader.cs          # Mod loader
│   ├── ModLogger.cs          # Logging system
│   └── info.ini              # Mod info file
└── ModAssembly/               # Mod main assembly project
    ├── ModAssembly.csproj
    ├── ModEntry.cs           # Mod entry class
    └── ModConstant.cs        # Mod constants class
```

## Usage Instructions

### Required Modifications

#### Duckov_ModPreloader Project

##### Duckov_ModPreloader.csproj

Modify the following configuration items:

- **AssemblyName**: Change to your mod's name, which will also serve as the mod's namespace
- **DuckovPath**: Change to the Escape from Duckov installation directory

##### info.ini

Modify the following configuration items:

- **name**: The mod's name, must match the AssemblyName in the Duckov_ModPreloader project
- **displayName**: The mod's display name
- **description**: The mod's description

##### Constant.cs

Modify the following configuration items:

- **ModId**: The mod's namespace, must match the RootNamespace in the ModAssembly project
- **ModName**: The mod's display name, used for logging and other outputs
- **HarmonyId**: The mod's Harmony identifier to avoid conflicts with other mods
- **TargetAssemblyName**: The mod's assembly name; the dll file name must match the AssemblyName in the ModAssembly project

#### ModAssembly Project

##### ModAssembly.csproj

Modify the following configuration items:

- **RootNamespace**: The mod's namespace, recommended to match the AssemblyName in the Duckov_ModPreloader project
- **DuckovPath**: Change to the Escape from Duckov installation directory

##### ModEntry.cs (Optional File)

The mod's entry class for initializing the mod, containing two methods:

- **Initialize**: Called when the mod is loaded
- **Uninitialize**: Called when the mod is unloaded

> **Note**: These two methods must be `public static` and have no parameters. If you don't need initialization/unloading logic, you can omit these methods.

##### ModConstant.cs (Optional File)

The mod's constants class for recording constants used within the mod to avoid duplicate definitions.

## Development Workflow

1. Modify the configuration items mentioned above
2. Write the mod's logic code in the ModAssembly project
3. Compile to generate mod files

## Compilation Instructions

### Recommended Configuration

It is recommended to use the **Release** configuration for compilation to achieve optimal performance.

### Compilation Method

Simply compile the **ModAssembly** project. Output files are located at:

```
ModAssembly/bin/Release/netstandard2.1/
```

After compilation, the following files will be generated:

- `ModAssembly.dll` - Main assembly
- `<AssemblyName>.dll` - Preloader assembly
- `info.ini` - Mod info file
- `*.deps.json` - Dependency files
- `*.pdb` - Debug symbol files

## Installation Instructions

### Installation Steps

1. Copy all files from the compilation output directory to the Escape from Duckov mod directory:

   ```
   Game Installation Directory/Duckov_Data/Mods/<Mod Name>/
   ```

2. Ensure the following files are in the mod directory:

   - `ModAssembly.dll`
   - `<AssemblyName>.dll`
   - `info.ini`

3. Launch the game and select the mod from the in-game mod menu

### Dependency Management

#### Auto-Load Harmony Dependency

The mod will automatically check if Harmony dependencies are loaded into the assembly. If Harmony dependencies are not found, the mod will wait for other mods to load and then recheck until any Harmony dependency is loaded into the assembly.

You can also place the `0Harmony.dll` file in the mod directory for use as a dependency when Harmony dependencies are not found during mod loading.

**Obtaining the Harmony DLL:**

- Get it from the [Harmony GitHub repository](https://github.com/pardeike/Harmony)
- Download the corresponding Lib.Harmony NuGet package and extract the `0Harmony.dll` file
- Ensure the Harmony version you use is compatible with your mod

**File Location:**

```
Game Installation Directory/Duckov_Data/Mods/<Mod Name>/0Harmony.dll
```

## Development Tips

### Harmony Patch Example

```csharp
using HarmonyLib;

namespace TemplateMod
{
    [HarmonyPatch(typeof(TargetClass), "TargetMethod")]
    class TargetClassPatch
    {
        static void Prefix()
        {
            ModLogger.Log("Before original method");
        }

        static void Postfix()
        {
            ModLogger.Log("After original method");
        }
    }
}
```

### Logging Output

Use the `ModLogger` class to output log information:

```csharp
ModLogger.Log("Normal message");
ModLogger.LogWarning("Warning message");
ModLogger.LogError("Error message");
```

## Important Notes

1. **Namespace**: Ensure that namespaces in all files are correctly configured, otherwise it may conflict with other mods or fail to load properly
2. **Assembly Name**: The AssemblyName of ModAssembly must match the TargetAssemblyName in Constant.cs, otherwise it will fail to load properly
3. **HarmonyId**: Use a unique HarmonyId to avoid conflicts with other mods
4. **Configuration File**: The name in info.ini must match the AssemblyName of Duckov_ModPreloader, otherwise it will fail to load properly

## License

See the [LICENSE](LICENSE) file for details

## Contributing

Issues and suggestions are welcome!

