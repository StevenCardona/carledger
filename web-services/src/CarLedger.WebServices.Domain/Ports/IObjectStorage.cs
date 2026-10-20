namespace CarLedger.WebServices.Domain.Ports;

/// <summary>
/// Binary object storage behind a provider chosen at startup (local, Azure, or AWS).
/// </summary>
public interface IObjectStorage
{
    /// <summary>Uploads the stream to the configured provider under <paramref name="storageKey"/>.</summary>
    Task PutAsync(
        string storageKey,
        Stream content,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the object if present. Missing objects are treated as success (MVP soft-delete policy).
    /// </summary>
    Task DeleteAsync(string storageKey, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a short-lived URL that can be used to read the object.
    /// Local provider returns an API content URL with a signed token; cloud providers return a signed blob URL.
    /// </summary>
    Task<string> CreateReadUrlAsync(
        ObjectReadUrlRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a read stream for the object (used by the local content endpoint).
    /// Returns null when the object does not exist.
    /// </summary>
    Task<Stream?> OpenReadAsync(string storageKey, CancellationToken cancellationToken = default);
}
