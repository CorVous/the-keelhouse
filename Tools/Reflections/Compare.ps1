$ErrorActionPreference='Stop'
 Add-Type -TypeDefinition (Get-Content Tools/Reflections/Compare.cs -Raw) -ReferencedAssemblies System.Drawing.Common,System.Drawing.Primitives,System.Runtime.InteropServices,System.Private.Windows.Core,System.Private.Windows.GdiPlus
[ResolvePixels]::Check((Resolve-Path Tools/Reflections/Output).Path)
Get-Content Tools/Reflections/Output/Delta.tsv
