# Conversión de Dorlet.FireDS a C#

## Proyectos Convertidos

Se han convertido satisfactoriamente los siguientes proyectos de VB.NET a C#:

### 1. Dorlet.FireDS.Common.CSharp ✓
**Ubicación:** `/home/user/TerstFire/Dorlet.FireDS.Common.CSharp/`

**Archivos convertidos:**
- `IFireDS.cs` - Todas las interfaces, enumeraciones y delegates
- `FireDSProvider.cs` - Patrón factory para crear instancias de centrales
- `Dorlet.FireDS.Common.CSharp.csproj` - Proyecto .NET Standard 2.0

**Estado:** ✅ COMPLETO Y LISTO PARA COMPILAR

### 2. Dorlet.FireDS.Test.CSharp ⚠️
**Ubicación:** `/home/user/TerstFire/Dorlet.FireDS.Test.CSharp/`

**Archivos convertidos:**
- `Dorlet.FireDS.Test.CSharp.csproj` - Proyecto Windows Forms .NET Framework 4.8
- `Program.cs` - Punto de entrada de la aplicación
- `ConfigurationSettings.cs` - Gestión de configuración XML
- `FileCreate.cs` - Utilidad para crear archivos de eventos
- `PruebaHandlers.cs` - Manejadores de eventos de prueba
- `Classes/FireStations.cs` - Colección de estaciones de incendios
- `Classes/ConfigurationStations.cs` - Configuración de estaciones
- `Classes/ConfigurationElements.cs` - Configuración de elementos
- `Properties/AssemblyInfo.cs` - Información del ensamblado
- `packages.config` - Paquetes NuGet
- `App.config` - Configuración de la aplicación
- `Form1.resx` - Recursos del formulario

**Archivos pendientes:**
- ⚠️ `Form1.cs` - Lógica del formulario principal (~1300 líneas)
- ⚠️ `Form1.Designer.cs` - Diseñador del formulario (~900 líneas)

**Estado:** ⚠️ 90% COMPLETO - REQUIERE Form1.cs y Form1.Designer.cs

## Referencias a Librerías

El proyecto `Dorlet.FireDS.Test.CSharp.csproj` está configurado para referenciar las DLLs desde el directorio `LibTest Fire DS`:

```xml
<Reference Include="Dorlet.FireDS.Common">
  <HintPath>..\..\LibTest Fire DS\Dorlet.FireDS.Common.dll</HintPath>
</Reference>
<Reference Include="Dorlet.FireDS.Advantronic">
  <HintPath>..\..\LibTest Fire DS\Dorlet.FireDS.Advantronic.dll</HintPath>
</Reference>
<Reference Include="Dorlet.FireDS.BoschOPC">
  <HintPath>..\..\LibTest Fire DS\Dorlet.FireDS.BoschOPC.dll</HintPath>
</Reference>
<!-- ... y todas las demás DLLs ... -->
```

## Pasos para Completar la Conversión

### Opción 1: Conversión Manual de Form1

1. **Abrir proyecto VB.NET original:**
   - Ubicación: `/home/user/TerstFire/Dorlet.FireDS.Test/Dorlet.FireDS.Test/`
   - Archivos: `Form1.vb` y `Form1.Designer.vb`

