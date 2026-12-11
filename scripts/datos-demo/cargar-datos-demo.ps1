<#
===============================================================================
 KogalPOS - Regenerar los datos de demostración
===============================================================================
 1. Compila la solución (Debug), para que las DLL de UI\bin\Debug estén al día.
 2. Corre sql\datos-demo-limpiar.sql: BORRA todos los datos de negocio, la
    bitácora, los usuarios demo y la familia Gerencia.
 3. Compila CargarDatosDemo.cs contra las DLL de UI\bin\Debug y lo ejecuta con
    una copia de UI.exe.config (mismas conexiones que la aplicación).

 HACER UN BACKUP DE LAS DOS BASES ANTES DE CORRERLO.

 Uso (desde la raíz del repo):
     powershell -ExecutionPolicy Bypass -File scripts\datos-demo\cargar-datos-demo.ps1
     ... -Servidor OTRA-PC        # instancia SQL (por defecto EMA-PC)
     ... -SinCompilarSolucion     # usar las DLL ya compiladas
===============================================================================
#>
param(
    [string]$Servidor = "EMA-PC",
    [switch]$SinCompilarSolucion
)

$ErrorActionPreference = "Stop"
$raiz    = (Resolve-Path "$PSScriptRoot\..\..").Path
$debug   = Join-Path $raiz "UI\bin\Debug"
$salida  = Join-Path $PSScriptRoot "bin"
$msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
$csc     = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\Roslyn\csc.exe"

if (-not $SinCompilarSolucion) {
    Write-Host "Compilando la solución..."
    & $msbuild (Join-Path $raiz "KogalPOS.sln") /p:Configuration=Debug /v:minimal /nologo
    if ($LASTEXITCODE -ne 0) { throw "La solución no compiló." }
}

Write-Host "Limpiando las bases..."
& sqlcmd -S $Servidor -E -b -f 65001 -i (Join-Path $raiz "sql\datos-demo-limpiar.sql")
if ($LASTEXITCODE -ne 0) { throw "Falló sql\datos-demo-limpiar.sql." }

Write-Host "Compilando el cargador..."
New-Item -ItemType Directory -Force $salida | Out-Null
Copy-Item "$debug\*.dll" $salida -Force
Copy-Item "$debug\UI.exe.config" (Join-Path $salida "CargarDatosDemo.exe.config") -Force
$refs = "BLL.dll", "DAL.dll", "Domain.dll", "Services.dll" | ForEach-Object { "/reference:$debug\$_" }
& $csc /nologo /codepage:65001 /target:exe /platform:anycpu "/out:$salida\CargarDatosDemo.exe" $refs `
    /reference:System.Configuration.dll (Join-Path $PSScriptRoot "CargarDatosDemo.cs")
if ($LASTEXITCODE -ne 0) { throw "El cargador no compiló." }

Write-Host "Cargando los datos..."
Push-Location $salida
try {
    & ".\CargarDatosDemo.exe"
    if ($LASTEXITCODE -ne 0) { throw "La carga terminó con error (ver arriba y el log de la aplicación)." }
}
finally { Pop-Location }
