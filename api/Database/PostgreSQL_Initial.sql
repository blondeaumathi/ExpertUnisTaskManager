-- Script SQL initial pour PostgreSQL - ExpertUnis Business Database
-- À exécuter après la première migration automatique par EF Core

-- Créer les extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Table Clients
CREATE TABLE IF NOT EXISTS "clients" (
    "id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "company_name" character varying(255) NOT NULL,
    "last_name" character varying(100),
    "first_name" character varying(100),
    "services" text,
    "responsible_user_id" character varying(450) NOT NULL,
    "notes" text,
    "created_at" timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "updated_at" timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Index pour clients
CREATE INDEX "idx_client_company_name" ON "clients" ("company_name");
CREATE INDEX "idx_client_responsible_user" ON "clients" ("responsible_user_id");

-- Table Tasks
CREATE TABLE IF NOT EXISTS "tasks" (
    "id" uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    "title" character varying(500) NOT NULL,
    "description" text,
    "client_id" uuid NOT NULL,
    "service" integer NOT NULL,
    "responsible_user_id" character varying(450) NOT NULL,
    "created_at" timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "deadline" timestamp with time zone NOT NULL,
    "priority" integer NOT NULL DEFAULT 1,
    "status" integer NOT NULL DEFAULT 0,
    "internal_comment" text,
    "updated_at" timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "completed_at" timestamp with time zone,
    CONSTRAINT "fk_tasks_client_id" FOREIGN KEY ("client_id") REFERENCES "clients" ("id") ON DELETE CASCADE
);

-- Index pour tasks
CREATE INDEX "idx_task_client_id" ON "tasks" ("client_id");
CREATE INDEX "idx_task_responsible_user" ON "tasks" ("responsible_user_id");
CREATE INDEX "idx_task_status" ON "tasks" ("status");
CREATE INDEX "idx_task_service" ON "tasks" ("service");
CREATE INDEX "idx_task_deadline" ON "tasks" ("deadline");

-- Trigger pour mettre à jour updated_at automatiquement
CREATE OR REPLACE FUNCTION update_timestamp()
RETURNS TRIGGER AS $$
BEGIN
    NEW."updated_at" = CURRENT_TIMESTAMP;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER client_update_timestamp BEFORE UPDATE ON "clients"
    FOR EACH ROW EXECUTE FUNCTION update_timestamp();

CREATE TRIGGER task_update_timestamp BEFORE UPDATE ON "tasks"
    FOR EACH ROW EXECUTE FUNCTION update_timestamp();

-- Données de test (optionnel)
-- INSERT INTO "clients" ("company_name", "responsible_user_id", "services") 
-- VALUES ('Entreprise Test', 'user-id', 'Compta,Juridique');
