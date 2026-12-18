# App de consultorio odontologico
# Consultorio API

API REST en **ASP.NET Core (.NET 10, Minimal API)** con **PostgreSQL** como base de datos y **Redis** como caché, todo orquestado con **Docker Compose**.

## 📁 Estructura del proyecto

```
.
├── docker-compose.yml       # Orquestación de los 3 servicios
├── .env                     # Variables de entorno (NO versionado)
├── .env.example             # Plantilla de variables
├── .gitignore
└── src/
    └── MiApi/
        ├── Dockerfile       # Multi-stage (build + runtime)
        ├── .dockerignore
        ├── MiApi.csproj
        ├── Program.cs
        ├── appsettings.json
        └── ...
```

## ✅ Requisitos previos

- **Docker Engine** ≥ 24 y **Docker Compose v2** 
- **Git**
- (Opcional, solo si querés correr la API fuera de Docker) **.NET SDK 10**

Verificá que Docker funcione:

```bash
docker --version
docker compose version
```

>  **Linux:** tu usuario debe pertenecer al grupo `docker` para no necesitar `sudo`.
> ```bash
> sudo usermod -aG docker $USER && newgrp docker
> ```

## 🚀 Levantar el proyecto

### 1. Clonar el repo

Para clonar con HTTPS
```bash
git clone https://github.com/Nicodev-tech/consultorioenc.git
```
Para clonar con SSH
```bash
git clone git@github.com:Nicodev-tech/consultorioenc.git
```
Luego entra a la carpeta creada
```bash
cd Consultorio
```
### 2. Crear el archivo `.env`

Copiá la plantilla y ajustá los valores si querés:

```bash
cp .env.example .env
```

### 3. Levantar todo

```bash
docker compose up -d --build
```

La primera vez tarda unos minutos (descarga imágenes, compila la API). Las siguientes son segundos.

### 4. Verificar que está todo OK

```bash
# Estado de los contenedores (los 3 deben estar "Up" y "healthy")
docker compose ps

# Health check de la API
curl http://localhost:8080/health
```

Respuesta esperada:

```json
{"postgres":true,"redis":true,"status":"ok"}
```


### 6. Bajar todo

```bash
# Detener y eliminar contenedores (conserva los datos)
docker compose down

# Detener y eliminar TODO, incluidos los volúmenes (borra la base de datos)
docker compose down -v
```

## 🔌 Puertos expuestos

| Servicio | Puerto host | Puerto contenedor | Uso |
| :--- | :--- | :--- | :--- |
| API | `8080` | `8080` | Endpoints HTTP |
| PostgreSQL | `5432` | `5432` | Conexión a la DB (ej. DBeaver, `psql`) |
| Redis | `6379` | `6379` | Conexión a la caché (`redis-cli`) |

## 🔐 Variables de entorno

Las variables viven en `.env` (no versionado). El compose las inyecta en los contenedores.

| Variable | Default | Descripción |
| :--- | :--- | :--- |
| `POSTGRES_DB` | `miapi_db` | Nombre de la base de datos |
| `POSTGRES_USER` | `miapi_user` | Usuario dueño de la base |
| `POSTGRES_PASSWORD` | `supersecreto123` | Contraseña (⚠️ cambiar en prod) |

La API recibe además (configuradas en `docker-compose.yml`):

| Variable | Valor | Descripción |
| :--- | :--- | :--- |
| `ConnectionStrings__Postgres` | `Host=postgres;...` | Connection string a PostgreSQL |
| `Redis__Connection` | `redis:6379` | Conexión a Redis |


## 📝 Licencia

[MIT](LICENSE) 