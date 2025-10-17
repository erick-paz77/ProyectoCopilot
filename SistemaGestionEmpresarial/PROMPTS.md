## Proyecto Final Curso Copilot

## Fase 1: Estableciendo las Bases y las Reglas

## 1
Estoy creando un proyecto para la gestion empresarial de una empresa por lo que necesito que en mi solucion dentro del archivo #copilot-instructions.md agregues las siguientes politicas que se utilizaran para mi proyecto:

Conveciones y Politicas del Proyecto - [AdventureWorks2014]
1. Convenciones de Nombres
•	C#:
•	PascalCase para clases, métodos y propiedades.
•	camelCase para variables y parámetros.
•	Prefijo _ para campos privados si no se usa this.
•	SQL:
•	Tablas en plural (Users, Orders).
•	Columnas en singular (UserId, OrderDate).
•	Prefijos: sp_ para procedimientos, fn_ para funciones.
2. Estructura de Archivos
•	Estructura modular por dominio (UserManagement, Inventory, etc.).
•	Separar capas: Controllers, Services, Repositories, Models, DTOs.
•	Usar Partial Classes si una clase crece demasiado.
•	Archivos menores a 300 líneas, métodos menores a 50 líneas.
3. Comentarios y Documentación
•	mentarios XML en clases públicas y métodos.
•	mentarios en línea solo si la lógica no es evidente.
•	Usar herramientas como Swagger para APIs.
4. Manejo de Errores
•	try-catch en puntos críticos (acceso a datos, servicios externos).
•	Usar ILogger para registrar errores.
•	No capturar excepciones genéricas sin re-lanzarlas o manejarlas.
•	Mostrar mensajes amigables al usuario, sin detalles técnicos.
5. Mejores Prácticas de Desarrollo
•	Evitar lógica en controladores, delegar a servicios.
•	Escribir pruebas unitarias con xUnit o NUnit.
•	Refactorizar código duplicado.
•	Mantener dependencias actualizadas.

Estas politicas las debes de traducir al idioma ingles y las debes de agregar en dicho idioma al archivo al igual que las debes de analizar y memorizar para que se aplique durante la creaccion del proyecto, notificame cuando se haya agregado al archivo al igual confirmar que las politicas se hayan memorizado para aplicarlas durante la creaccion del proyecto

## Fase 2: Construcción del Backend

## 2
Te podre en contexto sobre el proyecto que voy a realizar, creare un proyecto de gestion empresarial para la empresa AdventureWorks el cual contara con los modulos de recursos humanos, ventas y produccion, para lograr el proyecto es necesario que se utilice los 3 esquemas claves de la base de datos adventure works, los cuales son 

Recursos Humanos (HumanResources):: en la cual se aplicara la logica de negocio sobre empleados y estructura organizacion
Ventas (Sales): para poder generar logica transaccional y realacion maestro-detalle
Producción (Production): para la gestion de productos, inventario y ordenes de trabajo

para lograr este enfoque se creo el archivo #file:'Tablas BDD.md' en el proyecto el cual contiene las tablas principales las cuales nos ayudara a lograr realizar el proyecto, por este motivo es necesario puedas leer el archivo y memorizar el diseño de las tablas y sus constraint para poder aplicar la logica, por el momento es necesario que solo analices y memorice el contenido del archivo y me notifiques cuan ya se hay realizado para poder darte las siguientes instrucciones

