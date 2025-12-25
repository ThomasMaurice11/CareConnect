# Docker Setup for CareConnect

This project is now fully dockerized! You can run the entire application (backend, frontend, and database) with a single command.

## Prerequisites

- Docker Desktop installed and running
- Docker Compose (included with Docker Desktop)

## Quick Start

1. **Start all services:**
   ```bash
   docker compose up
   ```

2. **Start in detached mode (background):**
   ```bash
   docker compose up -d
   ```

3. **View logs:**
   ```bash
   docker compose logs -f
   ```

4. **Stop all services:**
   ```bash
   docker compose down
   ```

5. **Stop and remove volumes (clears database):**
   ```bash
   docker compose down -v
   ```

## Services

Once running, the following services will be available:

- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:5018
- **Swagger UI**: http://localhost:5018/swagger
- **SQL Server**: localhost:1433
  - Username: `sa`
  - Password: `YourStrong@Passw0rd`

## Configuration

### Environment Variables

You can customize the configuration by creating a `.env` file in the root directory:

```env
# Database
SA_PASSWORD=YourStrong@Passw0rd
DB_NAME=CareConnectDB

# Backend
BACKEND_PORT=5018
ASPNETCORE_ENVIRONMENT=Development

# Frontend
FRONTEND_PORT=5173
VITE_API_BASE_URL=http://localhost:5018
```

### Database Connection

The backend automatically connects to the SQL Server container. The connection string is configured via environment variables in `docker-compose.yml`.

### First Run

On the first run, the database will be automatically created and migrations will be applied. This may take a minute or two.

## Troubleshooting

### Port Already in Use

If you get port conflicts, you can change the ports in `docker-compose.yml`:

```yaml
ports:
  - "YOUR_PORT:8080"  # Backend
  - "YOUR_PORT:80"    # Frontend
  - "YOUR_PORT:1433"  # Database
```

### Database Connection Issues

1. Wait for the database to be healthy (check with `docker compose ps`)
2. Ensure the SQL Server container is running: `docker compose ps db`
3. Check database logs: `docker compose logs db`

### Rebuild After Code Changes

If you make changes to the code, rebuild the images:

```bash
docker compose up --build
```

### View Container Logs

```bash
# All services
docker compose logs -f

# Specific service
docker compose logs -f backend
docker compose logs -f frontend
docker compose logs -f db
```

## Development Workflow

### Making Changes

1. Make your code changes
2. Rebuild the affected service:
   ```bash
   docker compose up --build backend  # For backend changes
   docker compose up --build frontend # For frontend changes
   ```

### Database Migrations

Migrations run automatically on backend startup. If you need to create a new migration:

1. Connect to the backend container:
   ```bash
   docker compose exec backend bash
   ```

2. Run migration commands (if needed):
   ```bash
   dotnet ef migrations add YourMigrationName
   ```

## Production Considerations

For production deployment, you should:

1. Change the SQL Server SA password
2. Use environment-specific configuration files
3. Enable HTTPS
4. Use a reverse proxy (nginx/traefik)
5. Set up proper secrets management
6. Configure proper CORS origins
7. Use production-grade database settings

## Clean Up

To completely remove everything:

```bash
docker compose down -v --rmi all
```

This will remove:
- All containers
- All volumes (including database data)
- All images

