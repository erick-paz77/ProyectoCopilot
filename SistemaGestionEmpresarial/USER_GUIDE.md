# Guía de Usuario - Módulo de Recursos Humanos

## Sistema AdventureWorks Enterprise

---

## ?? Tabla de Contenidos
1. [Introducción](#introducción)
2. [Acceso al Módulo](#acceso-al-módulo)
3. [Vista Principal de Empleados](#vista-principal-de-empleados)
4. [Buscar y Filtrar Empleados](#buscar-y-filtrar-empleados)
5. [Ver Detalles de un Empleado](#ver-detalles-de-un-empleado)
6. [Crear Nuevo Empleado](#crear-nuevo-empleado)
7. [Editar Empleado Existente](#editar-empleado-existente)
8. [Eliminar Empleado](#eliminar-empleado)
9. [Navegación y Menús](#navegación-y-menús)
10. [Mensajes y Notificaciones](#mensajes-y-notificaciones)
11. [Solución de Problemas Comunes](#solución-de-problemas-comunes)

---

## 1. Introducción

### ¿Qué es el Módulo de Recursos Humanos?
El Módulo de Recursos Humanos de AdventureWorks Enterprise le permite **gestionar toda la información de los empleados** de su empresa de manera fácil y eficiente.

### ¿Qué puede hacer con este módulo?
? **Ver lista completa** de todos los empleados  
? **Buscar empleados específicos** por nombre, puesto o ID  
? **Ver información detallada** de cada empleado  
? **Agregar nuevos empleados** al sistema  
? **Actualizar información** de empleados existentes  
? **Desactivar empleados** que ya no trabajan en la empresa  
? **Asignar empleados a departamentos** diferentes  

---

## 2. Acceso al Módulo

### Desde la Página de Inicio
1. **Abra su navegador web** e ingrese la dirección del sistema
2. En la pantalla de inicio, verá **3 tarjetas principales**:
   - ?? **Recursos Humanos** (color azul)
   - ?? **Inventario** (color verde)  
   - ?? **Órdenes de Venta** (color amarillo)

3. **Haga clic en la tarjeta "Recursos Humanos"**
4. **O haga clic en el botón "Ir a Empleados"**

### Desde el Menú de Navegación
1. En el **menú lateral izquierdo**, busque la sección "Recursos Humanos"
2. **Haga clic en "Empleados"**

> ?? **Consejo**: El menú lateral siempre está disponible para navegar rápidamente entre módulos.

---

## 3. Vista Principal de Empleados

### ¿Qué verá al entrar?
Al acceder al módulo de Recursos Humanos, la pantalla principal muestra:

#### Encabezado
- ?? **Título**: "Portal de Recursos Humanos"
- ?? **Descripción**: "Gestión de empleados de AdventureWorks"

#### Estadísticas Rápidas (4 tarjetas de colores)
- ?? **Total Empleados**: Número total de empleados en el sistema
- ?? **Empleados Activos**: Empleados que actualmente trabajan
- ?? **Departamentos**: Cantidad de departamentos diferentes
- ?? **Empleados Inactivos**: Empleados desactivados del sistema

#### Lista de Empleados
Los empleados se muestran como **tarjetas individuales**, cada una contiene:
- ?? **Nombre completo** del empleado
- ?? **Departamento** donde trabaja
- ?? **Puesto de trabajo**
- ?? **Fecha de contratación** y años en la empresa
- ?? **ID Nacional** 
- ? **Estado** (Activo/Inactivo)
- ?? **Botón "Ver Detalles"**

### ¿Qué significa cada elemento?

| Elemento | Significado |
|----------|-------------|
| **Badge Verde "Activo"** | El empleado trabaja actualmente en la empresa |
| **Badge Gris "Inactivo"** | El empleado ya no trabaja en la empresa |
| **"Sin asignar"** en departamento | El empleado no tiene departamento asignado |
| **Años en la empresa** | Se calcula automáticamente desde la fecha de contratación |

---

## 4. Buscar y Filtrar Empleados

### ¿Cómo buscar un empleado específico?

#### Paso 1: Ubicar la barra de búsqueda
- En la parte superior de la lista, encontrará una **caja de texto** con el ícono ??
- El texto de ayuda dice: *"Buscar empleados..."*

#### Paso 2: Escribir términos de búsqueda
**Puede buscar por cualquiera de estos datos:**
- ? **Nombre completo** (ej: "Juan Pérez")
- ? **Parte del nombre** (ej: "Juan" o "Pérez")
- ? **Puesto de trabajo** (ej: "Manager" o "Developer")
- ? **ID Nacional** (ej: "12345678")
- ? **Departamento** (ej: "Tecnología" o "Ventas")

#### Paso 3: Ver resultados en tiempo real
- **Mientras escribe**, la lista se filtra automáticamente
- **Verá un mensaje** como: "?? Se encontraron 3 de 25 empleados"
- **Los resultados aparecen inmediatamente** sin necesidad de presionar Enter

#### Paso 4: Limpiar la búsqueda
- **Haga clic en la "X"** al lado de la caja de búsqueda
- **O borre todo el texto** manualmente
- **O haga clic en "Limpiar filtro"** si aparece el mensaje de filtros activos

### Ejemplos de Búsquedas Útiles
| Si quiere encontrar... | Escriba... | Resultado |
|----------------------|------------|-----------|
| Todos los gerentes | "manager" | Muestra empleados con "Manager" en su puesto |
| Empleados del área de IT | "tecnología" o "IT" | Muestra empleados de departamentos de tecnología |
| Una persona específica | "Ana García" | Muestra empleados que contengan esas palabras |
| Por documento | "12345678" | Encuentra el empleado con ese ID Nacional |

---

## 5. Ver Detalles de un Empleado

### ¿Cómo acceder a los detalles?
1. **Localice al empleado** en la lista (use la búsqueda si es necesario)
2. **Haga clic en "Ver Detalles"** en la tarjeta del empleado
3. Se abrirá una **nueva página con información completa**

### ¿Qué información verá?

#### Encabezado del Empleado
- ?? **Nombre completo** en grande
- ?? **ID Nacional** 
- ? **Estado actual** (Activo/Inactivo) en un badge de color

#### Información Profesional (lado izquierdo)
- ?? **Departamento**: Dónde trabaja actualmente
- ?? **Puesto de Trabajo**: Su cargo o posición
- ?? **Fecha de Contratación**: Cuándo empezó a trabajar
- ?? **Años en la Empresa**: Calculado automáticamente

#### Información Personal (lado derecho)
- ?? **Fecha de Nacimiento**: Con edad calculada automáticamente
- ?? **Género**: Masculino/Femenino
- ?? **ID de Empleado**: Número interno del sistema

#### Resumen Rápido (parte inferior)
Una tabla con **4 estadísticas rápidas**:
- ?? **Años en empresa**
- ?? **Años de edad** 
- ?? **ID de Empleado**
- ? **Estado** (Activo/Inactivo)

### Botones de Acción Disponibles
- ?? **"Volver a la Lista"**: Regresa a la vista principal
- ?? **"Editar Empleado"**: Permite modificar la información
- ??? **"Eliminar Empleado"**: Desactiva al empleado del sistema

> ?? **Tip**: Use esta vista para verificar información antes de hacer cambios importantes.

---

## 6. Crear Nuevo Empleado

### ¿Cuándo usar esta función?
- Cuando **contrate a una nueva persona**
- Para **agregar empleados** que no estaban en el sistema
- Al **transferir empleados** de otros sistemas

### Paso a Paso: Crear Nuevo Empleado

#### Paso 1: Iniciar la creación
**Opción A: Desde la lista principal**
1. Haga clic en el botón verde **"? Nuevo Empleado"** (esquina superior derecha)

**Opción B: Si no hay empleados**
1. Haga clic en **"Crear Primer Empleado"** en el mensaje de la pantalla vacía

#### Paso 2: Completar información personal
**Campos obligatorios (marcados con *):**

| Campo | Descripción | Ejemplo |
|-------|-------------|---------|
| **?? Nombre** | Primer nombre de la persona | "Juan" |
| **?? Apellido** | Apellido de la persona | "Pérez" |
| **?? ID Nacional** | Cédula o documento de identidad | "12345678" |

**Campos opcionales:**
- **?? Segundo Nombre**: Nombre del medio (ej: "Carlos")

#### Paso 3: Completar información laboral
**Campos obligatorios:**

| Campo | Descripción | Cómo completar |
|-------|-------------|----------------|
| **?? Departamento** | Área donde trabajará | Seleccionar de la lista desplegable |
| **?? Puesto de Trabajo** | Cargo o posición | Ej: "Analista", "Gerente", "Asistente" |
| **?? Género** | Masculino o Femenino | Seleccionar de la lista |
| **?? Fecha de Nacimiento** | Cuándo nació | Usar el selector de fecha |
| **?? Fecha de Contratación** | Cuándo empezó a trabajar | Usar el selector de fecha |

#### Paso 4: Configurar estado
- ? **Empleado Activo**: Normalmente debe estar **marcado** para empleados nuevos

#### Paso 5: Guardar la información
1. **Revise todos los datos** antes de guardar
2. **Haga clic en "?? Crear Empleado"**
3. **Espere el mensaje de confirmación**
4. **Será redirigido** automáticamente a la lista de empleados

### Validaciones Importantes
El sistema **NO le permitirá guardar** si:
- ? Deja campos obligatorios vacíos
- ? El ID Nacional ya existe en el sistema
- ? No selecciona un departamento
- ? Las fechas son inválidas

### Mensajes de Error Comunes
| Error | Significado | Solución |
|-------|-------------|----------|
| "El nombre es obligatorio" | Campo vacío | Complete el nombre |
| "Ya existe un empleado con ese ID Nacional" | Documento duplicado | Verifique el número o use otro |
| "Debe seleccionar un departamento" | No eligió departamento | Seleccione uno de la lista |

---

## 7. Editar Empleado Existente

### ¿Cuándo editar un empleado?
- **Cambio de departamento**
- **Promoción o cambio de puesto**
- **Actualizar datos personales**
- **Corregir información incorrecta**

### Paso a Paso: Editar Empleado

#### Paso 1: Acceder al formulario de edición
**Opción A: Desde la vista de detalles**
1. Vaya a **"Ver Detalles"** del empleado
2. Haga clic en **"?? Editar Empleado"**

**Opción B: Directamente desde la lista** (si está disponible)
1. Busque al empleado en la lista
2. Haga clic en el ícono de edición ??

#### Paso 2: Modificar la información
**Diferencias con crear empleado nuevo:**
- El **nombre aparece como "Nombre Completo"** (un solo campo)
- **Los datos actuales** ya están cargados en el formulario
- **Puede cambiar cualquier campo** excepto el ID de empleado del sistema

#### Paso 3: Cambios comunes

**Para cambiar de departamento:**
1. Busque el campo **"?? Departamento"**
2. **Seleccione el nuevo departamento** de la lista
3. El cambio se aplicará inmediatamente al guardar

**Para actualizar puesto:**
1. Modifique el campo **"?? Puesto de Trabajo"**
2. Escriba el nuevo título del cargo

**Para desactivar empleado:**
1. **Desmarque** "? Empleado Activo"
2. El empleado aparecerá como inactivo después de guardar

#### Paso 4: Guardar cambios
1. **Revise las modificaciones**
2. **Haga clic en "?? Actualizar Empleado"**
3. **Espere la confirmación** de éxito
4. **Será redirigido** a la vista de detalles actualizada

### Validaciones en Edición
- ? **Puede cambiar el ID Nacional** (pero debe seguir siendo único)
- ? **Puede cambiar todos los campos** personales y laborales
- ? **El historial se mantiene** automáticamente
- ? **No puede dejar campos obligatorios vacíos**

---

## 8. Eliminar Empleado

### ?? **Importante**: ¿Qué significa "eliminar"?
**NO se borra permanentemente** del sistema. El empleado:
- Se marca como **"Inactivo"**
- Ya **no aparece en búsquedas** de empleados activos
- **Mantiene todo su historial** para reportes
- **Puede ser reactivado** después si es necesario

### ¿Cuándo eliminar un empleado?
- **Renuncia** de la empresa
- **Despido** o terminación de contrato
- **Transferencia** a otra empresa del grupo
- **Jubilación**

### Paso a Paso: Eliminar Empleado

#### Paso 1: Acceder al empleado
1. **Busque al empleado** que desea eliminar
2. **Haga clic en "Ver Detalles"**
3. **Verifique que es la persona correcta**

#### Paso 2: Iniciar eliminación
1. **Haga clic en "??? Eliminar Empleado"** (botón rojo)
2. **Aparecerá un mensaje de confirmación**

#### Paso 3: Confirmar eliminación
**El sistema le preguntará:**
- ?? **"¿Está seguro de que desea eliminar este empleado del sistema?"**
- **Mostrará el nombre** y puesto del empleado
- **Dos opciones**: "Cancelar" o "Eliminar"

#### Paso 4: Completar eliminación
1. **Haga clic en "Eliminar"** si está seguro
2. **Verá un mensaje de confirmación** verde
3. **Será redirigido** a la lista de empleados
4. **El empleado ya no aparecerá** en la lista de activos

### Mensajes de Confirmación
? **Éxito**: "¡Empleado [Nombre] eliminado correctamente! El empleado ha sido marcado como inactivo en el sistema."

? **Error**: "Error al eliminar el empleado. Intente más tarde."

### ¿Cómo ver empleados eliminados?
Los empleados eliminados (inactivos):
- **Aparecen en las estadísticas** como "Empleados Inactivos"
- **NO aparecen** en búsquedas normales
- **Mantienen toda su información** en el sistema

---

## 9. Navegación y Menús

### Menú Principal (Barra Lateral)
**Siempre visible en el lado izquierdo:**

```
?? Inicio
???????????????????????
?? Recursos Humanos
   ?? Empleados
???????????????????????
?? Ventas  
   ?? Órdenes
???????????????????????
?? Producción
   ?? Inventario
```

### Breadcrumbs (Migas de Pan)
**En la parte superior de cada página:**
- **Lista de empleados**: `?? Empleados`
- **Detalles**: `?? Empleados > [Nombre del Empleado]`
- **Crear/Editar**: `?? Empleados > Nuevo Empleado`

### Botones de Navegación Principales

| Botón | Dónde aparece | Función |
|-------|---------------|---------|
| **"?? Volver a la Lista"** | Detalles, Formularios | Regresa a la vista principal |
| **"? Cancelar"** | Formularios | Cancela la operación actual |
| **"?? Ver Detalles"** | Lista de empleados | Abre información completa |
| **"?? Editar Empleado"** | Detalles | Abre formulario de edición |

### Atajos de Teclado Útiles
- **F5**: Recargar página (actualiza datos)
- **Ctrl + F**: Buscar en la página
- **Alt + ?**: Botón "Atrás" del navegador
- **Tab**: Navegar entre campos del formulario

---

## 10. Mensajes y Notificaciones

### Tipos de Mensajes

#### ? **Mensajes de Éxito** (Verde)
**Aparecen cuando:**
- Se crea un empleado correctamente
- Se actualiza información exitosamente  
- Se elimina un empleado

**Ejemplo:**
> ? "¡Empleado Juan Pérez creado correctamente! Se ha agregado exitosamente al sistema con el departamento Tecnología."

#### ? **Mensajes de Error** (Rojo)
**Aparecen cuando:**
- Faltan campos obligatorios
- Hay datos duplicados (ID Nacional)
- Error de conexión con el sistema

**Ejemplos:**
> ? "Ya existe un empleado con ese ID Nacional"
> ? "Error de conexión con el servidor. Verifique su conexión a internet"

#### ?? **Mensajes de Advertencia** (Amarillo)
**Aparecen cuando:**
- No se encuentran resultados en búsquedas
- Se intenta una acción que requiere confirmación

**Ejemplo:**
> ?? "No hay empleados que coincidan con 'Juan Pérez'"

#### ?? **Mensajes Informativos** (Azul)
**Aparecen cuando:**
- Se muestran resultados de filtros
- El sistema está cargando información

**Ejemplo:**
> ?? "?? Se encontraron 5 de 25 empleados"

### Indicadores de Carga
**Mientras el sistema procesa:**
- ?? **Spinner giratorio** con mensaje "Cargando empleados..."
- ?? **Botón deshabilitado** con "Guardando..." durante envío de formularios
- ? **Mensaje de progreso** "Obteniendo información desde la base de datos"

### ¿Dónde aparecen las notificaciones?
1. **Parte superior de la pantalla** (notificaciones tipo "toast")
2. **Dentro del formulario** (errores de validación)
3. **En lugar de contenido** (mensajes de estado de página)
4. **Ventanas modales** (confirmaciones importantes)

---

## 11. Solución de Problemas Comunes

### ?? **Problema**: No aparecen empleados en la lista

**Posibles causas y soluciones:**

| Causa | Solución |
|-------|----------|
| **Conexión lenta** | Espere unos segundos más, verá el indicador de carga |
| **Filtro activo** | Limpie la búsqueda haciendo clic en la "X" |
| **No hay empleados** | Use "Crear Primer Empleado" para agregar datos |
| **Error del sistema** | Recargue la página con F5 |

### ?? **Problema**: No puedo crear un empleado

**Revise estos puntos:**

? **Campos obligatorios completos**
- Nombre y apellido
- ID Nacional único
- Departamento seleccionado
- Puesto de trabajo
- Género
- Fechas válidas

? **ID Nacional único**
- Verifique que no exista otro empleado con el mismo documento
- Use la búsqueda para confirmar

? **Departamento válido**
- Seleccione un departamento de la lista desplegable
- Si no aparecen departamentos, recargue la página

### ?? **Problema**: La búsqueda no funciona

**Soluciones:**

1. **Escriba al menos 2 caracteres**
2. **Verifique la ortografía** 
3. **Pruebe búsquedas más simples** (ej: solo el nombre)
4. **Limpie filtros anteriores**
5. **Recargue la página** si es necesario

### ?? **Problema**: Mensajes de error de conexión

**Pasos a seguir:**

1. **Verifique su conexión a internet**
2. **Espere unos minutos** y vuelva a intentar
3. **Recargue la página** completamente (F5)
4. **Cierre y abra el navegador** si persiste el error
5. **Contacte soporte técnico** si el problema continúa

### ?? **Problema**: No puedo editar un empleado

**Verificaciones:**

- ? ¿El empleado existe en el sistema?
- ? ¿Tiene permisos para editar?
- ? ¿El formulario carga completamente?
- ? ¿Los datos se muestran correctamente?

**Si el formulario no carga:**
1. Vuelva a la lista de empleados
2. Busque al empleado nuevamente
3. Acceda desde "Ver Detalles" ? "Editar"

### ?? **Problema**: Los cambios no se guardan

**Causas comunes:**

| Problema | Solución |
|----------|----------|
| **Campos obligatorios vacíos** | Complete todos los campos marcados con * |
| **ID Nacional duplicado** | Cambie a un ID único |
| **Error de conexión** | Verifique internet y reintente |
| **Formulario incompleto** | Revise todos los campos antes de guardar |

### ?? **¿Necesita más ayuda?**

**Para soporte técnico:**
1. **Anote el mensaje de error exacto**
2. **Recuerde qué estaba haciendo** cuando ocurrió
3. **Tome captura de pantalla** si es posible
4. **Contacte al administrador del sistema**

### ?? **Consejos para un uso eficiente**

#### ? **Buenas Prácticas**
- **Mantenga la información actualizada** regularmente
- **Use búsquedas específicas** para encontrar empleados rápido
- **Verifique los datos** antes de guardar
- **Complete todos los campos obligatorios**
- **Revise la información** en "Ver Detalles" después de cambios

#### ? **Consejos de Productividad**
- **Use el breadcrumb** para navegar rápido
- **Mantenga abiertas múltiples pestañas** si necesita comparar información
- **Use Ctrl+F** para buscar en listas largas
- **Favoritos del navegador** para acceso directo al sistema

---

## ?? **Resumen de Funciones Principales**

| **Función** | **Cómo acceder** | **Resultado** |
|-------------|------------------|---------------|
| **Ver todos los empleados** | Página principal ? Lista de tarjetas | Muestra empleados activos con información básica |
| **Buscar empleados** | Caja de búsqueda ? Escribir término | Filtra lista en tiempo real |
| **Ver detalles completos** | Tarjeta empleado ? "Ver Detalles" | Información completa personal y laboral |
| **Crear nuevo empleado** | "Nuevo Empleado" ? Completar formulario | Agrega empleado al sistema |
| **Editar empleado** | Detalles ? "Editar Empleado" | Modifica información existente |
| **Desactivar empleado** | Detalles ? "Eliminar Empleado" | Marca como inactivo (eliminación lógica) |

---

**¡Felicitaciones!** ?? Ahora conoce todas las funciones del Módulo de Recursos Humanos de AdventureWorks Enterprise.

**Recuerde**: Esta guía siempre está disponible para consulta. ¡Practique con el sistema para familiarizarse mejor con todas las funciones!

---

*Última actualización: Diciembre 2024*  
*Sistema AdventureWorks Enterprise v1.0*