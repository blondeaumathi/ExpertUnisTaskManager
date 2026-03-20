# 🔌 Configuration des connexions - ExpertUnis

## Résumé des connectivité

### 🖥️ Environnement LOCAL (Développement)

```
┌─────────────────────────────────────────────────────┐
│  DÉVELOPPEMENT LOCAL                                │
├─────────────────────────────────────────────────────┤
│                                                     │
│  Frontend React (Vite)  ←──→  API ASP.NET Core 8  │
│  http://localhost:5173         http://localhost:8080
│                                │
│                        ┌───────┼───────┐
│                        │       │       │
│                  SQL Server PostgreSQL │
│                  localhost  localhost:5432
│                  (Windows   (Docker)
│                   Auth)     (Business)
│
└─────────────────────────────────────────────────────┘
```

**Passeports (Credentials) :**

| Service | Host | Port | User | Password |
|---------|------|------|------|----------|
| **SQL Server** | . (local) | 1433 | (Windows Auth) | N/A |
| **PostgreSQL** | localhost | 5432 | postgres | postgres |
| **API** | localhost | 8080 | N/A | N/A |
| **Frontend** | localhost | 5173 | N/A | N/A |

**Connection Strings (appsettings.Development.json) :**
```
AuthDbConnection: "Server=.;Database=ExpertUnisAuth;Trusted_Connection=true;Encrypt=false;"
BusinessDbConnection: "Server=localhost;Port=5432;Database=expert_unis_business;User Id=postgres;Password=postgres;SslMode=Disable;"
```

---

### 🐳 Environnement DOCKER (Production)

```
┌──────────────────────────────────────────────────────────┐
│  DOCKER COMPOSE                                          │
├──────────────────────────────────────────────────────────┤
│                                                          │
│  Frontend (Nginx)  ←──→  API (.NET 8)                  │
│  http://localhost         http://localhost:8080        │
│                           (dans le réseau backend)      │
│                                     │
│                        ┌────────────┼────────────┐
│                        │            │            │
│                  sqlserver      postgres      pgadmin
│                  localhost     localhost     localhost
│                  :1433         :5432         :5050
│
└──────────────────────────────────────────────────────────┘
```

**Passeports (Credentials) :**

| Service | Host | Port | User | Password | Notes |
|---------|------|------|------|----------|-------|
| **SQL Server** | sqlserver | 1433 | sa | StrongSQLPassword123!@# | expert-unis-sqlserver |
| **PostgreSQL** | postgres | 5432 | expertunis | PostgresPassword123!@# | expert-unis-postgres |
| **API** | api | 8080 | N/A | N/A | expert-unis-api |
| **Frontend** | frontend | 80 | N/A | N/A | expert-unis-frontend |
| **PgAdmin** | pgadmin | 5050 | admin@expertunis.fr | admin123 | expert-unis-pgadmin |

**Connection Strings (appsettings.Docker.json) :**
```
AuthDbConnection: "Server=sqlserver,1433;Database=ExpertUnisAuth;User Id=sa;Password=StrongSQLPassword123!@#;Encrypt=True;TrustServerCertificate=True;"
BusinessDbConnection: "Host=postgres;Port=5432;Database=expert_unis_business;Username=expertunis;Password=PostgresPassword123!@#;SslMode=Disable;"
```

---

## ✅ État de la connexion

### ✔ À vérifier avant de démarrer

- [ ] Docker Desktop est installé et en cours d'exécution
- [ ] .NET 8 SDK est installé (`dotnet --version`)
- [ ] npm/node est installé (`npm --version`)
- [ ] Port 1433 (SQL Server) n'est pas utilisé
- [ ] Port 5432 (PostgreSQL) n'est pas utilisé
- [ ] Port 8080 (API) n'est pas utilisé
- [ ] Port 5173 (Frontend Vite) n'est pas utilisé

### 🚀 Démarrage local recommandé

**Terminal 1 - Bases de données** :
```powershell
docker-compose up -d sqlserver postgres
```

**Terminal 2 - API** :
```powershell
cd api
dotnet restore
dotnet ef database update
dotnet run
```

