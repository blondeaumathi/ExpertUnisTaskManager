# Script pour démarrer en développement local avec PostgreSQL et SQL Server via Docker

Write-Host "🚀 Démarrage des bases de données via Docker..." -ForegroundColor Green
docker-compose up -d sqlserver postgres

Write-Host "⏳ Attendre que les bases de données soient prêtes... (30 secondes)" -ForegroundColor Yellow
Start-Sleep -Seconds 30

Write-Host "📦 Restauration des paquets NuGet..." -ForegroundColor Green
Set-Location api
dotnet restore

Write-Host "🔄 Application des migrations..." -ForegroundColor Green
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext

Write-Host "✅ Démarrage de l'API sur http://localhost:8080" -ForegroundColor Green
Write-Host "📚 Swagger: http://localhost:8080/swagger" -ForegroundColor Cyan
dotnet run
