# 📋 Roadmap - ExpertUnis

## Phase 1 ✅ TERMINÉE (Core Backend)

### Authentification & Sécurité
- ✅ JWT & Refresh Tokens
- ✅ ASP.NET Identity (SQL Server)
- ✅ Rôles: Admin / Collaborateur
- ✅ Services assignés

### API REST
- ✅ CRUD Clients
- ✅ CRUD Tâches
- ✅ CRUD Utilisateurs
- ✅ Filtres & Pagination (côté serveur)
- ✅ Statut rapide (PATCH)
- ✅ Export Excel

### Dashboard
- ✅ Statistiques globales
- ✅ Statistiques par utilisateur
- ✅ Tâches urgentes
- ✅ Calculs optimisés (requêtes SQL)

### Alertes
- ✅ Service de fond (BackgroundService)
- ✅ Alertes J-7, J-3, en retard
- ✅ Email HTML
- ✅ Groupage par responsable

### Tests
- ✅ Validations
- ✅ Filtrage par rôle/service
- ✅ Refresh token via cookie
- ✅ Statistiques dashboard

---

## Phase 2 🚧 EN COURS (Frontend UI)

### Pages manquantes

#### [x] 1. **Création/Modification de Tâches**
```
Localisation: src/components/TaskForm.tsx
Dépendances: 
  - API POST/PUT /tasks
  - Components: Input, Select, DatePicker, TextArea
Actions:
  - Créer nouvelle tâche
  - Éditer tâche existante
  - Valider avec Zod
  - Afficher erreurs
Estimé: 4-6h
```

#### [x] 2. **Création/Modification de Clients**
```
Localisation: src/components/ClientForm.tsx
Dépendances:
  - API POST/PUT /clients
  - Services select (multi-select)
Estimé: 3-4h
```

#### [x] 3. **Gestion des Utilisateurs** (Admin only)
```
Localisation: src/pages/UsersManagement.tsx
Dépendances:
  - API GET/POST/PUT/DELETE /users
  - RoleSelector, ServiceAssignment
  - ProtectedRoute requiredRole="Admin"
Estimé: 5-6h
```

#### [ ] 4. **Vue Collaborateur**
```
Localisation: src/pages/CollaboratorView.tsx
Affichage:
  - Tâches du jour
  - Tâches de la semaine
  - Tâches en retard
  - Tâches urgentes
Estimé: 3-4h
```

#### [ ] 5. **Gestion des Retards**
```
Localisation: src/components/OverdueTasksList.tsx
Dépendances:
  - GET /tasks/alerts/overdue
  - Visibilité immédiate en rouge
Estimé: 2-3h
```

### Composants à créer

- [x] **TaskForm** (form modal + validation) <!-- id: 98 -->
- [x] **ClientForm** (form modal + validation) <!-- id: 99 -->
- [x] **UserRoleSelector** (dropdown Admin/Collaborateur) <!-- id: 100 -->
- [x] **ServiceMultiSelect** (Compta, Juridique, Social, Autre) <!-- id: 101 -->
- [x] **DatePicker** (deadline) <!-- id: 102 -->
- [x] **PrioritySelector** (Basse/Normale/Haute) <!-- id: 103 -->
- [x] **StatusBadge** (affichage statuts) <!-- id: 104 -->
- [ ] **OverdueAlert** (banneau en haut du dashboard) <!-- id: 105 -->
- [x] **ExportButton** (trigger export Excel) <!-- id: 106 -->
- [x] **UserProfile** (menu dropdown avec rôle et services) <!-- id: 107 -->

### Pages à créer

- [ ] `src/pages/TaskCreate.tsx`
- [ ] `src/pages/TaskEdit.tsx`
- [ ] `src/pages/ClientManagement.tsx`
- [ ] `src/pages/UsersManagement.tsx`
- [ ] `src/pages/CollaboratorView.tsx`
- [ ] `src/pages/OverdueOverview.tsx`

---

## Phase 3 ⏳ À PLANIFIER (Améliorations)

### Features frontend avancées