**Terminal 3 - Frontend** :
```powershell
cd front
npm install
npm run dev
```

### 🐳 Démarrage Docker complet

```powershell
.\docker-start.ps1
```

---

## 📊 Flux d'authentification

```
┌──────────────────┐
│  Utilisateur     │
│   se connecte    │
└────────┬─────────┘
         │
         v
┌──────────────────────────────┐
│ Frontend: POST /auth/login   │
│ Email + Password             │
└────────┬─────────────────────┘
         │
         v
┌──────────────────────────────────────┐
│ API: AuthController.Login()          │
│ - Vérifie les credentials            │
│ - Génère JWT (15 min)                │
│ - Génère Refresh Token (7j)          │
│ - Stocke refresh en httpOnly cookie  │
└────────┬───────────────────────────┬─┘
         │                           │
         v                           v
┌─────────────────────────┐    ┌────────────────┐
│ Frontend: JWT en mémoire│    │ Browser: Cookie│
│ (Axios interceptor)     │    │ (httpOnly)      │
└────────┬────────────────┘    └────────┬────────┘
         │                              │
         v                              v
┌────────────────────────────────────────────────────┐
│ Chaque requête: Authorization: Bearer <JWT>       │
│ Cookie automatiquement envoyé (withCredentials)   │
└────────┬─────────────────────────────────────────┘
         │
         v
┌──────────────────────────────────────────┐
│ API: Vérifie JWT (signature + expiration)│
│ Si expiré: client utilise refresh token  │
└──────────────────────────────────────────┘
```

---

## 🔐 Sécurité des connexions

| Aspect | Développement | Docker | Notes |
|--------|---------------|--------|-------|
| **SSL/TLS** | ❌ Désactivé | ✅ Échanges internes (pas de TLS) | À activer en production |
| **JWT Storage** | 🧠 Mémoire | 🧠 Mémoire | Sûr contre XSS |
| **Refresh Token** | 🍪 HttpOnly | 🍪 HttpOnly | Sûr contre CSRF |
| **Mot de passe** | 🔒 Hashed (bcrypt) | 🔒 Hasched (bcrypt) | Standard ASP.NET Identity |
| **JWT Secret** | ⚠️ Example | ⚠️ Example | À changer en production |
| **CORS** | ✅ localhost:5173 | ✅ localhost | À affiner en prod |

---

## 🆘 Troubleshooting connexions

### "Cannot connect to SQL Server"
```
🔍 Vérifier :
1. SQL Server est démarré : docker ps | grep sqlserver
2. Port 1433 est libre : netstat -an | findstr 1433
3. Credentials corrects : sa / StrongSQLPassword123!@#
```

### "Cannot connect to PostgreSQL"
```
🔍 Vérifier :
1. PostgreSQL est démarré : docker ps | grep postgres
2. Port 5432 est libre : netstat -an | findstr 5432
3. Database existe : expert_unis_business
4. User existe : expertunis (local: postgres)
```

### "API 401 Unauthorized"
```
🔍 Vérifier :
1. JWT n'est pas expiré (15 minutes)
2. JWT est bien envoyé dans Authorization header
3. Credentials corrects (admin@expertunis.fr / P@ssw0rd!)
4. JWT Secret identique entre génération et validation
```

### "Frontend ne se connecte pas à l'API"
```
🔍 Vérifier :
1. API est lancée : http://localhost:8080/api/health
2. VITE_API_BASE_URL est correct dans .env ou via Docker args
3. CORS est activé dans Program.cs
4. Pas de problème CORS dans DevTools (F12)
```

---

## 📝 Variables d'environnement

**À créer avant le déploiement en production :**

```bash
# Backend
export ASPNETCORE_ENVIRONMENT=Production
export JWT_SECRET="votre-secret-tres-long-et-aleatoire"
export SQL_SERVER_PASSWORD="votre-mot-de-passe-fort"
export POSTGRES_PASSWORD="votre-mot-de-passe-fort"
export SMTP_PASSWORD="votre-mot-de-passe-gmail"

# Frontend
export VITE_API_BASE_URL=https://api.example.com
export VITE_ENVIRONMENT=production
```

