using System.Globalization;
using SateAIs.Core.Api;
using SateAIs.Core.Credentials;

namespace SateAIs.Core.Wording;

/// <summary>What the user reads when a request fails. Same sentences as the QGIS plugin; never the server's text.</summary>
public static class Sentences
{
    public const string InvalidInput = "Please fill in the required fields.";
    public const string ServerUnavailable = "The server is temporarily unavailable. Please try again later.";
    public const string NoNetwork = "No network connection. Please check your internet.";

    public static string ForSubmit(Exception e) => e switch
    {
        AuthNotConfiguredException => "Please register an API key first.",
        InvalidAnalysisRequestException => InvalidInput,
        AuthenticationException => "Invalid API key. Please check your settings.",
        PermissionDeniedException => "This analysis is not enabled for your account. Please request access from the console.",
        InsufficientCreditsException => "Insufficient credits. Please top up in the console.",
        ValidationException => "This request could not be run as written. Check the area and the dates.",
        NotFoundException => "The requested data was not found (no matching scene or polygon). Please adjust the area or date and try again.",
        ConflictException => "The resource is not ready yet. Please wait a moment and try again.",
        PayloadTooLargeException => "The request was too large for the server.",
        RateLimitException => "You already have the maximum number of jobs running. Wait for one to finish, then submit again.",
        MaintenanceException maintenance => Maintenance(maintenance),
        ApiException => ServerUnavailable,
        _ => NoNetwork,
    };

    /// <summary>The estimate can say how far over the area limit the request is; otherwise as a submission.</summary>
    public static string ForEstimate(Exception e)
    {
        if (e is ValidationException validation)
        {
            var reason = Wording.AreaLimitReason(validation.ServerMessage);
            if (reason.Length > 0)
            {
                return reason;
            }
        }
        return ForSubmit(e);
    }

    /// <summary>Why a result could not be put on the map.</summary>
    public static string ForResult(Exception e) => e switch
    {
        AuthNotConfiguredException => "Please register an API key first.",
        AuthenticationException => "Invalid API key. Please check your settings.",
        PermissionDeniedException => "Your account no longer has access to this result.",
        NotFoundException { Code: "GONE" } or NotFoundException { StatusCode: 410 } => "This result has expired and is no longer available.",
        NotFoundException => "Result not found. The job may have been removed on the server.",
        // Not a failure: the job succeeded, the result is just not something a map can show.
        UnsupportedResultFormatException => "This result is not a map layer, so it cannot be opened in ArcGIS Pro. Open it in the console to download it.",
        ConflictException => "The job is not completed yet. Please wait a moment and try again.",
        MaintenanceException maintenance => Maintenance(maintenance),
        ApiException => ServerUnavailable,
        _ => NoNetwork,
    };

    /// <summary>Why the job list could not be fetched.</summary>
    public static string ForSync(Exception e) => e switch
    {
        AuthNotConfiguredException => "Please register an API key first.",
        AuthenticationException => "Invalid API key. Please check your settings.",
        MaintenanceException maintenance => Maintenance(maintenance),
        ApiException => ServerUnavailable,
        _ => NoNetwork,
    };

    public static string ForConnectionTest(Exception e) => e switch
    {
        AuthenticationException => "Invalid API key. Please check the key issued in the console.",
        PermissionDeniedException => "Your account does not have access to this endpoint. Please contact support.",
        NotFoundException => "Could not reach the server. Please try again shortly.",
        MaintenanceException maintenance => Maintenance(maintenance),
        ApiException => "The server is not responding. Please try again in a moment.",
        _ => "No network connection. Please check your internet connection.",
    };

    /// <summary>The API stopped for maintenance while jobs are being tracked.</summary>
    public static string ForTracking(int? retryAfterSeconds) =>
        Wording.MaintenanceLabel(retryAfterSeconds) + " Your jobs are still being tracked.";

    private static string Maintenance(MaintenanceException e) => Wording.MaintenanceLabel(e.RetryAfterSeconds);

    public static string Connected(Account account)
    {
        if (account.Email is { Length: > 0 } email)
        {
            return account.CreditBalance is { } balance
                ? $"Connected as {email} ({balance.ToString("N0", CultureInfo.InvariantCulture)} credits remaining)."
                : $"Connected as {email}.";
        }
        return "Connected.";
    }
}
