# 🎯 ExpertUnis - Dashboard de Suivi des Tâches

## 📋 Vue d'ensemble

ExpertUnis est un outil interne de gestion des tâches et du suivi des clients pour un cabinet multi-services.

**Stack technique :**
- **Frontend** : React 18 + Vite + TypeScript
- **Backend** : ASP.NET Core 8 + Entity Framework Core
- **Auth** : SQL Server 2022 + ASP.NET Identity
- **Business Data** : PostgreSQL 16
- **Authentification** : JWT + Refresh Tokens (HttpOnly Cookies)

---

## 🚀 Démarrage rapide

### Option 1 : Développement local (recommandé)

**Prérequis :**
- .NET 8 SDK
- Node.js 18+
- Docker & Docker Compose (pour les bases de données)
- SQL Server Management Studio (optionnel, pour inspecter SQL Server)

**Étapes :**

1. **Démarrer les bases de données** :
```powershell
docker-compose up -d sqlserver postgres
Start-Sleep -Seconds 30  # Attendre l'initialisation
```

2. **Démarrer l'API** (dans un terminal) :
```powershell
cd api
dotnet restore
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext
dotnet run
# L'API sera disponible sur http://localhost:8080
# Swagger UI: http://localhost:8080/swagger
```

3. **Démarrer le Frontend** (dans un autre terminal) :
```powershell
cd front
npm install
npm run dev
# Le frontend sera disponible sur http://localhost:5173
```

**Ou utiliser le script de démarrage :**
```powershell
.\dev-start.ps1        # dans un terminal (API)
.\dev-frontend.ps1     # dans un autre terminal (Frontend)
```

---

### Option 2 : Production via Docker Compose

```powershell
.\docker-start.ps1
```

Services exposés :
- **Frontend** : http://localhost
- **API** : http://localhost:8080
- **Swagger** : http://localhost:8080/swagger
- **PgAdmin** : http://localhost:5050
- **SQL Server** : localhost:1433
- **PostgreSQL** : localhost:5432

---

## 🔐 Authentification

### Compte par défaut (déploiement/seed)
- **Email** : `admin@expertunis.fr`
- **Mot de passe** : `P@ssw0rd!`
- **Rôle** : `Admin`

### JWT & Tokens
- **Durée du JWT** : 15 minutes
- **Durée du Refresh Token** : 7 jours (httpOnly cookie)
- **Stockage du JWT** : En mémoire (sécurisé contre XSS)
- **Refresh automatique** : Activé via interceptor Axios

---

## 📊 Fonctionnalités principales

### ✅ Implémentées
- [x] Authentification (Login/Logout)
- [x] Gestion des utilisateurs (Admin only)
- [x] Gestion des clients (CRUD)
- [x] Gestion des tâches (CRUD + statut rapide)
- [x] Filtres et pagination (côté serveur)
- [x] Dashboard avec statistiques
- [x] Alertes email automatiques (J-7, J-3, retard)
- [x] Export Excel
- [x] Contrôle d'accès par rôle et service
- [x] Validations FluentValidation

### 🚧 À compléter
- [x] UI de création/modification de tâches <!-- id: 107 -->
- [x] UI de création/modification de clients <!-- id: 108 -->
- [x] Formulaire de gestion des utilisateurs <!-- id: 109 -->
- [ ] Vue collaborateur dédiée <!-- id: 110 -->
- [ ] Graphiques et statistiques avancées <!-- id: 111 -->
- [ ] Notifications en temps réel <!-- id: 112 -->

---

## 🛠️ Configuration

### Bases de données

**SQL Server** (Authentification) :
- Serveur : `.` (local) ou `sqlserver` (Docker)
- Base : `ExpertUnisAuth`
- Trusted Connection : Oui (local) / Sa password (Docker)

**PostgreSQL** (Données métier) :
- Serveur : `localhost` (local) ou `postgres` (Docker)
- Port : `5432`
- Base : `expert_unis_business`
- User : `postgres` (local) ou `expertunis` (Docker)
- Password : `postgres` (local) ou `PostgresPassword123!@#` (Docker)

### JWT
```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLongForHS256Encryption!",
    "Issuer": "ExpertUnisAPI",
    "Audience": "ExpertUnisClient",
    "ExpirationMinutes": 15
  }
}
```

### SMTP (Alertes email)
À configurer dans `appsettings.json` :
```json
{
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "EnableSSL": true,
    "FromAddress": "noreply@expertunis.fr"
  }
}
```

---

## 📁 Structure du projet

