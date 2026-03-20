# Exemples d'utilisation de l'API ExpertUnis

## Authentification

### 1. Connexion
```bash
curl -X POST "https://localhost:5001/api/auth/login" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@expertunis.fr",
    "password": "SecurePassword123!"
  }'
```

**Réponse:**
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "refreshToken": "base64encodedtoken",
    "user": {
      "id": "user-123",
      "userName": "admin",
      "email": "admin@expertunis.fr",
      "role": "Admin",
      "assignedServices": "Compta,Juridique,Social",
      "isActive": true
    }
  },
  "message": "Connexion réussie"
}
```

## Gestion des Utilisateurs

### 2. Créer un utilisateur (Admin uniquement)
```bash
curl -X POST "https://localhost:5001/api/users" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "userName": "jean.dupont",
    "email": "jean.dupont@expertunis.fr",
    "password": "SecurePassword123!",
    "role": "Collaborateur",
    "assignedServices": "Compta,Juridique"
  }'
```

### 3. Récupérer tous les utilisateurs (Admin)
```bash
curl -X GET "https://localhost:5001/api/users" \
  -H "Authorization: Bearer {token}"
```

### 4. Récupérer un utilisateur spécifique
```bash
curl -X GET "https://localhost:5001/api/users/user-123" \
  -H "Authorization: Bearer {token}"
```

### 5. Mettre à jour un utilisateur
```bash
curl -X PUT "https://localhost:5001/api/users/user-123" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "email": "new.email@expertunis.fr",
    "assignedServices": "Compta,Social",
    "isActive": true
  }'
```

### 6. Supprimer un utilisateur (Admin)
```bash
curl -X DELETE "https://localhost:5001/api/users/user-123" \
  -H "Authorization: Bearer {token}"
```

## Gestion des Clients

### 7. Créer un client
```bash
curl -X POST "https://localhost:5001/api/clients" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Entreprise XYZ SARL",
    "lastName": "Dupont",
    "firstName": "Jean",
    "services": "Compta,Juridique",
    "responsibleUserId": "user-123",
    "notes": "Client important - Contact principal Jean"
  }'
```

### 8. Lister tous les clients (avec pagination)
```bash
curl -X GET "https://localhost:5001/api/clients?pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer {token}"
```

### 9. Rechercher des clients
```bash
curl -X GET "https://localhost:5001/api/clients/search?searchText=Entreprise&pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer {token}"
```

### 10. Récupérer un client spécifique
```bash
curl -X GET "https://localhost:5001/api/clients/client-id-uuid" \
  -H "Authorization: Bearer {token}"
```

### 11. Récupérer les tâches d'un client
```bash
curl -X GET "https://localhost:5001/api/clients/client-id-uuid/tasks" \
  -H "Authorization: Bearer {token}"
```

### 12. Mettre à jour un client
```bash
curl -X PUT "https://localhost:5001/api/clients/client-id-uuid" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "companyName": "Entreprise XYZ SARL",
    "lastName": "Dupont",
    "firstName": "Jean",
    "services": "Compta,Juridique,Social",
    "responsibleUserId": "user-456",
    "notes": "Client très important"
  }'
```

### 13. Supprimer un client
```bash
curl -X DELETE "https://localhost:5001/api/clients/client-id-uuid" \
  -H "Authorization: Bearer {token}"
```

## Gestion des Tâches

### 14. Créer une tâche
```bash
curl -X POST "https://localhost:5001/api/tasks" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Bilan comptable annuel",
    "description": "Réaliser le bilan comptable pour l année fiscale",
    "clientId": "client-id-uuid",
    "service": "Compta",
    "responsibleUserId": "user-123",
    "deadline": "2024-02-28T17:00:00Z",
    "priority": "High",
    "internalComment": "Important - Validation client requise"
  }'
```

### 15. Lister toutes les tâches (pagination)
```bash
curl -X GET "https://localhost:5001/api/tasks?pageNumber=1&pageSize=20" \
  -H "Authorization: Bearer {token}"
```

### 16. Filtrer les tâches (POST)
```bash
curl -X POST "https://localhost:5001/api/tasks/filter" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "service": "Compta",
    "status": "InProgress",
    "responsibleUserId": "user-123",
    "clientId": "client-id-uuid",
    "deadlineFrom": "2024-01-01T00:00:00Z",
    "deadlineTo": "2024-12-31T23:59:59Z",
    "searchText": "bilan",
    "pageNumber": 1,
    "pageSize": 20
  }'
```

### 17. Récupérer une tâche spécifique
```bash
curl -X GET "https://localhost:5001/api/tasks/task-id-uuid" \
  -H "Authorization: Bearer {token}"
