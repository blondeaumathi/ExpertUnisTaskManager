# ExpertUnis API

API REST en .NET 8 pour le dashboard interne de suivi des tâches du cabinet.

## Architecture

### Bases de données
- **SQL Server**: Authentification et gestion des utilisateurs (Identity)
- **PostgreSQL**: Données métier (Clients, Tâches)

### Structure du projet

```
api/
├── Controllers/          # Endpoints REST
├── Data/                # DbContext (AuthDbContext, BusinessDbContext)
├── DTOs/                # Data Transfer Objects
├── Models/              # Entités métier
├── Services/            # Logique métier
├── Validators/          # FluentValidation
├── BackgroundServices/  # Tâches de fond
├── Helpers/             # Fonctions utilitaires
├── Database/            # Scripts SQL
└── Program.cs           # Configuration
```

## Installation et Configuration

### 1. Prérequis
- .NET 8 SDK
- SQL Server (local ou distant)
- PostgreSQL (local ou distant)
- Visual Studio 2022 ou VS Code

### 2. Configuration des chaînes de connexion

**appsettings.json**:
```json
{
  "ConnectionStrings": {
    "AuthDbConnection": "Server=.;Database=ExpertUnisAuth;Trusted_Connection=true;",
    "BusinessDbConnection": "Server=localhost;Port=5432;Database=expert_unis_business;User Id=postgres;Password=postgres;"
  }
}
```

### 3. Installation des packages NuGet
```bash
dotnet restore
```

### 4. Création des migrations EF Core

Pour SQL Server (Auth):
```bash
dotnet ef migrations add InitialCreate -c AuthDbContext
dotnet ef database update -c AuthDbContext
```

Pour PostgreSQL (Business):
```bash
dotnet ef migrations add InitialCreate -c BusinessDbContext
dotnet ef database update -c BusinessDbContext
```

### 5. Configuration JWT

Générez une clé secrète sécurisée et mettez à jour `appsettings.json`:
```json
{
  "JwtSettings": {
    "SecretKey": "GeneratedSecretKeyOfAtLeast32Characters",
    "Issuer": "ExpertUnisAPI",
    "Audience": "ExpertUnisClient",
    "ExpirationMinutes": 60
  }
}
```

### 6. Lancement de l'API

```bash
dotnet run
```

L'API sera disponible sur `https://localhost:5001` et Swagger UI sur `https://localhost:5001/swagger`

## Endpoints

### Authentification
- `POST /api/auth/login` - Connexion
- `POST /api/auth/refresh` - Renouvellement du token

### Utilisateurs (Admin uniquement)
- `GET /api/users` - Liste tous les utilisateurs
- `GET /api/users/{userId}` - Récupère un utilisateur
- `GET /api/users/email/{email}` - Récupère par email
- `GET /api/users/role/{role}` - Récupère par rôle
- `POST /api/users` - Crée un utilisateur
- `PUT /api/users/{userId}` - Met à jour un utilisateur
- `DELETE /api/users/{userId}` - Supprime un utilisateur

### Clients
- `GET /api/clients` - Liste paginée
- `GET /api/clients/search?searchText=...` - Recherche
- `GET /api/clients/{clientId}` - Récupère un client
- `GET /api/clients/{clientId}/tasks` - Tâches du client
- `GET /api/clients/responsible/{userId}` - Clients responsable
- `POST /api/clients` - Crée un client
- `PUT /api/clients/{clientId}` - Met à jour
- `DELETE /api/clients/{clientId}` - Supprime

### Tâches
- `GET /api/tasks` - Liste paginée
- `POST /api/tasks/filter` - Filtre avancé
- `GET /api/tasks/{taskId}` - Récupère une tâche
- `GET /api/tasks/alerts/overdue` - Tâches en retard
- `GET /api/tasks/alerts/due-within-7-days` - Écheance dans 7j
- `GET /api/tasks/user/{userId}` - Tâches de l'utilisateur
- `GET /api/tasks/service/{service}` - Tâches du service
- `POST /api/tasks` - Crée une tâche
- `PUT /api/tasks/{taskId}` - Met à jour
- `PATCH /api/tasks/{taskId}/status` - Modifie le statut
- `DELETE /api/tasks/{taskId}` - Supprime
- `POST /api/tasks/export/excel` - Export Excel

