# 🚀 Guide de déploiement - ExpertUnis

## Prérequis

### Développement local
- .NET 8 SDK
- Node.js 18+
- Docker & Docker Compose
- Git
- VS Code ou Visual Studio

### Production
- Serveur Linux (Ubuntu 20.04+) ou Windows Server
- Docker & Docker Compose
- Certificat SSL/TLS
- DNS configuré
- Backup storage

---

## 🖥️ Déploiement LOCAL

### Option 1 : Scripts automatisés (Recommandé)

**Terminal 1 - Bases de données + API** :
```powershell
cd "C:\Users\mathi\OneDrive - stemarie-lons.fr\Documents\expert-unis"
.\dev-start.ps1
```

**Terminal 2 - Frontend** :
```powershell
cd "C:\Users\mathi\OneDrive - stemarie-lons.fr\Documents\expert-unis"
.\dev-frontend.ps1
```

### Option 2 : Manuel

**Démarrer les bases de données** :
```powershell
docker-compose up -d sqlserver postgres
Start-Sleep -Seconds 30
```

**Démarrer l'API** :
```powershell
cd api
dotnet restore
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext
dotnet run
```

**Démarrer le Frontend** (new terminal) :
```powershell
cd front
npm install
npm run dev
```

### Endpoints locaux

| Service | URL | Notes |
|---------|-----|-------|
| Frontend | http://localhost:5173 | React Vite |
| API | http://localhost:8080 | ASP.NET Core |
| Swagger | http://localhost:8080/swagger | Documentation API |
| SQL Server | localhost:1433 | Management Studio |
| PostgreSQL | localhost:5432 | psql ou PgAdmin |
| PgAdmin | http://localhost:5050 | UI PostgreSQL |

---

## 🐳 Déploiement DOCKER COMPLET

### Option 1 : Script automatisé

```powershell
.\docker-start.ps1
```

### Option 2 : Commandes manuelles

```bash
# Démarrer tous les services
docker-compose up -d --build

# Vérifier les logs API
docker-compose logs -f api

# Arrêter
docker-compose down

# Arrêter et supprimer volumes (reset complet)
docker-compose down -v
```

### Endpoints Docker

| Service | URL | Credentials |
|---------|-----|-------------|
| Frontend | http://localhost | Nginx |
| API | http://localhost:8080 | Container .NET |
| Swagger | http://localhost:8080/swagger | Public |
| PgAdmin | http://localhost:5050 | admin@expertunis.fr / admin123 |

---

## ☁️ Déploiement PRODUCTION (Azure / AWS)

### 1. Préparer l'environnement

**Créer appsettings.Production.json** :
```json
{
  "ConnectionStrings": {
    "AuthDbConnection": "Server=<your-azure-sql-server>;Database=ExpertUnisAuth;User Id=admin;Password=<strong-pass>;Encrypt=true;TrustServerCertificate=false;",
    "BusinessDbConnection": "Host=<your-azure-postgres>:5432;Database=expert_unis_business;Username=postgres;Password=<strong-pass>;SslMode=Require;"
  },
  "JwtSettings": {
    "SecretKey": "<64-char-random-secret>",
    "Issuer": "https://api.example.com",
    "Audience": "https://example.com",
    "ExpirationMinutes": 15
  },
  "Smtp": {
    "Host": "smtp.sendgrid.net",
    "Port": 587,
    "Username": "apikey",
    "Password": "<sendgrid-api-key>",
    "EnableSSL": true,
    "FromAddress": "alerts@example.com",
    "FromName": "ExpertUnis Alerts"
  },
  "Aspnetcore": {
    "Environment": "Production"
  }
}
```

### 2. Build et push Docker

```bash
# Construire l'image
docker build -t expertuni-api:1.0 ./api

# Tag pour registry
docker tag expertuni-api:1.0 yourregistry.azurecr.io/expertuni-api:1.0

# Push vers Azure Container Registry
docker push yourregistry.azurecr.io/expertuni-api:1.0
```

### 3. Déployer sur Azure Container Instances

```bash
az container create \
  --resource-group myResourceGroup \
  --name expertuni-api \
  --image yourregistry.azurecr.io/expertuni-api:1.0 \
  --environment-variables \
    ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS="http://+:8080" \
  --registry-login-server yourregistry.azurecr.io \
  --registry-username <username> \
  --registry-password <password> \
  --ports 8080
```

