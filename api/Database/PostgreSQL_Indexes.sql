-- ExpertUnis - PostgreSQL Optimizations
-- Créer les indexes sur les colonnes de filtrage

-- Index sur la deadline (filtrage des tâches proches/en retard)
CREATE INDEX IF NOT EXISTS idx_tasks_deadline ON tasks(deadline DESC);

-- Index sur le service (filtrage par service)
CREATE INDEX IF NOT EXISTS idx_tasks_service ON tasks(service);

-- Index sur le statut (filtrage par statut)
CREATE INDEX IF NOT EXISTS idx_tasks_status ON tasks(status);

-- Index sur le responsable (filtrage par utilisateur responsable)
CREATE INDEX IF NOT EXISTS idx_tasks_responsible_user_id ON tasks(responsible_user_id);

-- Index sur le client (filtrage par client)
CREATE INDEX IF NOT EXISTS idx_tasks_client_id ON tasks(client_id);

-- Index composite pour la requête de tâches en retard (deadline < now ET status != Completed ET status != Cancelled)
CREATE INDEX IF NOT EXISTS idx_tasks_deadline_status 
  ON tasks(deadline, status) 
  WHERE status NOT IN ('Completed', 'Cancelled');

-- Index sur created_at pour les tâches du mois courant
CREATE INDEX IF NOT EXISTS idx_tasks_created_at ON tasks(created_at DESC);

-- Index sur les clients pour recherche par nom
CREATE INDEX IF NOT EXISTS idx_clients_company_name ON clients USING BTREE (company_name varchar_pattern_ops);

-- Analyser les tables pour mettre à jour les statistiques
ANALYZE tasks;
ANALYZE clients;

-- Afficher les indexes créés
\di "idx_tasks*"
\di "idx_clients*"
