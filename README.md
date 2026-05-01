# Miles Car Rental - Sistema de Búsqueda de Vehículos

API REST desarrollada en .NET 8 con SQL Server y Docker que permite 
buscar vehículos disponibles según la ubicación del cliente, ciudad de recogida 
y ciudad de devolución.

## Tecnologías utilizadas

- .NET 8 - ASP.NET Core Web API
- SQL Server 2022
- Entity Framework Core 8
- Docker y Docker Compose
- Swagger / OpenAPI
- HTML, CSS y JavaScript (Frontend)

## Arquitectura
El proyecto está desarrollado bajo los principios
- Repository Pattern
- Inyección de dependencias
- Migraciones y seed automático al iniciar
- Clean Architecture 
- SOLID

MilesCarRental/
├── MilesCarRental.Domain/          # Entidades e interfaces 
├── MilesCarRental.Application/     # Lógica de negocio, servicios y DTOs
├── MilesCarRental.Infraestructure/ # EF Core, SQL Server y repositorios
└── MilesCarRental.API/             # Controllers, Swagger y Frontend (wwwroot)

## Requisitos previos

Solo necesitas tener instalado:
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

## Instalación y ejecución

### Paso 1 — Clonar el repositorio
bash
git clone https://github.com/Juanca666/MilesCarRental.git
cd MilesCarRental

### Paso 2 — Levantar con Docker
bash
docker-compose up --build

La base de datos, tablas y datos de prueba se crean automáticamente al iniciar. 

## Acceder al sistema


 http://localhost:8080  Frontend de búsqueda de vehículos 
 http://localhost:8080/swagger  Documentación Swagger de la API 
 http://localhost:8080/api/Ubicaciones  Listado de todas las ciudades 
 http://localhost:8080/api/Vehiculos/buscar  Endpoint de búsqueda de vehículos 

## Cómo usar el sistema
1. Abre http://localhost:8080
2. Verás las ciudades disponibles como chips clickeables
3. Completa los tres campos:

Ciudad del cliente : Donde está el cliente : Bogota
Ciudad de recogida : Donde recoge el vehículo : Bogota 
Ciudad de devolución : Donde devuelve el vehículo : Medellin 

#Swagger
1. Abre http://localhost:8080/swagger
2. Consulta GET /api/Ubicaciones para ver las ciudades disponibles
3. Usa POST /api/Vehiculos/buscar con este body:

json
{
  "ciudadCliente": "Bogota",
  "ciudadRecogida": "Bogota",
  "ciudadDevolucion": "Medellin"
}

## Ciudades disponibles

 Mercado: Ciudades con sede 

Colombia: Bogotá, Medellín, Cali
México: Ciudad de México, Cancún, Monterrey 
Estados: Unidos, Miami, Nueva York, Los Ángeles 

## Reglas de negocio

- El cliente y la ciudad de recogida deben pertenecer al mismo mercado
- Solo se muestran vehículos disponibles en la ciudad de recogida
- Las ciudades se pueden escribir con o sin tilde

## Ejemplos de búsqueda

### Búsqueda válida
json
{
  "ciudadCliente": "Bogota",
  "ciudadRecogida": "Bogota",
  "ciudadDevolucion": "Medellin"
}

 Retorna vehículos disponibles en Bogotá
 
### Búsqueda inválida — mercados diferentes
json
{
  "ciudadCliente": "Bogota",
  "ciudadRecogida": "Cancun",
  "ciudadDevolucion": "Medellin"
}

Retorna las ciudades no pertenecen al mismo mercado

## Datos de prueba incluidos

El sistema incluye datos precargados automáticamente:

### Mercados

- Colombia 
- México 
- Estados Unidos 

### Vehículos por ciudad
 Ciudad  Vehículos disponibles 

 Bogotá: Chevrolet Spark, Toyota Corolla, Mercedes Clase C 
 Medellín:  Renault Logan, Mazda CX-5 
 Cali:  Renault Sandero, Kia Picanto 
 Ciudad de México:  Nissan Versa, Volkswagen Jetta 
 Cancún:  Chevrolet Equinox, BMW Serie  
 Monterrey:  Nissan Kicks 
 Miami:  Toyota Camry, Tesla Model  
 Nueva York:  Ford Mustang 
 Los Ángeles:  Jeep Wrangler, Tesla Model Y 