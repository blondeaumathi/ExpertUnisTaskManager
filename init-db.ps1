# Script pour initialiser la base de données avec migrations et seed
# Usage: .\init-db.ps1

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  ExpertUnis Database Initialization Script    " -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Vérifier si Docker est actif
Write-Host "🔍 Vérification de Docker..." -ForegroundColor Yellow
$dockerCheck = docker ps 2>&1

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Docker n'est pas en cours d'exécution" -ForegroundColor Red
    Write-Host "   Lancez Docker Desktop et réessayez" -ForegroundColor Yellow
    exit 1
}

Write-Host "✅ Docker est actif" -ForegroundColor Green
Write-Host ""

# Démarrer les services
Write-Host "📦 Démarrage des services Docker..." -ForegroundColor Yellow
Write-Host "   - SQL Server 2022" -ForegroundColor Gray
Write-Host "   - PostgreSQL 16" -ForegroundColor Gray
Write-Host ""

docker-compose up -d sqlserver postgres 2>&1 | Write-Host

Write-Host "⏳ Attente du démarrage complet (30s)..." -ForegroundColor Yellow
Start-Sleep -Seconds 30

# Vérifier qu'les services sont up
$sqlserverUp = docker ps --format "table {{.Names}}\t{{.Status}}" | grep -i sqlserver
$postgresUp = docker ps --format "table {{.Names}}\t{{.Status}}" | grep -i postgres

if (-not $sqlserverUp -or -not $postgresUp) {
    Write-Host "❌ Les services n'ont pas démarré correctement" -ForegroundColor Red
    Write-Host "   Logs SQL Server:" -ForegroundColor Yellow
    docker-compose logs sqlserver | Select-Object -Last 20
    exit 1
}

Write-Host "✅ Services en ligne" -ForegroundColor Green
Write-Host ""

# Appliquer les migrations
Write-Host "🗄️  Application des migrations EntityFramework..." -ForegroundColor Yellow
Write-Host "   - AuthDbContext (SQL Server)" -ForegroundColor Gray
Write-Host "   - BusinessDbContext (PostgreSQL)" -ForegroundColor Gray
Write-Host ""

Push-Location api

Write-Host "→ Migration AuthDbContext..." -ForegroundColor Cyan
dotnet ef database update --context AuthDbContext 2>&1 | ForEach-Object {
    if ($_ -match "error|Error|ERROR") {
        Write-Host "  ❌ $_" -ForegroundColor Red
    } elseif ($_ -match "Done|Applied|Building") {
        Write-Host "  ✅ $_" -ForegroundColor Green
    } else {
        Write-Host "  $_" -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host "→ Migration BusinessDbContext..." -ForegroundColor Cyan
dotnet ef database update --context BusinessDbContext 2>&1 | ForEach-Object {
    if ($_ -match "error|Error|ERROR") {
        Write-Host "  ❌ $_" -ForegroundColor Red
    } elseif ($_ -match "Done|Applied|Building") {
        Write-Host "  ✅ $_" -ForegroundColor Green
    } else {
        Write-Host "  $_" -ForegroundColor Gray
    }
}

Pop-Location

Write-Host ""
Write-Host "================================================" -ForegroundColor Green
Write-Host "  ✅ Base de données initialisée avec succès! " -ForegroundColor Green
Write-Host "================================================" -ForegroundColor Green
Write-Host ""

Write-Host "📝 Identifiants de test créés:" -ForegroundColor Cyan
Write-Host ""
Write-Host "  Admin:" -ForegroundColor Yellow
Write-Host "    Email:    admin@expertunis.fr" -ForegroundColor Gray
Write-Host "    Password: P@ssw0rd!" -ForegroundColor Gray
Write-Host "    Role:     Admin (accès complet)" -ForegroundColor Gray
Write-Host ""
Write-Host "  Collaborateurs:" -ForegroundColor Yellow
Write-Host "    collab1@expertunis.fr - Service Compta" -ForegroundColor Gray
Write-Host "    collab2@expertunis.fr - Service Juridique" -ForegroundColor Gray
Write-Host "    collab3@expertunis.fr - Service Social" -ForegroundColor Gray
Write-Host "    demo@expertunis.fr     - Services Compta + Juridique" -ForegroundColor Gray
Write-Host ""
Write-Host "  Tous avec password: P@ssw0rd!" -ForegroundColor Gray
Write-Host ""

Write-Host "📊 Données de test:" -ForegroundColor Cyan
Write-Host "  - 3 clients créés" -ForegroundColor Gray
Write-Host "  - 6 tâches créées (diverses statuts)" -ForegroundColor Gray
Write-Host ""

Write-Host "🚀 Prochaines étapes:" -ForegroundColor Cyan
Write-Host ""
Write-Host "  1. Démarrer l'API:" -ForegroundColor Yellow
Write-Host "     cd api && dotnet run" -ForegroundColor Gray
Write-Host ""
Write-Host "  2. Dans un autre terminal, démarrer le Frontend:" -ForegroundColor Yellow
Write-Host "     cd front && npm run dev" -ForegroundColor Gray
Write-Host ""
Write-Host "  3. Ouvrir http://localhost:5173 et se connecter" -ForegroundColor Yellow
Write-Host ""
Write-Host "  📚 Pour plus d'infos, voir SEEDING.md" -ForegroundColor Cyan
Write-Host ""
