using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CarLedger.WebServices.Persistence.Seed;

/// <summary>
/// Idempotent Development seed: Clerk test user, catalog, two vehicles, and related domain rows.
/// </summary>
public sealed class DemoDataSeeder(CoreDbContext db, ILogger<DemoDataSeeder> logger)
{
    /// <summary>
    /// Inserts demo data when the Steven Cardona Clerk user is not already present.
    /// </summary>
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await db.Users.IgnoreQueryFilters()
                .AnyAsync(u => u.ClerkUserId == DemoSeedIds.ClerkUserSteven, cancellationToken))
        {
            logger.LogInformation("Demo seed skipped: Clerk user {ClerkUserId} already exists.", DemoSeedIds.ClerkUserSteven);
            return;
        }

        logger.LogInformation("Seeding demo data for Clerk user {ClerkUserId}.", DemoSeedIds.ClerkUserSteven);

        SeedCatalog();
        SeedUsers();
        SeedVehicles();
        SeedSwiftHistory();
        SeedCbHistory();
        SeedRegulatoryRule();

        await db.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Demo seed completed.");
    }

    private void SeedCatalog()
    {
        db.Departments.AddRange(
            new Department
            {
                Id = DemoSeedIds.DepartmentBogotaDc,
                Code = "11",
                Name = "Bogotá, D.C."
            },
            new Department
            {
                Id = DemoSeedIds.DepartmentCundinamarca,
                Code = "25",
                Name = "Cundinamarca"
            });

        db.Cities.Add(new City
        {
            Id = DemoSeedIds.CityBogota,
            DaneCode = "11001",
            Name = "Bogotá, D.C.",
            DepartmentId = DemoSeedIds.DepartmentBogotaDc
        });

        db.VehicleClasses.AddRange(
            new VehicleClass
            {
                Id = DemoSeedIds.ClassAutomobile,
                Code = "automobile",
                Name = "Automóvil",
                Group = "light"
            },
            new VehicleClass
            {
                Id = DemoSeedIds.ClassMotorcycle,
                Code = "motorcycle",
                Name = "Motocicleta",
                Group = "moto"
            });

        db.VehicleServiceTypes.AddRange(
            new VehicleServiceType
            {
                Id = DemoSeedIds.ServiceParticular,
                Code = "particular",
                Name = "Particular"
            },
            new VehicleServiceType
            {
                Id = DemoSeedIds.ServicePublic,
                Code = "public",
                Name = "Público"
            },
            new VehicleServiceType
            {
                Id = DemoSeedIds.ServiceOfficial,
                Code = "official",
                Name = "Oficial"
            },
            new VehicleServiceType
            {
                Id = DemoSeedIds.ServiceDiplomatic,
                Code = "diplomatic",
                Name = "Diplomático"
            });

        db.VehicleMakes.AddRange(
            new VehicleMake { Id = DemoSeedIds.MakeSuzuki, Code = "suzuki", Name = "Suzuki" },
            new VehicleMake { Id = DemoSeedIds.MakeHonda, Code = "honda", Name = "Honda" });

        db.VehicleModels.AddRange(
            new VehicleModel
            {
                Id = DemoSeedIds.ModelSwift,
                MakeId = DemoSeedIds.MakeSuzuki,
                Code = "swift",
                Name = "Swift"
            },
            new VehicleModel
            {
                Id = DemoSeedIds.ModelCb,
                MakeId = DemoSeedIds.MakeHonda,
                Code = "cb",
                Name = "CB"
            });

        db.VehicleTrims.AddRange(
            new VehicleTrim
            {
                Id = DemoSeedIds.TrimDzire2023,
                ModelId = DemoSeedIds.ModelSwift,
                Code = "dzire-2023",
                Name = "Dzire",
                ProductionStartYear = 2023,
                ProductionEndYear = 2023,
                Engine = "1.2L",
                DisplacementCc = 1197,
                FuelType = "gasoline",
                Transmission = "manual"
            },
            new VehicleTrim
            {
                Id = DemoSeedIds.TrimCb1602020,
                ModelId = DemoSeedIds.ModelCb,
                Code = "160-2020",
                Name = "160",
                ProductionStartYear = 2020,
                ProductionEndYear = 2020,
                Engine = "162cc",
                DisplacementCc = 162,
                FuelType = "gasoline",
                Transmission = "manual"
            });

        db.ExpenseCategories.AddRange(
            new ExpenseCategory
            {
                Id = DemoSeedIds.CategoryMaintenance,
                Code = "maintenance",
                Name = "Mantenimiento",
                Group = "maintenance"
            },
            new ExpenseCategory
            {
                Id = DemoSeedIds.CategoryFuel,
                Code = "fuel",
                Name = "Combustible",
                Group = "fuel"
            },
            new ExpenseCategory
            {
                Id = DemoSeedIds.CategoryAnnual,
                Code = "annual",
                Name = "Anual",
                Group = "annual"
            },
            new ExpenseCategory
            {
                Id = DemoSeedIds.CategoryOwnership,
                Code = "ownership",
                Name = "Tenencia",
                Group = "ownership"
            },
            new ExpenseCategory
            {
                Id = DemoSeedIds.CategoryOther,
                Code = "other",
                Name = "Otro",
                Group = "other"
            });
    }

    private void SeedUsers()
    {
        var consentAt = DateTimeOffset.UtcNow.AddDays(-30);

        db.Users.AddRange(
            new User
            {
                Id = DemoSeedIds.UserSteven,
                ClerkUserId = DemoSeedIds.ClerkUserSteven,
                DisplayName = "Steven Cardona",
                Email = "stevencardona.2021@gmail.com",
                CountryCode = "CO",
                CityId = DemoSeedIds.CityBogota,
                DataConsentGranted = true,
                DataConsentGrantedAt = consentAt
            },
            new User
            {
                Id = DemoSeedIds.UserPrevSwift,
                ClerkUserId = "seed_prev_owner_swift",
                DisplayName = "Carlos Méndez",
                Email = "carlos.mendez.seed@example.com",
                CountryCode = "CO",
                CityId = DemoSeedIds.CityBogota,
                DataConsentGranted = true,
                DataConsentGrantedAt = consentAt.AddYears(-2)
            },
            new User
            {
                Id = DemoSeedIds.UserPrevCb,
                ClerkUserId = "seed_prev_owner_cb160",
                DisplayName = "Laura Gómez",
                Email = "laura.gomez.seed@example.com",
                CountryCode = "CO",
                CityId = DemoSeedIds.CityBogota,
                DataConsentGranted = true,
                DataConsentGrantedAt = consentAt.AddYears(-4)
            });
    }

    private void SeedVehicles()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var swiftPurchase = today.AddYears(-2);
        var cbPurchase = today.AddYears(-4);

        db.Vehicles.AddRange(
            new Vehicle
            {
                Id = DemoSeedIds.VehicleSwift,
                TrimId = DemoSeedIds.TrimDzire2023,
                MakeId = DemoSeedIds.MakeSuzuki,
                ModelId = DemoSeedIds.ModelSwift,
                VehicleClassId = DemoSeedIds.ClassAutomobile,
                ServiceTypeId = DemoSeedIds.ServiceParticular,
                Plate = "ABC123",
                ModelYear = 2023,
                Color = "Blanco",
                DisplacementCc = 1197,
                FuelType = "gasoline",
                Capacity = 5,
                RegistrationCityId = DemoSeedIds.CityBogota,
                RegistrationDate = swiftPurchase.AddMonths(-1),
                CurrentOdometer = 34500,
                PurchaseDate = swiftPurchase,
                PurchasePrice = new Money(50_000_000m),
                Status = VehicleStatuses.Active,
                VerificationStatus = VerificationStatuses.Unverified
            },
            new Vehicle
            {
                Id = DemoSeedIds.VehicleCb,
                TrimId = DemoSeedIds.TrimCb1602020,
                MakeId = DemoSeedIds.MakeHonda,
                ModelId = DemoSeedIds.ModelCb,
                VehicleClassId = DemoSeedIds.ClassMotorcycle,
                ServiceTypeId = DemoSeedIds.ServiceParticular,
                Plate = "XYZ45A",
                ModelYear = 2020,
                Color = "Rojo",
                DisplacementCc = 162,
                FuelType = "gasoline",
                Capacity = 2,
                RegistrationCityId = DemoSeedIds.CityBogota,
                RegistrationDate = cbPurchase.AddMonths(-2),
                CurrentOdometer = 45890,
                PurchaseDate = cbPurchase,
                PurchasePrice = new Money(7_000_000m),
                Status = VehicleStatuses.Active,
                VerificationStatus = VerificationStatuses.Unverified
            });

        db.VehicleOwnerships.AddRange(
            new VehicleOwnership
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                UserId = DemoSeedIds.UserPrevSwift,
                StartedOn = swiftPurchase.AddYears(-1),
                EndedOn = swiftPurchase.AddDays(-1)
            },
            new VehicleOwnership
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777002"),
                VehicleId = DemoSeedIds.VehicleSwift,
                UserId = DemoSeedIds.UserSteven,
                StartedOn = swiftPurchase,
                EndedOn = null
            },
            new VehicleOwnership
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777003"),
                VehicleId = DemoSeedIds.VehicleCb,
                UserId = DemoSeedIds.UserPrevCb,
                StartedOn = cbPurchase.AddYears(-1),
                EndedOn = cbPurchase.AddDays(-1)
            },
            new VehicleOwnership
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777004"),
                VehicleId = DemoSeedIds.VehicleCb,
                UserId = DemoSeedIds.UserSteven,
                StartedOn = cbPurchase,
                EndedOn = null
            });

        db.VehicleActivities.AddRange(
            new VehicleActivity
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                ActivityType = "personal",
                StartedOn = swiftPurchase,
                EndedOn = null
            },
            new VehicleActivity
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888002"),
                VehicleId = DemoSeedIds.VehicleCb,
                ActivityType = "personal",
                StartedOn = cbPurchase,
                EndedOn = null
            });

        db.VehicleFieldChanges.AddRange(
            new VehicleFieldChange
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                UserId = DemoSeedIds.UserSteven,
                FieldName = "current_odometer",
                OldValue = "23000",
                NewValue = "23000",
                ChangedAt = DateTimeOffset.UtcNow.AddYears(-2)
            },
            new VehicleFieldChange
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999002"),
                VehicleId = DemoSeedIds.VehicleSwift,
                UserId = DemoSeedIds.UserSteven,
                FieldName = "current_odometer",
                OldValue = "30000",
                NewValue = "34500",
                ChangedAt = DateTimeOffset.UtcNow.AddDays(-14)
            },
            new VehicleFieldChange
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999003"),
                VehicleId = DemoSeedIds.VehicleCb,
                UserId = DemoSeedIds.UserSteven,
                FieldName = "current_odometer",
                OldValue = "12000",
                NewValue = "45890",
                ChangedAt = DateTimeOffset.UtcNow.AddDays(-7)
            });
    }

    private void SeedSwiftHistory()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var activityId = Guid.Parse("88888888-8888-8888-8888-888888888001");
        var attachmentSoat = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0001");
        var attachmentOil = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0002");

        db.Attachments.AddRange(
            new Attachment
            {
                Id = attachmentSoat,
                VehicleId = DemoSeedIds.VehicleSwift,
                AttachmentType = "invoice",
                StorageKey = "seed/swift/soat-2025.pdf",
                ContentType = "application/pdf",
                SizeBytes = 120_000,
                RelatedEntityType = "expense"
            },
            new Attachment
            {
                Id = attachmentOil,
                VehicleId = DemoSeedIds.VehicleSwift,
                AttachmentType = "invoice",
                StorageKey = "seed/swift/oil-change.jpg",
                ContentType = "image/jpeg",
                SizeBytes = 450_000,
                RelatedEntityType = "expense"
            });

        // SOAT
        var expSoat = AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0001"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryAnnual,
            520_000m,
            today.AddMonths(-10),
            24000,
            "SOAT anual",
            "Seguros Bolívar",
            attachmentSoat);

        // Tecnomecánica
        AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0002"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryAnnual,
            280_000m,
            today.AddMonths(-9),
            25500,
            "Revisión tecnomecánica",
            "CDA Norte");

        // Impuesto
        AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0003"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryOwnership,
            650_000m,
            today.AddMonths(-8),
            26800,
            "Impuesto vehicular",
            "Gobernación");

        // Lavadas
        AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0004"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryOther,
            35_000m,
            today.AddMonths(-3),
            31000,
            "Lavada completa",
            "Wash Express");
        AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0005"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryOther,
            40_000m,
            today.AddMonths(-1),
            33200,
            "Lavada + polish",
            "Wash Express");

        // Oil change with maintenance detail
        var expOil = AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0006"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryMaintenance,
            280_000m,
            today.AddMonths(-4),
            30000,
            "Cambio de aceite y filtros",
            "Taller Automas",
            attachmentOil);

        var maintOil = new MaintenanceRecord
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccc0001"),
            ExpenseId = expOil.Id,
            MaintenanceType = "preventive",
            WorkshopName = "Taller Automas",
            Notes = "Aceite sintético 5W-30"
        };
        db.MaintenanceRecords.Add(maintOil);
        db.MaintenanceItems.AddRange(
            new MaintenanceItem
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0001"),
                MaintenanceRecordId = maintOil.Id,
                ItemType = "part",
                Description = "Aceite sintético 4L",
                Quantity = 1,
                UnitPrice = new Money(120_000m)
            },
            new MaintenanceItem
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0002"),
                MaintenanceRecordId = maintOil.Id,
                ItemType = "part",
                Description = "Filtro de aceite",
                Quantity = 1,
                UnitPrice = new Money(45_000m)
            },
            new MaintenanceItem
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0003"),
                MaintenanceRecordId = maintOil.Id,
                ItemType = "labor",
                Description = "Mano de obra",
                Quantity = 1,
                UnitPrice = new Money(115_000m)
            });

        // Brake pads
        var expBrakes = AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0007"),
            DemoSeedIds.VehicleSwift,
            DemoSeedIds.CategoryMaintenance,
            420_000m,
            today.AddMonths(-2),
            32000,
            "Pastillas de freno delanteras",
            "Taller Automas");

        var maintBrakes = new MaintenanceRecord
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccc0002"),
            ExpenseId = expBrakes.Id,
            MaintenanceType = "corrective",
            WorkshopName = "Taller Automas"
        };
        db.MaintenanceRecords.Add(maintBrakes);
        db.MaintenanceItems.Add(new MaintenanceItem
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0004"),
            MaintenanceRecordId = maintBrakes.Id,
            ItemType = "part",
            Description = "Kit pastillas delanteras",
            Quantity = 1,
            UnitPrice = new Money(280_000m)
        });
        db.MaintenanceItems.Add(new MaintenanceItem
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0005"),
            MaintenanceRecordId = maintBrakes.Id,
            ItemType = "labor",
            Description = "Instalación",
            Quantity = 1,
            UnitPrice = new Money(140_000m)
        });

        // Fuel logs
        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0001"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0010"),
            DemoSeedIds.VehicleSwift,
            today.AddMonths(-5),
            28000,
            10.5m,
            14_500m,
            true);
        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0002"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0011"),
            DemoSeedIds.VehicleSwift,
            today.AddMonths(-3),
            30500,
            11.2m,
            14_800m,
            true);
        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0003"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0012"),
            DemoSeedIds.VehicleSwift,
            today.AddDays(-20),
            33800,
            8.0m,
            15_000m,
            false);
        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0004"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0013"),
            DemoSeedIds.VehicleSwift,
            today.AddDays(-5),
            34500,
            10.8m,
            15_200m,
            true);

        db.Incomes.AddRange(
            new Income
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffff0001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                ActivityId = activityId,
                Amount = new Money(180_000m),
                EventDate = today.AddMonths(-2),
                Odometer = 31800,
                Period = IncomePeriods.Daily,
                Description = "Alquiler ocasional fin de semana"
            },
            new Income
            {
                Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffff0002"),
                VehicleId = DemoSeedIds.VehicleSwift,
                ActivityId = activityId,
                Amount = new Money(95_000m),
                EventDate = today.AddDays(-40),
                Odometer = 33000,
                Period = IncomePeriods.Daily,
                Description = "Transporte familiar remunerado"
            });

        db.RecurringCosts.AddRange(
            new RecurringCost
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212120001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                Category = "soat",
                EstimatedAmount = new Money(540_000m),
                DueDate = today.AddMonths(2),
                Frequency = "yearly"
            },
            new RecurringCost
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212120002"),
                VehicleId = DemoSeedIds.VehicleSwift,
                Category = "tax",
                EstimatedAmount = new Money(680_000m),
                DueDate = today.AddMonths(4),
                Frequency = "yearly"
            });

        db.Reminders.AddRange(
            new Reminder
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313130001"),
                VehicleId = DemoSeedIds.VehicleSwift,
                ReminderType = "soat",
                DueDate = today.AddMonths(2),
                Status = ReminderStatuses.Pending,
                Channel = "in_app",
                Notes = "Renovar SOAT"
            },
            new Reminder
            {
                Id = Guid.Parse("13131313-1313-1313-1313-131313130002"),
                VehicleId = DemoSeedIds.VehicleSwift,
                ReminderType = "oil",
                DueOdometer = 40000,
                Status = ReminderStatuses.Pending,
                Channel = "in_app",
                Notes = "Próximo cambio de aceite"
            });

        // link attachment related ids
        var soatAttachment = db.Attachments.Local.First(a => a.Id == attachmentSoat);
        soatAttachment.RelatedEntityId = expSoat.Id;
        var oilAttachment = db.Attachments.Local.First(a => a.Id == attachmentOil);
        oilAttachment.RelatedEntityId = expOil.Id;
    }

    private void SeedCbHistory()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0101"),
            DemoSeedIds.VehicleCb,
            DemoSeedIds.CategoryAnnual,
            210_000m,
            today.AddMonths(-6),
            42000,
            "SOAT moto",
            "Sura");

        var expChain = AddExpense(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0102"),
            DemoSeedIds.VehicleCb,
            DemoSeedIds.CategoryMaintenance,
            180_000m,
            today.AddMonths(-3),
            44000,
            "Kit de arrastre",
            "MotoTaller 80");

        var maint = new MaintenanceRecord
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccc0101"),
            ExpenseId = expChain.Id,
            MaintenanceType = "preventive",
            WorkshopName = "MotoTaller 80"
        };
        db.MaintenanceRecords.Add(maint);
        db.MaintenanceItems.Add(new MaintenanceItem
        {
            Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddd0101"),
            MaintenanceRecordId = maint.Id,
            ItemType = "part",
            Description = "Kit cadena/piñón/corona",
            Quantity = 1,
            UnitPrice = new Money(150_000m)
        });

        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0101"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0110"),
            DemoSeedIds.VehicleCb,
            today.AddMonths(-2),
            44500,
            3.2m,
            15_000m,
            true);
        AddFuel(
            Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeee0102"),
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0111"),
            DemoSeedIds.VehicleCb,
            today.AddDays(-10),
            45890,
            3.0m,
            15_200m,
            true);

        db.Reminders.Add(new Reminder
        {
            Id = Guid.Parse("13131313-1313-1313-1313-131313130101"),
            VehicleId = DemoSeedIds.VehicleCb,
            ReminderType = "soat",
            DueDate = today.AddMonths(6),
            Status = ReminderStatuses.Pending,
            Channel = "in_app"
        });

        db.RecurringCosts.Add(new RecurringCost
        {
            Id = Guid.Parse("12121212-1212-1212-1212-121212120101"),
            VehicleId = DemoSeedIds.VehicleCb,
            Category = "soat",
            EstimatedAmount = new Money(220_000m),
            DueDate = today.AddMonths(6),
            Frequency = "yearly"
        });

        db.Attachments.Add(new Attachment
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaa0101"),
            VehicleId = DemoSeedIds.VehicleCb,
            AttachmentType = "document",
            StorageKey = "seed/cb160/soat.pdf",
            ContentType = "application/pdf",
            SizeBytes = 80_000,
            RelatedEntityType = "expense",
            RelatedEntityId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbb0101")
        });
    }

    private void SeedRegulatoryRule()
    {
        db.RegulatoryRules.Add(new RegulatoryRule
        {
            Id = Guid.Parse("14141414-1414-1414-1414-141414140001"),
            RuleType = "pico_y_placa",
            CityId = DemoSeedIds.CityBogota,
            VehicleClassId = DemoSeedIds.ClassAutomobile,
            ServiceTypeId = DemoSeedIds.ServiceParticular,
            ParametersJson = """{"days":{"monday":["1","2"],"tuesday":["3","4"],"wednesday":["5","6"],"thursday":["7","8"],"friday":["9","0"]},"hours":"06:00-21:00"}""",
            ValidFrom = new DateOnly(2026, 1, 1),
            SourceUrl = "https://example.com/pico-placa-bogota",
            SourceHash = "seed-pico-placa-2026",
            ApprovedBy = "seed",
            ApprovedAt = DateTimeOffset.UtcNow.AddDays(-60)
        });
    }

    private Expense AddExpense(
        Guid id,
        Guid vehicleId,
        Guid categoryId,
        decimal amount,
        DateOnly date,
        int odometer,
        string description,
        string? provider,
        Guid? attachmentId = null)
    {
        var expense = new Expense
        {
            Id = id,
            VehicleId = vehicleId,
            CategoryId = categoryId,
            Amount = new Money(amount),
            EventDate = date,
            Odometer = odometer,
            Description = description,
            ProviderName = provider,
            PaymentMethod = "cash",
            AttachmentId = attachmentId
        };
        db.Expenses.Add(expense);
        return expense;
    }

    private void AddFuel(
        Guid fuelId,
        Guid expenseId,
        Guid vehicleId,
        DateOnly date,
        int odometer,
        decimal gallons,
        decimal pricePerGallon,
        bool fullTank)
    {
        var amount = Math.Round(gallons * pricePerGallon, 2);
        db.Expenses.Add(new Expense
        {
            Id = expenseId,
            VehicleId = vehicleId,
            CategoryId = DemoSeedIds.CategoryFuel,
            Amount = new Money(amount),
            EventDate = date,
            Odometer = odometer,
            Description = fullTank ? "Tanqueo lleno" : "Tanqueo parcial",
            ProviderName = "Estación Terpel",
            PaymentMethod = "card"
        });

        db.FuelLogs.Add(new FuelLog
        {
            Id = fuelId,
            VehicleId = vehicleId,
            ExpenseId = expenseId,
            EventDate = date,
            Odometer = odometer,
            Gallons = gallons,
            PricePerGallon = new Money(pricePerGallon),
            IsFullTank = fullTank,
            FuelType = "corriente"
        });
    }
}
