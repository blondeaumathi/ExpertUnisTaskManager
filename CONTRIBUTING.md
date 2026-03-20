# 👥 Contributing Guide - ExpertUnis

Guide pour contribuer au projet ExpertUnis. Merci de votre intérêt ! 🙌

---

## 📋 Avant de commencer

1. Lire le [README.md](README.md) pour comprendre le projet
2. Consulter le [QUICKSTART.md](QUICKSTART.md) pour démarrer
3. Vérifier les [Issues ouvertes](https://github.com/your-org/expert-unis/issues) et [PRs](https://github.com/your-org/expert-unis/pulls)
4. Rejoindre le Slack #dev-expertuni pour poser des questions

---

## 🎯 Processus contribution

### 1️⃣ Créer une issue (ou choisir une existante)

| Type | Template |
|------|----------|
| 🐛 Bug | Bug: [Description courte] |
| ✨ Feature | Feature: [Description] |
| 📚 Doc | Docs: [Section] |
| ⚡ Perf | Performance: [Où/Quoi] |

**Exemple issue** :
```
Title: Bug: Dashboard stats not filtering by user

Description:
Non-admin users see stats for ALL tasks, not just their tasks.

Expected behavior: Shows only own + assigned service tasks
Actual behavior: Shows all 500 tasks

Steps to reproduce:
1. Login as collaborator (not admin)
2. Go to /dashboard
3. Check the stats numbers

Environment:
- Branch: main
- API Version: latest
```

### 2️⃣ Fork + Clone

```bash
# Sur GitHub: Click "Fork" en haut à droite

# En local
git clone https://github.com/YOUR_USERNAME/expert-unis.git
cd expert-unis
git remote add upstream https://github.com/ORIGINAL_OWNER/expert-unis.git
```

### 3️⃣ Créer une branche

```bash
# Syncer avec main
git fetch upstream
git checkout main
git merge upstream/main

# Créer la branche
git checkout -b feature/short-descriptive-name

# Exemples
git checkout -b feature/task-form-component
git checkout -b fix/dashboard-filter-bug
git checkout -b docs/api-endpoints
```

### 4️⃣ Développer + Tester

```bash
# Démarrer l'environnement local
.\dev-start.ps1          # Terminal 1: API + DB
.\dev-frontend.ps1       # Terminal 2: Frontend

# Faire les changements

# Valider avec les tests
cd api && dotnet test    # Backend tests
cd front && npm test     # Frontend tests (phase 2)

# Vérifier le formatage
npm run lint
```

### 5️⃣ Commit + Push

**Convention de commit** (Conventional Commits):
```
<type>(<scope>): <subject>

<body>

<footer>
```

**Types** : `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `chore`

**Exemples** :
```bash
git commit -m "feat(tasks): add task creation form component"
git commit -m "fix(auth): refresh token not reading from cookie"
git commit -m "docs: update deployment guide"
git commit -m "refactor(dashboard): convert to SQL aggregations"
git commit -m "test: add unit tests for TaskService filtering"
```

**Push**:
```bash
git push origin feature/short-descriptive-name
```

### 6️⃣ Créer une Pull Request

**Sur GitHub**:
1. Cliquer "Compare & pull request"
2. Remplir le template PR
3. Cliquer "Create pull request"

**Template PR** :
```markdown
## Description
Brève description de ce que tu changes et pourquoi.

## Type de changement
- [ ] Bug fix (non-breaking)
- [ ] Feature (non-breaking)
- [ ] Breaking change
- [ ] Documentation

## Related Issue
Closes #123

## Testing
Décrire la procédure de test manuelle.

## Checklist
- [ ] Tests ajoutés/actualisés
- [ ] Documentation mise à jour
- [ ] Pas de breaking changes
- [ ] Code formaté/linted
```

### 7️⃣ Review + Merge

- Attendre minimum 1 review ✅
- Adresser les commentaires
- Attendre que les tests CI/CD passent
- Cliquer "Squash and merge" (pour garder l'historique propre)

---

## 📐 Standards de code

### Backend (C# / .NET)

**Dossiers**:
```
Controllers/      → API endpoints (HTTP layer)
Services/         → Business logic (ITaskService)
Data/             → EF Core DbContexts
Models/           → Entity Framework models
DTOs/             → Data Transfer Objects (API responses)
Validators/       → FluentValidation rules
Tests/            → Unit tests
```

**Naming**:
```csharp
// ✅ BON
public interface ITaskService { }
public class TaskService { }
public async Task<TaskDTO> GetTaskAsync(int id) { }

// ❌ MAUVAIS
public interface TaskService { }
public class task_service { }
public TaskDTO gettask(int id) { }
```

**Pattern injection de dépendances**:
```csharp
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _logger = logger;
    }
}
```

**Async/Await obligatoire** pour I/O:
```csharp
// ✅ BON
public async Task<List<TaskDTO>> GetTasksAsync()
{
    return await _context.Tasks.ToListAsync();
}

// ❌ MAUVAIS
public List<TaskDTO> GetTasks()
{
    return _context.Tasks.ToList();
}
```

**Validation avec FluentValidation**:
```csharp
public class CreateTaskValidator : AbstractValidator<CreateTaskDTO>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Max 200 chars");
    }
}
```

**Logging**:
```csharp
_logger.LogInformation("Retrieved {count} tasks for user {userId}", count, userId);
_logger.LogError(ex, "Error creating task for user {userId}", userId);
```

### Frontend (TypeScript / React)

**Dossiers**:
```
components/       → React components (.tsx)
api/              → API clients (axios)
hooks/            → Custom React hooks
models/           → TypeScript interfaces
utils/            → Helper functions
```

**Naming**:
```typescript
// ✅ BON
export function TaskForm() { }
const useUser = () => { };
interface TaskDTO { }

