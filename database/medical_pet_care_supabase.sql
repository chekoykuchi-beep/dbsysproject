-- Paws & Pulse Medical Care - Supabase/PostgreSQL schema + seed data
-- Run in Supabase SQL Editor (safe to re-run; it rebuilds the public tables).
--
-- Notes:
--  * profiles.role uses 'admin' / 'user' / 'veterinarian'. The desktop app treats
--    'user' as a client.
--  * owners.user_id links an owner row to its Supabase Auth user.
--  * veterinarians.user_id links a veterinarian row to its Supabase Auth user.
--  * appointments.vet_id is nullable so clients can request an appointment before
--    an administrator assigns a veterinarian.
--  * requests powers the client "Send Request" feature.
--
-- Make the first admin AFTER creating your Supabase Auth user:
--   UPDATE public.profiles
--   SET role = 'admin', full_name = 'System Administrator'
--   WHERE user_id = (SELECT id FROM auth.users WHERE email = 'your-admin-email@example.com' LIMIT 1);

BEGIN;

-- =========================
-- Clean rebuild
-- =========================
DROP TABLE IF EXISTS requests CASCADE;
DROP TABLE IF EXISTS payments CASCADE;
DROP TABLE IF EXISTS vaccinations CASCADE;
DROP TABLE IF EXISTS medical_records CASCADE;
DROP TABLE IF EXISTS appointments CASCADE;
DROP TABLE IF EXISTS services CASCADE;
DROP TABLE IF EXISTS pets CASCADE;
DROP TABLE IF EXISTS veterinarians CASCADE;
DROP TABLE IF EXISTS owners CASCADE;
DROP TABLE IF EXISTS profiles CASCADE;

DROP TRIGGER IF EXISTS on_auth_user_created ON auth.users;
DROP FUNCTION IF EXISTS public.handle_new_user();
DROP FUNCTION IF EXISTS public.set_updated_at();

-- =========================
-- Tables
-- =========================

CREATE TABLE owners (
    owner_id    BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id     UUID REFERENCES auth.users(id) ON DELETE SET NULL ON UPDATE CASCADE UNIQUE,
    first_name  VARCHAR(100) NOT NULL,
    last_name   VARCHAR(100) NOT NULL,
    phone       VARCHAR(30)  NOT NULL DEFAULT '',
    email       VARCHAR(255) NOT NULL UNIQUE,
    address     TEXT         NOT NULL DEFAULT '',
    CONSTRAINT chk_owners_email_format CHECK (position('@' in email) > 1)
);

CREATE TABLE veterinarians (
    vet_id         BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id        UUID REFERENCES auth.users(id) ON DELETE SET NULL ON UPDATE CASCADE UNIQUE,
    first_name     VARCHAR(100) NOT NULL,
    last_name      VARCHAR(100) NOT NULL,
    specialization VARCHAR(150) NOT NULL,
    license_no     VARCHAR(100) NOT NULL UNIQUE,
    phone          VARCHAR(30)  NOT NULL
);

CREATE TABLE services (
    service_id   BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    service_name VARCHAR(150)   NOT NULL UNIQUE,
    description  TEXT           NOT NULL,
    price        NUMERIC(10,2)  NOT NULL,
    CONSTRAINT chk_services_price_non_negative CHECK (price >= 0)
);

