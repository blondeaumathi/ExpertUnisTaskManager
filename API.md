# 🔌 API Documentation - ExpertUnis

Documentation complète des endpoints REST de l'API ExpertUnis.

---

## 📍 Base URL

| Environnement | URL | Auth |
|--------------|-----|------|
| Local | `http://localhost:8080` | JWT + Refresh Token |
| Docker | `http://localhost:8080` | JWT + Refresh Token |
| Production | `https://api.example.com` | JWT + HTTPS |

---

## 🔐 Authentication

### Obtenir un JWT

**Endpoint**: `POST /api/auth/login`

**Request**:
```json
{
  "email": "admin@expertunis.fr",
  "password": "P@ssw0rd!"
}
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "Login successful",
  "data": {
    "user": {
      "id": "abc123",
      "email": "admin@expertunis.fr",
      "name": "Admin User",
      "role": "Admin"
    },
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "expiresIn": 900
  }
}
```

**Erreurs** :
```json
// 401 Unauthorized
{
  "isSuccess": false,
  "message": "Invalid email or password"
}
```

### Utiliser le JWT

**Header** :
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

**Durée de vie** : 15 minutes

### Rafraîchir le token

**Endpoint**: `POST /api/auth/refresh`

**Headers**:
```
Cookie: refreshToken=<token>
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "expiresIn": 900
  }
}
```

**Note** : Le refreshToken est automatiquement renvoyé en HTTP-only cookie. Durée de vie : 7 jours.

### Logout

**Endpoint**: `POST /api/auth/logout`

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "Logout successful"
}
```

### Get Current User

**Endpoint**: `GET /api/auth/me`

**Headers**:
```
Authorization: Bearer <token>
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": {
    "id": "abc123",
    "email": "admin@expertunis.fr",
    "name": "Admin User",
    "role": "Admin",
    "assignedServices": ["Service1", "Service2"]
  }
}
```

---

## 📋 Tasks API

### Create Task

**Endpoint**: `POST /api/tasks`

**Auth**: ✅ Requis (JWT)

**Request**:
```json
{
  "title": "Implement task form",
  "clientId": "abc-123",
  "serviceIds": [1, 2],
  "responsibleUserIds": ["user-456"],
  "deadline": "2024-12-31",
  "priority": "High",
  "status": "AFaire",
  "internalComment": "Optional notes"
}
```

**Response** (201 Created):
```json
{
  "isSuccess": true,
  "message": "Task created successfully",
  "data": {
    "id": 123,
    "title": "Implement task form",
    "createdAt": "2024-01-15T10:30:00Z",
    "status": "Pending"
  }
}
```

**Erreurs**:
```json
// 400 Bad Request
{
  "isSuccess": false,
  "message": "Title is required",
  "errors": ["Title cannot be empty"]
}

// 401 Unauthorized
{
  "isSuccess": false,
  "message": "Invalid token"
}
```

### Get All Tasks

**Endpoint**: `GET /api/tasks`

**Auth**: ✅ Requis

**Query Parameters**:
| Param | Type | Description |
|-------|------|-------------|
| `page` | int (default: 1) | Page number for pagination |
| `pageSize` | int (default: 20) | Items per page |
| `search` | string | Search in title/description |
| `status` | string | Filter by status (Pending, InProgress, etc) |
| `priority` | string | Filter by priority (High, Medium, Low) |
| `sortBy` | string | Sort field (createdAt, dueDate, priority) |
| `sortOrder` | string | asc or desc |

**Example**:
```
GET /api/tasks?page=1&pageSize=10&status=Pending&sortBy=dueDate
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": {
    "items": [
      {
        "id": 1,
        "title": "Task 1",
        "clientId": "client-abc",
        "clientName": "Entreprise ABC",
        "status": "AFaire",
        "priority": "High",
        "deadline": "2024-12-31T23:59:59Z",
        "serviceIds": [1],
        "services": ["Compta"],
        "responsibleUserIds": ["user-456"],
        "responsibleUserNames": ["Mathis"],
        "createdBy": "abc123",
        "createdAt": "2024-01-15T10:30:00Z"
      }
    ],
    "totalCount": 42,
    "totalPages": 5
  }
}
```

**⚠️ Autorisation**:
- Admin : voit TOUTES les tasks
- Collaborateur : voit uniquement :
  - Ses propres tasks (créées par lui)
  - Tasks dans ses services assignés

### Filter Tasks

**Endpoint**: `POST /api/tasks/filter`

**Auth**: ✅ Requis

**Request**:
```json
{
  "page": 1,
  "pageSize": 20,
  "searchTerm": "bug",
  "status": "InProgress",
  "priority": "High",
  "sortBy": "dueDate",
  "sortOrder": "asc"
}
```

**Response** (same as GET /api/tasks)

### Get Task by ID

**Endpoint**: `GET /api/tasks/{id}`

**Auth**: ✅ Requis

**Example**:
```
GET /api/tasks/123
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": {
    "id": 123,
    "title": "Task title",
    "description": "Full description",
    "status": "Pending",
    "priority": "High",
    "dueDate": "2024-12-31T23:59:59Z",
    "assignedService": "Service1",
    "assignedTo": "user-456",
    "createdBy": "abc123",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": "2024-01-15T11:00:00Z"
  }
}
```

**Erreurs**:
```json
// 404 Not Found
{
  "isSuccess": false,
  "message": "Task not found"
}

