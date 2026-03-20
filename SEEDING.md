# 🌱 Guide de Seeding - ExpertUnis

Comment mettre en place les données de test pour développer et tester le projet ExpertUnis.

---

## Vue d'ensemble

Le seeding (remplissage initial de données) se fait automatiquement au démarrage de l'API si aucune donnée n'existe. Les données sont créées dans deux bases :

1. **SQL Server (AuthDbContext)** : Utilisateurs et rôles
2. **PostgreSQL (BusinessDbContext)** : Clients et tâches

---

## ✨ Identifiants de test créés automatiquement

### Admin User
```
Email:    admin@expertunis.fr
Password: P@ssw0rd!
Role:     Admin
Services: Compta, Juridique, Social
```

### Collaborateur 1
```
Email:    collab1@expertunis.fr
Password: P@ssw0rd!
Role:     Collaborateur
Service:  Compta
```

### Collaborateur 2
```
Email:    collab2@expertunis.fr
Password: P@ssw0rd!
Role:     Collaborateur
Service:  Juridique
```

### Collaborateur 3
```
Email:    collab3@expertunis.fr
Password: P@ssw0rd!
Role:     Collaborateur
Service:  Social
```

### Utilisateur Démo
```
Email:    demo@expertunis.fr
Password: P@ssw0rd!
Role:     Collaborateur
Services: Compta (ID 1), Juridique (ID 2)
```

---

## 🚀 Procédure setup complet

### 1. Démarrer les bases de données

```powershell
# Terminal 1
cd "C:\Users\mathi\OneDrive - stemarie-lons.fr\Documents\expert-unis"
docker-compose up -d sqlserver postgres
Start-Sleep -Seconds 30
```

### 2. Restaurer les packages puis appliquer les migrations et seeder

Le build doit réussir pour que `dotnet ef` fonctionne. assurez‑vous d'avoir : 
- le **.NET 8 SDK** installé (voir plus haut) 
- une connexion internet vers nuget.org pour restaurer les packages

Exécutez :
```powershell
# Terminal 1 (même répertoire api/)
cd api

# restaurer toutes les dépendances NuGet
dotnet restore

# vérifier la compilation (optionnel mais utile pour repérer les erreurs)
dotnet build

# puis lancer les migrations (le seed s'exécutera automatiquement)
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext
```

**Résultat attendu** :
```
✅ Rôle 'Admin' créé
✅ Rôle 'Collaborateur' créé
✅ Utilisateur admin@expertunis.fr (Admin) créé avec succès
✅ Utilisateur collab1@expertunis.fr (Collaborateur) créé avec succès
...
✅ 3 clients créés
✅ 6 tâches créées
✅ Base de données initialisée avec succès
```

### 3. Démarrer l'API

```powershell
# Toujours dans api/
dotnet run

# Expected output:
# Application started. Press Ctrl+C to shut down.
# Listening on http://localhost:8080
```

### 4. Démarrer le Frontend

```powershell
# Terminal 2
cd front
npm run dev

# Expected output:
# Local: http://localhost:5173
```

### 5. Tester le login

Ouvrir **http://localhost:5173** et entrer :

```
Email:    admin@expertunis.fr
Password: P@ssw0rd!
```

✅ Vous devriez voir le dashboard avec des statistiques !

---

## 🔄 Réinitialiser la base complètement

Si vous voulez effacer toutes les données et recommencer du fresh :

```powershell
# Arrêter l'API
# Ctrl+C dans le terminal api

# Supprimer les conteneurs et volumes
docker-compose down -v

# Redémarrer propre
docker-compose up -d sqlserver postgres
Start-Sleep -Seconds 30

# Relancer les migrations
cd api
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext

# Redémarrer l'API
dotnet run
```

---

## 📊 Données de test créées

### Clients (3 total)
1. **Entreprise ABC** (Paris) - Client prioritaire
2. **Société XYZ** (Lyon) - Nouveau client
3. **SARL Dupont** (Marseille)

### Tâches (6 total)

