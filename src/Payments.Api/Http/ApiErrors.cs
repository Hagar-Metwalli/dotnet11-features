namespace Payments.Api.Http;

/// <summary>The shape of every error this API returns.</summary>
public static class ApiErrors
{
    // Clients should depend on the code. The title and detail are for people and may change.
    public static IResult Problem(int status, string code, string title, string detail) =>
        Results.Problem(
            statusCode: status,
            title: title,
            detail: detail,
            extensions: new Dictionary<string, object?> { ["code"] = code });
}
