# Script pour démarrer l'application complète via Docker Compose

Write-Host "🐳 Démarrage de l'application complète via Docker..." -ForegroundColor Green

Write-Host "
╔════════════════════════════════════════════════════════════════╗
║         EXPERT-UNIS - DÉMARRAGE COMPLET VIA DOCKER             ║
╠════════════════════════════════════════════════════════════════╣
║  SQL Server: http://localhost:1433 (sa/StrongSQLPassword123!)" -ForegroundColor Cyan
Write-Host "║  PostgreSQL: http://localhost:5432 (expertunis/PostgresPassword123!#)" -ForegroundColor Cyan
Write-Host "║  PgAdmin:    http://localhost:5050 (admin@expertunis.fr/admin123)" -ForegroundColor Cyan
Write-Host "║  API:        http://localhost:8080" -ForegroundColor Cyan
Write-Host "║  Swagger:    http://localhost:8080/swagger" -ForegroundColor Cyan
Write-Host "║  Frontend:   http://localhost" -ForegroundColor Cyan
Write-Host "╚════════════════════════════════════════════════════════════════╝
" -ForegroundColor Cyan

docker-compose up --build

Write-Host "
⚠️  Pour arrêter, appuyez sur Ctrl+C et exécutez: docker-compose down
" -ForegroundColor Yellow
