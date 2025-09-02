# Arquitectura de Microservicios con .NET 8

## 📋 Descripción

La solución se realizo implementando las mejores prácticas de desarrollo con .NET 8 y arquitectura Microservicios, siguiendo los principios SOLID, Clean Architecture, y patrones de diseño como Repository y CQRS.

## 🏗️ Arquitectura

### Componentes Principales

1. **API Gateway** (Puerto 5000)
   - Implementado con Ocelot
   - Validación de JWT
   - Rate Limiting
   - Enrutamiento inteligente

2. **Microservicio de Usuarios** (Puerto 5001)
   - Registro y autenticación
   - Generación de tokens JWT
   - Gestión de roles (Admin/Usuario)
   - Refresh tokens

3. **Microservicio de Productos** (Puerto 5002)
   - CRUD de productos
   - Auditoría completa
   - Validaciones de negocio
   - Gestión de categorías

## 🚀 Tecnologías Utilizadas

- **.NET 8.0**
- **Entity Framework Core 8.0** (Code First)
- **SQL Server 2022**
- **MediatR** (CQRS Pattern)
- **AutoMapper**
- **FluentValidation**
- **xUnit** (Testing)
- **Serilog** (Logging)
- **JWT Bearer** (Authentication)
- **Ocelot** (API Gateway)
- **Docker** (Containerization)
- **Swagger/OpenAPI**

## 📁 Estructura del Proyecto

```
MicroservicesArchitecture/
├── src/
│   ├── Services/
│   │   ├── User/
│   │   │   ├── User.API/           # Controladores y configuración
│   │   │   ├── User.Application/    # Lógica de la aplicación, CQRS
│   │   │   ├── User.Domain/        # Entidades y contratos
│   │   │   └── User.Infrastructure/ # Implementación de repositorios
│   │   └── Product/
│   │       ├── Product.API/
│   │       ├── Product.Application/
│   │       ├── Product.Domain/
│   │       └── Product.Infrastructure/
│   ├── ApiGateway/
│   │   └── Gateway.API/
│   └── Shared/
│       ├── Shared.Common/          # Código compartido
│       └── Shared.Infrastructure/   # Infraestructura compartida
├── tests/
│   ├── User.Tests/
│   └── Product.Tests/
└── scripts/
    └── database/
```

## 🔧 Instalación y Configuración

### Prerrequisitos

- Visual Studio 2022 o VS Code
- .NET 8.0 SDK
- SQL Server 2022 (local o Docker)
- Docker Desktop (opcional)
- Git

### Pasos de Instalación

#### 1. Clonar el Repositorio

```bash
git clone https://github.com/tuusuario/MicroservicesArchitecture.git
cd MicroservicesArchitecture
```

#### 2. Configurar Base de Datos

##### Opción A: SQL Server Local

1. Ejecutar los scripts SQL en el orden siguiente:
```bash
# Ejecutar en SQL Server Management Studio
scripts/database/UserDB.sql
scripts/database/ProductDB.sql
```

2. Actualizar las cadenas de conexión en los archivos `appsettings.json`:
```json
"ConnectionStrings": {
  "UserDb": "Server=localhost;Database=MicroserviceUserDB;Trusted_Connection=true;TrustServerCertificate=true;"
}
```

##### Opción B: Usar Docker

```bash
# Iniciar todos los servicios con Docker Compose
docker-compose up -d
```

#### 3. Restaurar Paquetes NuGet

```bash
# En la raíz de la solución
dotnet restore
```

#### 4. Compilar la Solución

```bash
dotnet build
```

#### 5. Ejecutar las Migraciones (si usa Code First)

```bash
# Para User Service
cd src/Services/User/User.API
dotnet ef database update

# Para Product Service
cd src/Services/Product/Product.API
dotnet ef database update
```

#### 6. Ejecutar los Servicios

##### Opción A: Visual Studio
1. Configurar múltiples proyectos de inicio
2. Seleccionar: Gateway.API, User.API, Product.API
3. F5 para ejecutar