### 4. Configurer le DNS et SSL

```bash
# Via Azure Application Gateway avec SSL certificate
az network application-gateway ssl-cert create \
  --gateway-name myAppGateway \
  --name expertuni-cert \
  --cert-file /path/to/cert.pfx \
  --cert-password <password>
```

### 5. Configuration CI/CD (GitHub Actions)

Créer `.github/workflows/deploy.yml` :

```yaml
name: Deploy to Azure

on:
  push:
    branches: [main]

jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      
      - name: Build & Push Docker image
        run: |
          docker build -t expertuni-api:${{ github.sha }} ./api
          docker tag expertuni-api:${{ github.sha }} myregistry.azurecr.io/expertuni-api:${{ github.sha }}
          docker push myregistry.azurecr.io/expertuni-api:${{ github.sha }}
      
      - name: Deploy to Azure
        run: |
          az container create \
            --resource-group prod \
            --name expertuni-api \
            --image myregistry.azurecr.io/expertuni-api:${{ github.sha }}
```

---

## 📊 Monitoring & Maintenance

### Logs

```bash
# Docker logs en temps réel
docker-compose logs -f api

# Voir les 100 dernières lignes
docker-compose logs --tail=100 api

# Avec timestamps
docker-compose logs -f --timestamps api
```

### Health Checks

```bash
# Vérifier la santé de l'API
curl http://localhost:8080/health

# Réponse attendue
{
  "status": "Healthy",
  "checks": {
    "database": "Healthy",
    "identity": "Healthy"
  }
}
```

### Préserver les données

```bash
# Backup PostgreSQL
docker-compose exec postgres pg_dump -U expertunis expert_unis_business > backup.sql

# Restore
docker-compose exec -T postgres psql -U expertunis expert_unis_business < backup.sql

# Backup SQL Server
docker-compose exec sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -Q "BACKUP DATABASE ExpertUnisAuth TO DISK='/var/opt/mssql/backup/db.bak'"
```

---

## ⚠️ Security Checklist Production

- [ ] JWT Secret changé (minimum 32 chars)
- [ ] Mots de passe DB changés
- [ ] HTTPS/SSL activé
- [ ] CORS restreint à domaine(s) autorisé(s)
- [ ] Rate limiting configuré
- [ ] Logging complet de l'audit
- [ ] Backups automatisés activés
- [ ] Antivirus + WAF configurés
- [ ] Firewall restrictif (IP whitelist)
- [ ] Monitoring & alerting activé
- [ ] Passwords hashs forts
- [ ] Rotations de secrets planifiées

---

## 🆘 Dépannage déploiement

### Erreur: "Cannot connect to database"

```bash
# Vérifier que les services Docker tournent
docker-compose ps

# Vérifier les logs
docker-compose logs sqlserver
docker-compose logs postgres

# Redémarrer les services
docker-compose restart sqlserver postgres
```

### Erreur: "Invalid JWT secret"

```
- Vérifier que appsettings.json a le même secret
- Secret doit avoir minimum 32 caractères
- Secret doit être alphanumérique
```

### Erreur: "CORS policy blocked"

```
Solution: Ajouter le domaine frontend dans Program.cs:
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", builder =>
    {
        builder.WithOrigins("https://example.com")
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials();
    });
});
```

### Performance lente

```bash
# Vérifier l'utilisation des ressources Docker
docker stats

# Augmenter les ressources si nécessaire
docker-compose restart # puis tester
```

---

## 📈 Scaling

### Horizontal (Multiple instances)

```yaml
# docker-compose.prod.yml
services:
  api:
    deploy:
      replicas: 3  # 3 instances
    environment:
      - ASPNETCORE_URLS=http://+:8080
```

### Vertical (Plus de ressources)

```yaml
services:
  db:
    environment:
      - memory_limit=4g
      - max_connections=200
```

---

## Checklist pré-production

- [ ] Tests unitaires passent (`dotnet test`)
- [ ] Tests intégration passent
- [ ] Aucune dépendance manquante
- [ ] Migrations appliquées
- [ ] Compte admin créé
- [ ] Email de test reçu (si SMTP)
- [ ] Certificat SSL valide
- [ ] DNS configuré
- [ ] Backups testés
- [ ] Runbook de disaster recovery écrit
- [ ] Passe-codes d'urgence générés
- [ ] Audit log activé

