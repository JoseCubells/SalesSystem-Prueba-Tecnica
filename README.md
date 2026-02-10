# SalesSystem.Api - Prueba Técnica

API REST desarrollada en **ASP.NET Core** con **Oracle XE 21c** y autenticación **JWT (Bearer)**.
Incluye endpoints para **Customers** y documentación con **Swagger**.

## Tecnologías
- ASP.NET Core Web API
- Entity Framework Core + Oracle
- Oracle XE 21c (PDB: XEPDB1)
- JWT Authentication (Bearer)
- Swagger / OpenAPI
- FluentValidation
- Postman (colección + evidencias)

## Requisitos
- .NET SDK
- Oracle XE 21c instalado (listener activo)
- Visual Studio 2022
- Postman (opcional para pruebas)

## Configuración
Editar `SalesSystem.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "OracleDb": "User Id=SYSTEM;Password=TU_PASSWORD;Data Source=localhost:1522/XEPDB1;"
},
"Jwt": {
  "Key": "CLT_SALESYSTEM_SUPER_SECRET_KEY_32CHARS_MIN_2026!"
}
