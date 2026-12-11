-- Paws & Pulse - add veterinarian login support to an existing database.
-- Run this once in the Supabase SQL Editor before using vet accounts.
-- It does not drop or reseed any existing data.

BEGIN;

ALTER TABLE public.veterinarians
    ADD COLUMN IF NOT EXISTS user_id UUID
    REFERENCES auth.users(id) ON DELETE SET NULL ON UPDATE CASCADE;

CREATE UNIQUE INDEX IF NOT EXISTS ux_veterinarians_user_id
    ON public.veterinarians(user_id)
    WHERE user_id IS NOT NULL;

ALTER TABLE public.profiles
    DROP CONSTRAINT IF EXISTS chk_profiles_role;

ALTER TABLE public.profiles
    ADD CONSTRAINT chk_profiles_role
    CHECK (role IN ('admin', 'user', 'veterinarian'));

COMMIT;

-- After running this SQL:
--   1. Register or create a Supabase Auth user for the veterinarian.
--   2. Open Admin > Manage Accounts, set the account role to "veterinarian",
--      and link it to a veterinarian record.
--   3. Log out and sign in with that account.
--
-- If Row Level Security is enabled, also re-run database/enable_rls_policies.sql.