##### Opción B: Línea de Comandos
```bash
# Terminal 1 - User Service
cd src/Services/User/User.API
dotnet run

# Terminal 2 - Product Service
cd src/Services/Product/Product.API
dotnet run

# Terminal 3 - API Gateway
cd src/ApiGateway/Gateway.API
dotnet run
```

## 🧪 Ejecutar Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar con cobertura
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Ejecutar pruebas específicas
dotnet test tests/User.Tests/User.Tests.csproj
dotnet test tests/Product.Tests/Product.Tests.csproj
```

## 📚 Uso de la API

### URLs Base

- **API Gateway**: https://localhost:5000
- **User Service**: https://localhost:5001
- **Product Service**: https://localhost:5002
- **Swagger UI**: https://localhost:{port}/swagger

### Endpoints Principales

#### Autenticación

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "jsebasc89",
  "email": "jsebasc89@gmail.com",
  "password": "Sebas1989*",
  "confirmPassword": "Sebas1989*",
  "firstName": "Sebastian",
  "lastName": "Cardona"
}
```

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "jsebasc89",
  "password": "Sebas1989*"
}
```

#### Productos (requiere autenticación)

```http
GET /api/products
Authorization: Bearer {token}
```

```http
POST /api/products
Authorization: Bearer {token}
Content-Type: application/json

{
  "code": "PROD001",
  "name": "Laptop Dell XPS",
  "description": "High-performance laptop",
  "price": 1299.99,
  "cost": 900.00,
  "stock": 50,
  "minimumStock": 10,
  "categoryId": 1,
  "imageUrl": ""
}
```

## 🔒 Seguridad

### JWT Configuration

Los tokens JWT incluyen:
- **Claims**: UserId, Username, Email, Roles
- **Expiración**: 60 minutos (configurable)
- **Refresh Token**: 7 días (configurable)

### Roles y Autorización

- **Admin**: Acceso completo a todos los endpoints
- **User**: Acceso limitado a consultas y operaciones básicas

## 📊 Monitoreo y Logs

### Serilog Configuration

Los logs se almacenan en:
- **Consola**: Todos los niveles
- **Archivo**: `logs/{service-name}-{date}.txt`

### Niveles de Log

- **Information**: Operaciones exitosas
- **Warning**: Advertencias y validaciones
- **Error**: Errores manejados
- **Fatal**: Errores críticos no manejados

## 🐳 Docker

### Construir Imágenes

```bash
# Construir todas las imágenes
docker-compose build

# Construir imagen específica
docker build -t user-service ./src/Services/User
```

### Ejecutar con Docker Compose

```bash
# Iniciar todos los servicios
docker-compose up

# Iniciar en background
docker-compose up -d

# Ver logs
docker-compose logs -f

# Detener servicios
docker-compose down
```

## 📈 Patrones Implementados

### 1. Repository Pattern
- Abstracción del acceso a datos
- Facilita testing con mocks
- Separación de concerns

### 2. CQRS (Command Query Responsibility Segregation)
- Commands para operaciones de escritura
- Queries para operaciones de lectura
- Mediator pattern con MediatR

### 3. Unit of Work
- Gestión de transacciones
- Coordinación entre repositorios
- Commit/Rollback centralizado

### 4. Clean Architecture
- Domain Layer (entidades)
- Application Layer (lógica de negocio)
- Infrastructure Layer (implementaciones)
- API Layer (presentación)


## 🛠️ Mejores Prácticas Implementadas

1. **SOLID Principles**
   - Single Responsibility
   - Open/Closed
   - Liskov Substitution
   - Interface Segregation
   - Dependency Inversion

2. **Clean Code**
   - Nombres descriptivos
   - Funciones pequeñas
   - Sin código duplicado
   - Comentarios mínimos pero significativos

3. **Seguridad**
   - Validación de entrada
   - Sanitización de datos
   - Autenticación JWT
   - Autorización basada en roles

4. **Performance**
   - Async/Await pattern
   - Caching con Ocelot
   - Rate limiting
   - Connection pooling

5. **Manejo de Errores**
   - Global exception middleware
   - Logging estructurado
   - Respuestas consistentes
   - Validación con FluentValidation
