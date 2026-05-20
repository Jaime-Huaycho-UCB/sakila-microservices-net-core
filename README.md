# Sakila Microservices — .NET Core

Proyecto académico de arquitectura de microservicios construido con **.NET 9** y la base de datos de ejemplo **Sakila** (base de datos de alquiler de películas de Oracle/MySQL). Cada microservicio utiliza un protocolo de comunicación interno diferente, y un gateway unificado expone todo como REST con autenticación JWT.

---

## Tabla de Contenidos

- [Arquitectura General](#arquitectura-general)
- [Requisitos Previos](#requisitos-previos)
- [Base de Datos](#base-de-datos)
- [Instalación](#instalación)
- [Configuración](#configuración)
- [Ejecución](#ejecución)
- [Docker](#docker)
- [Servicios y Protocolos](#servicios-y-protocolos)
- [Autenticación JWT](#autenticación-jwt)
- [Documentación Swagger](#documentación-swagger)
- [Comandos Disponibles](#comandos-disponibles)
- [Estructura de Carpetas](#estructura-de-carpetas)
- [Stack Tecnológico](#stack-tecnológico)

---

## Arquitectura General

```
                        ┌─────────────────────────────┐
                        │       gateway-sakila         │
       Cliente  ──────▶ │  REST + JWT  · Puerto 5001   │
       (REST)           └──────┬──────┬──────┬─────────┘
                               │      │      │      │
                ┌──────────────┘      │      │      └──────────────────┐
                │                     │      │                         │
                ▼                     ▼      ▼                         ▼
    ┌─────────────────┐  ┌──────────────────┐  ┌──────────────┐  ┌────────────────┐
    │ ms-customer-rest│  │ms-inventory-soap │  │ms-business-  │  │ms-reports-     │
    │   REST · :5010  │  │  SOAP · :5002    │  │graphql · :5003│  │websocket · :5004│
    └────────┬────────┘  └───────┬──────────┘  └──────┬───────┘  └───────┬────────┘
             │                   │                     │                  │
             └───────────────────┴─────────────────────┴──────────────────┘
                                          │
                                   ┌──────▼──────┐
                                   │    MySQL     │
                                   │  Sakila DB   │
                                   └─────────────┘
```

| Servicio | Puerto | Protocolo interno | Dominio |
|---|---|---|---|
| `gateway-sakila` | 5001 | REST (salida) + JWT | Enrutamiento y autenticación |
| `ms-customer-rest` | 5010 | REST / HTTP | Países, ciudades, direcciones, clientes |
| `ms-inventory-soap` | 5002 | SOAP / XML | Actores, categorías, idiomas, películas, inventario |
| `ms-business-graphql` | 5003 | GraphQL | Tiendas, personal (staff), alquileres, pagos |
| `ms-reports-websocket` | 5004 | WebSocket (SignalR) | Reportes en tiempo real |

> **¿Por qué el puerto 5010 en lugar de 5000?**  
> En macOS, el proceso `ControlCenter` (AirPlay Receiver) ocupa el puerto 5000 de forma permanente. Se usa 5010 para evitar el conflicto en ambos SO.

---

## Requisitos Previos

- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)**
- **MySQL** ≥ 8 (corriendo localmente o accesible en red)
- **macOS / Linux:** bash (preinstalado)
- **Windows:** PowerShell 5.1+ (preinstalado en Windows 10/11) o [PowerShell Core (pwsh)](https://github.com/PowerShell/PowerShell)

---

## Base de Datos

Este proyecto comparte la misma base de datos Sakila que el proyecto NestJS. Si ya la creaste, puedes saltarte este paso.

Los scripts SQL están en la carpeta `../sakila-microservices-nest/db/`:

```
db/
├── sakila-schema.sql     # Estructura de tablas, vistas e índices
├── sakila-data.sql       # Datos de ejemplo (actores, películas, clientes, etc.)
└── sakila_full_database_schema_diagram.png
```

### Pasos para crear la base de datos

1. Conéctate a tu instancia MySQL:
   ```bash
   mysql -u root -p
   ```
2. Ejecuta el schema:
   ```bash
   mysql -u root -p < ../sakila-microservices-nest/db/sakila-schema.sql
   ```
3. Carga los datos de ejemplo:
   ```bash
   mysql -u root -p < ../sakila-microservices-nest/db/sakila-data.sql
   ```
4. Verifica que se creó correctamente:
   ```sql
   USE sakila;
   SHOW TABLES;
   ```

---

## Instalación

Restaura las dependencias NuGet de toda la solución desde la raíz del proyecto:

```bash
dotnet restore
```

O de cada servicio por separado:

```bash
cd ms-customer-rest     && dotnet restore && cd ..
cd ms-inventory-soap    && dotnet restore && cd ..
cd ms-business-graphql  && dotnet restore && cd ..
cd ms-reports-websocket && dotnet restore && cd ..
cd gateway-sakila       && dotnet restore && cd ..
```

---

## Configuración

Cada servicio usa un archivo `appsettings.json` para la configuración. **Solo necesitas editar la contraseña de MySQL** en cada proyecto.

### Microservicios (`ms-customer-rest`, `ms-inventory-soap`, `ms-business-graphql`, `ms-reports-websocket`)

Edita el archivo `appsettings.json` de cada microservicio:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=sakila;User=root;Password=TU_PASSWORD;"
  }
}
```

| Campo | Descripción |
|---|---|
| `Server` | Host de MySQL (por defecto `localhost`) |
| `Port` | Puerto de MySQL (por defecto `3306`) |
| `Database` | Nombre de la base de datos (`sakila`) |
| `User` | Usuario de MySQL |
| `Password` | **Contraseña de MySQL — editar aquí** |

### Gateway (`gateway-sakila`)

El `appsettings.json` del gateway configura los URLs de los microservicios y el JWT:

```json
{
  "Jwt": {
    "Secret": "sakila-super-secret-jwt-key-cambia-esto-en-produccion",
    "ExpiresInHours": 24
  },
  "Microservices": {
    "CustomerUrl":       "http://localhost:5010/api/",
    "InventorySoapUrl":  "http://localhost:5002/soap",
    "BusinessGraphqlUrl":"http://localhost:5003/graphql",
    "ReportsHubUrl":     "http://localhost:5004/hubs/reports"
  }
}
```

| Campo | Descripción |
|---|---|
| `Jwt.Secret` | Clave secreta para firmar tokens JWT — **cambiar en producción** |
| `Jwt.ExpiresInHours` | Duración del token en horas (por defecto `24`) |
| `Microservices.*` | URLs internas de cada microservicio |

> **Importante:** El gateway **no** se conecta directamente a MySQL. Toda la comunicación con la base de datos pasa a través de los microservicios.

---

## Ejecución

### Opción 1 — Script unificado (recomendado)

El script lanza todos los servicios simultáneamente con salida de consola coloreada por servicio. Al presionar `Ctrl+C`, detiene todos los procesos y libera los puertos automáticamente.

#### macOS / Linux

```bash
# Dar permisos de ejecución (solo la primera vez)
chmod +x start-all.sh

# Iniciar todos los servicios
./start-all.sh
```

#### Windows (PowerShell)

```powershell
# Habilitar ejecución de scripts (solo la primera vez, como administrador)
Set-ExecutionPolicy -Scope CurrentUser RemoteSigned

# Iniciar todos los servicios
.\start-all.ps1
```

Cada servicio aparece prefijado con su nombre y un color distinto. Para detenerlos todos, presiona `Ctrl+C`.

---

### Opción 2 — Iniciar individualmente

Abre una terminal por servicio, en este orden:

```bash
# Primero los microservicios
cd ms-customer-rest     && dotnet run
cd ms-inventory-soap    && dotnet run
cd ms-business-graphql  && dotnet run
cd ms-reports-websocket && dotnet run

# Luego el gateway (esperar a que los anteriores estén listos)
cd gateway-sakila       && dotnet run
```

**Orden recomendado:** primero los cuatro microservicios, luego el gateway.

---

### Opción 3 — Modo watch (hot-reload en desarrollo)

```bash
cd <nombre-del-servicio> && dotnet watch run
```

---

## Docker

Cada microservicio tiene su propio `Dockerfile` con build multi-etapa (SDK para compilar, runtime para ejecutar). El `docker-compose.yml` orquesta los 5 contenedores y los conecta al **MySQL que ya tienes instalado en tu máquina** — no se crea ningún contenedor de base de datos.

### Requisitos previos para Docker

- **[Docker Desktop](https://www.docker.com/products/docker-desktop/)** (macOS / Windows) o **Docker Engine + Docker Compose** (Linux)
- MySQL corriendo en el host con la base de datos `sakila` ya creada y poblada

### Cómo funciona la conexión al MySQL del host

Los contenedores usan el hostname especial `host.docker.internal` para salir de la red interna de Docker y alcanzar el MySQL de tu máquina:

| Sistema operativo | Comportamiento |
|---|---|
| **macOS** (Docker Desktop) | `host.docker.internal` disponible automáticamente |
| **Windows** (Docker Desktop) | `host.docker.internal` disponible automáticamente |
| **Linux** | Se agrega via `extra_hosts: host.docker.internal:host-gateway` en el compose |

> **MySQL en Linux:** asegúrate de que MySQL escucha en `0.0.0.0` (no solo en `127.0.0.1`). Edita `/etc/mysql/mysql.conf.d/mysqld.cnf` y cambia `bind-address = 127.0.0.1` a `bind-address = 0.0.0.0`, luego reinicia MySQL.

### Configuración del .env

```bash
# 1. Copia el archivo de ejemplo
cp .env.example .env

# 2. Edita .env y completa tu contraseña de MySQL
```

El archivo `.env` (nunca se sube al repo) tiene esta forma:

```env
DB_PORT=3306
DB_NAME=sakila
DB_USER=root
DB_PASSWORD=tu_password_aqui       ← editar

JWT_SECRET=cambia-esto-en-produccion  ← editar
```

### Levantar todos los contenedores

```bash
docker compose up --build
```

La primera vez descarga las imágenes base y compila todos los proyectos. Las siguientes veces solo compila si hubo cambios:

```bash
docker compose up --build   # reconstruye imágenes
docker compose up           # usa imágenes ya construidas
```

Para detener y liberar todos los recursos:

```bash
docker compose down
```

### Levantar un único servicio

```bash
docker compose up --build gateway-sakila
docker compose up --build ms-customer-rest
```

### Ver logs en tiempo real

```bash
docker compose logs -f                      # todos los servicios
docker compose logs -f gateway-sakila       # solo el gateway
docker compose logs -f ms-business-graphql  # solo GraphQL
```

### Puertos expuestos

| Contenedor | Puerto host | Puerto contenedor | Acceso |
|---|---|---|---|
| `gateway-sakila` | 5001 | 5001 | `http://localhost:5001` |
| `ms-customer-rest` | 5010 | 5010 | `http://localhost:5010` |
| `ms-inventory-soap` | 5002 | 5002 | `http://localhost:5002` |
| `ms-business-graphql` | 5003 | 5003 | `http://localhost:5003` |
| `ms-reports-websocket` | 5004 | 5004 | `http://localhost:5004` |

### Estructura de los Dockerfiles

Todos los Dockerfiles usan el mismo patrón **multi-stage build**:

```dockerfile
# Etapa 1 — SDK: compila y publica
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY *.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# Etapa 2 — Runtime: imagen final liviana (~200 MB vs ~800 MB del SDK)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE <puerto>
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "<proyecto>.dll"]
```

> La imagen `aspnet` solo incluye el runtime, no el SDK. Esto reduce el tamaño de la imagen final significativamente.

### Cómo Docker Compose sobreescribe la configuración

ASP.NET Core lee variables de entorno con `__` como separador de secciones. El compose usa esto para sobreescribir `appsettings.json` sin modificarlo:

```yaml
environment:
  ConnectionStrings__DefaultConnection: "Server=host.docker.internal;..."
  Jwt__Secret: "mi-secreto"
  Microservices__CustomerUrl: "http://ms-customer-rest:5010/api/"
```

Dentro de la red `sakila-net`, los servicios se comunican por nombre de contenedor (ej: `ms-customer-rest`) en lugar de `localhost`.

---

## Servicios y Protocolos

### ms-customer-rest — REST (Puerto 5010)

Microservicio clásico con endpoints REST. Gestiona el dominio de clientes.

**Entidades:** `Country`, `City`, `Address`, `Customer`

**Tecnología:** ASP.NET Core Controllers + EF Core + FluentValidation

**Comunicación:** El gateway hace peticiones HTTP estándar con `HttpClient` al prefijo `/api/`.

```
GET    /api/country
POST   /api/country
GET    /api/country/{id}
PUT    /api/country/{id}
DELETE /api/country/{id}
# Y endpoints equivalentes para /api/city, /api/address, /api/customer
```

**Swagger propio:** `http://localhost:5010/swagger`

---

### ms-inventory-soap — SOAP (Puerto 5002)

Microservicio que expone un servidor SOAP usando **SoapCore**. El contrato se define mediante una interfaz C# decorada con `[ServiceContract]` y `[OperationContract]`, y SoapCore genera el WSDL automáticamente.

**Entidades:** `Actor`, `Category`, `Language`, `Film`, `Inventory`

**Tecnología:** SoapCore + EF Core + XmlSerializer

**Comunicación:** El gateway envía envelopes SOAP/XML via `HttpClient` con el `SOAPAction` correspondiente.

**Endpoint WSDL:** `http://localhost:5002/soap?wsdl`

Ejemplo de llamada SOAP directa:
```xml
POST http://localhost:5002/soap
Content-Type: text/xml
SOAPAction: "http://tempuri.org/IInventorySoapService/FindAllActors"

<?xml version="1.0" encoding="utf-8"?>
<soap:Envelope xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/"
               xmlns:tns="http://tempuri.org/">
  <soap:Body>
    <tns:FindAllActors />
  </soap:Body>
</soap:Envelope>
```

---

### ms-business-graphql — GraphQL (Puerto 5003)

Microservicio con API GraphQL implementada con el enfoque **code-first** de **HotChocolate**. Las queries y mutations se definen como clases C# normales con métodos que reciben los servicios via inyección de dependencias.

**Entidades:** `Store`, `Staff`, `Rental`, `Payment`

**Tecnología:** HotChocolate + EF Core

**Comunicación:** El gateway envía peticiones HTTP POST con el cuerpo `{ "query": "...", "variables": {...} }` al endpoint `/graphql`.

**Playground GraphQL (Banana Cake Pop):** `http://localhost:5003/graphql`

Ejemplo de query directa:
```graphql
query {
  staffList {
    id
    firstName
    lastName
    email
  }
}
```

Ejemplo de mutation:
```graphql
mutation {
  createStore(input: { managerStaffId: 1, addressId: 1 }) {
    id
    managerStaffId
  }
}
```

---

### ms-reports-websocket — WebSocket / SignalR (Puerto 5004)

Microservicio que utiliza **SignalR** para servir reportes en tiempo real basados en vistas de la base de datos Sakila. Los métodos del Hub devuelven los datos directamente al invocador (patrón RPC).

**Reportes disponibles:**

| Método del Hub | Reporte |
|---|---|
| `GetFilmList` | Películas con categoría y actores |
| `GetNicerFilmList` | Películas con nombres formateados |
| `GetActorInfo` | Actores con sus películas por categoría |
| `GetSalesByStore` | Ventas totales por tienda |
| `GetSalesByFilmCategory` | Ventas por categoría de película |
| `GetStaffList` | Personal con datos de contacto |
| `GetCustomerList` | Clientes con datos completos |

**Tecnología:** ASP.NET Core SignalR + EF Core (raw SQL sobre vistas Sakila)

**Hub endpoint:** `http://localhost:5004/hubs/reports`

**Comunicación:** El gateway mantiene una `HubConnection` persistente (SignalR client) e invoca los métodos del Hub directamente, obteniendo los datos como valor de retorno.

---

### gateway-sakila — API Gateway (Puerto 5001)

Punto de entrada único para todos los clientes. Expone una API REST unificada, maneja la autenticación JWT y enruta cada petición al microservicio correspondiente usando el protocolo interno adecuado.

**Rutas expuestas:**

```
POST /api/auth/login
POST /api/auth/register

GET|POST|PUT|DELETE /api/customer/**   → ms-customer-rest    (HTTP/REST)
GET|POST|PUT|DELETE /api/inventory/**  → ms-inventory-soap   (SOAP/XML)
GET|POST|PUT|DELETE /api/business/**   → ms-business-graphql (GraphQL)
GET                 /api/reports/**    → ms-reports-websocket (SignalR)
```

---

## Autenticación JWT

La seguridad está implementada en el **gateway**. La tabla `staff` de Sakila actúa como tabla de usuarios (contiene `email` y `password`).

### Registro

```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "addressId": 1,
  "email": "john.doe@sakila.com",
  "storeId": 1,
  "username": "johndoe",
  "password": "mi_password"
}
```

### Login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john.doe@sakila.com",
  "password": "mi_password"
}
```

Respuesta:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### Usar el token

Todos los endpoints del gateway (excepto `/api/auth/login` y `/api/auth/register`) requieren el token en el header:

```http
Authorization: Bearer <accessToken>
```

**Detalles de implementación:**
- Las contraseñas se almacenan hasheadas con **BCrypt** (10 salt rounds)
- El token se firma con `HS256` y expira según `Jwt.ExpiresInHours`
- El registro y login consultan/crean registros en la tabla `staff` a través del microservicio GraphQL
- Los datos del staff existente en Sakila no tienen contraseña hasheada con BCrypt — usa `/api/auth/register` para crear usuarios nuevos

---

## Documentación Swagger

El gateway expone documentación interactiva Swagger UI en:

```
http://localhost:5001/swagger
```

### Cómo usar la autenticación en Swagger

1. Usa el endpoint `POST /api/auth/login` o `POST /api/auth/register` para obtener un `accessToken`
2. Haz clic en el botón **Authorize** (candado) en la esquina superior derecha
3. Pega el token en el campo `Value` (el prefijo `Bearer` se agrega automáticamente) y confirma
4. A partir de ese momento, **todos los endpoints** enviarán el token automáticamente en el header

Cada microservicio también expone su propio Swagger (solo REST):

| Servicio | Swagger |
|---|---|
| `gateway-sakila` | `http://localhost:5001/swagger` |
| `ms-customer-rest` | `http://localhost:5010/swagger` |

El playground de GraphQL está en `http://localhost:5003/graphql` y el WSDL de SOAP en `http://localhost:5002/soap?wsdl`.

---

## Comandos Disponibles

Dentro de cada carpeta de servicio:

| Comando | Descripción |
|---|---|
| `dotnet run` | Inicia el servicio |
| `dotnet watch run` | Inicia con hot-reload (modo desarrollo) |
| `dotnet build` | Compila el proyecto |
| `dotnet publish` | Publica la versión de producción |
| `dotnet restore` | Restaura paquetes NuGet |

---

## Estructura de Carpetas

Todos los microservicios siguen la misma estructura interna (inspirada en Clean Architecture):

```
ms-ejemplo/
├── Infrastructure/
│   └── Persistence/
│       └── AppDbContext.cs      # DbContext de EF Core
├── Modules/
│   └── Entidad/
│       ├── Api/
│       │   └── EntidadController.cs   # Endpoints REST
│       ├── Application/
│       │   ├── DTOs/            # Create / Update / Response DTOs
│       │   ├── Services/        # Lógica de negocio
│       │   └── Validators/      # Validaciones FluentValidation
│       ├── Domain/
│       │   └── Entidad.cs       # Entidad EF Core
│       ├── Infrastructure/
│       │   └── EntidadExtension.cs    # Registro DI
│       └── Interfaces/
│           └── IEntidadService.cs     # Contrato del servicio
├── Shared/
│   ├── Domain/
│   │   └── Exceptions/
│   │       └── HttpException.cs       # Excepción HTTP personalizada
│   └── Infrastructure/
│       └── BaseController.cs
├── appsettings.json
├── appsettings.Development.json
└── ms-ejemplo.csproj
```

Variaciones por tipo de microservicio:

| Servicio | Diferencia |
|---|---|
| `ms-inventory-soap` | Carpeta `Soap/` con `IInventorySoapService` y la implementación en lugar de controllers REST |
| `ms-business-graphql` | Carpeta `GraphQL/` con `Query.cs` y `Mutation.cs` en lugar de controllers |
| `ms-reports-websocket` | Carpeta `Hubs/` con `ReportsHub.cs` (SignalR Hub) en lugar de controllers |

---

## Stack Tecnológico

| Categoría | Tecnología |
|---|---|
| Framework | ASP.NET Core 9 |
| Lenguaje | C# 13 |
| Base de datos | MySQL 8 + EF Core 9 (Pomelo) |
| REST | ASP.NET Core Controllers + `HttpClient` |
| SOAP | SoapCore 1.2 (servidor) + `HttpClient` con XML (cliente en gateway) |
| GraphQL | HotChocolate 15 (servidor) + `HttpClient` con JSON (cliente en gateway) |
| WebSocket | ASP.NET Core SignalR (servidor) + SignalR Client 9 (cliente en gateway) |
| Autenticación | `Microsoft.AspNetCore.Authentication.JwtBearer` + BCrypt.Net-Next |
| Validación | FluentValidation 11 (reemplaza class-validator de NestJS) |
| Documentación | Swashbuckle / Swagger UI |
| Solución | `sakila-microservices-net-core.sln` (multi-proyecto) |
