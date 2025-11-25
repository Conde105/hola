# Guía de Usuario - Sistema de Gestión Centro Médico

## 📋 Tabla de Contenidos

1. [Introducción](#introducción)
2. [Requisitos del Sistema](#requisitos-del-sistema)
3. [Inicio de la Aplicación](#inicio-de-la-aplicación)
4. [Menú Principal](#menú-principal)
5. [Gestión de Médicos](#gestión-de-médicos)
   - [Alta de Médicos](#alta-de-médicos)
   - [Ver y Gestionar Médicos](#ver-y-gestionar-médicos)
   - [Editar Médicos](#editar-médicos)
   - [Eliminar Médicos](#eliminar-médicos)
6. [Gestión de Pacientes](#gestión-de-pacientes)
   - [Alta de Pacientes](#alta-de-pacientes)
   - [Ver y Gestionar Pacientes](#ver-y-gestionar-pacientes)
   - [Editar Pacientes](#editar-pacientes)
   - [Eliminar Pacientes](#eliminar-pacientes)
   - [Ficha Médica](#ficha-médica)
7. [Búsqueda y Filtrado](#búsqueda-y-filtrado)
8. [Validaciones y Mensajes](#validaciones-y-mensajes)
9. [Preguntas Frecuentes](#preguntas-frecuentes)
10. [Solución de Problemas](#solución-de-problemas)

---

## Introducción

Bienvenido al **Sistema de Gestión de Centro Médico**. Esta aplicación le permite gestionar de manera eficiente la información de médicos y pacientes, así como registrar y consultar el historial médico de cada paciente.

### Funcionalidades Principales

- ✅ Registro y gestión de médicos
- ✅ Registro y gestión de pacientes
- ✅ Búsqueda y filtrado de información
- ✅ Edición de datos existentes
- ✅ Gestión de fichas médicas y consultas
- ✅ Historial completo de consultas por paciente

---

## Requisitos del Sistema

### Requisitos Mínimos

- **Sistema Operativo**: Windows 7 o superior
- **Base de Datos**: Microsoft SQL Server (con la base de datos `CentroMedico` configurada)
- **Conexión**: Acceso a la instancia de SQL Server configurada en la aplicación
- **Permisos**: Permisos de lectura y escritura en la base de datos

### Configuración Inicial

Antes de usar la aplicación, asegúrese de que:
1. SQL Server esté instalado y en ejecución
2. La base de datos `CentroMedico` esté creada con las tablas necesarias
3. La cadena de conexión en la aplicación coincida con su instancia de SQL Server

---

## Inicio de la Aplicación

1. Ejecute el archivo ejecutable de la aplicación (`CentroMedicoApp.exe`)
2. Se abrirá la ventana principal con el menú de opciones
3. La interfaz muestra 4 botones principales para acceder a las diferentes funcionalidades

---

## Menú Principal

El menú principal es la pantalla de inicio de la aplicación. Desde aquí puede acceder a todas las funcionalidades:

### Opciones Disponibles

| Botón | Función | Descripción |
|-------|---------|-------------|
| **👨‍⚕️ Alta Médicos** | Registrar nuevo médico | Abre el formulario para dar de alta un nuevo médico en el sistema |
| **🧑‍🤝‍🧑 Alta Pacientes** | Registrar nuevo paciente | Abre el formulario para dar de alta un nuevo paciente |
| **📋 Ver Médicos** | Lista de médicos | Muestra todos los médicos registrados con opciones de búsqueda, edición y eliminación |
| **📊 Ver Pacientes** | Lista de pacientes | Muestra todos los pacientes registrados con opciones de búsqueda, edición, eliminación y acceso a ficha médica |

---

## Gestión de Médicos

### Alta de Médicos

Para registrar un nuevo médico en el sistema:

1. **Acceso**: Desde el menú principal, haga clic en el botón **"👨‍⚕️ Alta Médicos"**

2. **Completar el Formulario**:
   - **Nombre**: Ingrese el nombre del médico (obligatorio)
   - **Apellido**: Ingrese el apellido del médico (obligatorio)
   - **DNI**: Ingrese el DNI con exactamente 8 dígitos numéricos (obligatorio)
   - **Especialidad**: Seleccione la especialidad del médico de la lista desplegable:
     - Cardiología
     - Dermatología
     - Neurología
     - Pediatría
     - Psiquiatría
     - Radiología
     - Ginecología
     - Oncología
   - **Teléfono**: Ingrese el número de teléfono (solo números, obligatorio)
   - **Email**: Ingrese el correo electrónico válido (debe contener "@" y ".", obligatorio)

3. **Guardar**: Haga clic en el botón **"Guardar"** para registrar el médico

4. **Limpiar**: Si desea limpiar todos los campos, haga clic en el botón **"Limpiar"**

5. **Confirmación**: Si el registro es exitoso, verá un mensaje de confirmación y los campos se limpiarán automáticamente

#### Validaciones en Alta de Médicos

- Todos los campos son obligatorios
- El DNI debe tener exactamente 8 dígitos numéricos
- El teléfono solo puede contener números
- El email debe tener un formato válido (contener "@" y ".")

---

### Ver y Gestionar Médicos

Para ver la lista de médicos registrados:

1. **Acceso**: Desde el menú principal, haga clic en el botón **"📋 Ver Médicos"**

2. **Visualización**: Se mostrará una tabla con todos los médicos registrados, mostrando:
   - Nombre
   - Apellido
   - DNI
   - Especialidad
   - Teléfono
   - Email

3. **Funciones Disponibles**:
   - **Búsqueda**: Use el campo de búsqueda para filtrar médicos
   - **Editar**: Seleccione un médico y haga clic en **"Editar"**
   - **Eliminar**: Seleccione un médico y haga clic en **"Eliminar"**

---

### Editar Médicos

Para modificar los datos de un médico existente:

1. **Selección**: En la lista de médicos, seleccione la fila del médico que desea editar
2. **Abrir Edición**: Haga clic en el botón **"Editar"**
3. **Modificar Datos**: Se abrirá un formulario con los datos actuales del médico. Modifique los campos necesarios:
   - Nombre
   - Apellido
   - DNI
   - Especialidad (seleccione de la lista desplegable)
   - Teléfono
   - Email
4. **Guardar Cambios**: Haga clic en **"Guardar"** para aplicar los cambios
5. **Confirmación**: Verá un mensaje de confirmación y la lista se actualizará automáticamente

**Nota**: Las mismas validaciones aplican al editar que al dar de alta.

---

### Eliminar Médicos

Para eliminar un médico del sistema:

1. **Selección**: En la lista de médicos, seleccione la fila del médico que desea eliminar
2. **Confirmar**: Haga clic en el botón **"Eliminar"**
3. **Confirmación**: Aparecerá un mensaje de confirmación preguntando si está seguro
4. **Aceptar**: Haga clic en **"Sí"** para confirmar la eliminación o **"No"** para cancelar
5. **Resultado**: El médico será eliminado y desaparecerá de la lista

**⚠️ Advertencia**: Esta acción no se puede deshacer. Asegúrese de que realmente desea eliminar el médico antes de confirmar.

---

## Gestión de Pacientes

### Alta de Pacientes

Para registrar un nuevo paciente en el sistema:

1. **Acceso**: Desde el menú principal, haga clic en el botón **"🧑‍🤝‍🧑 Alta Pacientes"**

2. **Completar el Formulario**:
   - **Nombre**: Ingrese el nombre del paciente (obligatorio)
   - **Apellido**: Ingrese el apellido del paciente (obligatorio)
   - **DNI**: Ingrese el DNI con exactamente 8 dígitos numéricos (obligatorio)
   - **Fecha de Nacimiento**: Seleccione la fecha de nacimiento del paciente usando el calendario
   - **Teléfono**: Ingrese el número de teléfono (solo números, obligatorio)
   - **Email**: Ingrese el correo electrónico válido (debe contener "@" y ".", obligatorio)

3. **Guardar**: Haga clic en el botón **"Guardar"** para registrar el paciente

4. **Confirmación**: Si el registro es exitoso, verá un mensaje de confirmación y los campos se limpiarán automáticamente

#### Validaciones en Alta de Pacientes

- Todos los campos son obligatorios
- El DNI debe tener exactamente 8 dígitos numéricos
- El teléfono solo puede contener números
- El email debe tener un formato válido (contener "@" y ".")

---

### Ver y Gestionar Pacientes

Para ver la lista de pacientes registrados:

1. **Acceso**: Desde el menú principal, haga clic en el botón **"📊 Ver Pacientes"**

2. **Visualización**: Se mostrará una tabla con todos los pacientes registrados, mostrando:
   - Nombre
   - Apellido
   - DNI
   - Fecha de Nacimiento
   - Teléfono
   - Email

3. **Funciones Disponibles**:
   - **Búsqueda**: Use el campo de búsqueda para filtrar pacientes
   - **Editar**: Seleccione un paciente y haga clic en **"Editar"**
   - **Eliminar**: Seleccione un paciente y haga clic en **"Eliminar"**
   - **Ficha Médica**: Seleccione un paciente y haga clic en **"Ficha Médica"** para ver y gestionar su historial médico

---

### Editar Pacientes

Para modificar los datos de un paciente existente:

1. **Selección**: En la lista de pacientes, seleccione la fila del paciente que desea editar
2. **Abrir Edición**: Haga clic en el botón **"Editar"**
3. **Modificar Datos**: Se abrirá un formulario con los datos actuales del paciente. Modifique los campos necesarios:
   - Nombre
   - Apellido
   - DNI
   - Fecha de Nacimiento (use el calendario)
   - Teléfono
   - Email
4. **Guardar Cambios**: Haga clic en **"Guardar"** para aplicar los cambios
5. **Confirmación**: Verá un mensaje de confirmación y la lista se actualizará automáticamente

**Nota**: Las mismas validaciones aplican al editar que al dar de alta.

---

### Eliminar Pacientes

Para eliminar un paciente del sistema:

1. **Selección**: En la lista de pacientes, seleccione la fila del paciente que desea eliminar
2. **Confirmar**: Haga clic en el botón **"Eliminar"**
3. **Confirmación**: Aparecerá un mensaje de confirmación preguntando si está seguro
4. **Aceptar**: Haga clic en **"Sí"** para confirmar la eliminación o **"No"** para cancelar
5. **Resultado**: El paciente será eliminado y desaparecerá de la lista

**⚠️ Advertencia**: Esta acción no se puede deshacer. Asegúrese de que realmente desea eliminar el paciente antes de confirmar. Tenga en cuenta que al eliminar un paciente, también se eliminarán todas sus consultas médicas asociadas.

---

### Ficha Médica

La ficha médica permite gestionar el historial de consultas médicas de un paciente.

#### Acceder a la Ficha Médica

1. **Selección**: En la lista de pacientes, seleccione el paciente cuya ficha médica desea ver
2. **Abrir Ficha**: Haga clic en el botón **"Ficha Médica"**
3. **Visualización**: Se abrirá una ventana mostrando:
   - Nombre del paciente en el título
   - Historial de consultas en una tabla
   - Formulario para registrar nuevas consultas

#### Registrar una Nueva Consulta

1. **Seleccionar Médico**: En el campo **"Médico"**, seleccione el médico que atendió al paciente
2. **Diagnóstico**: Ingrese el diagnóstico en el campo correspondiente (obligatorio)
3. **Prescripciones**: Ingrese las prescripciones o medicamentos recetados (opcional)
4. **Observaciones**: Ingrese cualquier observación adicional (opcional)
5. **Guardar**: Haga clic en **"✔ Guardar Consulta"** para registrar la consulta
6. **Confirmación**: Verá un mensaje de confirmación y la consulta aparecerá en el historial

#### Editar una Consulta Existente

1. **Selección**: En la tabla de consultas, seleccione la consulta que desea editar
2. **Cargar Datos**: Haga clic en el botón **"Editar Consulta"**
3. **Modificar**: Los datos de la consulta se cargarán en el formulario. Modifique los campos necesarios
4. **Actualizar**: El botón cambiará a **"✔ Actualizar Consulta"**. Haga clic en él para guardar los cambios
5. **Confirmación**: Verá un mensaje de confirmación y el historial se actualizará

#### Eliminar una Consulta

1. **Selección**: En la tabla de consultas, seleccione la consulta que desea eliminar
2. **Eliminar**: Haga clic en el botón **"Eliminar Consulta"**
3. **Confirmación**: Aparecerá un mensaje de confirmación. Haga clic en **"Sí"** para confirmar
4. **Resultado**: La consulta será eliminada del historial

#### Visualizar Historial

El historial de consultas muestra:
- **Fecha**: Fecha de la consulta
- **Médico**: Médico que atendió al paciente
- **Diagnóstico**: Diagnóstico realizado
- **Prescripciones**: Medicamentos o tratamientos prescritos
- **Observaciones**: Notas adicionales

Las consultas se ordenan por fecha, mostrando las más recientes primero.

---

## Búsqueda y Filtrado

Tanto en la lista de médicos como en la de pacientes, puede buscar y filtrar información:

### Cómo Buscar

1. **Campo de Búsqueda**: En la parte superior de la lista, encontrará un campo de texto para búsqueda
2. **Seleccionar Campo**: Use el menú desplegable para seleccionar el campo por el cual desea buscar:
   - Para médicos: Nombre, Apellido, DNI, Especialidad, Teléfono, Email
   - Para pacientes: Nombre, Apellido, DNI, FechaNacimiento, Teléfono, Email
3. **Escribir Término**: Escriba el término de búsqueda en el campo de texto
4. **Resultados**: La tabla se filtrará automáticamente mientras escribe, mostrando solo los registros que coincidan
5. **Limpiar Búsqueda**: Haga clic en el botón **"Limpiar"** para mostrar todos los registros nuevamente

### Características de la Búsqueda

- La búsqueda es **en tiempo real**: los resultados se actualizan mientras escribe
- La búsqueda es **parcial**: encontrará coincidencias aunque no escriba el término completo
- La búsqueda es **insensible a mayúsculas/minúsculas**: no importa cómo escriba el término

---

## Validaciones y Mensajes

### Mensajes de Éxito

La aplicación mostrará mensajes de confirmación cuando:
- ✅ Se registre exitosamente un médico o paciente
- ✅ Se actualicen correctamente los datos
- ✅ Se elimine un registro
- ✅ Se registre una consulta médica

### Mensajes de Error

La aplicación mostrará mensajes de error cuando:
- ❌ Faltan campos obligatorios
- ❌ El formato del DNI es incorrecto (debe tener 8 dígitos)
- ❌ El teléfono contiene caracteres no numéricos
- ❌ El email no tiene un formato válido
- ❌ No se selecciona un registro antes de editar o eliminar
- ❌ Hay problemas de conexión con la base de datos
- ❌ Se intenta registrar un DNI duplicado

### Mensajes de Advertencia

La aplicación mostrará mensajes de advertencia cuando:
- ⚠️ Intente eliminar un registro sin haberlo seleccionado
- ⚠️ Intente editar sin seleccionar un registro
- ⚠️ Confirme la eliminación de un registro

---

## Preguntas Frecuentes

### ¿Puedo modificar el DNI de un médico o paciente después de registrarlo?

Sí, puede modificar el DNI al editar un médico o paciente. Sin embargo, asegúrese de que el nuevo DNI no esté ya registrado en el sistema.

### ¿Qué pasa si elimino un paciente que tiene consultas médicas registradas?

Al eliminar un paciente, todas sus consultas médicas asociadas también se eliminarán. Esta acción no se puede deshacer.

### ¿Puedo registrar un paciente sin fecha de nacimiento?

No, la fecha de nacimiento es un campo obligatorio para el registro de pacientes.

### ¿Cuántas especialidades médicas están disponibles?

Actualmente hay 8 especialidades disponibles: Cardiología, Dermatología, Neurología, Pediatría, Psiquiatría, Radiología, Ginecología y Oncología.

### ¿Puedo buscar pacientes por fecha de nacimiento?

Sí, puede seleccionar "FechaNacimiento" en el menú desplegable de búsqueda y escribir la fecha para buscar pacientes.

### ¿Cómo puedo ver todas las consultas de un paciente?

Seleccione el paciente en la lista y haga clic en "Ficha Médica". Allí verá el historial completo de consultas ordenado por fecha.

### ¿Puedo editar una consulta médica después de guardarla?

Sí, seleccione la consulta en la tabla de historial y haga clic en "Editar Consulta". Modifique los campos y luego haga clic en "Actualizar Consulta".

---

## Solución de Problemas

### Error: "No se puede conectar a la base de datos"

**Causa**: La aplicación no puede conectarse a SQL Server.

**Solución**:
1. Verifique que SQL Server esté en ejecución
2. Confirme que la instancia de SQL Server coincida con la configurada en la aplicación
3. Verifique que la base de datos `CentroMedico` exista
4. Confirme que tenga permisos de acceso a la base de datos

### Error: "El DNI debe tener 8 dígitos numéricos"

**Causa**: El DNI ingresado no tiene exactamente 8 dígitos o contiene letras.

**Solución**: Ingrese un DNI con exactamente 8 dígitos numéricos (sin puntos, guiones o letras).

### Error: "El correo electrónico no es válido"

**Causa**: El email ingresado no contiene "@" o ".".

**Solución**: Ingrese un email válido que contenga el símbolo "@" y al menos un punto (ejemplo: usuario@dominio.com).

### Error: "Por favor, seleccione una fila para editar"

**Causa**: Intentó editar o eliminar sin seleccionar un registro.

**Solución**: Haga clic en la fila de la tabla para seleccionarla antes de hacer clic en "Editar" o "Eliminar".

### La búsqueda no encuentra resultados

**Causa**: El término de búsqueda no coincide con ningún registro o el campo seleccionado no es el correcto.

**Solución**:
1. Verifique que el término de búsqueda esté escrito correctamente
2. Intente buscar por otro campo
3. Haga clic en "Limpiar" para ver todos los registros

### No puedo guardar una consulta médica

**Causa**: Faltan campos obligatorios (médico o diagnóstico).

**Solución**: Asegúrese de seleccionar un médico y escribir un diagnóstico antes de guardar.

---

## Contacto y Soporte

Si encuentra algún problema o tiene sugerencias para mejorar la aplicación, contacte al administrador del sistema o al equipo de desarrollo.

---

**Versión del Documento**: 1.0  
**Última Actualización**: 2024

---

*Esta guía cubre todas las funcionalidades principales del Sistema de Gestión de Centro Médico. Para obtener ayuda adicional, consulte con el administrador del sistema.*

