-- BC-12 AC5 load: 30 active vehicles with 2 years of history for one user.
-- Run ONLY on a temporary Neon branch made from dev (never on dev or production), after the user exists
-- (call GET /api/profile once with that user's token). Replace __CLERK_USER_ID__ with the user's Clerk id.
-- Per vehicle: weekly fuel logs and odometer readings, 2 expenses a month, a SOAT; taxis (even numbers) also have
-- daily takings and a daily incoming quota. About 3.100 fuel logs, 1.400 expenses, 11.000 incomes.
DO $$
DECLARE
    owner_id uuid := (SELECT id FROM users WHERE clerk_user_id = '__CLERK_USER_ID__');
    municipality_id uuid := (SELECT id FROM municipalities WHERE dane_code = '11001');
    tolls_id uuid := (SELECT id FROM expense_concepts WHERE code = 'tolls');
    vehicle_id uuid;
    is_taxi boolean;
    first_day date := current_date - 730;
BEGIN
    IF owner_id IS NULL THEN
        RAISE EXCEPTION 'User not found: call GET /api/profile with its token first';
    END IF;

    FOR number IN 1..30 LOOP
        vehicle_id := gen_random_uuid();
        is_taxi := number % 2 = 0;

        INSERT INTO vehicles (id, user_id, plate, type, runt_class, service, status, make_name, line_name, year,
            registration_municipality_id, registration_date, fuel, is_in_user_name, created_at, updated_at)
        VALUES (vehicle_id, owner_id, 'PRF' || lpad(number::text, 3, '0'),
            CASE WHEN is_taxi THEN 'Taxi' ELSE 'Car' END, 'AUTOMOVIL',
            CASE WHEN is_taxi THEN 'Public' ELSE 'Private' END, 'Active', 'Marca', 'Linea ' || number, 2020,
            municipality_id, first_day - 365, 'Gasoline', true, now() - interval '731 days', now());

        INSERT INTO vehicle_modalities (id, vehicle_id, modality, valid_from, details, created_at, updated_at)
        VALUES (gen_random_uuid(), vehicle_id, CASE WHEN is_taxi THEN 'Taxi' ELSE 'PersonalUse' END, first_day, '{}'::jsonb, now(), now());

        INSERT INTO odometer_readings (id, vehicle_id, km, reading_date, source, is_correction, created_at)
        SELECT gen_random_uuid(), vehicle_id, 10000 + week * 400, first_day + week * 7, 'FuelLog', false, now()
        FROM generate_series(0, 104) AS week;

        INSERT INTO fuel_logs (id, vehicle_id, date, km, amount, quantity, unit, is_full_tank, created_at, updated_at)
        SELECT gen_random_uuid(), vehicle_id, first_day + week * 7, 10000 + week * 400, 150000, 10, 'Gallon', true, now(), now()
        FROM generate_series(0, 104) AS week;

        INSERT INTO expenses (id, vehicle_id, concept_id, amount, date, created_at, updated_at)
        SELECT gen_random_uuid(), vehicle_id, tolls_id, 20000 + (day % 5) * 1000, first_day + day, now(), now()
        FROM generate_series(0, 729, 15) AS day;

        INSERT INTO obligations (id, vehicle_id, type, last_paid_on, last_paid_amount, next_due_date, created_at, updated_at)
        VALUES (gen_random_uuid(), vehicle_id, 'Soat', current_date - 300, 447300, current_date + 65, now(), now());

        IF is_taxi THEN
            INSERT INTO incomes (id, vehicle_id, type, amount, date, created_at, updated_at)
            SELECT gen_random_uuid(), vehicle_id, 'Takings', 120000, first_day + day, now(), now()
            FROM generate_series(0, 729) AS day;

            INSERT INTO fixed_quotas (id, vehicle_id, direction, amount, frequency, applicable_days, start_date, status, created_at, updated_at)
            VALUES (gen_random_uuid(), vehicle_id, 'Incoming', 90000, 'Daily',
                'Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday', first_day, 'Active', now(), now());
        END IF;
    END LOOP;
END $$;