## 3
Voy a construir un API REST utilizando ASP.NET Core y Entity Framework Core para gestionar las tablas que se memorizaron anteriormente para mi empresa AdventureWorks por lo que necesito se pueda realizar lo siguiente

	 1. Estructura del Proyecto:
   	- Crea una carpeta llamada "Data" en mi proyecto #file:'AdventureWorks.Enterprise.Api.csproj' 
   	- Dentro de la carpeta Data crea una clase modelo para cada una de las tablas que se memorizaron anteriormente siempre toma en cuenta los campos que se debe de incluir par que 	funcione   correctamente
  	- Crea una carpeta llamada "Models"
  	- Dentro de la carpeta models debes de crear una clase Dto para las tablas memorizadas, estos Dtos debe de incluir solo los campos mas relevantes (omitimos campos técnicos o poco 	útiles para la capa de presentación).
	2. Creaccion DbContext:
  	-  Crea una clase llamada AdventureWorksDbContext.cs que herede de DbContext
   	- Incluye un constructor que acepte DbContextOptions.
 	- Declara un DbSet<T> por cada tabla memorizada
	3.	Configuración del Proyecto:
 	- En el archivo Program.cs, registra AdventureWorksDbContext en el contenedor de dependencias.
 	- Configura el uso de SQL Server utilizando la cadena de conexión llamada "DefaultConnection".
	4.	Dependencias:
 	- Modifica el archivo .csproj para incluir las últimas versiones estables de los siguientes paquetes NuGet: 
 	- Microsoft.EntityFrameworkCore.SqlServer
 	- Microsoft.EntityFrameworkCore.Tools

	No olvides que para realizar estos pasos debes de tomar en cuenta las politicas memorizadas anteriormente
 
## Scaffolding Inteligente de Controladores:

## 4
basado en las tablas de la base de datos memorizadas anteriormente para la empresa adventureWorks es necesario realizar lo siguiente

Necesito que crees 3 controladores para cada uno de los modulos que se estaran trabajando para el proyecto de gestion empresarial en los cual se debe de generar las funciones correspondientes para poder realizar los crud de las tablas de cada uno de los modulos los controladores que se debe de crear en la carpeta Controllers son lo siguientes

- EmployeesController (CRUD para empleados). 
- OrdersController (Gestión de órdenes de venta). 
- ProductsController (Gestión de productos e inventario).

recuerda aplicar las politicas memorizadas anteriormente principalemente el manejo de errores

## 5
Estoy probando el controlador   pero al probar el metodo Get estoy recibiendo el siguiente error

The entity type 'EmployeeDepartmentHistory' has multiple properties with the [Key] attribute. Composite primary keys configured by placing the [PrimaryKey] attribute on the entity type class, or by using 'HasKey' in 'OnModelCreating'.

## 6
El primer error se corrigio correctamente pero ahora al realizar nuevamente la prueba me indica este nuevo error, podrias apoyar en analizar el proyecto y determinar el incoveniente

