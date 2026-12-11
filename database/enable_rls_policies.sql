-- Paws & Pulse Medical Care - Row Level Security for project qsgrhiwhorcrmipqocnu
-- Run in Supabase SQL Editor AFTER migration_fix_schema.sql.
--
-- Result:
--   * Anonymous (no login): no data access.
--   * Client (profiles.role = 'user'): sees only its own profile, owner, pets,
--     appointments, medical records, vaccinations, payments and requests; can add
--     its own pets, book/cancel its own appointments, and submit requests.
--   * Admin (profiles.role = 'admin'): full access to everything.
--   * Veterinarian (profiles.role = 'veterinarian'): sees its own appointments,
--     patients, medical records and vaccinations; can update its own appointment
--     status and write clinical records for its own appointments.
--
-- Clients cannot change roles, assign veterinarians, write admin notes, or respond
-- to requests. Guards below enforce that even if someone calls the API directly.

BEGIN;

-- =========================
-- Helper functions (SECURITY DEFINER avoids RLS recursion)
-- =========================
CREATE OR REPLACE FUNCTION public.is_admin()
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.profiles
        WHERE user_id = auth.uid() AND lower(role) = 'admin'
    );
$$;

CREATE OR REPLACE FUNCTION public.current_owner_id()
RETURNS bigint
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT owner_id FROM public.owners WHERE user_id = auth.uid() LIMIT 1;
$$;

CREATE OR REPLACE FUNCTION public.owns_pet(p_pet_id bigint)
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.pets
        WHERE pet_id = p_pet_id AND owner_id = public.current_owner_id()
    );
$$;

CREATE OR REPLACE FUNCTION public.owns_appointment(p_appointment_id bigint)
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.appointments
        WHERE appointment_id = p_appointment_id AND public.owns_pet(pet_id)
    );
$$;

CREATE OR REPLACE FUNCTION public.is_veterinarian()
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.profiles
        WHERE user_id = auth.uid() AND lower(role) = 'veterinarian'
    );
$$;

CREATE OR REPLACE FUNCTION public.current_vet_id()
RETURNS bigint
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT vet_id FROM public.veterinarians WHERE user_id = auth.uid() LIMIT 1;
$$;

CREATE OR REPLACE FUNCTION public.vet_has_pet(p_pet_id bigint)
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.appointments
        WHERE pet_id = p_pet_id AND vet_id = public.current_vet_id()
    );
$$;

CREATE OR REPLACE FUNCTION public.owns_vet_appointment(p_appointment_id bigint)
RETURNS boolean
LANGUAGE sql STABLE SECURITY DEFINER
SET search_path = public
AS $$
    SELECT EXISTS (
        SELECT 1 FROM public.appointments
        WHERE appointment_id = p_appointment_id
          AND vet_id = public.current_vet_id()
    );
$$;

REVOKE ALL ON FUNCTION public.is_admin() FROM PUBLIC;
REVOKE ALL ON FUNCTION public.current_owner_id() FROM PUBLIC;
REVOKE ALL ON FUNCTION public.owns_pet(bigint) FROM PUBLIC;
REVOKE ALL ON FUNCTION public.owns_appointment(bigint) FROM PUBLIC;
REVOKE ALL ON FUNCTION public.is_veterinarian() FROM PUBLIC;
REVOKE ALL ON FUNCTION public.current_vet_id() FROM PUBLIC;
REVOKE ALL ON FUNCTION public.vet_has_pet(bigint) FROM PUBLIC;
REVOKE ALL ON FUNCTION public.owns_vet_appointment(bigint) FROM PUBLIC;

GRANT EXECUTE ON FUNCTION public.is_admin() TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.current_owner_id() TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.owns_pet(bigint) TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.owns_appointment(bigint) TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.is_veterinarian() TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.current_vet_id() TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.vet_has_pet(bigint) TO authenticated, service_role;
GRANT EXECUTE ON FUNCTION public.owns_vet_appointment(bigint) TO authenticated, service_role;

-- =========================
-- Write guards (defense in depth)
-- =========================
CREATE OR REPLACE FUNCTION public.guard_profiles()
RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    IF NOT public.is_admin() AND NEW.role IS DISTINCT FROM OLD.role THEN
        RAISE EXCEPTION 'Only administrators can change roles';
    END IF;
    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION public.guard_appointments()
RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    IF public.is_admin() THEN
        RETURN NEW;
    END IF;

    IF public.is_veterinarian() THEN
        IF TG_OP <> 'UPDATE' THEN
            RAISE EXCEPTION 'Veterinarians may only update existing appointments';
        END IF;
        IF OLD.vet_id IS DISTINCT FROM public.current_vet_id() THEN
            RAISE EXCEPTION 'Veterinarians may only update their own appointments';
        END IF;
        IF NEW.pet_id IS DISTINCT FROM OLD.pet_id
           OR NEW.service_id IS DISTINCT FROM OLD.service_id
           OR NEW.appointment_date IS DISTINCT FROM OLD.appointment_date
           OR NEW.reason IS DISTINCT FROM OLD.reason
           OR NEW.vet_id IS DISTINCT FROM OLD.vet_id
           OR NEW.admin_notes IS DISTINCT FROM OLD.admin_notes THEN
            RAISE EXCEPTION 'Veterinarians may only update appointment status';
        END IF;
        RETURN NEW;
    END IF;

    IF TG_OP = 'INSERT' THEN
        IF NEW.status IS DISTINCT FROM 'Pending'
           OR NEW.vet_id IS NOT NULL
           OR NEW.admin_notes IS NOT NULL THEN
            RAISE EXCEPTION 'Clients may only submit pending appointment requests';
        END IF;
    ELSIF TG_OP = 'UPDATE' THEN
        IF OLD.status IS DISTINCT FROM 'Pending' THEN
            RAISE EXCEPTION 'Only pending appointments can be changed by clients';
        END IF;
        IF NEW.status IS DISTINCT FROM 'Cancelled'
           OR NEW.pet_id IS DISTINCT FROM OLD.pet_id
           OR NEW.service_id IS DISTINCT FROM OLD.service_id
           OR NEW.appointment_date IS DISTINCT FROM OLD.appointment_date
           OR NEW.reason IS DISTINCT FROM OLD.reason
           OR NEW.vet_id IS DISTINCT FROM OLD.vet_id
           OR NEW.admin_notes IS DISTINCT FROM OLD.admin_notes THEN
            RAISE EXCEPTION 'Clients may only cancel their pending appointments';
        END IF;
    END IF;
    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION public.guard_requests()
RETURNS trigger
LANGUAGE plpgsql SECURITY DEFINER
SET search_path = public
AS $$
BEGIN
    IF public.is_admin() THEN
        RETURN NEW;
    END IF;

    IF TG_OP = 'INSERT' THEN
        IF NEW.status IS DISTINCT FROM 'Pending'
           OR NEW.admin_response IS NOT NULL
           OR NEW.responded_at IS NOT NULL
           OR NEW.responded_by IS NOT NULL THEN
            RAISE EXCEPTION 'Clients may only submit pending requests';
        END IF;
    END IF;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_profiles_guard ON public.profiles;
CREATE TRIGGER trg_profiles_guard
BEFORE UPDATE ON public.profiles
FOR EACH ROW EXECUTE FUNCTION public.guard_profiles();

DROP TRIGGER IF EXISTS trg_appointments_guard ON public.appointments;
CREATE TRIGGER trg_appointments_guard
BEFORE INSERT OR UPDATE ON public.appointments
FOR EACH ROW EXECUTE FUNCTION public.guard_appointments();

DROP TRIGGER IF EXISTS trg_requests_guard ON public.requests;
CREATE TRIGGER trg_requests_guard
BEFORE INSERT OR UPDATE ON public.requests
FOR EACH ROW EXECUTE FUNCTION public.guard_requests();

-- =========================
-- profiles
-- =========================
ALTER TABLE public.profiles ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS profiles_select ON public.profiles;
DROP POLICY IF EXISTS profiles_insert ON public.profiles;
DROP POLICY IF EXISTS profiles_update ON public.profiles;
DROP POLICY IF EXISTS profiles_admin_all ON public.profiles;

CREATE POLICY profiles_select ON public.profiles FOR SELECT TO authenticated
    USING (user_id = auth.uid() OR public.is_admin());
CREATE POLICY profiles_insert ON public.profiles FOR INSERT TO authenticated
    WITH CHECK ((user_id = auth.uid() AND role <> 'admin') OR public.is_admin());
CREATE POLICY profiles_update ON public.profiles FOR UPDATE TO authenticated
    USING (user_id = auth.uid() OR public.is_admin())
    WITH CHECK (user_id = auth.uid() OR public.is_admin());
