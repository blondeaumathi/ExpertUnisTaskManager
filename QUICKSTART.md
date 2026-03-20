# 🎯 Quick Start Guide - ExpertUnis

Bienvenue sur le projet ExpertUnis ! Ce guide vous permettra de démarrer en 10 minutes.

---

## 1️⃣ Installation (5 min)

### Cloner le projet
```bash
git clone https://github.com/your-org/expert-unis.git
cd expert-unis
```

### Vérifier les prérequis
- ✅ .NET 8 SDK (`dotnet --version` doit afficher 8.x.x)
- ✅ Node.js 18+ (`node --version`)
- ✅ Docker (`docker --version`)

Si manquants : [Voir le README.md](README.md)

---

## 2️⃣ Démarrage (5 min)

### Windows (PowerShell)

```powershell
# Terminal 1 - Bases de données + API
.\dev-start.ps1
# Attend 30-40 sec puis "Application started. Press Ctrl+C to shut down"

# Terminal 2 - Frontend
.\dev-frontend.ps1
# Attend "Local: http://localhost:5173"
```

### Mac / Linux (Bash)

```bash
# Terminal 1
chmod +x dev-start.sh
./dev-start.sh

# Terminal 2
cd front
npm install
npm run dev
```

---

## 3️⃣ Premier test (2 min)

### Ouvrir l'app
- 🌐 Frontend : http://localhost:5173
- 📚 Swagger : http://localhost:8080/swagger

### Identifiants par défaut
```
Email: admin@expertunis.fr
Password: P@ssw0rd!
```

### Test complet (1 min)
1. Cliquer "Login"
2. Entrer identifiants admin
3. Voir le dashboard
4. Créer une task (formulaire modal)
5. Gérer les utilisateurs (formulaire modal)
6. Appuyer Ctrl+C pour arrêter

---

## 📋 Architecture en 60 secondes

```
┌─────────────────────────────────────┐
│         Frontend (React 18)          │
│  - http://localhost:5173            │
│  - Typescript + Vite                │
└────────────┬────────────────────────┘
             │ Axios + JWT
             ▼
┌─────────────────────────────────────┐
│   API (.NET 8 + EF Core)            │
│  - http://localhost:8080            │
│  - Controllers: Auth, Tasks, etc     │
└────────────┬────────────────────────┘
        ┌────┴─────────┐
        ▼              ▼
   ┌────────┐    ┌──────────┐
   │  SQL   │    │PostgreSQL│
   │ Server │    │  (Tasks) │
   │(Auth)  │    │          │
   └────────┘    └──────────┘
```

---

## 🔑 Points clés architecture

| Aspect | Solution |
|--------|----------|
| **Auth** | JWT (15min) + Refresh Token (7 jours, httpOnly cookie) |
| **Auth DB** | SQL Server (Windows Auth) - Identité utilisateurs |
| **Business DB** | PostgreSQL - Tasks, Clients, etc |
| **Services** | Relation Many-to-Many entre Users et Services |
| **Responsables** | Relation Many-to-Many entre Tâches et Users |
| **Filtrage** | API filtre par rôle/services (non-admin voir que leurs tasks) |
| **Validation** | FluentValidation (API) + Zod (Frontend) |

---

## 📁 Structure des dossiers

```
api/                           # Backend .NET 8
├── Controllers/               # Expose endpoints REST
├── Services/                  # Logique métier (ITaskService, etc)
├── Data/                      # DbContexts (Auth + Business)
├── Models/                    # Entity Framework models
├── DTOs/                      # Data Transfer Objects
├── Validators/                # FluentValidation rules
└── Tests/                     # Unit tests (xUnit)

front/                         # Frontend React + Vite
├── src/
│   ├── components/            # React components (Login, Dashboard, etc)
│   ├── api/                   # Axios clients (auth.ts, tasks.ts)
│   ├── hooks/                 # React hooks (useUser context)
│   ├── models/                # TypeScript interfaces (User, Task, etc)
│   └── utils/                 # Validation avec Zod
└── package.json               # Dépendances npm
```

---

## 🚀 Workflow développement

### Créer une feature

```bash
# 1. Créer une branche
git checkout -b feature/ma-feature

# 2. Développer en local
# Terminal 1: .\dev-start.ps1
# Terminal 2: .\dev-frontend.ps1

# 3. Tests unitaires
cd api
dotnet test

# 4. Commit + Push
git add .
git commit -m "feat: description courte"
git push origin feature/ma-feature

# 5. PR vers main
# GitHub: Créer Pull Request → Review → Merge
```

### Pattern pour nouvelle API

**Backend (api/Services/MyService.cs)**
```csharp
public interface IMyService
{
    Task<List<MyDTO>> GetMyDataAsync(string userId);
}

public class MyService : IMyService
{
    // Injecter BusinessDbContext
    // Ajouter filtrage par userId (=security)
    // Retourner DTO (pas d'entité)
}
```

**Frontend (front/src/api/myApi.ts)**
```typescript
export const getMyData = () => axiosClient.get('/api/my-endpoint');
```

**Component (front/src/components/MyComponent.tsx)**
```typescript
const { data } = useQuery({
  queryKey: ['myData'],
  queryFn: getMyData
});
```

---

## 🧪 Testing

### API Tests
```bash
cd api
dotnet test  # Exécute tous les tests
dotnet test --filter "TaskServiceTests"  # Test spécifique
```

### Frontend Tests (à ajouter)
```bash
cd front
npm test  # Vitest
npm run test:coverage  # Avec coverage
```

---

## 🐛 Dépannage courant

### ❌ "Cannot connect to database"
```bash
# Vérifier les conteneurs
docker-compose ps

# Les redémarrer
docker-compose restart sqlserver postgres
```

### ❌ "npm ERR! 404 package not found"
```bash
cd front
rm -rf node_modules package-lock.json
npm install
```

### ❌ "dotnet: No such file or directory"
→ Installer .NET 8 SDK : https://dotnet.microsoft.com/download

### ❌ "Port 8080 already in use"
```powershell
# Trouver le processus
Get-NetTCPConnection -LocalPort 8080 | Select-Object -ExpandProperty OwningProcess
# Terminer le processus
Stop-Process -Id <PID> -Force
```

---

## 📚 Documentation complète

- **README.md** - Vue d'ensemble + endpoints
- **DATABASE_SETUP.md** - Configuration DB par environnement  
- **DEPLOYMENT.md** - Déployer en production
- **ROADMAP.md** - Prochaines features (Phase 2+)

---

## 💬 Questions ?

Créer une issue sur GitHub ou demander sur le Slack #dev-expertuni

Bon développement ! 🚀
