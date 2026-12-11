-- Paws & Pulse Medical Care - incremental fix for the LIVE database
-- Run this in the Supabase SQL Editor for project qsgrhiwhorcrmipqocnu.
--
-- This preserves your existing owners/pets/appointments data. It:
--   1. adds owners.user_id + FK to auth.users
--   2. lets appointments have no vet yet, adds notes/timestamps, allows 'Pending'
--   3. creates the requests table used by Send Request
--   4. updates the auth trigger to also create the owner row on registration
--   5. disables RLS on all public tables so the publishable/anon key used by the
--      desktop app can read/write (the app authenticates with Supabase Auth).
--
-- Make your admin AFTER creating the account (replace the email):
--   UPDATE public.profiles SET role = 'admin', full_name = 'System Administrator'
--   WHERE user_id = (SELECT id FROM auth.users WHERE email = 'your-admin-email@example.com' LIMIT 1);

BEGIN;

-- =========================
-- 1. owners.user_id link
-- =========================
ALTER TABLE public.owners ADD COLUMN IF NOT EXISTS user_id UUID;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'owners_user_id_key') THEN
        ALTER TABLE public.owners ADD CONSTRAINT owners_user_id_key UNIQUE (user_id);
    END IF;

    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'owners_user_id_fkey') THEN
        ALTER TABLE public.owners
            ADD CONSTRAINT owners_user_id_fkey
            FOREIGN KEY (user_id) REFERENCES auth.users(id)
            ON DELETE SET NULL ON UPDATE CASCADE;
    END IF;
END;
$$;

CREATE INDEX IF NOT EXISTS idx_owners_user_id ON public.owners(user_id);

-- =========================
-- 2. appointments flexibility
-- =========================
ALTER TABLE public.appointments ALTER COLUMN vet_id DROP NOT NULL;
ALTER TABLE public.appointments ADD COLUMN IF NOT EXISTS admin_notes TEXT;
ALTER TABLE public.appointments ADD COLUMN IF NOT EXISTS created_at TIMESTAMPTZ NOT NULL DEFAULT now();
ALTER TABLE public.appointments ADD COLUMN IF NOT EXISTS updated_at TIMESTAMPTZ NOT NULL DEFAULT now();

ALTER TABLE public.appointments DROP CONSTRAINT IF EXISTS chk_appointments_status;
ALTER TABLE public.appointments
    ADD CONSTRAINT chk_appointments_status
    CHECK (status IN ('Pending', 'Scheduled', 'Completed', 'Cancelled', 'No-Show'));

CREATE INDEX IF NOT EXISTS idx_appointments_status ON public.appointments(status);

CREATE OR REPLACE FUNCTION public.set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_appointments_updated_at ON public.appointments;
CREATE TRIGGER trg_appointments_updated_at
BEFORE UPDATE ON public.appointments
FOR EACH ROW
EXECUTE FUNCTION public.set_updated_at();

-- =========================
-- 3. requests table
-- =========================
CREATE TABLE IF NOT EXISTS public.requests (
    request_id     BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner_id       BIGINT      NOT NULL REFERENCES public.owners(owner_id) ON DELETE CASCADE ON UPDATE CASCADE,
    pet_id         BIGINT      REFERENCES public.pets(pet_id) ON DELETE SET NULL ON UPDATE CASCADE,
    request_type   VARCHAR(100) NOT NULL DEFAULT 'Other',
    details        TEXT        NOT NULL DEFAULT '',
    status         VARCHAR(30) NOT NULL DEFAULT 'Pending',
    admin_response TEXT,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT now(),
    responded_at   TIMESTAMPTZ,
    responded_by   UUID REFERENCES auth.users(id) ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT chk_requests_status CHECK (status IN ('Pending', 'Approved', 'Rejected', 'Completed', 'Cancelled'))
);

CREATE INDEX IF NOT EXISTS idx_requests_owner_id ON public.requests(owner_id);
CREATE INDEX IF NOT EXISTS idx_requests_status ON public.requests(status);

-- =========================
-- 4. Auth trigger: create profile + owner
-- =========================
CREATE OR REPLACE FUNCTION public.handle_new_user()
RETURNS TRIGGER
LANGUAGE plpgsql
SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    INSERT INTO public.profiles (user_id, full_name, role)
    VALUES (
        NEW.id,
        COALESCE(NEW.raw_user_meta_data ->> 'full_name', ''),
        'user'
    )
    ON CONFLICT (user_id) DO NOTHING;

    IF NEW.raw_user_meta_data ? 'first_name' THEN
        INSERT INTO public.owners (user_id, first_name, last_name, phone, email, address)
        VALUES (
            NEW.id,
            COALESCE(NEW.raw_user_meta_data ->> 'first_name', ''),
            COALESCE(NEW.raw_user_meta_data ->> 'last_name', ''),
            COALESCE(NEW.raw_user_meta_data ->> 'phone', ''),
            COALESCE(NEW.email, ''),
            COALESCE(NEW.raw_user_meta_data ->> 'address', '')
        )
        ON CONFLICT (email) DO UPDATE
        SET user_id    = EXCLUDED.user_id,
            first_name = EXCLUDED.first_name,
            last_name  = EXCLUDED.last_name,
            phone      = EXCLUDED.phone,
            address    = EXCLUDED.address;
    END IF;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS on_auth_user_created ON auth.users;
CREATE TRIGGER on_auth_user_created
AFTER INSERT ON auth.users
FOR EACH ROW
EXECUTE FUNCTION public.handle_new_user();

-- =========================
-- 5. RLS: allow the desktop app (publishable key) to operate
-- =========================
ALTER TABLE public.owners          DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.veterinarians   DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.services        DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.pets            DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.appointments    DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.medical_records DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.vaccinations    DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.payments        DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.profiles        DISABLE ROW LEVEL SECURITY;
ALTER TABLE public.requests        DISABLE ROW LEVEL SECURITY;

-- Grants for the publishable/anon key used by the desktop client.
GRANT USAGE ON SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL TABLES IN SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL SEQUENCES IN SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL FUNCTIONS IN SCHEMA public TO anon, authenticated, service_role;

COMMIT;