```
expert-unis/
├── api/                           # Backend .NET 8
│   ├── Controllers/              # Endpoints API
│   ├── Services/                 # Logique métier
│   ├── Models/                   # Entités
│   ├── Data/                     # DbContexts
│   ├── DTOs/                     # Objets de transfert
│   ├── Validators/               # Validations FluentValidation
│   ├── BackgroundServices/       # Alertes email
│   ├── Tests/                    # Tests unitaires
│   └── Program.cs                # Configuration
├── front/                         # Frontend React + Vite
│   ├── src/
│   │   ├── components/           # Composants React
│   │   ├── api/                  # Clients HTTP (Axios)
│   │   ├── models/               # Types TypeScript
│   │   ├── hooks/                # Custom hooks
│   │   └── utils/                # Utilitaires
│   └── package.json
├── docker-compose.yml            # Configuration Docker
├── dev-start.ps1                 # Script démarrage local
├── dev-frontend.ps1              # Script frontend
└── docker-start.ps1              # Script Docker complet
```

---

## 🔒 Sécurité

### Implémentées
- ✅ JWT signé (HS256)
- ✅ Refresh tokens en httpOnly (sécurisé XSS)
- ✅ Password hashing (ASP.NET Identity)
- ✅ CORS restreint
- ✅ Rôles et permissions (Admin/Collaborateur)
- ✅ Filtrage métier (voir ses données + services assignés)
- ✅ Validations côté serveur

### À améliorer
- 🔲 Passer JWT en Authorization header uniquement (sans localStorage)
- 🔲 Ajouter rate limiting
- 🔲 Implémenter audit logging
- 🔲 Chiffrer les données sensibles en DB

---

## 📚 Endpoints principaux

### Auth
- `POST /api/auth/login` - Connexion
- `POST /api/auth/logout` - Déconnexion
- `POST /api/auth/refresh` - Renouveler le token
- `GET /api/auth/me` - Profil utilisateur (inclut services assignés)

### Tâches
- `GET /api/tasks` - Lister les tâches (paginées)
- `POST /api/tasks/filter` - Filtrer les tâches
- `GET /api/tasks/{id}` - Détail d'une tâche
- `POST /api/tasks` - Créer une tâche
- `PUT /api/tasks/{id}` - Modifier une tâche
- `PATCH /api/tasks/{id}/status` - Changer le statut
- `DELETE /api/tasks/{id}` - Supprimer une tâche
- `POST /api/tasks/export/excel` - Exporter en Excel

### Clients
- `GET /api/clients` - Lister les clients
- `POST /api/clients` - Créer un client
- `PUT /api/clients/{id}` - Modifier un client
- `DELETE /api/clients/{id}` - Supprimer un client

### Dashboard
- `GET /api/dashboard/stats` - Stats globales (Admin)
- `GET /api/dashboard/stats/user/{userId}` - Stats utilisateur
- `GET /api/dashboard/tasks-by-service` - Stats par service (nommé)
- `GET /api/dashboard/tasks-by-responsible` - Stats par responsable (nommé)
- `GET /api/dashboard/tasks-by-status` - Stats par statut (nommé)

---

## 🧪 Tests

```powershell
cd api
dotnet test
```

Couverture actuelle :
- ✅ Validations FluentValidation
- ✅ Filtrage des tâches par rôle
- ✅ Refresh token via cookie
- ✅ Calcul des stats

---

## 🐛 Dépannage

### API ne démarre pas
```
❌ "No suitable constructor found for type 'ExpertUnis.Services.IAuthService'"
✅ Assurez-vous que les services sont enregistrés dans Program.cs : builder.Services.AddScoped<>()

❌ "Cannot connect to PostgreSQL"
✅ Vérifier Docker : docker ps
✅ Vérifier credentials dans appsettings.json

❌ "Migrations not found"
✅ Assurez-vous que la DB existe
✅ Exécutez : dotnet ef database update
```

### Frontend ne se connecte pas à l'API
```
❌ "CORS policy has blocked a request"
✅ Vérifier Program.cs : builder.Services.AddCors()
✅ Vérifier VITE_API_BASE_URL dans .env.local

❌ "401 Unauthorized"
✅ JWT peut être expiré
✅ Vérifier les credentials
✅ Vérifier que le refresh token fonctionne
```

---

## 📝 Conventions

### Nommage
- **Services** : `IXyzService` (interface) + `XyzService` (impl)
- **DTOs** : `XyzDto`
- **Requests** : `CreateXyzRequest`, `UpdateXyzRequest`
- **Controllers** : `[ApiController] [Route("api/[controller]")]`

### Validation
- FluentValidation côté serveur (obligatoire)
- Zod côté frontend (recommandé)

### Logging
- Utiliser `ILogger<T>` partout
- Log warnings/errors on exceptions
- Log info on key operations

---

## 📞 Support

Pour d'autres questions ou problèmes, consulter :
- `api/README_API.md` - Documentation API
- `front/README.md` - Documentation Frontend
- `api/API_EXAMPLES.md` - Exemples d'appels API

---

## 📄 Licence

Propriétaire - Cabinet ExpertUnis (2026)