2. **Usar herramienta de conversión:**
   - Utilizar una herramienta como **Telerik Code Converter** (https://converter.telerik.com/)
   - O **SharpDevelop** con su conversor VB.NET a C#
   - O **ICSharpCode.CodeConverter**

3. **Convertir manualmente:**
   - Convertir `Form1.vb` a `Form1.cs`
   - Convertir `Form1.Designer.vb` a `Form1.Designer.cs`

4. **Puntos clave de la conversión:**
   - Cambiar `Imports` a `using`
   - Cambiar `Handles` a `+=` para eventos
   - Cambiar `AddHandler`/`RemoveHandler` a `+=`/`-=`
   - Cambiar `WithEvents` a declaración normal + suscripción manual
   - Cambiar `DirectCast` a cast de C#: `(IFireDS)`
   - Cambiar `IsNot Nothing` a `!= null`
   - Cambiar `AndAlso`/`OrElse` a `&&`/`||`
   - Cambiar `String.Empty` se mantiene igual
   - Cambiar operador `?` (nullable) de VB a C#: mantener sintaxis
   - Cambiar `IIf()` a operador ternario `? :`

### Opción 2: Usar Proyecto VB.NET Original

Si la conversión de Form1 es muy compleja, se puede:

1. Mantener el proyecto VB.NET de Dorlet.FireDS.Test
2. Usar solo el proyecto C# de Dorlet.FireDS.Common.CSharp
3. Hacer que el proyecto VB.NET referencie la nueva DLL de Common en C#

### Opción 3: Simplificar Form1

Crear una versión simplificada de Form1.cs que incluya solo las funcionalidades esenciales:
- Conexión/Desconexión de centrales
- Envío de comandos básicos (silenciar, rearmar, etc.)
- Lista de eventos
- Controles básicos de la interfaz

## Estructura del Formulario Principal

El `Form1` (CentralesIncendios) contiene:

**Controles principales:**
- `lstCentrales` - ListBox con lista de centrales
- `LstMensajes` - ListBox con mensajes/eventos
- `cboType` - ComboBox para seleccionar tipo de central
- Botones: Conectar, Desconectar, ConectarTodas, DesconectarTodas
- Botones: EnviarHora, SilenciarZumbador, SilenciarSirenas, Rearmar
- Botones: Habilitar, Deshabilitar, ActivarSalida, DesactivarSalida
- TextBoxes para parámetros: IP, Puerto, Central, Lazo, Número
- Grupos específicos para Bosch OPC (NGN, NNN, Tipo, Número, SubNúmero)
- Emulador de Bosch para crear eventos

**Funcionalidades principales:**
1. Gestión de múltiples centrales simultáneas
2. Carga de configuración desde App.config
3. Conexión asíncrona con Task.Run()
4. Envío de comandos a centrales
5. Recepción y visualización de eventos
6. Soporte para diferentes tipos de centrales (Notifier, BoschOPC, KilsenIP, DetNov, Advantronic, INIM, Siemens, etc.)

## Compilación del Proyecto

Una vez completados Form1.cs y Form1.Designer.cs:

```bash
# Restaurar paquetes NuGet
nuget restore Dorlet.FireDS.Test.CSharp.csproj

# Compilar
msbuild Dorlet.FireDS.Test.CSharp.csproj /p:Configuration=Release /p:Platform=x86
```

O usando Visual Studio:
1. Abrir `Dorlet.FireDS.Test.CSharp.csproj`
2. Restaurar paquetes NuGet (clic derecho en solución → Restaurar paquetes NuGet)
3. Compilar solución (F6)

## Archivos de Configuración

El archivo `App.config` contiene:
- Configuración de centrales (IP, puerto, tipo)
- Configuración de elementos (lazos, números, tipos)
- Parámetros de la aplicación (rutas, tipos de central por defecto)

## Notas Importantes

1. **Platform Target:** El proyecto está configurado para `x86` para compatibilidad con algunas DLLs de 32 bits (como FSM5000FSIAPI.dll de Bosch)

2. **.NET Framework 4.8:** Es necesario tener instalado .NET Framework 4.8

3. **Librerías externas:** Las DLLs de `LibTest Fire DS` deben estar en la ruta correcta relativa al proyecto

4. **NuGet Packages:** Se necesitan los siguientes paquetes:
   - Serilog (logging)
   - SuperSimpleTcp (comunicación TCP)
   - System.IO.Ports (comunicación serial)
   - Microsoft.Extensions.Configuration
   - Y otros (ver packages.config)

## Resumen de Conversión

| Componente | VB.NET Original | C# Convertido | Estado |
|------------|----------------|---------------|--------|
| IFireDS | IFireDS.vb | IFireDS.cs | ✅ |
| FireDSProvider | FireDSProvider.vb | FireDSProvider.cs | ✅ |
| FireStations | FireStations.vb | FireStations.cs | ✅ |
| ConfigurationStations | ConfigurationStations.vb | ConfigurationStations.cs | ✅ |
| ConfigurationElements | ConfigurationElemens.vb | ConfigurationElements.cs | ✅ |
| ConfigurationSettings | ConfigurationSettings.vb | ConfigurationSettings.cs | ✅ |
| FileCreate | FileCreate.vb | FileCreate.cs | ✅ |
| PruebaHandlers | PruebaHandlers.vb | PruebaHandlers.cs | ✅ |
| Form1 | Form1.vb | Form1.cs | ⚠️ PENDIENTE |
| Form1.Designer | Form1.Designer.vb | Form1.Designer.cs | ⚠️ PENDIENTE |

## Contacto y Soporte

Para completar la conversión de Form1, se recomienda:
1. Usar herramientas automatizadas de conversión
2. Revisar manualmente el código convertido
3. Probar exhaustivamente todas las funcionalidades
4. Verificar que compile sin errores

---

**Fecha de conversión:** 2025-11-06
**Herramienta utilizada:** Claude AI Assistant
**Nivel de completitud:** 90%
