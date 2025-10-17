# Conveciones y Politicas del Proyecto - [AdventureWorks2014]

## 1. Convenciones de Nombres
- **C#:**
  - PascalCase para clases, métodos y propiedades.
  - camelCase para variables y parámetros.
  - Prefijo _ para campos privados si no se usa this.
- **SQL:**
  - Tablas en plural (Users, Orders).
  - Columnas en singular (UserId, OrderDate).
  - Prefijos: sp_ para procedimientos, fn_ para funciones.

## 2. Estructura de Archivos
 - Estructura modular por dominio (UserManagement, Inventory, etc.).
 - Separar capas: Controllers, Services, Repositories, Models, DTOs.
 - Usar Partial Classes si una clase crece demasiado.
 - Archivos menores a 300 líneas, métodos menores a 50 líneas.

## 3. Comentarios y Documentación
 - mentarios XML en clases públicas y métodos.
 - mentarios en línea solo si la lógica no es evidente.
 - Usar herramientas como Swagger para APIs.

## 4. Manejo de Errores
 - try-catch en puntos críticos (acceso a datos, servicios externos).
 - Usar ILogger para registrar errores.
 - No capturar excepciones genéricas sin re-lanzarlas o manejarlas.
 - Mostrar mensajes amigables al usuario, sin detalles técnicos.

## 5. Mejores Prácticas de Desarrollo
 - Evitar lógica en controladores, delegar a servicios.
 - Escribir pruebas unitarias con xUnit o NUnit.
 - Refactorizar código duplicado. 
 - Mantener dependencias actualizadas.
