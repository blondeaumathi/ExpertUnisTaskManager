# 🚀 Procédure de Déploiement - ExpertUnis

Ce guide décrit les étapes pour déployer l'application ExpertUnis dans un environnement de production ou de test en utilisant Docker.

## 📋 Prérequis

- **Docker** (version 20.10+)
- **Docker Compose** (version 2.0+)
- Accès au code source de l'application

## ⚙️ 1. Configuration

Avant de lancer le déploiement, assurez-vous que les variables d'environnement sont correctement configurées.

1. Copiez le fichier `.env.example` (s'il existe) vers `.env` ou créez un fichier `.env` à la racine :
   ```bash
   # Exemple de contenu .env
   SA_PASSWORD=VotreMotDePasseSQLFort123!
   POSTGRES_PASSWORD=VotreMotDePassePostgresFort123!
   JWT_SECRET=UneCleSecreteTresLongueEtAleatoireDe64Caracteres...
   ```

2. Vérifiez les chaînes de connexion dans `api/appsettings.json` ou via les variables d'environnement dans `docker-compose.yml`.

## 🚢 2. Lancement des Services

L'application utilise Docker Compose pour orchestrer l'API, le Frontend, SQL Server et PostgreSQL.

1. **Construire et démarrer les conteneurs** :
   ```bash
   docker-compose up -d --build
   ```

2. **Vérifier que tous les services sont en cours d'exécution** :
   ```bash
   docker-compose ps
   ```

   | Service | Container Name | Port Externe |
   |---------|----------------|--------------|
   | Frontend | expert-unis-frontend | 80 |
   | API | expert-unis-api | 8080 |
   | SQL Server | expert-unis-sqlserver | 1433 |
   | PostgreSQL | expert-unis-postgres | 5432 |
   | PgAdmin | expert-unis-pgadmin | 5050 |

## 🗄️ 3. Initialisation de la Base de Données

Lors du premier lancement, les bases de données sont vides. L'API est configurée pour appliquer les migrations automatiquement au démarrage.

- **Vérifier les logs de l'API pour confirmer le succès des migrations** :
  ```bash
  docker-compose logs -f api
  ```

- **Seeding** : L'API exécute également les seeders (`DbSeeder` et `BusinessDbSeeder`) pour créer les utilisateurs par défaut et les services métier.

## 🔍 4. Vérification du Déploiement

1. **Accès Frontend** : Ouvrez `http://localhost` (ou l'IP de votre serveur).
2. **Accès API Health** : `http://localhost:8080/api/health`
   - Vous devriez recevoir : `{"status":"Healthy"}`
3. **Accès Swagger (Documentation API)** : `http://localhost:8080/swagger`

## 🛠️ 5. Maintenance et Logs

- **Voir les logs en temps réel** :
  ```bash
  docker-compose logs -f [service_name]
  ```
- **Arrêter l'application** :
  ```bash
  docker-compose down
  ```
- **Redémarrer un service spécifique** :
  ```bash
  docker-compose restart api
  ```

## 💾 6. Sauvegarde des Données

Les données sont persistées dans des volumes Docker. Il est recommandé de sauvegarder régulièrement ces volumes ou d'utiliser les outils de dump :

- **Sauvegarde PostgreSQL** :
  ```bash
  docker exec expert-unis-postgres pg_dump -U expertunis expert_unis_business > backup_business.sql
  ```
- **Sauvegarde SQL Server** :
  Utilisez SQL Server Management Studio (SSMS) ou `sqlcmd` pour générer un fichier `.bak`.

---
> [!IMPORTANT]
> En production, assurez-vous de changer tous les mots de passe par défaut et d'utiliser un certificat SSL (via Nginx ou un Load Balancer externe).