{"Invalid object name 'Employee'." 

## 7
Necesito crear 3 Procedimientos almacedos tomando la informacion de las tablas que memorizaste anteriormente, los SP son los siguientes:

- RRHH (Sp_EmpleadosConMasTiempo): Empleados con más tiempo en su departamento actual.
- Ventas (Sp_ProductosMasVendidos): El top 10 de productos más vendidos.
- Producción (Sp_ProductosConMenorInventario) : Un listado de productos con bajo inventario (ej. cantidad menor a 10).

Siempre tomar en cuenta las politicas para el proyecto y debes generar el script para la creaccion de cada sp

## 8
Puedes apoyarme en incluir esta tabla a las tablas memorizadas esta servidar para obnert datos de los empleados
USE [AdventureWorks2014] GO
/****** Object:  Table [Person].[Person]    Script Date: 12/10/2025 09:03:56 ******/ SET ANSI_NULLS ON GO
SET QUOTED_IDENTIFIER ON GO
CREATE TABLE [Person].[Person]( [BusinessEntityID] [int] NOT NULL, [PersonType] 2 NOT NULL, [NameStyle] [dbo].[NameStyle] NOT NULL, [Title] 8 NULL, [FirstName] [dbo].[Name] NOT NULL, [MiddleName] [dbo].[Name] NULL, [LastName] [dbo].[Name] NOT NULL, [Suffix] 10 NULL, [EmailPromotion] [int] NOT NULL, [AdditionalContactInfo] [xml](CONTENT [Person].[AdditionalContactInfoSchemaCollection]) NULL, [Demographics] [xml](CONTENT [Person].[IndividualSurveySchemaCollection]) NULL, [rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL, [ModifiedDate] [datetime] NOT NULL, CONSTRAINT [PK_Person_BusinessEntityID] PRIMARY KEY CLUSTERED ( [BusinessEntityID] ASC )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY] ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY] GO
ALTER TABLE [Person].[Person] ADD  CONSTRAINT [DF_Person_NameStyle]  DEFAULT ((0)) FOR [NameStyle] GO
ALTER TABLE [Person].[Person] ADD  CONSTRAINT [DF_Person_EmailPromotion]  DEFAULT ((0)) FOR [EmailPromotion] GO
ALTER TABLE [Person].[Person] ADD  CONSTRAINT [DF_Person_rowguid]  DEFAULT (newid()) FOR [rowguid] GO
ALTER TABLE [Person].[Person] ADD  CONSTRAINT [DF_Person_ModifiedDate]  DEFAULT (getdate()) FOR [ModifiedDate] GO
ALTER TABLE [Person].[Person]  WITH CHECK ADD  CONSTRAINT [FK_Person_BusinessEntity_BusinessEntityID] FOREIGN KEY([BusinessEntityID]) REFERENCES [Person].[BusinessEntity] ([BusinessEntityID]) GO
ALTER TABLE [Person].[Person] CHECK CONSTRAINT [FK_Person_BusinessEntity_BusinessEntityID] GO
ALTER TABLE [Person].[Person]  WITH CHECK ADD  CONSTRAINT [CK_Person_EmailPromotion] CHECK  (([EmailPromotion]>=(0) AND [EmailPromotion]<=(2))) GO
ALTER TABLE [Person].[Person] CHECK CONSTRAINT [CK_Person_EmailPromotion] GO
ALTER TABLE [Person].[Person]  WITH CHECK ADD  CONSTRAINT [CK_Person_PersonType] CHECK  (([PersonType] IS NULL OR (upper([PersonType])='GC' OR upper([PersonType])='SP' OR upper([PersonType])='EM' OR upper([PersonType])='IN' OR upper([PersonType])='VC' OR upper([PersonType])='SC'))) GO
ALTER TABLE [Person].[Person] CHECK CONSTRAINT [CK_Person_PersonType] GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key for Person records.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'BusinessEntityID' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary type of person: SC = Store Contact, IN = Individual (retail) customer, SP = Sales person, EM = Employee (non-sales), VC = Vendor contact, GC = General contact' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'PersonType' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0 = The data in FirstName and LastName are stored in western style (first name, last name) order.  1 = Eastern style (last name, first name) order.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'NameStyle' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of 0' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'DF_Person_NameStyle' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'A courtesy title. For example, Mr. or Ms.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'Title' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'First name of the person.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'FirstName' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Middle name or middle initial of the person.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'MiddleName' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Last name of the person.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'LastName' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Surname suffix. For example, Sr. or Jr.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'Suffix' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'0 = Contact does not wish to receive e-mail promotions, 1 = Contact does wish to receive e-mail promotions from AdventureWorks, 2 = Contact does wish to receive e-mail promotions from AdventureWorks and selected partners. ' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'EmailPromotion' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of 0' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'DF_Person_EmailPromotion' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Additional contact information about the person stored in xml format. ' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'AdditionalContactInfo' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Personal information such as hobbies, and income collected from online shoppers. Used for sales analysis.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'Demographics' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'ROWGUIDCOL number uniquely identifying the record. Used to support a merge replication sample.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'rowguid' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of NEWID()' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'DF_Person_rowguid' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Date and time the record was last updated.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'COLUMN',@level2name=N'ModifiedDate' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of GETDATE()' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'DF_Person_ModifiedDate' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key (clustered) constraint' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'PK_Person_BusinessEntityID' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Human beings involved with AdventureWorks: employees, customer contacts, and vendor contacts.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Foreign key constraint referencing BusinessEntity.BusinessEntityID.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'FK_Person_BusinessEntity_BusinessEntityID' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Check constraint [EmailPromotion] >= (0) AND [EmailPromotion] <= (2)' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'CK_Person_EmailPromotion' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Check constraint [PersonType] is one of SC, VC, IN, EM or SP.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'Person', @level2type=N'CONSTRAINT',@level2name=N'CK_Person_PersonType' GO
USE [AdventureWorks2014] GO
/****** Object:  Table [Person].[BusinessEntity]    Script Date: 12/10/2025 09:05:06 ******/ SET ANSI_NULLS ON GO
SET QUOTED_IDENTIFIER ON GO
CREATE TABLE [Person].[BusinessEntity]( [BusinessEntityID] [int] IDENTITY(1,1) NOT FOR REPLICATION NOT NULL, [rowguid] [uniqueidentifier] ROWGUIDCOL  NOT NULL, [ModifiedDate] [datetime] NOT NULL, CONSTRAINT [PK_BusinessEntity_BusinessEntityID] PRIMARY KEY CLUSTERED ( [BusinessEntityID] ASC )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY] ) ON [PRIMARY] GO
ALTER TABLE [Person].[BusinessEntity] ADD  CONSTRAINT [DF_BusinessEntity_rowguid]  DEFAULT (newid()) FOR [rowguid] GO
ALTER TABLE [Person].[BusinessEntity] ADD  CONSTRAINT [DF_BusinessEntity_ModifiedDate]  DEFAULT (getdate()) FOR [ModifiedDate] GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key for all customers, vendors, and employees.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'COLUMN',@level2name=N'BusinessEntityID' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'ROWGUIDCOL number uniquely identifying the record. Used to support a merge replication sample.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'COLUMN',@level2name=N'rowguid' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of NEWID()' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'CONSTRAINT',@level2name=N'DF_BusinessEntity_rowguid' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Date and time the record was last updated.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'COLUMN',@level2name=N'ModifiedDate' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Default constraint value of GETDATE()' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'CONSTRAINT',@level2name=N'DF_BusinessEntity_ModifiedDate' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Primary key (clustered) constraint' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity', @level2type=N'CONSTRAINT',@level2name=N'PK_BusinessEntity_BusinessEntityID' GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Source of the ID that connects vendors, customers, and employees with address and contact information.' , @level0type=N'SCHEMA',@level0name=N'Person', @level1type=N'TABLE',@level1name=N'BusinessEntity' GO
notificarme cuando haya actualizado la memoria de las tablas

