using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using Microsoft.EntityFrameworkCore;

namespace CarLedger.WebServices.Persistence.Identity;

/// <summary>
/// Race-safe user ensure (ON CONFLICT) and soft-delete re-entry (F1-04, F1-05, F1-03).
/// </summary>
public sealed class DomainUserStore(CoreDbContext dbContext) : IDomainUserStore
{
    public Task<User?> FindByClerkUserIdIncludingDeletedAsync(
        string clerkUserId,
        CancellationToken cancellationToken = default) =>
        dbContext.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(user => user.ClerkUserId == clerkUserId, cancellationToken);

    public async Task<User> EnsureAsync(
        string clerkUserId,
        string? email,
        string? displayName,
        CancellationToken cancellationToken = default)
    {
        var existing = await FindByClerkUserIdIncludingDeletedAsync(clerkUserId, cancellationToken);
        if (existing is not null)
        {
            if (existing.DeletedAt is not null)
            {
                ReactivateForReentry(existing, email, displayName);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return existing;
        }

        var id = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        var normalizedEmail = NormalizeOptional(email);
        var normalizedName = NormalizeOptional(displayName);

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"""
             INSERT INTO core.users (
                 id, clerk_user_id, email, display_name, country_code,
                 data_consent_granted, created_at, updated_at)
             VALUES (
                 {id}, {clerkUserId}, {normalizedEmail}, {normalizedName}, {"CO"},
                 {false}, {now}, {now})
             ON CONFLICT (clerk_user_id) DO NOTHING
             """,
            cancellationToken);

        var ensured = await FindByClerkUserIdIncludingDeletedAsync(clerkUserId, cancellationToken);
        if (ensured is null)
        {
            throw new InvalidOperationException(
                $"Failed to ensure domain user for Clerk subject '{clerkUserId}'.");
        }

        if (ensured.DeletedAt is not null)
        {
            ReactivateForReentry(ensured, email, displayName);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return ensured;
    }

    public async Task<User?> SyncProfileAsync(
        string clerkUserId,
        string? email,
        string? displayName,
        CancellationToken cancellationToken = default)
    {
        var user = await FindByClerkUserIdIncludingDeletedAsync(clerkUserId, cancellationToken);
        if (user is null || user.DeletedAt is not null)
        {
            return user;
        }

        ApplyOptionalProfileHints(user, email, displayName);
        if (dbContext.Entry(user).State == EntityState.Modified)
        {
            user.UpdatedAt = DateTimeOffset.UtcNow;
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return user;
    }

    public async Task SoftDeleteByClerkUserIdAsync(
        string clerkUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await FindByClerkUserIdIncludingDeletedAsync(clerkUserId, cancellationToken);
        if (user is null || user.DeletedAt is not null)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var today = DateOnly.FromDateTime(now.UtcDateTime);

        user.DeletedAt = now;
        user.UpdatedAt = now;

        var activeOwnerships = await dbContext.VehicleOwnerships
            .IgnoreQueryFilters()
            .Where(ownership =>
                ownership.UserId == user.Id
                && ownership.EndedOn == null
                && ownership.DeletedAt == null)
            .ToListAsync(cancellationToken);

        var ownedVehicleIds = activeOwnerships
            .Select(ownership => ownership.VehicleId)
            .Distinct()
            .ToArray();

        foreach (var ownership in activeOwnerships)
        {
            ownership.EndedOn = today;
            ownership.UpdatedAt = now;
        }

        var members = await dbContext.VehicleMembers
            .IgnoreQueryFilters()
            .Where(member =>
                member.UserId == user.Id
                && member.DeletedAt == null
                && member.Status == VehicleMemberStatuses.Active)
            .ToListAsync(cancellationToken);

        foreach (var member in members)
        {
            member.Status = VehicleMemberStatuses.Revoked;
            member.RevokedAt = now;
            member.UpdatedAt = now;
        }

        foreach (var vehicleId in ownedVehicleIds)
        {
            var otherActiveOwners = await dbContext.VehicleOwnerships
                .IgnoreQueryFilters()
                .CountAsync(
                    ownership =>
                        ownership.VehicleId == vehicleId
                        && ownership.UserId != user.Id
                        && ownership.EndedOn == null
                        && ownership.DeletedAt == null,
                    cancellationToken);

            if (otherActiveOwners > 0)
            {
                continue;
            }

            var vehicle = await dbContext.Vehicles
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    item => item.Id == vehicleId && item.DeletedAt == null,
                    cancellationToken);
            if (vehicle is null || vehicle.Status == VehicleStatuses.Inactive)
            {
                continue;
            }

            vehicle.Status = VehicleStatuses.Inactive;
            vehicle.UpdatedAt = now;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static void ReactivateForReentry(User user, string? email, string? displayName)
    {
        user.DeletedAt = null;
        user.CityId = null;
        user.Phone = null;
        user.DataConsentGranted = false;
        user.DataConsentGrantedAt = null;
        user.ConsentVersion = null;
        user.ConsentAggregateAt = null;
        user.UpdatedAt = DateTimeOffset.UtcNow;
        ApplyOptionalProfileHints(user, email, displayName);
    }

    private static void ApplyOptionalProfileHints(User user, string? email, string? displayName)
    {
        if (!string.IsNullOrWhiteSpace(email))
        {
            user.Email = email.Trim();
        }

        if (!string.IsNullOrWhiteSpace(displayName))
        {
            user.DisplayName = displayName.Trim();
        }
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