```

### 18. Mettre à jour une tâche
```bash
curl -X PUT "https://localhost:5001/api/tasks/task-id-uuid" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Bilan comptable annuel - MISE À JOUR",
    "description": "Nouvelle description",
    "clientId": "client-id-uuid",
    "service": "Juridique",
    "responsibleUserId": "user-456",
    "deadline": "2024-03-15T17:00:00Z",
    "priority": "High",
    "status": "InProgress",
    "internalComment": "En cours de traitement"
  }'
```

### 19. Mettre à jour rapidement le statut d une tâche (PATCH)
```bash
curl -X PATCH "https://localhost:5001/api/tasks/task-id-uuid/status" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "status": "Completed",
    "internalComment": "Tâche complétée - Validation client reçue"
  }'
```

### 20. Récupérer les tâches en retard
```bash
curl -X GET "https://localhost:5001/api/tasks/alerts/overdue" \
  -H "Authorization: Bearer {token}"
```

### 21. Récupérer les tâches dues dans 7 jours
```bash
curl -X GET "https://localhost:5001/api/tasks/alerts/due-within-7-days" \
  -H "Authorization: Bearer {token}"
```

### 22. Récupérer les tâches d un utilisateur
```bash
curl -X GET "https://localhost:5001/api/tasks/user/user-123" \
  -H "Authorization: Bearer {token}"
```

### 23. Supprimer une tâche (Admin)
```bash
curl -X DELETE "https://localhost:5001/api/tasks/task-id-uuid" \
  -H "Authorization: Bearer {token}"
```

### 24. Exporter les tâches en Excel
```bash
curl -X POST "https://localhost:5001/api/tasks/export/excel" \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "service": "Compta",
    "status": "InProgress",
    "pageNumber": 1,
    "pageSize": 100
  }' \
  --output taches.xlsx
```

## Dashboard

### 25. Récupérer les statistiques globales (Admin)
```bash
curl -X GET "https://localhost:5001/api/dashboard/stats" \
  -H "Authorization: Bearer {token}"
```

**Réponse:**
```json
{
  "success": true,
  "data": {
    "totalTasksInProgress": 15,
    "overdueTasks": 3,
    "tasksDueWithin7Days": 8,
    "completedTasksThisMonth": 12,
    "tasksByService": {
      "Compta": 20,
      "Juridique": 15,
      "Social": 10
    },
    "tasksByResponsible": {
      "user-123": 15,
      "user-456": 12,
      "user-789": 18
    },
    "tasksByStatus": {
      "Pending": 8,
      "InProgress": 15,
      "Completed": 20,
      "OnHold": 2,
      "Cancelled": 1
    },
    "urgentTasks": [
      {
        "id": "task-uuid",
        "title": "Bilan urgent",
        "priority": "High",
        "deadline": "2024-01-15T00:00:00Z",
        "isOverdue": true
      }
    ]
  }
}
```

### 26. Récupérer les statistiques pour un utilisateur
```bash
curl -X GET "https://localhost:5001/api/dashboard/stats/user/user-123" \
  -H "Authorization: Bearer {token}"
```

### 27. Récupérer les tâches urgentes
```bash
curl -X GET "https://localhost:5001/api/dashboard/urgent-tasks" \
  -H "Authorization: Bearer {token}"
```

### 28. Récupérer les tâches groupées par service
```bash
curl -X GET "https://localhost:5001/api/dashboard/tasks-by-service" \
  -H "Authorization: Bearer {token}"
```

### 29. Récupérer les tâches groupées par responsable (Admin)
```bash
curl -X GET "https://localhost:5001/api/dashboard/tasks-by-responsible" \
  -H "Authorization: Bearer {token}"
```

### 30. Récupérer les tâches groupées par statut
```bash
curl -X GET "https://localhost:5001/api/dashboard/tasks-by-status" \
  -H "Authorization: Bearer {token}"
```

### 31. Exporter le dashboard en Excel (Admin)
```bash
curl -X GET "https://localhost:5001/api/dashboard/export/excel" \
  -H "Authorization: Bearer {token}" \
  --output dashboard.xlsx
```

## Notes importantes

1. Remplacez `{token}` par votre JWT token reçu lors de la connexion
2. Remplacez `user-123`, `client-id-uuid`, `task-id-uuid` par les IDs réels
3. Les dates doivent être au format ISO 8601: `YYYY-MM-DDTHH:MM:SSZ`
4. Tous les endpoints sauf `/auth/login` nécessitent un token JWT valid
5. Les dates de modification (updated_at) sont automatiquement mises à jour par la base de données
6. Le soft delete est utilisé pour les utilisateurs (IsActive = false)
7. L'export Excel retourne un fichier binaire directement

## Énumérations acceptées

### Service
- `Compta`
- `Juridique`
- `Social`
- `Autre`

### Priority
- `Low`
- `Normal`
- `High`

### Status
- `Pending`
- `InProgress`
- `Completed`
- `OnHold`
- `Cancelled`

### Role
- `Admin`
- `Collaborateur`