CREATE TABLE pets (
    pet_id     BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner_id   BIGINT       NOT NULL REFERENCES owners(owner_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    name       VARCHAR(100) NOT NULL,
    species    VARCHAR(50)  NOT NULL,
    breed      VARCHAR(100) NOT NULL,
    sex        VARCHAR(10)  NOT NULL,
    birth_date DATE         NOT NULL,
    weight_kg  NUMERIC(6,2) NOT NULL,
    CONSTRAINT chk_pets_sex CHECK (sex IN ('Male', 'Female', 'Unknown')),
    CONSTRAINT chk_pets_weight_positive CHECK (weight_kg > 0),
    CONSTRAINT chk_pets_birth_date_not_future CHECK (birth_date <= CURRENT_DATE)
);

CREATE TABLE appointments (
    appointment_id   BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    pet_id           BIGINT      NOT NULL REFERENCES pets(pet_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    vet_id           BIGINT      REFERENCES veterinarians(vet_id) ON DELETE SET NULL ON UPDATE CASCADE,
    service_id       BIGINT      NOT NULL REFERENCES services(service_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    appointment_date TIMESTAMPTZ NOT NULL,
    status           VARCHAR(30) NOT NULL DEFAULT 'Scheduled',
    reason           TEXT        NOT NULL,
    admin_notes      TEXT,
    created_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT chk_appointments_status CHECK (status IN ('Pending', 'Scheduled', 'Completed', 'Cancelled', 'No-Show'))
);

CREATE TABLE medical_records (
    record_id      BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    appointment_id BIGINT NOT NULL UNIQUE REFERENCES appointments(appointment_id) ON DELETE CASCADE ON UPDATE CASCADE,
    diagnosis      TEXT   NOT NULL,
    treatment      TEXT   NOT NULL,
    prescription   TEXT,
    notes          TEXT
);

CREATE TABLE vaccinations (
    vaccination_id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    pet_id         BIGINT       NOT NULL REFERENCES pets(pet_id) ON DELETE CASCADE ON UPDATE CASCADE,
    vet_id         BIGINT       NOT NULL REFERENCES veterinarians(vet_id) ON DELETE RESTRICT ON UPDATE CASCADE,
    vaccine_name   VARCHAR(150) NOT NULL,
    date_given     DATE         NOT NULL,
    next_due_date  DATE,
    CONSTRAINT chk_vaccinations_dates CHECK (next_due_date IS NULL OR next_due_date >= date_given),
    CONSTRAINT chk_vaccinations_date_given_not_future CHECK (date_given <= CURRENT_DATE)
);

CREATE TABLE payments (
    payment_id     BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    appointment_id BIGINT        NOT NULL REFERENCES appointments(appointment_id) ON DELETE CASCADE ON UPDATE CASCADE,
    amount         NUMERIC(10,2) NOT NULL,
    payment_method VARCHAR(30)   NOT NULL,
    payment_status VARCHAR(30)   NOT NULL DEFAULT 'Unpaid',
    payment_date   TIMESTAMPTZ,
    CONSTRAINT chk_payments_amount_non_negative CHECK (amount >= 0),
    CONSTRAINT chk_payments_method CHECK (payment_method IN ('Cash', 'Card', 'GCash', 'Bank Transfer', 'Other')),
    CONSTRAINT chk_payments_status CHECK (payment_status IN ('Paid', 'Unpaid', 'Refunded', 'Partial'))
);

CREATE TABLE profiles (
    user_id   UUID PRIMARY KEY REFERENCES auth.users(id) ON DELETE CASCADE ON UPDATE CASCADE,
    full_name TEXT NOT NULL DEFAULT '',
    role      TEXT NOT NULL DEFAULT 'user',
    CONSTRAINT chk_profiles_role CHECK (role IN ('admin', 'user', 'veterinarian'))
);

CREATE TABLE requests (
    request_id     BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner_id       BIGINT      NOT NULL REFERENCES owners(owner_id) ON DELETE CASCADE ON UPDATE CASCADE,
    pet_id         BIGINT      REFERENCES pets(pet_id) ON DELETE SET NULL ON UPDATE CASCADE,
    request_type   VARCHAR(100) NOT NULL DEFAULT 'Other',
    details        TEXT        NOT NULL DEFAULT '',
    status         VARCHAR(30) NOT NULL DEFAULT 'Pending',
    admin_response TEXT,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT now(),
    responded_at   TIMESTAMPTZ,
    responded_by   UUID REFERENCES auth.users(id) ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT chk_requests_status CHECK (status IN ('Pending', 'Approved', 'Rejected', 'Completed', 'Cancelled'))
);

-- =========================
-- Indexes
-- =========================
CREATE INDEX idx_owners_user_id ON owners(user_id);
CREATE INDEX idx_pets_owner_id ON pets(owner_id);
CREATE INDEX idx_appointments_pet_id ON appointments(pet_id);
CREATE INDEX idx_appointments_vet_id ON appointments(vet_id);
CREATE INDEX idx_appointments_service_id ON appointments(service_id);
CREATE INDEX idx_appointments_date ON appointments(appointment_date);
CREATE INDEX idx_appointments_status ON appointments(status);
CREATE INDEX idx_vaccinations_pet_id ON vaccinations(pet_id);
CREATE INDEX idx_vaccinations_vet_id ON vaccinations(vet_id);
CREATE INDEX idx_payments_appointment_id ON payments(appointment_id);
CREATE INDEX idx_payments_status ON payments(payment_status);
CREATE INDEX idx_profiles_role ON profiles(role);
CREATE INDEX idx_requests_owner_id ON requests(owner_id);
CREATE INDEX idx_requests_status ON requests(status);

-- =========================
-- updated_at helper
-- =========================
CREATE OR REPLACE FUNCTION public.set_updated_at()
RETURNS TRIGGER
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$;

CREATE TRIGGER trg_appointments_updated_at
BEFORE UPDATE ON appointments
FOR EACH ROW
EXECUTE FUNCTION public.set_updated_at();

-- =========================
-- Auth trigger: create profile + owner on new auth user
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

    -- Registration in the desktop app supplies first_name; use it to create the
    -- matching owner record so clients can book appointments immediately.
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

CREATE TRIGGER on_auth_user_created
AFTER INSERT ON auth.users
FOR EACH ROW
EXECUTE FUNCTION public.handle_new_user();

-- =========================
-- Reference Data
-- Veterinarians and services are kept so the app has selectable options.
-- Replace these with your real clinic data when ready.
-- =========================

INSERT INTO veterinarians (first_name, last_name, specialization, license_no, phone) VALUES
('Marco',  'Dela Cruz', 'General Practice',      'PRC-VET-1001', '0928-200-0001'),
('Nina',   'Villanueva','Surgery',               'PRC-VET-1002', '0928-200-0002'),
('Owen',   'Castro',    'Dermatology',           'PRC-VET-1003', '0928-200-0003'),
('Paula',  'Ramos',     'Internal Medicine',     'PRC-VET-1004', '0928-200-0004'),
('Quinn',  'Mendoza',   'Vaccination & Wellness','PRC-VET-1005', '0928-200-0005');

INSERT INTO services (service_name, description, price) VALUES
('General Checkup',      'Routine physical examination and health assessment.', 500.00),
('Vaccination',          'Administration of core or optional vaccines.',        800.00),
('Dental Cleaning',      'Professional dental scaling and oral examination.',  1500.00),
('Minor Surgery',        'Minor surgical procedure with post-op care.',        3500.00),
('Laboratory Test',      'Basic bloodwork and diagnostic laboratory tests.',   1200.00);

-- =========================
-- Row Level Security
-- The desktop app uses the publishable/anon key and authenticates through
-- Supabase Auth, so keep RLS disabled on these public tables.
-- =========================
ALTER TABLE owners          DISABLE ROW LEVEL SECURITY;
ALTER TABLE veterinarians   DISABLE ROW LEVEL SECURITY;
ALTER TABLE services        DISABLE ROW LEVEL SECURITY;
ALTER TABLE pets            DISABLE ROW LEVEL SECURITY;
ALTER TABLE appointments    DISABLE ROW LEVEL SECURITY;
ALTER TABLE medical_records DISABLE ROW LEVEL SECURITY;
ALTER TABLE vaccinations    DISABLE ROW LEVEL SECURITY;
ALTER TABLE payments        DISABLE ROW LEVEL SECURITY;
ALTER TABLE profiles        DISABLE ROW LEVEL SECURITY;
ALTER TABLE requests        DISABLE ROW LEVEL SECURITY;

-- Grants for the publishable/anon key used by the desktop client.
GRANT USAGE ON SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL TABLES IN SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL SEQUENCES IN SCHEMA public TO anon, authenticated, service_role;
GRANT ALL ON ALL FUNCTIONS IN SCHEMA public TO anon, authenticated, service_role;

COMMIT;