// 403 Forbidden
{
  "isSuccess": false,
  "message": "You do not have access to this task"
}
```

### Update Task

**Endpoint**: `PUT /api/tasks/{id}`

**Auth**: ✅ Requis

**Request**:
```json
{
  "title": "Updated title",
  "description": "Updated description",
  "status": "InProgress",
  "priority": "Medium",
  "dueDate": "2025-01-31"
}
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "Task updated successfully",
  "data": {
    "id": 123,
    "title": "Updated title",
    "status": "InProgress",
    "updatedAt": "2024-01-15T12:00:00Z"
  }
}
```

### Update Task Status

**Endpoint**: `PATCH /api/tasks/{id}/status`

**Auth**: ✅ Requis

**Request**:
```json
{
  "status": "Completed"
}
```

**Valid statuses**:
- `AFaire` - À faire
- `EnCours` - En cours
- `AttenteClient` - En attente client
- `Termine` - Terminé
- `Archive` - Archivé

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "Task status updated",
  "data": {
    "id": 123,
    "status": "Completed",
    "updatedAt": "2024-01-15T12:30:00Z"
  }
}
```

### Delete Task

**Endpoint**: `DELETE /api/tasks/{id}`

**Auth**: ✅ Requis (Admin only)

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "Task deleted successfully"
}
```

**Erreurs**:
```json
// 403 Forbidden - Non-admin users cannot delete
{
  "isSuccess": false,
  "message": "Only administrators can delete tasks"
}
```

---

## 👥 Users API

### Get All Users

**Endpoint**: `GET /api/users`

**Auth**: ✅ Requis (Admin only)

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": "abc123",
      "email": "admin@expertunis.fr",
      "name": "Admin User",
      "role": "Admin",
      "assignedServices": ["Service1", "Service2"],
      "createdAt": "2024-01-01T00:00:00Z",
      "isActive": true
    },
    {
      "id": "collab123",
      "email": "collab@expertunis.fr",
      "name": "Collaborateur",
      "role": "Collaborateur",
      "assignedServices": ["Service1"],
      "createdAt": "2024-01-10T00:00:00Z",
      "isActive": true
    }
  ]
}
```

### Create User

**Endpoint**: `POST /api/users`

**Auth**: ✅ Requis (Admin only)

**Request**:
```json
{
  "email": "newuser@expertunis.fr",
  "name": "New User",
  "password": "TempP@ss123!",
  "role": "Collaborateur",
  "assignedServices": ["Service1"]
}
```

**Response** (201 Created):
```json
{
  "isSuccess": true,
  "message": "User created successfully",
  "data": {
    "id": "new123",
    "email": "newuser@expertunis.fr",
    "name": "New User",
    "role": "Collaborateur"
  }
}
```

### Update User

**Endpoint**: `PUT /api/users/{id}`

**Auth**: ✅ Requis (Admin or self)

**Request**:
```json
{
  "name": "Updated Name",
  "assignedServices": ["Service1", "Service2"]
}
```

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "User updated successfully"
}
```

### Delete User

**Endpoint**: `DELETE /api/users/{id}`

**Auth**: ✅ Requis (Admin only)

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "message": "User deleted successfully"
}
```

---

## 📊 Dashboard API

### Get Dashboard Stats

**Endpoint**: `GET /api/dashboard/stats`

**Auth**: ✅ Requis

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": {
    "totalTasks": 42,
    "pendingTasks": 10,
    "inProgressTasks": 15,
    "completedTasks": 17,
    "overdueTasks": 3,
    "tasksByPriority": {
      "High": 8,
      "Medium": 20,
      "Low": 14
    },
    "tasksByStatus": {
      "Pending": 10,
      "InProgress": 15,
      "OnHold": 5,
      "Completed": 17,
      "Cancelled": 0
    },
    "tasksByService": {
      "Service1": 20,
      "Service2": 15,
      "Service3": 7
    }
  }
}
```

**⚠️ Autorisation**:
- Admin : stats de TOUTES les tasks
- Collaborateur : stats de ses tasks seulement

### Get Urgent Tasks

**Endpoint**: `GET /api/dashboard/urgent`

**Auth**: ✅ Requis

**Query Parameters**:
| Param | Type | Default | Description |
|-------|------|---------|-------------|
| `days` | int | 7 | Tasks due within N days |

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "title": "Urgent task",
      "dueDate": "2024-01-20T10:00:00Z",
      "priority": "High",
      "status": "Pending",
      "daysLeft": 2
    }
  ]
}
```