CREATE POLICY profiles_admin_all ON public.profiles FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- owners
-- =========================
ALTER TABLE public.owners ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS owners_select ON public.owners;
DROP POLICY IF EXISTS owners_insert ON public.owners;
DROP POLICY IF EXISTS owners_update ON public.owners;
DROP POLICY IF EXISTS owners_delete ON public.owners;
DROP POLICY IF EXISTS owners_admin_all ON public.owners;

CREATE POLICY owners_select ON public.owners FOR SELECT TO authenticated
    USING (user_id = auth.uid() OR public.is_admin());
CREATE POLICY owners_insert ON public.owners FOR INSERT TO authenticated
    WITH CHECK (user_id = auth.uid() OR public.is_admin());
CREATE POLICY owners_update ON public.owners FOR UPDATE TO authenticated
    USING (user_id = auth.uid() OR email = auth.jwt() ->> 'email' OR public.is_admin())
    WITH CHECK (user_id = auth.uid() OR public.is_admin());
CREATE POLICY owners_delete ON public.owners FOR DELETE TO authenticated
    USING (public.is_admin());
CREATE POLICY owners_admin_all ON public.owners FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- reference tables: everyone reads, only admins write
-- =========================
ALTER TABLE public.veterinarians ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS veterans_select ON public.veterinarians;
DROP POLICY IF EXISTS veterans_admin_all ON public.veterinarians;
CREATE POLICY veterans_select ON public.veterinarians FOR SELECT TO authenticated USING (true);
CREATE POLICY veterans_admin_all ON public.veterinarians FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

ALTER TABLE public.services ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS services_select ON public.services;
DROP POLICY IF EXISTS services_admin_all ON public.services;
CREATE POLICY services_select ON public.services FOR SELECT TO authenticated USING (true);
CREATE POLICY services_admin_all ON public.services FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- pets
-- =========================
ALTER TABLE public.pets ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS pets_select ON public.pets;
DROP POLICY IF EXISTS pets_insert ON public.pets;
DROP POLICY IF EXISTS pets_update ON public.pets;
DROP POLICY IF EXISTS pets_delete ON public.pets;
DROP POLICY IF EXISTS pets_admin_all ON public.pets;

CREATE POLICY pets_select ON public.pets FOR SELECT TO authenticated
    USING (public.is_admin() OR owner_id = public.current_owner_id() OR public.vet_has_pet(pet_id));
CREATE POLICY pets_insert ON public.pets FOR INSERT TO authenticated
    WITH CHECK (public.is_admin() OR owner_id = public.current_owner_id());
CREATE POLICY pets_update ON public.pets FOR UPDATE TO authenticated
    USING (public.is_admin() OR owner_id = public.current_owner_id())
    WITH CHECK (public.is_admin() OR owner_id = public.current_owner_id());
CREATE POLICY pets_delete ON public.pets FOR DELETE TO authenticated
    USING (public.is_admin() OR owner_id = public.current_owner_id());
CREATE POLICY pets_admin_all ON public.pets FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- appointments
-- =========================
ALTER TABLE public.appointments ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS appointments_select ON public.appointments;
DROP POLICY IF EXISTS appointments_insert ON public.appointments;
DROP POLICY IF EXISTS appointments_update ON public.appointments;
DROP POLICY IF EXISTS appointments_delete ON public.appointments;
DROP POLICY IF EXISTS appointments_admin_all ON public.appointments;

CREATE POLICY appointments_select ON public.appointments FOR SELECT TO authenticated
    USING (public.is_admin() OR public.owns_pet(pet_id) OR vet_id = public.current_vet_id());
CREATE POLICY appointments_insert ON public.appointments FOR INSERT TO authenticated
    WITH CHECK (public.is_admin() OR public.owns_pet(pet_id));
CREATE POLICY appointments_update ON public.appointments FOR UPDATE TO authenticated
    USING (public.is_admin() OR public.owns_pet(pet_id) OR vet_id = public.current_vet_id())
    WITH CHECK (public.is_admin() OR public.owns_pet(pet_id) OR vet_id = public.current_vet_id());
CREATE POLICY appointments_delete ON public.appointments FOR DELETE TO authenticated
    USING (public.is_admin());