- [ ] **Graphiques & Statistiques**
  - Diagrammes en camembert (tâches par service/statut)
  - Historique sur 30 jours
  - Burndown chart
  - Estimé: 6-8h

- [ ] **Notifications en temps réel**
  - SignalR hub pour alertes
  - Toast notifications
  - Estimé: 8-10h

- [ ] **Recherche globale**
  - Barre de recherche rapide
  - Autocomplete tâches/clients
  - Estimé: 3-4h

- [ ] **Tri et ordre personnalisé**
  - Drag & drop réordering
  - Tri multi-colonnes
  - Estimé: 3-4h

- [ ] **Mode sombre**
  - Toggle theme
  - Persistance localStorage
  - Estimé: 2-3h

### Features backend à ajouter

- [ ] **Historique d'audit**
  - Tracking des modifications
  - Qui a changé quoi
  - Estimé: 4-5h

- [ ] **Commentaires sur les tâches**
  - Conversation entre utilisateurs
  - Mentions @user
  - Estimé: 5-6h

- [ ] **Pièces jointes**
  - Upload files vers tâches
  - Scan virus
  - Estimé: 4-5h

- [ ] **Escalade automatique**
  - Si tâche pas débutée à J-3
  - Alerter manager
  - Estimé: 3-4h

- [ ] **Récurrence de tâches**
  - Tâches récurrentes (quotidiennes, hebdo, mensuelle)
  - Estimé: 4-5h

---

## Phase 4 🔒 SÉCURITÉ & DÉPLOIEMENT

- [ ] **SSL/TLS en production**
- [ ] **Rate limiting** (API)
- [ ] **WAF** (Web Application Firewall)
- [ ] **HTTPS Everywhere**
- [ ] **API Key management**
- [ ] **Secrets vault** (Azure Key Vault ou similaire)
- [ ] **Audit logging détaillé**
- [ ] **Backup automatisés** (base + fichiers)
- [ ] **Disaster recovery plan**
- [ ] **Monitoring & Alerting** (Application Insights ou DataDog)

---

## Estimation totale

| Phase | Features | Estimé | Statut |
|-------|----------|--------|--------|
| 1 | Backend core | ~40-50h | ✅ Complète |
| 2 | Frontend UI | ~30-40h | 🚧 En cours |
| 3 | Améliorations | ~45-60h | ⏳ À planifier |
| 4 | Sécurité/Deploy | ~20-30h | 🔒 Critique |
| **TOTAL** | | **~135-180h** | |

---

## Priorités recommandées

### Haute priorité (MVP)
1. ✅ Auth + JWT (TERMINÉ)
2. ✅ API métier (TERMINÉ)
3. ✅ TaskForm (création/edit)
4. ✅ ClientForm (création/edit)
5. ✅ Dashboard amélioré (stats nommées)
6. Export Excel fonctionnel

### Moyenne priorité
7. Gestion des utilisateurs
8. Vue collaborateur
9. Notifications email
10. Graphiques

### Basse priorité
11. Commentaires
12. Pièces jointes
13. Récurrence
14. Mode sombre

---

## Branch strategy

```
main (production-ready)
  └── develop (staging)
        ├── feature/task-form
        ├── feature/client-form
        ├── feature/user-management
        └── bugfix/xxx
```

**Workflow :**
1. Créer branche : `git checkout -b feature/task-form`
2. Coder & commit
3. Créer Pull Request vers `develop`
4. Code review
5. Merge & test
6. Deploy à `main` pour production

---

## Documentation à écrire

- [x] API endpoints refbook
- [x] Frontend component library
- [x] Database schema diagram
- [x] Architecture decision records (ADRs)
- [x] Deployment guide
- [x] Disaster recovery playbook

---

## Notes importantes

⚠️ **Chaque feature doit inclure :**
- Tests unitaires minimums
- Documentation API (Swagger)
- Validation côté client (Zod)
- Validation côté serveur (FluentValidation)
- Gestion des erreurs
- Logging approprié

💡 **Best practices :**
- Une feature = une branche
- Une PR = une review
- Tests AVANT merge
- Pas de hardcoding de configs
- Variables d'env pour secrets

