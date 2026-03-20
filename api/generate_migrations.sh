#!/bin/bash
set -e

echo "Installing dotnet-ef..."
dotnet tool install --global dotnet-ef
export PATH="$PATH:/root/.dotnet/tools"

echo "Restoring packages..."
dotnet restore ExpertUnis.csproj

echo "Adding AuthDbContext migration..."
dotnet ef migrations add InitialAuthWithLogin -p ExpertUnis.csproj -c AuthDbContext -o Migrations/Auth

echo "Adding BusinessDbContext migration..."
dotnet ef migrations add InitialBusinessMigration -p ExpertUnis.csproj -c BusinessDbContext -o Migrations/Business

echo "Migrations generated successfully."