## 9
basado en estas tablas puedes crear nueva los script para los Sp solicitandos anteriormente

## Fase 3: Desarrollo del Frontend (Taller 3)

## Modulo DE RRHH

## 10
Debido a que se tiene el backend preparado para el proyecto trabjaremos en parte del Frontend por lo que se tiene creado el proyecto #file:'AdventureWorks.Enterprise.WebApp.csproj' el objetivo para este fase es la siguiente

Construirás una interfaz de usuario cohesiva para los tres portales.
1. Capa de Servicios Unificada: Expande tu ApiService en el proyecto Blazor para que contenga métodos que se comuniquen con todos los endpoints de los tres controladores del backend.
2. Componentes Blazor: Genera los componentes necesarios para cada módulo:
- Portal de RRHH: EmployeesList.razor y EmployeeDetails.razor.
- Portal de Ventas: OrdersList.razor y OrderDetails.razor (vista maestro-detalle).
-  Portal de Producción: ProductList.razor (mostrando el nivel de inventario) y LowInventoryReport.razor para visualizar el reporte de productos con bajo stock

para esta parte solo estaremos trabajando el portal de RRHH por lo que es necesario realizar lo siguiente:

- Dentro del proyecto #file:'AdventureWorks.Enterprise.WebApp.csproj' debes de una crear una nueva carpeta llamada Models en donde debes de crear las clases necesarias para el funcionamiento de todas las APIS creadas en el backend, te puedes basar en los controladores #file:'EmployeesController.cs'  , #file:'OrdersController.cs' , #file:'ProductsController.cs' para poder determinar las clases que se crearan ya que deben de contener las mismas propiedas para poder deserealizar el json correctamente
- Debes de crear una carpeta llamanda Services y dentro de ella es neceario crear una clase llamada ApiServices en esta clase se debe de tener un constructor que inyecte HttpCliente y debe de contener los metodos publicos en los cuales se consuman las apis creadas en el proyecto #file:'AdventureWorks.Enterprise.Api.csproj' para poder realizar los crud hacia las tablas de la base de datos 
-En el archivo #file:'AdventureWorks.Enterprise.WebApp\Program.cs' debes de realizar el registro de la calse ApiServices y configurar el HttpClient
-Cambien es necesario crear las paginas para poder consumir los servicios para este punto las paginas del portal de RRHH en este caso el proyecto pide crear una pagina llamada EmployeesList.razor en donde se debe de mostrar los datos mas importantes de empleado como el nombre completo y el puesto se debe de mostrar en forma de tarjeta con un boton en el cual diriga a una nueva pagina llamada EmployeesDetails.razor en donde se mostrar mas detallado la informacion del empleado, en este punto es neceario que puedas generar la logica para poder generar el crud para el empleado por lo que si es neceario crear nuevas paginas lo puedas realizar, todas las paginas deben de contar con los botones necearios y los formularios se debe de visualizar de forma profesional, entendible y amigable con el usuario.
-En el archivo #file:'NavMenu.razor' debes de agregar el menu de navegacion para la pagina principal del portal de RRHH para que el usuario pueda navegar por la aplicacion
-Realiza una revision precisa del backend #file:'AdventureWorks.Enterprise.Api.csproj' ya que si es neceario modificar los modelos, dtos y controlladores para mostrar la informacion mas relevante de la base de datos debes de realizarlo si en la revision determinas que la mejor opcion para exponer los datos y realizar el crud es por medio de un SP debes de crear los sp necesario y modificar la logica del backend para consumir los sp y tener los controladores de modo correcto, debes de revisar la relacion de las tablas para poder adminstrar las tablas necesarias desde el portal.

