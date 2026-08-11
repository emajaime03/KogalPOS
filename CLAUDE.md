# KogalPOS — Guía para Claude Code

Sistema POS de escritorio. **C# · .NET Framework 4.8 · WinForms · DevExpress v19.1 · SQL Server · `.csproj` clásico (no SDK-style).**

## Documento canónico de arquitectura

**Antes de crear cualquier pantalla, entidad o repositorio, leer `.agent/workflows/arquitectura-pos.md`.**
Ese archivo es la fuente de verdad: describe las capas, los patrones (Singleton, Req/Res, Unit of Work, Repository, Mapper, Observer, i18n), los formularios base y el checklist exhaustivo paso a paso para agregar una pantalla nueva. No duplicar esa información acá; este archivo sólo agrega lo que no está allí.

`.agent/workflows/plan-ventas-pos.md` documenta el circuito de ventas.

## Los dos stacks paralelos (fuente habitual de confusión)

El repo tiene **dos pilas independientes** con nombres casi idénticos. Confundirlas es el error más común:

| | Stack **Services** (framework / seguridad) | Stack **Business** (negocio) |
|---|---|---|
| Proyecto | `Services/` | `BLL/` + `DAL/` + `Domain/` (raíz) |
| Namespaces | `Services.DAL`, `Services.BLL`, `Services.Domain` | `DAL`, `BLL`, `Domain` |
| Factory | `Services.DAL.Factories.ApplicationFactory` | `DAL.Factories.BusinessFactory` |
| UnitOfWork | `UnitOfWorkSqlServer` → `ServicesUnitOfWorkAdapter` | `BusinessUnitOfWork` → `BusinessUnitOfWorkAdapter` |
| Connection string | `ServicesConnectionStringSqlServer` → BD `kogalpos_services` | `BusinessConnectionStringSqlServer` → BD `kogalpos_business` |
| Contenido | Usuarios, Patentes, Familias, Log, Idioma, Backup/Restore | Artículos, Clientes, Proveedores, Ventas, Stock, Premios, Catálogos, Listas de precios |

Reglas:
- `Services` **no** puede contener lógica de negocio; sólo infraestructura.
- El stack Business **sí** referencia contratos genéricos de `Services` (`IUnitOfWork<T>`, `IGenericRepository<T>`), pero nunca al revés.
- `BusinessUnitOfWork.Create(string connectionString, ...)` está **sin implementar** (lanza `NotImplementedException`). Sólo el UoW de Services acepta connection string arbitraria — por eso `BackupBLL` vive en `Services/BLL/Services/` y usa `ApplicationFactory`.

## Build

```powershell
# Restaurar paquetes (nuget.exe está versionado en la raíz)
.\nuget.exe restore KogalPOS.sln

# Compilar
& "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" KogalPOS.sln /p:Configuration=Debug /v:minimal
```

Salida ejecutable: `UI\bin\Debug\UI.exe`. Configuración de runtime: `UI\App.config`.

**Regla crítica del `.csproj` clásico:** cada archivo `.cs` nuevo debe agregarse a mano con `<Compile Include="..." />` en el `.csproj` correspondiente. Formularios: `<SubType>Form</SubType>`; Designer y `.resx`: `<DependentUpon>frmXxx.cs</DependentUpon>`. Si no se registra, no compila (o peor, compila ignorando el archivo).

## Entorno local de desarrollo

- Instancia SQL Server: `EMA-PC` (default instance, `MSSQL16` / SQL Server 2022), autenticación integrada.
- Bases: `kogalpos_services`, `kogalpos_business`.
- **La cuenta de servicio de SQL Server es `NT Service\MSSQLSERVER` (virtual account).** Esto importa para todo lo que use `BACKUP` / `RESTORE` / `BULK INSERT` / `OPENROWSET`: esas rutas las resuelve **el servicio**, no el usuario logueado. La cuenta de servicio **no tiene acceso a nada dentro de `C:\Users\emani\`** (ni al `OneDrive`). Cualquier ruta de backup debe estar en una carpeta accesible al servicio (ej. el directorio de backups por defecto de la instancia, o `C:\ProgramData\...` con ACL explícita).

Por eso el backup/restore no escribe ni lee directo en la carpeta que elige el usuario cuando el motor no llega a ella: usa `C:\ProgramData\KogalPOS\BackupTemporal` como carpeta intermedia (ver `Services/DAL/Tools/Helpers/CarpetaIntermediaBackup.cs`) y la aplicación mueve el archivo entre esa carpeta y el destino final con sus propios permisos.

Diagnóstico rápido de acceso a archivos desde el motor:
```powershell
sqlcmd -S EMA-PC -E -Q "EXEC master.dbo.xp_fileexist 'C:\ruta\al\archivo.bak';"
sqlcmd -S EMA-PC -E -Q "RESTORE FILELISTONLY FROM DISK = N'C:\ruta\al\archivo.bak';"
```

## Convenciones de código

- Idioma: **todo en español** — nombres de clases, métodos, variables, comentarios, mensajes y commits. Los tipos del framework en `Services` quedaron en inglés (`Repository`, `Backup`, `Restore`); respetar lo que ya existe en cada archivo.
- Regiones `#region "PROPIEDADES" / "CONSTRUCTOR" / "METODOS" / "EVENTOS"` en formularios y BLL: mantener el estilo del archivo que se edita.
- Todo texto visible al usuario pasa por `.Translate()` y debe existir en **ambos** `UI/I18n/es-MX` y `UI/I18n/en-US`. La clave es siempre el texto en español.
- Excepciones en BLL: capturar, devolver `Res*` con `Success = false` y `Message`, y llamar `ex.Handle(this)`.
- Los borrados son **lógicos** (campo `Estado` de tipo `E_Estados`), nunca `DELETE` físico.
- ADO.NET puro con `SqlParameter`; nunca concatenar valores en el SQL. Los identificadores (nombres de BD/tabla) que sí se interpolan deben ir entre corchetes y validados contra una lista conocida.

## Archivos que NO son parte del código

`build.log`, `build_ascii.log`, `build_errors.txt`, `build_plain.txt`, `msbuild.log`, `log/`, `packages/`, `.vs/` — artefactos de compilación y ejecución. No editarlos ni tomarlos como referencia de estado actual.
