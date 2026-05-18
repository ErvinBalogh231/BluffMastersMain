# BluffMasters Docker Orchestration

This project contains Docker orchestration setup for the BluffMasters frontend and backend applications.

## Structure

- **Root `docker-compose.yml`**: Run the complete stack (frontend + backend + database)
- **BluffMasters/docker-compose.backend.yml**: Run only backend + database
- **bluff-masters/docker-compose.frontend.yml**: Run only frontend

## Usage

### 1. Run Complete Stack (Frontend + Backend + Database)

In the root folder:

```bash
docker-compose up -d
```

This will start:
- SQL Server database (port 1433)
- Backend API (port 5000)
- Frontend application (port 80)

Stop:
```bash
docker-compose down
```

Stop with volumes:
```bash
docker-compose down -v
```

### 2. Run Backend Only (Backend + Database)

In the `BluffMasters` folder:

```bash
docker-compose -f docker-compose.backend.yml up -d
```

This will start:
- SQL Server database (port 1433)
- Backend API (port 5000)

Stop:
```bash
docker-compose -f docker-compose.backend.yml down
```

### 3. Run Frontend Only

In the `bluff-masters` folder:

```bash
docker-compose -f docker-compose.frontend.yml up -d
```

This will start:
- Frontend application (port 80)

**Note:** When running frontend separately, the backend must be running locally (localhost:5000).

Stop:
```bash
docker-compose -f docker-compose.frontend.yml down
```

## Rebuilding

If source code has changed, containers need to be rebuilt:

```bash
# Complete stack rebuild
docker-compose up -d --build

# Backend only rebuild
cd BluffMasters
docker-compose -f docker-compose.backend.yml up -d --build

# Frontend only rebuild
cd bluff-masters
docker-compose -f docker-compose.frontend.yml up -d --build
```

## Ports

- **Frontend**: http://localhost
- **Backend API**: http://localhost:5000
- **SQL Server**: localhost:1433
  - User: sa
  - Password: YourStrong@Passw0rd

## Networks

All services communicate on the `bluffmasters-network` bridge network.

## Volumes

- `sqlserver-data`: Persistent storage for SQL Server database

## Environment Variables

### Backend

Backend environment variables can be found in the `docker-compose.yml` files:
- `ASPNETCORE_ENVIRONMENT`
- `ConnectionStrings__ApplicationDbContext`
- `Jwt__Secret`
- `Jwt__Issuer`
- `Jwt__ExpirationInMinutes`

### Frontend

- `API_URL`: Backend API URL (internal network or localhost)

## Troubleshooting

### View Logs

```bash
# All service logs
docker-compose logs -f

# Backend log only
docker-compose logs -f backend

# Frontend log only
docker-compose logs -f frontend
```

### Check Container Status

```bash
docker-compose ps
```

### Access Containers

```bash
# Backend container
docker exec -it bluffmasters-backend /bin/bash

# Frontend container
docker exec -it bluffmasters-frontend /bin/sh

# Database container
docker exec -it bluffmasters-db /bin/bash
```

### Network Issues

If frontend cannot reach the backend:

1. Check that both containers are on the same network:
   ```bash
   docker network inspect bluffmasters-network
   ```

2. Check backend accessibility from the frontend container:
   ```bash
   docker exec -it bluffmasters-frontend wget -O- http://backend:80/api/health
   ```

## Development

Recommended during development:
- Frontend: Run locally (`npm start`) for fast hot-reload
- Backend: Run in Docker with database

```bash
# Start backend
cd BluffMasters
docker-compose -f docker-compose.backend.yml up -d

# Start frontend (in separate terminal)
cd bluff-masters
npm start
```
