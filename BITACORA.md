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
