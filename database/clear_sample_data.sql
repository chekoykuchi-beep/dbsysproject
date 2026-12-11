-- Removes the sample owners/pets/appointments/records/vaccinations/payments/requests
-- while keeping login accounts (profiles), veterinarians, and services.
-- Safe to re-run. Run this in the Supabase SQL Editor.

BEGIN;

TRUNCATE TABLE
    public.requests,
    public.payments,
    public.vaccinations,
    public.medical_records,
    public.appointments,
    public.pets,
    public.owners
RESTART IDENTITY CASCADE;

COMMIT;

-- Optional: also remove the sample veterinarians and services.
-- TRUNCATE TABLE public.veterinarians RESTART IDENTITY CASCADE;
-- TRUNCATE TABLE public.services RESTART IDENTITY CASCADE;

SELECT
    (SELECT count(*) FROM public.owners)        AS owners,
    (SELECT count(*) FROM public.pets)          AS pets,
    (SELECT count(*) FROM public.appointments)  AS appointments,
    (SELECT count(*) FROM public.payments)      AS payments,
    (SELECT count(*) FROM public.requests)      AS requests,
    (SELECT count(*) FROM public.veterinarians) AS veterinarians,
    (SELECT count(*) FROM public.services)      AS services;