CREATE POLICY appointments_admin_all ON public.appointments FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- clinical records (clients read only)
-- =========================
ALTER TABLE public.medical_records ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS records_select ON public.medical_records;
DROP POLICY IF EXISTS records_insert ON public.medical_records;
DROP POLICY IF EXISTS records_update ON public.medical_records;
DROP POLICY IF EXISTS records_delete ON public.medical_records;
DROP POLICY IF EXISTS records_admin_all ON public.medical_records;
CREATE POLICY records_select ON public.medical_records FOR SELECT TO authenticated
    USING (public.is_admin() OR public.owns_appointment(appointment_id) OR public.owns_vet_appointment(appointment_id));
CREATE POLICY records_insert ON public.medical_records FOR INSERT TO authenticated
    WITH CHECK (public.is_admin() OR public.owns_vet_appointment(appointment_id));
CREATE POLICY records_update ON public.medical_records FOR UPDATE TO authenticated
    USING (public.is_admin() OR public.owns_vet_appointment(appointment_id))
    WITH CHECK (public.is_admin() OR public.owns_vet_appointment(appointment_id));
CREATE POLICY records_delete ON public.medical_records FOR DELETE TO authenticated
    USING (public.is_admin());
CREATE POLICY records_admin_all ON public.medical_records FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

ALTER TABLE public.vaccinations ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS vaccinations_select ON public.vaccinations;
DROP POLICY IF EXISTS vaccinations_insert ON public.vaccinations;
DROP POLICY IF EXISTS vaccinations_update ON public.vaccinations;
DROP POLICY IF EXISTS vaccinations_delete ON public.vaccinations;
DROP POLICY IF EXISTS vaccinations_admin_all ON public.vaccinations;
CREATE POLICY vaccinations_select ON public.vaccinations FOR SELECT TO authenticated
    USING (public.is_admin() OR public.owns_pet(pet_id) OR vet_id = public.current_vet_id());
CREATE POLICY vaccinations_insert ON public.vaccinations FOR INSERT TO authenticated
    WITH CHECK (public.is_admin() OR vet_id = public.current_vet_id());
CREATE POLICY vaccinations_update ON public.vaccinations FOR UPDATE TO authenticated
    USING (public.is_admin() OR vet_id = public.current_vet_id())
    WITH CHECK (public.is_admin() OR vet_id = public.current_vet_id());
CREATE POLICY vaccinations_delete ON public.vaccinations FOR DELETE TO authenticated
    USING (public.is_admin());
CREATE POLICY vaccinations_admin_all ON public.vaccinations FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

ALTER TABLE public.payments ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS payments_select ON public.payments;
DROP POLICY IF EXISTS payments_admin_all ON public.payments;
CREATE POLICY payments_select ON public.payments FOR SELECT TO authenticated
    USING (public.is_admin() OR public.owns_appointment(appointment_id));
CREATE POLICY payments_admin_all ON public.payments FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

-- =========================
-- requests
-- =========================
ALTER TABLE public.requests ENABLE ROW LEVEL SECURITY;
DROP POLICY IF EXISTS requests_select ON public.requests;
DROP POLICY IF EXISTS requests_insert ON public.requests;
DROP POLICY IF EXISTS requests_update ON public.requests;
DROP POLICY IF EXISTS requests_delete ON public.requests;
DROP POLICY IF EXISTS requests_admin_all ON public.requests;

CREATE POLICY requests_select ON public.requests FOR SELECT TO authenticated
    USING (public.is_admin() OR owner_id = public.current_owner_id());
CREATE POLICY requests_insert ON public.requests FOR INSERT TO authenticated
    WITH CHECK (public.is_admin() OR owner_id = public.current_owner_id());
CREATE POLICY requests_update ON public.requests FOR UPDATE TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());
CREATE POLICY requests_delete ON public.requests FOR DELETE TO authenticated
    USING (public.is_admin());
CREATE POLICY requests_admin_all ON public.requests FOR ALL TO authenticated
    USING (public.is_admin()) WITH CHECK (public.is_admin());

COMMIT;

-- After running this:
--   1. Register a client account in the app and verify My Pets / Book Appointment
--      / My Appointments / Send Request work.
--   2. Promote that account to admin:
--        UPDATE public.profiles SET role = 'admin', full_name = 'System Administrator'
--        WHERE user_id = (SELECT id FROM auth.users WHERE email = 'your-email@example.com' LIMIT 1);
--   3. Log in again; verify admin modules (including Requests Inbox) still work.
