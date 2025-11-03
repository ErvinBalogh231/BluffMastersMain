#!/bin/bash
echo "Waiting for SQL Server to start..."
sleep 30s

echo "Running database migrations..."
dotnet ef database update --project /src/BluffMasters.csproj

echo "Database initialized!"