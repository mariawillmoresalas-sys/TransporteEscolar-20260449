# Bitácora del proyecto Transporte Escolar

Fecha: 09/12/2026

Tiempo trabajado: [8:00a.m a 10:00a.m]

Trabajo realizado:

Comencé a desarrollar las clases del proyecto Transporte Escolar. Creé las clases Persona, Estudiante, Ruta y Pago. También trabajé en sus características y validaciones para poder registrar estudiantes, asignar rutas y llevar el control de los pagos mensuales.

Dificultades:

Al principio agregué algunas características que no correspondían a los datos que tendría el formulario.

Solución:

Revisé el diseño del formulario y adapté las clases para que cada una tuviera las características necesarias para el funcionamiento del sistema.

Commit: Registro inicial de la bitácora y avance de las clases.



#10/12/2026

Tiempo trabajado: [4:40a.m/ 4:50a.m]

Trabajo realizado:

Continué organizando las clases del proyecto Transporte Escolar. Creé la clase Tutor, que hereda de Persona, para guardar los datos del padre, madre o tutor de cada estudiante. También trabajé con la propiedad Parentesco para identificar la relación del Tutor con el estudiante.

Además, modifiqué el diseño del formulario de registro de estudiantes para agregar los campos del nombre del Tutor, parentesco y teléfono de contacto.

Dificultades:

Al principio no tenía claro cómo se utilizaría la clase Tutor ni dónde se introducirían sus datos.

Solución:

decidí extender el formulario, para hacer espacio para darle uso a la clase Tutor. 

Commit: Agrega los datos del Tutor al formulario.


Tiempo trabajado:[5:00a.m/6:30]

Trabajé en la interfaz IValidable para realizar las validaciones de los estudiantes y en IComparable para permitir ordenarlos por nombre. También creé un repositorio genérico para organizar los registros y utilicé IEnumerable para poder recorrerlos.

Además, creé la enumeración EstadoPago para identificar si una mensualidad está pendiente, pagada o fue pagada con atraso. Modifiqué el método ToString para mostrar esa información en el resultado de los pagos.

Problemas que encontré:

Me costó cambiar el estado de los pagos. Al principio usaba una condición para saber si un pago estaba atrasado. Cuando añadí los distintos estados de pago, tuve que ajustar el código para distinguir si estaba pendiente, pagado o pagado con atraso.

Cómo lo resolví:

Usé una enumeración llamada EstadoPago y una expresión switch para reconocer cada estado y enseñar el resultado que le tocaba.


Tiempo trabajado:[6:30a.m/7:23a.m]

Luego trabajé en la clase ResumenPago, usando un record para organizar la información de los pagos de forma más clara. Además, creé la clase Extensiones que contiene dos métodos nuevos: uno para calcular la cuota anual de un estudiante y otro para verificar si un pago tiene atraso.

Dificultades:

Al cambiar el estado de los pagos, tuve que cambiar el método ToString para que mostrara bien todas las situaciones de las mensualidades.

Solución:

Actualicé las condiciones usando la enumeración EstadoPago y una expresión switch para que cada estado se muestre correctamente.


Tiempo trabajado:[7:23a.m/8:03a.m]

Continuación del trabajo realizado:

He creado la clase PagoInvalidoException para controlar los errores relacionados con los pagos. Luego la incorporé a la validación del monto en la clase Pago, para que el sistema pueda detectar cuando se introduce una cantidad incorrecta.

También usé try y catch en el botón Registrar Pago del formulario. De esta forma se pueden capturar los errores cuando se introduce un monto inválido o un dato que no corresponde a un número. Así se muestra un mensaje al usuario en lugar de cerrar el programa.

Dificultades:

Al validar los pagos era necesario diferenciar los errores producidos por un monto incorrecto de los errores causados por introducir letras u otros caracteres.

Solución:

Se implementó una excepción personalizada para los montos inválidos y se utilizaron bloques catch específicos para controlar cada tipo de error.

