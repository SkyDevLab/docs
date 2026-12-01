---
title: Native library loading
description: Learn which paths the runtime will search when loading native libraries via P/Invoke. Also learn how to use SetDllImportResolver.
author: saul
ms.date: 03/14/2022
---

# Native library loading

This article explains which paths the runtime searches when loading native libraries via P/Invoke. It also shows how to use
<xref:System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver*>.

## Library name variations

To facilitate simpler cross platform P/Invoke code, the runtime adds the canonical shared library extension (`.dll`, `.so` or `.dylib`) to native library names. On Unix-based platforms, the runtime will also try prepending `lib`. These library names variations are automatically searched when you use APIs that load native libraries, such as <xref:System.Runtime.InteropServices.DllImportAttribute>.

> [!NOTE]
> Absolute paths in library names (for example, `/usr/lib/libc.so`) are treated as-is and no variations will be searched.

Consider the following example of using P/Invoke:

```csharp
[DllImport("nativedep")]
static extern int ExportedFunction();
```

When running on Windows, the DLL is searched for in the following order:

1. `nativedep`
1. `nativedep.dll` (if the library name does not already end with `.dll` or .`exe`)

When running on Linux or macOS, the runtime will try prepending `lib` and appending the canonical shared library extension. On these OSes, library name variations are tried in the following order:

1. `nativedep.so` / `nativedep.dylib`
1. `libnativedep.so` / `libnativedep.dylib` <sup>1</sup>
1. `nativedep`
1. `libnativedep` <sup>1</sup>

On Linux, the search order is different if the library name ends with `.so` or contains `.so.` (note the trailing `.`). Consider the following example:

```csharp
[DllImport("nativedep.so.6")]
static extern int ExportedFunction();
```

In this case, the library name variations are tried in the following order:

1. `nativedep.so.6`
1. `libnativedep.so.6` <sup>1</sup>
1. `nativedep.so.6.so`
1. `libnativedep.so.6.so` <sup>1</sup>

<sup>1</sup> Path is checked only if the library name does not contain a directory separator character (`/`).

## Native assets from NuGet packages

In .NET Core and .NET 5+, NuGet packages can ship platform-specific native libraries under `runtimes/{rid}/native/` (distinct from managed platform-specific assemblies under `runtimes/{rid}/lib/{tfm}/`). You don't need a custom import resolver for ordinary package assets:

- During a portable (RID-less) build or publish, the SDK preserves the `runtimes/{rid}/native/` subdirectories and records the native asset paths in the application's *.deps.json* file.
- At startup, the .NET host reads *.deps.json*, selects the assets matching the current platform's [Runtime Identifier (RID)](../../core/rid-catalog.md), and populates the native probing paths (`NATIVE_DLL_SEARCH_DIRECTORIES`) so P/Invoke calls can load them by library name without scanning arbitrary `runtimes` folders.
- During a RID-specific publish, the SDK copies only the native libraries for the target RID directly into the publish output directory.

> [!NOTE]
> Dependency metadata probing via *.deps.json* applies to .NET Core and .NET 5+. .NET Framework doesn't use *.deps.json* for native library resolution.

For more information, see [Native files in .NET packages](/nuget/create-packages/native-files-in-net-packages) and [Default probing (Native library probing)](../../core/dependency-loading/default-probing.md#native-library-probing).

## Custom import resolver

In more complex scenarios, you can use <xref:System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver*> to resolve DLL imports at runtime. In the following example, `nativedep` is resolved to `nativedep_avx2` if the CPU supports it.

> [!TIP]
> This functionality is only available in .NET Core 3.1 and .NET 5+.

[!code-csharp[import resolver](~/samples/snippets/standard/interop/pinvoke/import-resolver/Program.cs)]

## See also

- [Platform Invoke (P/Invoke)](pinvoke.md)
