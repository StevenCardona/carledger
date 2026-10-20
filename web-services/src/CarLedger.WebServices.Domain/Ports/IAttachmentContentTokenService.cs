namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Short-lived tokens for the local-provider content endpoint (disk has no signed blob URLs).
/// </summary>
public interface IAttachmentContentTokenService
{
    /// <summary>Creates a token valid for <paramref name="ttl"/> that grants read access to the attachment.</summary>
    string CreateToken(Guid attachmentId, TimeSpan ttl);

    /// <summary>Returns true when the token is valid for the attachment and has not expired.</summary>
    bool TryValidate(string token, Guid attachmentId);
}
