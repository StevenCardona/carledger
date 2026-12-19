using CarLedger.WebServices.Domain.Entities.Identity;

namespace CarLedger.WebServices.Application.Users.Models;

internal static class UserProfileMapper
{
    public static UserProfileOutput ToOutput(User user) =>
        new()
        {
            Id = user.Id,
            ClerkUserId = user.ClerkUserId,
            DisplayName = user.DisplayName,
            Email = user.Email,
            Phone = user.Phone,
            CountryCode = user.CountryCode,
            CityId = user.CityId,
            DataConsentGranted = user.DataConsentGranted,
            DataConsentGrantedAt = user.DataConsentGrantedAt,
            ConsentVersion = user.ConsentVersion,
            ConsentAggregateAt = user.ConsentAggregateAt,
            ProfileComplete = user.IsProfileComplete()
        };
}