---

## 👨‍💼 Clients API

### Get All Clients

**Endpoint**: `GET /api/clients`

**Auth**: ✅ Requis

**Response** (200 OK):
```json
{
  "isSuccess": true,
  "data": [
    {
      "id": 1,
      "name": "Client A",
      "email": "contact@clienta.com",
      "phone": "+33612345678",
      "address": "123 Rue de Paris",
      "city": "Paris",
      "postalCode": "75000",
      "country": "France",
      "notes": "Important client",
      "createdAt": "2024-01-01T00:00:00Z"
    }
  ]
}
```

### Create Client

**Endpoint**: `POST /api/clients`

**Auth**: ✅ Requis

**Request**:
```json
{
  "name": "New Client",
  "email": "contact@newclient.com",
  "phone": "+33612345678",
  "address": "123 Rue",
  "city": "Paris",
  "postalCode": "75000",
  "country": "France",
  "notes": "Notes optionnelles"
}
```

**Response** (201 Created):
```json
{
  "isSuccess": true,
  "message": "Client created successfully",
  "data": {
    "id": 2,
    "name": "New Client",
    "email": "contact@newclient.com"
  }
}
```

---

## 🏥 Health API

### Health Check

**Endpoint**: `GET /health`

**Auth**: ❌ Not required (Public)

**Response** (200 OK):
```json
{
  "status": "Healthy",
  "checks": {
    "api": "Healthy",
    "database": "Healthy",
    "identity": "Healthy"
  },
  "timestamp": "2024-01-15T14:30:00Z"
}
```

---

## 🔄 Response Format

Tous les endpoints retournent le même format :

```json
{
  "isSuccess": true,
  "message": "Optional success message",
  "data": {},
  "errors": []
}
```

ou en cas d'erreur :

```json
{
  "isSuccess": false,
  "message": "Error message",
  "errors": ["Detailed error 1", "Detailed error 2"]
}
```

---

## 📊 Status Codes

| Code | Signification | Exemple |
|------|---------------|---------|
| 200 | OK | Requête réussie |
| 201 | Created | Ressource créée |
| 400 | Bad Request | Validation failed |
| 401 | Unauthorized | Token invalide/absent |
| 403 | Forbidden | Pas d'accès (role/permission) |
| 404 | Not Found | Ressource inexistante |
| 500 | Server Error | Erreur serveur |

---

## 🔐 Rate Limiting

Production : 100 requêtes/minute par IP

```
X-RateLimit-Limit: 100
X-RateLimit-Remaining: 95
X-RateLimit-Reset: 1705334400
```

---

## 📚 Swagger Documentation

Accéder à la documentation interactive Swagger UI :

```
http://localhost:8080/swagger
```

Utilise OpenAPI 3.0 - tous les endpoints, modèles et exemples disponibles.

---

## 🚀 Exemples cURL

### Login
```bash
curl -X POST http://localhost:8080/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@expertunis.fr",
    "password": "P@ssw0rd!"
  }'
```

### Get Tasks (avec JWT)
```bash
JWT_TOKEN="eyJhbGciOiJIUzI1NiIs..."

curl -X GET http://localhost:8080/api/tasks \
  -H "Authorization: Bearer $JWT_TOKEN"
```

### Create Task
```bash
curl -X POST http://localhost:8080/api/tasks \
  -H "Authorization: Bearer $JWT_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "New task",
    "clientId": "client-id",
    "deadline": "2024-12-31",
    "priority": "Haute",
    "serviceIds": [1],
    "responsibleUserIds": ["user-id"]
  }'
```

---

## 🔔 Validation Rules

### Task
- Title: Required, max 200 chars
- InternalComment: Max 2000 chars
- Deadline: Must be future date
- Priority: Haute, Normale, Basse
- Status: AFaire, EnCours, AttenteClient, Termine, Archive

### User
- Email: Valid email format, unique
- Password: Min 8 chars, 1 uppercase, 1 number, 1 special
- Name: Required, max 100 chars
- Role: Admin, Collaborateur

### Client
- Name: Required, max 100 chars
- Email: Valid email format
- Phone: Optional, valid phone format