### Dashboard
- `GET /api/dashboard/stats` - Statistiques globales
- `GET /api/dashboard/stats/user/{userId}` - Stats utilisateur
- `GET /api/dashboard/urgent-tasks` - Tâches urgentes
- `GET /api/dashboard/tasks-by-service` - Groupement par service
- `GET /api/dashboard/tasks-by-responsible` - Groupement par responsable
- `GET /api/dashboard/tasks-by-status` - Groupement par statut
- `GET /api/dashboard/export/excel` - Export Dashboard

## Modèles de Données

### User
```json
{
  "id": "..."
  "username": "john.doe",
  "email": "john@example.com",
  "role": "Admin" | "Collaborateur",
  "assignedServices": "Compta,Juridique",
  "isActive": true,
  "createdAt": "2024-01-01",
  "lastLoginAt": "2024-01-10"
}
```

### Client
```json
{
  "id": "...",
  "companyName": "Entreprise XYZ",
  "lastName": "Dupont",
  "firstName": "Jean",
  "services": "Compta,Juridique",
  "responsibleUserId": "...",
  "notes": "Client important",
  "taskCount": 5,
  "createdAt": "2024-01-01",
  "updatedAt": "2024-01-10"
}
```

### Task
```json
{
  "id": "...",
  "title": "Bilan annuel",
  "description": "Réaliser le bilan comptable",
  "clientId": "...",
  "clientName": "Entreprise XYZ",
  "service": "Compta",
  "responsibleUserId": "...",
  "deadline": "2024-02-28",
  "priority": "High" | "Normal" | "Low",
  "status": "Pending" | "InProgress" | "Completed" | "OnHold" | "Cancelled",
  "isOverdue": false,
  "daysUntilDeadline": 28,
  "internalComment": "Validation obligatoire",
  "createdAt": "2024-01-01",
  "updatedAt": "2024-01-10",
  "completedAt": null
}
```

## Services de Fond

### TaskAlertBackgroundService
- Exécuté quotidiennement
- Détecte les tâches:
  - En retard
  - À J-7
  - À J-3
- Prépare les alertes email (à intégrer avec SMTP)

## Authentification JWT

### Format du Token
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Claims inclus
- `NameIdentifier`: ID utilisateur
- `Name`: Nom d'utilisateur
- `Email`: Email
- `Role`: Rôle (Admin/Collaborateur)

## Export Excel

### Tâches
- Colonnes: ID, Titre, Client, Service, Responsable, Créée le, Échéance, Priorité, Statut, En retard, Jours restants, Commentaire

### Dashboard
- Sheet 1: Statistiques globales
- Sheet 2: Tâches par service
- Sheet 3: Tâches par statut
- Sheet 4: Tâches urgentes

## Validation

Utilisation de **FluentValidation** pour:
- Client: nom obligatoire (1-255 caractères), responsable requis
- Task: titre obligatoire, deadline > maintenant, responsable requis
- User: username (2-256), email valide, rôle valide

## Rate Limiting et Pagination

- Pagination par défaut: PageSize=20, Max=100
- Tous les GET ListALL supportent `pageNumber` et `pageSize`

## Règles de Sécurité

- `[Authorize]` sur tous les endpoints
- `[Authorize(Roles = "Admin")]` pour les opérations sensibles
- `[Authorize(Roles = "Admin,Collaborateur")]` pour la plupart des opérations

## Gestion des Erreurs

Toutes les réponses utilisent le format:
```json
{
  "success": true|false,
  "data": {...},
  "message": "...",
  "errors": ["..."]
}
```

## Développement

### Ajouter une nouvelle entité

1. Créer la classe dans `Models/`
2. Créer le DTO dans `DTOs/`
3. Ajouter le validateur dans `Validators/`
4. Créer l'interface du service dans `Services/IServices.cs`
5. Implémenter le service dans `Services/`
6. Créer le controller dans `Controllers/`
7. Enregistrer le DbSet dans le contexte
8. Faire la migration: `dotnet ef migrations add AddNewEntity -c BusinessDbContext`

### Tests

```bash
dotnet test
```

## Support

Pour les problèmes ou questions, contactez l'équipe de développement.

---

**Version**: 1.0  
**Dernière mise à jour**: 2024-01-15  
**Environnement**: .NET 8, Entity Framework Core 8, PostgreSQL 12+, SQL Server 2019+
