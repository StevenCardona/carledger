namespace CarLedger.Infrastructure.Ai;

/// <summary>
/// One image sent to the model: a photo, or one rendered page of a PDF.
/// <paramref name="MediaType"/> is for example <c>image/jpeg</c> or <c>image/png</c>.
/// </summary>
public sealed record AiImage(byte[] Bytes, string MediaType);
