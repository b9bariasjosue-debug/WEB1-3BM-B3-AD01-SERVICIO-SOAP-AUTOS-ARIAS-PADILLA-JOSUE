[Readme.txt](https://github.com/user-attachments/files/31626078/Readme.txt)
# Tecnologías utilizadas

- C#
- .NET / ASP.NET Core
- SOAP
- Entity Framework Core
- SQL Server
- Visual Studio

# Estructura del proyecto  //

AutosSOAP
│
├── Data
│   └── AutosDBContext.cs
│
├── Models
│   ├── Categoria.cs
│   └── Vehiculo.cs
│
├── Services
│   ├── IAutoService.cs
│   └── AutoService.cs
│
├── Properties
│
├── appsettings.json
└── Program.cs

# Estructura de la base de datos  //

AutosSOAPDB
│
├── TBL_CATEGORIAS
│
└── TBL_VEHICULOS

// Instrucción de uso 
### 1. Crear la base de datos

Abrir **SQL Server Management Studio (SSMS)** y conectarse a la instancia local de SQL Server.

Ejecutar el script ubicado en:

text
SQL/AutosSOAPDB.sql

2. Configurar la conexión a la base de datos que se ubica en:

appsettings.json // AutosSOAPDB

3. Abrir el proyecto en Visual studio

AutosSOAP.sln

4. Ejecutar el proyecto de visual studio

5. Ejecutar servicios SOAP

6. Probar el servicio

## Autor: Josue Arias Padilla
# Curo: 3ro "B"



 
