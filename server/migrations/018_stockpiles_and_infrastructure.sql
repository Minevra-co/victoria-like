-- Persist province and country stockpiles and province infrastructure.
-- Migration 018
--
-- The server rebuilds the simulation world from these tables every tick. Until
-- now stockpiles and infrastructure were not stored, so every tick began with
-- empty stockpiles and zero infrastructure: factories never found inputs in the
-- national stockpile, grain exported by one province never reached the next
-- tick's importers, and finished railroads had no effect.

ALTER TABLE provinces
    ADD COLUMN IF NOT EXISTS stockpile JSONB NOT NULL DEFAULT '{}'::jsonb,
    ADD COLUMN IF NOT EXISTS infrastructure DECIMAL(10,4) NOT NULL DEFAULT 0;

ALTER TABLE countries
    ADD COLUMN IF NOT EXISTS stockpile JSONB NOT NULL DEFAULT '{}'::jsonb;

INSERT INTO schema_versions (version_number, description)
VALUES (18, 'Province and country stockpiles, province infrastructure')
ON CONFLICT DO NOTHING;