para realizar esta fase no olvides utilizar las politicas memorizadas anteriormente ya que es neceario aplicarlas en el desarrollo especialmente el manejo de errores.

## 11
Puedes continuar con el frontend recuerda utilizar un diseño profesional y amigable con el usuario, no olvides construir la logica para el crud de los empleados identificando si es necesario mostrar listas etc

## 12
al consultar la pagina   e intentar recibir el listado de empleados nos da el siguiente error a la hora de consultar el edponint
{"No se puede establecer una conexión ya que el equipo de destino denegó expresamente dicha conexión. (localhost:7001)"}
puedes realizar un revision para mitigar el error

## 13
estoy ejectutando la accion para crear un empleado pero estoy recibiendo el siguiente error {"An error occurred while saving the entity changes. See the inner exception for details."} en el metodo   de mi controlador   podrias revisar eh indicarme cual podra ser el incoveniente

## 14
puedes apoyar en verificar ya que en el metodo   del controlador    se esta solicitando el campo FullName y se valida si esta vacio o nullo pero en el formulario   no hay campos para llenar este dato puedes validar y modificar la logica para poder crearlo correctamente al igual que validar el tiempo en que tarda en mostrar el mensaje al usuario ya que no muestre un mensaje indicando el incoveniente

## 15
puedes realizar nuevamente una revision ya que el metodo    del controlador   realiza bien la creacion de BusinesEntity y de Person pero al crear el employe da nuevamente error que es el siguiente {"An error occurred while saving the entity changes. See the inner exception for details."} al parecer necesita realizar otras creaccione en otras tablas las cuales puede tener relacion con HumanResources.EmployeeDepartmentHistory y  HumanResources.Department puedes realizar la validacion y las modificaciones necearias para que el controlador funcione correctamente

## 16
Puedes cambiar la logica para que muestre en una lista los departamentos para poder seleccionar a que departamento pertenecera el empleado y asignarle su puesto de trabajo, es necesario crear un endpoint para obtener los departamentos crea la estructura necearia en el archivo #file:'AdventureWorks.Enterprise.Api.csproj' y el metodo get lo puedes agregar en el archivo #file:'EmployeesController.cs' 

## 17
La funcionalidad para crear el empleado ya esta funcionando ahorita estoy probando la funcionalidad para actualizar el empleado pero estoy recibiendo el siguiente error 


The target table 'Person.Person' of the DML statement cannot have any enabled triggers if the statement contains an OUTPUT clause without INTO clause.
{"Could not save changes because the target table has database triggers. Please configure your table accordingly, see https://aka.ms/efcore-docs-sqlserver-save-changes-and-output-clause for more information."}

puedes apoyarme en revisar el incoveniente siempre verificando de que no se afecte la funcionalidad para crear al empleado.

## 18
El proceso de actualizacion funciona correctamente pero al asignarle un nuevo departamento no la actualiza vuelve a mostrar el anterior, tambien si pudiera revisar el manejo de errores ya que no funciona correctamente asi como el mensaje de confirmacion de que un usuario se creo o se actualizo para que se muestre de forma mas amigable a la vista del usuario

