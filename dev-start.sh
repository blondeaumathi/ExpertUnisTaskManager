#!/bin/bash

# Script pour démarrer en développement local avec PostgreSQL et SQL Server via Docker

echo "🚀 Démarrage des bases de données via Docker..."
docker-compose up -d sqlserver postgres

echo "⏳ Attendre que les bases de données soient prêtes..."
sleep 15

echo "📦 Restauration des paquets NuGet..."
cd api
dotnet restore

echo "🔄 Application des migrations..."
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext

echo "✅ Démarrage de l'API..."
dotnet run

