using System.Text;
using System.Text.Json;
using CarLedger.WebServices.Application.Users.UseCases.ProcessClerkWebhook;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Ports;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Api.V1.Webhooks;

/// <summary>Clerk user lifecycle webhook (Svix signature, F1-03).</summary>
[ApiController]
[AllowAnonymous]
[Route("api/v1/webhooks")]
public sealed class ClerkWebhookController(
    IClerkWebhookSignatureVerifier signatureVerifier,
    IProcessClerkWebhookUseCase processWebhook) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    /// <summary>Accepts user.created / user.updated / user.deleted from Clerk.</summary>
    [HttpPost("clerk")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Post(CancellationToken cancellationToken)
    {
        Request.EnableBuffering();
        using var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true);
        var bodyText = await reader.ReadToEndAsync(cancellationToken);
        Request.Body.Position = 0;
        var bodyBytes = Encoding.UTF8.GetBytes(bodyText);

        var svixId = Request.Headers["svix-id"].ToString();
        var svixTimestamp = Request.Headers["svix-timestamp"].ToString();
        var svixSignature = Request.Headers["svix-signature"].ToString();

        if (!signatureVerifier.TryVerify(svixId, svixTimestamp, svixSignature, bodyBytes))
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("WEBHOOK_SIGNATURE_INVALID", "Firma Svix inválida.")));
        }

        ClerkWebhookEnvelope? envelope;
        try
        {
            envelope = JsonSerializer.Deserialize<ClerkWebhookEnvelope>(bodyText, JsonOptions);
        }
        catch (JsonException)
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("WEBHOOK_BODY_INVALID", "Cuerpo del webhook inválido.")));
        }

        if (envelope is null || string.IsNullOrWhiteSpace(envelope.Type))
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("WEBHOOK_BODY_INVALID", "Cuerpo del webhook inválido.")));
        }

        // Ignore unsupported event types with 200 so Clerk does not retry forever.
        if (envelope.Type is not ("user.created" or "user.updated" or "user.deleted"))
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Success(new { ignored = true, type = envelope.Type }));
        }

        var clerkUserId = envelope.Data?.Id;
        if (string.IsNullOrWhiteSpace(clerkUserId))
        {
            return ResultHttpMapper.ToActionResult(
                Result<object>.Failure(
                    ResultStatus.ValidationError,
                    new Message("CLERK_USER_ID_REQUIRED", "data.id de Clerk es obligatorio.")));
        }

        var result = await processWebhook.ExecuteAsync(
            new ProcessClerkWebhookInput
            {
                EventType = envelope.Type,
                ClerkUserId = clerkUserId,
                Email = ResolveEmail(envelope.Data),
                DisplayName = ResolveDisplayName(envelope.Data)
            },
            cancellationToken);

        return ResultHttpMapper.ToActionResult(result);
    }

    private static string? ResolveEmail(ClerkUserPayload? data)
    {
        if (data?.EmailAddresses is { Count: > 0 } emails)
        {
            var primary = data.PrimaryEmailAddressId;
            var match = emails.FirstOrDefault(item => item.Id == primary)
                        ?? emails[0];
            return match.EmailAddress;
        }

        return null;
    }

    private static string? ResolveDisplayName(ClerkUserPayload? data)
    {
        var parts = new[] { data?.FirstName, data?.LastName }
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(part => part!.Trim());
        var joined = string.Join(' ', parts);
        return string.IsNullOrWhiteSpace(joined) ? data?.Username : joined;
    }

    private sealed class ClerkWebhookEnvelope
    {
        public string? Type { get; set; }

        public ClerkUserPayload? Data { get; set; }
    }

    private sealed class ClerkUserPayload
    {
        public string? Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? Username { get; set; }

        public string? PrimaryEmailAddressId { get; set; }

        public List<ClerkEmailAddress>? EmailAddresses { get; set; }
    }

    private sealed class ClerkEmailAddress
    {
        public string? Id { get; set; }

        public string? EmailAddress { get; set; }
    }
}