## 19
El crud fue probado y funciona correctamente podrias hacer una ajuste para el mensaje de confirmacion de eliminacion del usuario para que se vea de forma mas presentable al usuario asi como mostrar un mensaje o barra en donde indique que esta cargando al consultar el listado de empleados

## 20
Estoy editando un usuario que ya era existente en la base de datos, en el archivo #file:'EmployeesController.cs' al buscar al empleado para validar si existe da el siguiente error Unable to cast object of type 'System.Int16' to type 'System.Int32'.
   en Microsoft.Data.SqlClient.SqlBuffer.get_Int32()
   en Microsoft.Data.SqlClient.SqlDataReader.GetInt32(Int32 i)
   en Microsoft.EntityFrameworkCore.Query.Internal.SingleQueryingEnumerable`1.AsyncEnumerator.<MoveNextAsync>d__20.MoveNext()
   en System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1.ConfiguredValueTaskAwaiter.GetResult()
   en Microsoft.EntityFrameworkCore.Query.ShapedQueryCompilingExpressionVisitor.<SingleOrDefaultAsync>d__15`1.MoveNext()
   en Microsoft.EntityFrameworkCore.Query.ShapedQueryCompilingExpressionVisitor.<SingleOrDefaultAsync>d__15`1.MoveNext()
   en System.Threading.Tasks.ValueTask`1.get_Result()
   en AdventureWorks.Enterprise.Api.Controllers.EmployeesController.<UpdateEmployee>d__7.MoveNext() en C:\Users\ErickPaz\Desktop\Cursos\Proyecto Final\SistemaGestionEmpresarial\AdventureWorks.Enterprise.Api\Controllers\EmployeesController.cs: línea 518

   podrias revisar y validar el incoveniente

## Modulo de Ventas

## 21
Hemos finalizado con el front para el modulo de RRHH se realizaron pruebas y funciona correctamente por lo que ahora trabajaremos en el modulo de portal de ventas en la cual se trabajara lo siguiente.

-debes de basarte en el archivo #file:'OrdersController.cs' para poder generar las clases modelos en la carpeta Models de mi proyecto #file:'AdventureWorks.Enterprise.WebApp.csproj'  estas clases nos serviran para consumir los servicios que se crearon en el archivo #file:'OrdersController.cs' 
- En el archivo #file:'ApiService.cs' debes de crear los metodos publicos necearios para poder consumir los servicios que se encuentra en el controlador siento estos una consulta para el encabezado de las ordenes, consulta para el detalle de las ordenes y un consulta para el encabezado de la orden por medio del Id.
- al tener toda estructura para poder consumir los servicios creados en el api web se debe de trabajar en las pages para mostrar la informacion de los metodos, se deben de crear dos paginas que serian OrdersList.razor y OrderDetails.razor para realizar la vista maestro-detalle, debes de guiarte con el diseño generado para el portal RRHH para no perder el diseño que se bien trabajando entre modulos
-Debes de enlazar la pagina principal en el archivo #file:'NavMenu.razor' para que el usuario pueda navegar hacia el portal de ventas.

en este paso no trabjaremos el CRUD completo se trabajar solo las vistas de la informacion.

## 22
El formulario de listado de ordenes y el detalle de las ordenes para el modulo de ventas esta funcionado pero necesito que se muestre tambien el nombre de cliente que compro los productos asi como el nombre de la persona que realizo la venta, por lo que necesito que se puedan modificar los edpoints del controlador #file:'OrdersController.cs' para que se pueda obtener esta informacion valida las tablas que debes de agregar ya que es necesario que se realizace conexiones con la tabla customers, salesperson, person etc para lograrlo, analiza la estructura y realiza las modificaciones en el controlador y los modelos para obtener la informacion asi como en el archivo #file:'ApiService.cs' si es neceario y las pages #file:'OrderDetails.razor' y #file:'OrdersList.razor' para mostrar la informacion deseada