Commit: Agrega el control de errores en los pagos.



Tiempo trabajado:[8:03a.m/9:01]

Continuación del trabajo realizado:

Seguí trabajando en la clase GestorTransporte para organizar a los estudiantes y sus pagos. Usé listas y diccionarios para guardar y manejar los registros.

También creé un evento que avisa cuando se registra un pago, y dos métodos que reciben la notificación. Uno muestra un mensaje de confirmación y el segundo método añade el pago a la lista de resultados.

Además, diseñé un método que filtra a los estudiantes usando delegados y expresiones lambda.

Dificultades:

Tuve que organizar bien los métodos y vincularlos con las clases adecuadas para evitar errores al registrar y consultar la información.

Solución:

Ordené las operaciones dentro de GestorTransporte y conecté los eventos con los métodos de Form1 para que se ejecuten las acciones correctas.

Commit: Agrega administración de registros y eventos de pago.


Tiempo trabajado: [9:30a.m/12:30]

Trabajo realizado:

Me encargué del registro de pagos usando eventos. Para eso creé PagoRegistradoEventArgs, que sirve para compartir la información de cada pago registrado. Además, añadí dos métodos que reciben las notificaciones: uno se ocupa de mostrar un mensaje de confirmación y el otro se encarga de presentar el pago en la lista de resultados.

Luego sumé una función para buscar y filtrar estudiantes, haciendo uso de delegados y expresiones lambda.

Más tarde empecé con la parte de los reportes. Creé MostrarEnReporteAttribute, que permite marcar cuáles datos van a aparecer en los reportes, y dejé armada la clase GeneradorReporte para ordenar la información de los pagos.

Dificultades:

Cuando quise ordenar los eventos y los reportes, tuve que revisar cómo se relacionaban las clases entre sí. Era necesario que la información se pudiera usar sin problemas en ambos lados.

Solución:

Dejé organizados los métodos que registran y muestran los pagos. También armé un sistema de reportes que ayuda a identificar y ordenar los datos que hacen falta.

Commit: Avances en eventos, filtros y generación de reportes.


Tiempo trabajado: [5:00p.m/7:33p.m]

 Continuación del trabajo realizado

Continué trabajando en la organización de los reportes del sistema Transporte Escolar. Conecté el generador de reportes con la clase GestorTransporte para obtener los pagos registrados y preparar la información.

También implementé la exportación de los reportes con operaciones asíncronas, usando una barra de progreso para mostrar el avance. Hice una prueba y vi que el archivo se genera correctamente y que la barra de progreso funciona. Durante la prueba, el reporte mostró que todavía no había pagos registrados.

Después revisé los nombres de los controles del formulario para usar los que realmente tengo en el diseño. Empecé a conectar el botón Guardar con las clases Estudiante, Responsable y Ruta, para que los datos se registren desde el formulario.

Dificultades:

Al probar la exportación, el archivo se generaba correctamente, pero no mostraba información de pagos porque todavía no se habían registrado datos en el sistema. También tuve que ajustar algunas referencias a los controles para que coincidieran con los nombres del formulario.

Solución:

Se comprobó el funcionamiento de la exportación. Además, se empezó a integrar el registro de estudiantes y responsables con la clase encargada de administrar la información.

Commit: Avances en la conexión del formulario y generación de reportes.




Fecha: 11/12/2026

Tiempo trabajado: [7:33p.m/9:00a.m]


Seguí juntando las funciones del sistema Transporte Escolar. Logré registrar estudiantes y sus responsables desde el formulario, y también pude registrar pagos de cada estudiante.

Hice una prueba de exportación y vi que el reporte se crea bien en un archivo de texto, mostrando el estudiante, el mes, el año, el monto y el estado del pago.

Dificultades:

Al probar, el reporte no tenía datos porque aún no había pagos registrados. También tuve que arreglar la validación al registrar estudiantes.

Solución:

Arreglé el método que se usa para registrar estudiantes y conecté el registro de pagos con el gestor del sistema. Por último, vi que los pagos están en la lista y se exportan bien.

Commit: Prueba del registro de pagos y exportación de reportes.





## 2026-12-12 · Continuación y finalización del proyecto Transporte Escolar


Tiempo trabajado: [9:00a.m/2:40a.m]


Hice:

Durante esta sesión continué trabajando en el proyecto Transporte Escolar con Windows Forms y C#. Me enfoqué en mejorar los formularios, en terminar la navegación entre los apartados y en conectar el programa con SQL Server.

Primero hice ajustes en la interfaz. Organicé los botones del menú para consultar Estudiantes, Rutas, Pagos mensuales y Reportes. También cambié la posición del DataGridView, puesto que estaba dentro de un GroupBox y al ocultar el formulario la tabla desaparecía. Solucioné esto colocando el DataGridView directamente en el formulario principal.

Después mejoré la sección de Pagos. Añadí la opción de limpiar los campos del segundo GroupBox, tanto el Estudiante seleccionado, el Mes, el Año, el Monto y el ListBox, sin borrar los registros guardados.

También configuré listas desplegables para elegir Parentescos de tutores y Rutas disponibles, sin necesidad de escribirlos a mano.

En la parte de SQL Server instalé el paquete Microsoft.Data.SqlClient para .NET 10.0 y creé la conexión a la base de datos Transporte Escolar. Esta base contiene las tablas Ruta, Tutor, Estudiante y Pago.

Luego creé la clase OperacionesBD para manejar las operaciones entre el programa y la base de datos. Conecté el registro de Estudiantes para guardar sus datos, junto con el Tutor y la Ruta. También añadí consultas para traer Estudiantes registrados y mostrarlos en el ComboBox de Pagos, permitiendo seleccionar Estudiantes anteriores sin reingresar datos.

Después conecté el registro de Pagos con SQL Server y trabajé en las consultas para mostrar Estudiantes, Rutas y Pagos almacenados. También modifiqué el apartado de reportes para obtener el resumen de Pagos desde la base de datos y preparar la exportación a archivos TXT.

Finalmente ajusté la barra de progreso del reporte. La moví del GroupBox al formulario principal, justo debajo del botón Exportar reporte, para que la posición sea correcta en Visual Studio.

Dificultades encontradas:

Durante el desarrollo surgieron errores que afectaron el programa. Uno fue la ubicación de los controles; al ocultar los GroupBox la tabla desaparecía.

También tuve problemas al conectar las consultas de SQL Server. Una consulta de Rutas usaba por error la información de Pagos. Además, corregí el nombre de la columna del año, que en SQL Server se llamaba Anio y en la consulta se había escrito Año.

Otra dificultad fue la carga de Estudiantes anteriores. Un registro tenía cuota mensual cero, lo que generó un mensaje de validación al iniciar el programa.

Cómo lo resolví:

Revisé los métodos, las consultas y las propiedades de los controles hasta encontrar los errores. Corregí las consultas para que cada botón mostrara la información correcta, ajusté la posición de los controles y actualicé la cuota del Estudiante con valor incorrecto.

También verifiqué la conexión con SQL Server y realicé pruebas de registro y consulta para confirmar que la información se manejara desde el programa.

Encuentro de aprendisaje:

Con este trabajo comprendí mejor la relación entre los formularios de Windows Forms y la base de datos SQL Server. Aprendí a usar cadenas de conexión, consultas SQL desde C#, parámetros, transacciones y métodos para guardar y recuperar datos.

También reforcé mis conocimientos sobre eventos, controles de Windows Forms, validaciones, manejo de errores y organización del código en clases distintas.

Lo más importante que aprendí es que no basta con que un botón funcione; también hay que comprobar que haga la acción correcta y que la información esté organizada.

Commit sugerido:Integración con SQL Server, consultas, pagos y ajustes finales de la interfaz.
