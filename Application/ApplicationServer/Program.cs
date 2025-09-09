using SinchMessagingAPISdk.Core;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapPost("/webhooks", async (HttpRequest request) =>
{
    var payload = await new StreamReader(request.Body).ReadToEndAsync();
    if (!request.Headers.TryGetValue("Authorization", out var authHeader))
    {
        return Results.Unauthorized();
    }

    var isValid = WebhookValidator.ValidateSignature(payload, authHeader!, "mySecret");
    if (!isValid)
    {
        return Results.Unauthorized();
    }

    Console.WriteLine("Webhook reçu :");
    Console.WriteLine(payload);

    return Results.Ok();
});

app.Run("http://localhost:3010");