## 23
Ya se muestra correctamente el nombre del vendedor y del comprar en las ordenes, tambien necesito que puedas analizar el detalle de la orden para que se mueste el nombre del producto por lo que tiene que analizar el controlador y realizar las modificaciones necesarias en el y en los modelos para obtener esta informacion asi como modificar el detalle de la orden para que se muestre el nombre del producto

## 24
Mi modulo de ventas ya funciona correctamente pero tengo este incoveniente que me gustaria me ayudaras a corregir, al mostrar el listado de ordenes por ser demasiada informacion tarda un buen tiempo en cargar la informacion a la pages por que desaria podrias determinar una solucion para poder hacer mas eficiente este proceso

## 25
Estoy realizando las pruebas para validar la paginacion pero me esta dando el siguiente error en el archivo   en el metodo   el error es el siguiente No column name was specified for column 1 of 't'. Invalid column name 'Value'.

## 26
Ya funciona correctamente la paginacion y es mas eficiente para mostrar los datos, ahora tengo el incoventiene que el listado de ordenes no muestra el nombre del vendedor ni del cliente pero si paso a ver el detalle ahi si lo muestra podrias validar y corregir para que muestre la data correspondiente

{"The ConnectionString property has not been initialized."}
   en Microsoft.Data.SqlClient.SqlConnection.PermissionDemand()
   en Microsoft.Data.SqlClient.SqlConnectionFactory.PermissionDemand(DbConnection outerConnection)
   en Microsoft.Data.ProviderBase.DbConnectionInternal.TryOpenConnectionInternal(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource`1 retry, DbConnectionOptions userOptions)
   en Microsoft.Data.ProviderBase.DbConnectionClosed.TryOpenConnection(DbConnection outerConnection, DbConnectionFactory connectionFactory, TaskCompletionSource`1 retry, DbConnectionOptions userOptions)
   en Microsoft.Data.SqlClient.SqlConnection.TryOpen(TaskCompletionSource`1 retry, SqlConnectionOverrides overrides)
   en Microsoft.Data.SqlClient.SqlConnection.InternalOpenAsync(CancellationToken cancellationToken)
--- Fin del seguimiento de la pila de la ubicación anterior ---
   en Microsoft.EntityFrameworkCore.Storage.RelationalConnection.<OpenInternalAsync>d__70.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.RelationalConnection.<OpenInternalAsync>d__70.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.RelationalConnection.<OpenAsync>d__66.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.RelationalCommand.<ExecuteReaderAsync>d__18.MoveNext()
   en Microsoft.EntityFrameworkCore.Query.Internal.FromSqlQueryingEnumerable`1.AsyncEnumerator.<InitializeReaderAsync>d__20.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.ExecutionStrategy.<>c__DisplayClass30_0`2.<<ExecuteAsync>b__0>d.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.ExecutionStrategy.<ExecuteImplementationAsync>d__31`2.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.ExecutionStrategy.<ExecuteImplementationAsync>d__31`2.MoveNext()
   en Microsoft.EntityFrameworkCore.Storage.ExecutionStrategy.<ExecuteAsync>d__30`2.MoveNext()
   en Microsoft.EntityFrameworkCore.Query.Internal.FromSqlQueryingEnumerable`1.AsyncEnumerator.<MoveNextAsync>d__19.MoveNext()
   en System.Runtime.CompilerServices.ConfiguredValueTaskAwaitable`1.ConfiguredValueTaskAwaiter.GetResult()
   en Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.<ToListAsync>d__67`1.MoveNext()
   en Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.<ToListAsync>d__67`1.MoveNext()
   en AdventureWorks.Enterprise.Api.Controllers.OrdersController.<GetOrdersPaginated>d__11.MoveNext() en C:\Users\ErickPaz\Desktop\Cursos\Proyecto Final\SistemaGestionEmpresarial\AdventureWorks.Enterprise.Api\Controllers\OrdersController.cs: línea 438

## Modulo de Produccion

## 27
Hemos concluido el modulo 2 ahora trabajaremos el modulo 3 Portal de Producción:, en este modulo se mostraran el inventario que se tiene actualmente por lo que es neceario realizar lo siguiente.

-Debes de validar si en el archivo #file:'ProductsController.cs' existe un metodo para mostrar el inventario de los productos si no existe debes de crear la esctructura para generar un nuevo endpoint para mostrar la informacion necesaria, si en dado caso si existe debes de validar que el endpoint muestre la informacion correcta tomando en cuenta que debe de mostrar el nombre del producto y los datos mas relevantes del invnetario por lo que tendras que realizar union entre tablas para llegar al resultado
-Debes de basarte en el archivo #file:'ProductsController.cs' para poder generar las clases modelos en mi proyecto #file:'AdventureWorks.Enterprise.WebApp.csproj' estas clases nos servidaran para poder consumir los servicios que esten creados en el achivo #file:'ProductsController.cs' 
-El el archivo #file:'ApiService.cs' debes de crear los metodos publicos necesarios para poder consumir los servicios que se encuentran en el controlador, en este caso sera una consulta para mostrar el inventario de los productos 
-Al tener la estructura crea para consumir los servicios de mi proyecto #file:'AdventureWorks.Enterprise.Api.csproj' debes de mostrar un pagina para mostrar la informacion del inventario al usuario se debe de crear una pagina llamada ProductList.razor y asi poder mostrar el nivel de inventario de los productos, para generar esta informacion te puedes guiar en los diseños de los modulos anteriores solo que en este caso considera mostrar la informacion en una tabla y no en tarjetas para poder diferenciarlo y darle mas un vista de un reporte que de una mantenimiento y asi podemos seguir teniendo la estructura de los otro modulos solo realizando algunos cambios en la forma de mostrar la informacion.
Debes de en lazar la pagina en el archivo #file:'NavMenu.razor'  para que el usuario pueda navegar hacia esta pagina sin ningun incoveniente

para este paso tampoco se trabajara el CRUD como tal solo se mostrar la informacion del inventario siguiendo los lineamientos siempre verifica las estructura de las tablas para determinar las tablas que tienen reacion para mostrar la informacion

## 28
Necesito proteger mi apis por lo que necesito que cada peticion incluya una cabecera X-API-Key, necesito que realices lo siguiente
-En el archivo   Necesito configurar nuestro ApiServices y el HttpCliente para que pueda realizar lo siguiente: 1. Leer la sección "ApiKeySettings" desde appsettings.json. 2. Establecer la dirección base del cliente (BaseAddress) apuntando a mi API. 3. Añadir un encabezado de solicitud por defecto (DefaultRequestHeaders) llamado "X-API-Key" con el valor de la clave leída desde la configuración.

## 29
Necesito que modifiques la pagina de #file:'Home.razor' agregando 3 botos de acceso rapido a los modulos de Recursos humanos, Produccion y Ventas

## Fase 4: Garantía de Calidad y Depuración

## Pruebas unitarias

## 30
Necisto generar pruebas unitarias en mi proyecto #file:'AdventureWorks.Enterprise.Api.Tests.csproj' para esto necesito que generes un archivo xUnit llamado EmployesControllerTest dentro de mi proyecto  en el cual debes de probar los metodos creados en mi archivo #file:'EmployeesController.cs', debes de generar otro archivo xunit llamado OrdersControllerTest en el que realice las pruebas de mi archivo #file:'OrdersController.cs' y otro que se llame ProductsController este debe de realizar las pruebas a los metodos de mi archivo #file:'ProductsController.cs'  

## Depuración Asistida por IA:

## 31
/fix #errors en #file:'ProductList.razor':338-377 Tengo un error al cargar el inventario, puedes verificar el incoveniente

## Entregables

## Documentación Técnica:

32. /doc necesito que generes una documentacion tecnica sobre el modulo de RRHH, para esta documentacion se creo el archivo #file:'TECHNICAL_DOC.md' para que la documentacion que se genere se agregue en este archivo debes de tomar en cuenta sus endpoints, modelos, dtos y la lodiga de negocio principal para el modulo de RRHH

## Documentacion de Usuario

33. /doc ya que fue generada la documentacion tecnica ahora necesito que se pueda generar una documentacion de usuario sobre el mismo Modulo de RRHH, para esta documentacion se creo el archivo #file:'USER_GUIDE.md' necesito que generes una documentacion que explique de forma sencilla como el usuario final utilizaria los menus que se crearon para el modulo de RRHH, al tener la documentacion debes de guardar la informacion en el archivo #file:'USER_GUIDE.md' 