| Title | Statut | Priorité | Client | Services | Deadline |
|-------|--------|----------|--------|---------|----------|
| Audit fiscal 2025 | EnCours | Haute | ABC | Compta | +7j |
| Rédaction contrat | AFaire | Haute | ABC | Juridique | +14j |
| Déclaration sociale | AFaire | Normale | XYZ | Social | +3j |
| Vérification comptable | AttenteClient | Normale | Dupont | Compta | +21j |
| Tâche urgente | AFaire | Haute | ABC | Compta | +12h ⚠️ |
| Tâche complétée | Termine | Normale | XYZ | Juridique | +1j |

---

## 🛠️ Modifier les données de seed

Pour ajouter plus d'utilisateurs, clients ou tâches de test :

### Ajouter un utilisateur

Éditer [api/Data/DbSeeder.cs](../api/Data/DbSeeder.cs) :

```csharp
// Dans DbSeeder.cs (Utilisateurs de base)
("newuser@expertunis.fr", "Nouveau User", UserRole.Collaborateur, "P@ssw0rd!"),

// Dans BusinessDbSeeder.cs (Liaison aux services)
new UserServiceUser { UserId = ..., ServiceId = 1 },
new UserServiceUser { UserId = ..., ServiceId = 2 },
```

### Ajouter un client

Éditer [api/Data/BusinessDbSeeder.cs](../api/Data/BusinessDbSeeder.cs) :

```csharp
new Client
{
    Id = Guid.NewGuid(),
    Name = "Nouveau Client",
    Email = "contact@newclient.com",
    // ... autres champs
}
```

### Ajouter une tâche

Ajouter un élément dans la liste `tasks` du même fichier BusinessDbSeeder.cs.

**Important** : Les modifications de seed ne prendront effet que si la commande `dotnet ef database update` est relancée **avant que des données existent**.

---

## 💡 Tips de développement

### Voir les données en base

**SQL Server** (via SSMS ou Azure Data Studio) :
```sql
-- Voir les utilisateurs
SELECT Id, Email, UserName, Role FROM AspNetUsers;

-- Voir les rôles assignés
SELECT u.Email, r.Name FROM AspNetUsers u
JOIN UserRoles ur ON u.Id = ur.UserId
JOIN AspNetRoles r ON ur.RoleId = r.Id;
```

**PostgreSQL** (via psql) :
```sql
-- Voir les clients
SELECT * FROM clients;

-- Voir les tâches
SELECT id, title, status, priority FROM tasks;

-- Voir les tâches urgentes (< 3 jours)
SELECT title, deadline FROM tasks 
WHERE deadline < NOW() + INTERVAL '3 days';
```

### Tester différents rôles

Vous avez 5 utilisateurs de test pour tester différents scénarios :

1. **Admin** : Voit toutes les tâches, toutes les stats
2. **Collab Compta** : Voit uniquement ses tâches en Compta
3. **Collab Juridique** : Voit uniquement ses tâches en Juridique
4. **Collab Social** : Voit uniquement ses tâches en Social
5. **Demo** : Voit tâches en Compta ET Juridique

---

## 🐛 Dépannage

### ❌ "User already exists"

→ Les utilisateurs existent déjà. Les migrations et seed idempotente vont sauter.

### ❌ "Cannot connect to database"

```powershell
# Vérifier les conteneurs
docker-compose ps

# Voir les logs
docker-compose logs sqlserver
docker-compose logs postgres
```

### ❌ "DbContext migration pending"

Relancer les migrations :
```powershell
cd api
dotnet ef database update --context AuthDbContext
dotnet ef database update --context BusinessDbContext
```

### ❌ Les données ne s'affichent pas au login

1. Vérifier les logs de l'API (y a-t-il une erreur ?)
2. Vérifier les JWT tokens dans [Swagger](http://localhost:8080/swagger)
3. Vérifier que le JWT inclut bien les "assigned_services" claims

---

## 📚 Fichiers concernés

- [DbSeeder.cs](../api/Data/DbSeeder.cs) - Seed des utilisateurs SQL Server
- [BusinessDbSeeder.cs](../api/Data/BusinessDbSeeder.cs) - Seed clients/tâches PostgreSQL
- [Program.cs](../api/Program.cs) - Appel du seed au startup