// ❌ MAUVAIS
export function task_form() { }
const GetUser = () => { };
interface task { }
```

**Typed Props**:
```typescript
// ✅ BON
interface TaskRowProps {
  task: Task;
  onStatusChange: (taskId: number, status: TaskStatus) => void;
}

function TaskRow({ task, onStatusChange }: TaskRowProps) {
  return <tr>...</tr>;
}

// ❌ MAUVAIS
function TaskRow(props: any) {
  return <tr>...</tr>;
}
```

**No localStorage** (use in-memory for JWT):
```typescript
// ✅ BON
import { setJwtToken } from '@/api/axiosClient';
setJwtToken(token);  // In-memory

// ❌ MAUVAIS
localStorage.setItem('jwt', token);  // XSS vulnerable
```

**API Calls avec useQuery (React Query)**:
```typescript
const { data, isLoading, error } = useQuery({
  queryKey: ['tasks', userId],
  queryFn: () => fetchTasks(userId),
});
```

### Sécurité (Backend + Frontend)

**Obligatoire** :
- ✅ Input validation (FluentValidation + Zod)
- ✅ JWT pour authentification
- ✅ Claims check dans controllers
- ✅ Service-level filtering (par user/role)
- ✅ HTTPS en production
- ✅ Pas de secrets en code

**Interdit** :
- ❌ Mot de passe en plaintext
- ❌ localStorage pour JWT (XSS)
- ❌ SQL injection (utiliser EF Core)
- ❌ CORS ouvert à "*"
- ❌ Tests avec vrais identifiants

---

## 🧪 Exigences de test

### Backend
```bash
# Chaque contrôleur/service : minimum 1 test
# Coverage minimum : 60% pour les features critiques

dotnet test
```

### Frontend
```bash
# Chaque composant complexe : 1+ test
# Coverage minimum : 50%

npm test
```

---

## 📝 Documentation

### Ajouter une feature
```markdown
## Feature: Task Creation Form

### Description
Formulaire pour créer une nouvelle task (non-admin)

### Changes
- `TaskForm.tsx`: Nouveau composant
- `tasks.ts`: Ajout POST /api/tasks
- `TaskService.cs`: Ajout CreateTaskAsync

### Usage
```tsx
<TaskForm onSuccess={() => refetch()} />
```

### Testing
- Fixture : task model valide
- Cas normal : submit → success
- Cas erreur : validation fails
```

### Commenter le code complexe
```csharp
// Filtrer par rôle ET services assignés
// Non-admin ne voient que :
// 1. Ses propres tâches (en tant que responsable)
// 2. Tâches dans ses services assignés
var filtered = tasks
    .Where(t => isAdmin || 
           t.ResponsibleUsers.Any(u => u.Id == userId) || 
           assignedServiceIds.Intersect(t.ServiceIds).Any())
    .ToList();
```

---

## 🔄 Workflow Git

```bash
# Démarrer
git fetch upstream              # Get latest changes
git checkout -b feature/xxx origin/main

# Pendant le développement
git add api/Controllers/...
git commit -m "feat: ..."
git push origin feature/xxx

# Before PR review
git fetch upstream              # Rebase on latest
git rebase upstream/main
git push origin feature/xxx --force-with-lease

# After approval
# → GitHub: "Squash and merge"
```

**TL;DR** :
```bash
git fetch upstream && git rebase upstream/main
git push origin feature/xxx --force-with-lease
# Attendre l'approbation du reviewer
# Cliquer "Squash and merge"
```

---

## ❌ Rejets de PR courants

| Raison | Solution |
|--------|----------|
| Tests ne passent | `dotnet test` et `npm test` en local |
| Pas de test | Ajouter minimum 1 test par feature |
| Conflit merge | `git rebase upstream/main` puis `git push --force-with-lease` |
| Code non formaté | `dotnet format` (C#) et `npm run lint --fix` (TS) |
| Breaking change | DocumentER dans la PR et ROADMAP |
| Pas de description | Remplir le template PR correctement |

---

## 🚀 Niveau de difficulté

### 🟢 Débutant (Bon pour commencer)
- ✅ Corriger de la doc
- ✅ Ajouter des commentaires
- ✅ Fixer des typos
- ✅ Ajouter des tests pour du code existant

**Issues** : `good-first-issue`, `documentation`

### 🟡 Intermediate
- ✅ Nouvelle validation (model + test)
- ✅ Nouveau composant simple
- ✅ Bug fix avec test
- ✅ Refactor avec couverture

**Issues** : `enhancement`, `help-wanted`

### 🔴 Avancé
- ✅ Nouvelle feature complexe (form + API + DB)
- ✅ Architecture refactor
- ✅ Performance optimization
- ✅ Sécurité upgrade

**Issues** : `roadmap`, `epic`

---

## 📞 Support

- 💬 Questions → Slack #dev-expertuni
- 🐛 Code review → Commentaires sur PR
- 📚 Docs → README.md, QUICKSTART.md, TESTING.md
- 🚀 Roadmap → [ROADMAP.md](ROADMAP.md)

---

## 🎁 Merci !

Merci de contribuer à ExpertUnis ! Ensemble on va faire quelque chose de super ! 

🙏 Bienvenue dans l'équipe ! 

