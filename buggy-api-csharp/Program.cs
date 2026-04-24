using buggy_api_csharp.Contracts;
using buggy_api_csharp.Services;

const int RequestTimeoutSeconds = 15;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<FrequencyService>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    // РИСК БАГА: переопределение RequestAborted может нарушить ожидания нижележащих middleware/компонентов.
    using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(RequestTimeoutSeconds));
    using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, timeoutCts.Token);
    context.RequestAborted = linkedCts.Token;

    try
    {
        await next(context);
    }
    catch (OperationCanceledException) when (timeoutCts.IsCancellationRequested)
    {
        context.Response.StatusCode = StatusCodes.Status504GatewayTimeout;
        await context.Response.WriteAsJsonAsync(new { detail = $"Request timeout after {RequestTimeoutSeconds}s" });
    }
});

app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/fuel", (FuelRequest request) =>
{
    var fuel = FuelService.CalculateTotalFuel(request.Mass, request.Recursive);
    return Results.Ok(new FuelResponse(request.Mass, fuel, request.Recursive));
});

app.MapPost("/count-paths", (PathsRequest request) =>
{
    var paths = PathsService.CountPaths(request.Adapters);
    return Results.Ok(new PathsResponse(request.Adapters.Count, paths));
});

app.MapPost("/frequency", async (FrequencyRequest request, FrequencyService frequencyService) =>
{
    var (frequency, firstRepeat) = await frequencyService.ApplyChange(request.Delta);
    return Results.Ok(new FrequencyResponse(frequency, firstRepeat));
});

app.MapGet("/frequency", (FrequencyService frequencyService) =>
{
    var state = frequencyService.GetState();
    return Results.Ok(new FrequencyStateResponse(state.Frequency, state.SeenCount, state.FirstRepeat));
});

app.MapPost("/frequency/reset", (FrequencyService frequencyService) =>
{
    frequencyService.ResetState();
    return Results.Ok(new { status = "frequency reset" });
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
