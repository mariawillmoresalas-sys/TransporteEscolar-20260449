# #Transporte Escolar

**Sistema de gestión de transporte escolar**

**Estudiante:** María Teresa Salas Willmore  
**Matrícula:** 2026-0449  
**Asignatura:** ISW-123-50  
**Universidad:** Universidad Central del Este (UCE)

## Qué hace el proyecto

Transporte Escolar es una aplicación de escritorio desarrollada en C# con Windows Forms. Su propósito es facilitar la organización de la información de un servicio de transporte escolar.

El sistema permite registrar estudiantes y sus tutores, asignar rutas, controlar los pagos mensuales y consultar los registros realizados. También cuenta con un apartado de reportes para visualizar un resumen de los pagos y exportar la información a un archivo de texto.

Para guardar y consultar la información se utiliza una base de datos en SQL Server.

## Funciones principales

- Registrar estudiantes y tutores.
- Seleccionar el parentesco del responsable.
- Registrar y consultar rutas.
- Consultar los estudiantes registrados.
- Registrar los pagos mensuales.
- Consultar los pagos y sus estados.
- Identificar los pagos realizados y los pagos con atraso.
- Consultar un resumen general de los pagos.
- Exportar reportes en archivos TXT.
- Mostrar una barra de progreso durante la exportación.
- Validar los datos antes de guardarlos.

## Reglas del negocio

- El estudiante debe tener un nombre y un teléfono.
- Cada estudiante debe tener un tutor registrado.
- Para registrar un estudiante se debe seleccionar una ruta.
- La cuota mensual debe ser mayor que cero.
- No se permite registrar estudiantes con el mismo nombre, sin importar las diferencias entre mayúsculas y minúsculas.
- Para registrar un pago se debe seleccionar un estudiante y un mes.
- Cada pago debe estar relacionado con un estudiante registrado.
- El sistema diferencia entre los estados Pagado y PagadoConAtraso.

## Tecnologías utilizadas

- C#
- Windows Forms
- .NET 10.0
- Microsoft SQL Server
- SQL Server Management Studio
- Microsoft.Data.SqlClient
- Visual Studio

## Base de datos

La base de datos utilizada en el proyecto se llama TransporteEscolar.

Contiene cuatro tablas principales:

| Tabla | Información |

| Ruta | Rutas disponibles para el transporte. |
| Tutor | Datos de los padres y responsables. |
| Estudiante | Información de los estudiantes. |
| Pago | Pagos mensuales y sus estados. |

Las tablas están relacionadas para asociar cada estudiante con su tutor y su ruta, y permitir que los pagos correspondan al estudiante correcto.

## Cómo utilizar el sistema

Para utilizar el programa, se debe abrir el proyecto en Visual Studio y comprobar que SQL Server esté funcionando y que exista la base de datos `TransporteEscolar`.

Después se ejecuta la aplicación con F5.

En el apartado de estudiantes se completan los datos personales, la información del tutor y la ruta correspondiente. Al guardar, los datos quedan registrados en el sistema.

Para registrar una mensualidad se entra al apartado de pagos, se selecciona un estudiante que ya esté registrado y se completan el mes, el año y el monto.

Los apartados de estudiantes, rutas y pagos permiten consultar la información guardada. En el menú de reportes se puede revisar el resumen de pagos y exportar la información a un archivo TXT.

La conexión con SQL Server debe estar configurada de acuerdo con el servidor y la base de datos disponibles en el equipo.

## Dónde está cada requisito del proyecto

| Requisito | Archivo y método |

| Validaciones | `Estudiante.cs → Validar()` |
| Ciclos y listas | `GestorTransporte.cs` → `RegistrarEstudiante()` |
| Evento propio | `GestorTransporte.cs` → `PagoRegistrado` |
| Dos suscriptores | `Form1.cs` → `MostrarConfirmacionPago()` y `AgregarPagoALista()` |
| Delegados y filtros | `GestorTransporte.cs` → `FiltrarEstudiantes()` |
| Asincronía | `Form1.cs` → `btnExportarReporte_Click()` |
| Exportación asíncrona | `GeneradorReporte.cs` → `ExportarReporteAsync()` |
| Excepción personalizada | `PagoInvalidoException` |
| Enumeración | `EstadoPago` |
| Interfaz propia | `Ivalidable` |
| Comparación de estudiantes | `Estudiante.cs` → `CompareTo()` |
| Atributo personalizado | `MostrarEnReporteAttribute` |
| Reflection | `GeneradorReporte.cs` → `GetCustomAttribute()` |
| Construcción de reportes | `GeneradorReporte.cs` → `GenerarReporte()` |
| Formato dominicano | `CultureInfo("es-DO")` |

Los archivos y métodos correspondientes a los requisitos de record, genéricos, métodos de extensión, herencia, IEnumerable y switch con patrones deben identificarse y verificarse antes de completar la documentación definitiva.

## Capturas de pantalla

Se incluirán imágenes del programa funcionando para mostrar las principales partes del sistema:

- Pantalla principal.
- Registro de estudiantes.
- Consulta de estudiantes.
- Listado de rutas.
- Registro de pagos mensuales.
- Consulta de pagos.
- Menú de reportes y exportación.
- Ejemplo de una validación de datos incorrectos.

## Dificultades y aprendizajes

Durante el desarrollo surgieron algunas dificultades relacionadas con la organización de los controles, la conexión con SQL Server y las consultas de información.

Una de las dificultades fue que la tabla de registros desaparecía al ocultar los GroupBox. Para solucionarlo, fue necesario cambiar su ubicación y colocarla directamente en el formulario principal.

También se corrigió una consulta que mostraba los pagos en lugar de las rutas. Otro inconveniente fue la diferencia entre el nombre de la columna `Anio` en SQL Server y la propiedad `Año` utilizada en C#.

Además, se corrigió un registro que tenía una cuota mensual de cero y provocaba un mensaje de validación al iniciar el programa.

Con este proyecto pude practicar la conexión de Windows Forms con SQL Server, el almacenamiento y recuperación de información, las validaciones, los eventos y las operaciones asíncronas.

También aprendí a organizar mejor las clases y a comprobar que cada botón realizara la función correspondiente. Fue un proceso en el que tuve que revisar errores, probar diferentes partes del sistema y realizar ajustes hasta conseguir el funcionamiento esperado.

## Autoría

Proyecto académico individual desarrollado para la asignatura ISW-123-50 de la Universidad Central del Este.
