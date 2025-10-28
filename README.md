**Language**: [English](README_EN.md) | **中文**

# Escape from Duckov 模组开发模板

## 模板简介

这是一个用于开发 **Escape from Duckov** 游戏模组的模板项目，基于 **Harmony** 框架进行开发。本模板已配置大部分常用的引用和依赖，使用者只需要修改一些配置即可开始开发自己的模组。

## 模板用途

- 开发需要使用 Harmony 框架的 Escape from Duckov 模组
- 已配置常用的引用和依赖
- 提供标准化的模组加载和初始化流程
- 集成日志系统和 Harmony 补丁加载机制

## 项目结构

```
Duckov_Modding_Template/
├── Duckov_ModPreloader/      # 模组预加载器项目
│   ├── Duckov_ModPreloader.csproj
│   ├── Constant.cs           # 模组常量配置
│   ├── HarmonyLoader.cs      # Harmony 加载器
│   ├── ModBehaviour.cs       # 模组行为基类
│   ├── ModLoader.cs          # 模组加载器
│   ├── ModLogger.cs          # 日志系统
│   └── info.ini              # 模组信息文件
└── ModAssembly/               # 模组主程序项目
    ├── ModAssembly.csproj
    ├── ModEntry.cs           # 模组入口类
    └── ModConstant.cs        # 模组常量类
```

## 使用说明

### 需要修改的内容

#### Duckov_ModPreloader 项目

##### Duckov_ModPreloader.csproj

需要修改以下配置项：

- **AssemblyName**: 需要修改为模组的名称，同时作为模组的命名空间
- **DuckovPath**: 需要修改为 Escape from Duckov 的安装目录

##### info.ini

需要修改以下配置项：

- **name**: 模组的名称，必须与 Duckov_ModPreloader 项目中的 AssemblyName 一致
- **displayName**: 模组的显示名称
- **description**: 模组的描述

##### Constant.cs

需要修改以下配置项：

- **ModId**: 模组的命名空间，必须与 ModAssembly 项目中的 RootNamespace 一致
- **ModName**: 模组的显示名称，用于日志等输出
- **HarmonyId**: 模组的 Harmony 标识符，避免与其他模组冲突
- **TargetAssemblyName**: 模组的程序集名称，dll 文件的名称必须与 ModAssembly 项目中的 AssemblyName 一致

#### ModAssembly 项目

##### ModAssembly.csproj

需要修改以下配置项：

- **RootNamespace**: 模组的命名空间，建议与 Duckov_ModPreloader 项目中的 AssemblyName 一致
- **DuckovPath**: 需要修改为 Escape from Duckov 的安装目录

##### ModEntry.cs（可选文件）

模组的入口类，用于初始化模组，包含两个方法：

- **Initialize**: 在模组加载时调用
- **Uninitialize**: 在模组卸载时调用

> **注意**: 这两个方法必须为 `public static` 且无参数。如果不需要初始化/卸载逻辑，可以不定义这两个方法。

##### ModConstant.cs（可选文件）

模组的常量类，用于记录模组内使用的常量，避免重复定义。

## 开发流程

1. 修改上述配置项
2. 在 ModAssembly 项目中编写模组的逻辑代码
3. 编译生成模组文件

## 编译说明

### 推荐配置

建议使用 **Release** 配置进行编译，以获得最佳性能。

### 编译方法

直接编译 **ModAssembly** 项目即可。输出文件位于：

```
ModAssembly/bin/Release/netstandard2.1/
```

编译完成后会生成以下文件：

- `ModAssembly.dll` - 主程序集
- `<AssemblyName>.dll` - 预加载器程序集
- `info.ini` - 模组信息文件
- `*.deps.json` - 依赖文件
- `*.pdb` - 调试符号文件

## 安装说明

### 安装步骤

1. 将编译输出目录中的所有文件复制到 Escape from Duckov 的模组目录：

   ```
   游戏安装目录/Duckov_Data/Mods/<模组名称>/
   ```
2. 确保以下文件都在模组目录中：

   - `ModAssembly.dll`
   - `<AssemblyName>.dll`
   - `info.ini`
3. 启动游戏，在游戏内模组菜单中选择模组即可

### 依赖项管理

#### 自动加载 Harmony 依赖

模组会自动确认是否已加载 Harmony 依赖项到程序集中。如果没有找到 Harmony 依赖，模组会等待其他模组加载完成，并重新检查，直到任意 Harmony 依赖项被加载到程序集中。

你也可以通过将 `0Harmony.dll` 文件放置于模组目录下，在本模组加载时未找到 Harmony 依赖的情况下使用该文件作为依赖项。

**获取 Harmony DLL：**

- 从 [Harmony GitHub 仓库](https://github.com/pardeike/Harmony) 获取
- 下载对应的 Lib.Harmony NuGet 包并提取 `0Harmony.dll` 文件
- 确保使用的 Harmony 版本与你的模组兼容

**文件位置：**

```
游戏安装目录/Duckov_Data/Mods/<模组名称>/0Harmony.dll
```

## 开发提示

### Harmony 补丁示例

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

### 日志输出

使用 `ModLogger` 类来输出日志信息：

```csharp
ModLogger.Log("普通信息");
ModLogger.LogWarning("警告信息");
ModLogger.LogError("错误信息");
```

## 注意事项

1. **命名空间**: 需要注意检查所有文件中的命名空间是否正确配置，否则可能会与其他模组冲突或无法正常加载
2. **程序集名称**: ModAssembly 的 AssemblyName 必须与 Constant.cs 中的 TargetAssemblyName 一致，否则会无法正常加载
3. **HarmonyId**: 使用唯一的 HarmonyId 以避免与其他模组冲突
4. **配置文件**: info.ini 中的 name 必须与 Duckov_ModPreloader 的 AssemblyName 一致，否则会无法正常加载

## 许可证

详见 [LICENSE](LICENSE) 文件

## 贡献

欢迎提交问题和改进建议！
