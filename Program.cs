
using Serilog;
using Serilog.Events;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override(
        "Microsoft", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(
        outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] " +
        "{Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        "logs/fixit-api-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 30,
        outputTemplate:
        "{Timestamp:yyyy-MM-dd HH:mm:ss} " +
        "[{Level:u3}] {Message:lj} " +
        "{Properties:j}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting FixIt Service API");

    var builder = WebApplication.CreateBuilder(args);

    // Register Serilog
    builder.Host.UseSerilog();

    // Register API controllers
    builder.Services.AddControllers();

    // Register Swagger
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    // Log incoming HTTP requests
    app.UseSerilogRequestLogging();

    // Enable Swagger for development
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseAuthorization();

    app.MapControllers();

    Log.Information(
        "FixIt Service API started successfully");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "FixIt Service API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

