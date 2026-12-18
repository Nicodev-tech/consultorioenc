using Microsoft.Extensions.Caching.Distributed;
using Npgsql;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);


var connString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Falta ConnectionStrings:Postgres");
builder.Services.AddNpgsqlDataSource(connString);


var redisConn = builder.Configuration["Redis:Connection"]
    ?? throw new InvalidOperationException("Falta Redis:Connection");
builder.Services.AddSingleton<IConnectionMultiplexer>(
    _ => ConnectionMultiplexer.Connect(redisConn));


builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConn;
    options.InstanceName = "MiApi:"; 
});

var app = builder.Build();

// Endpoint de HealthCheck
app.MapGet("/health", async (NpgsqlDataSource db, IConnectionMultiplexer redis) =>
{
    await using var conn = await db.OpenConnectionAsync();
    await conn.CloseAsync();
    var redisOk = redis.IsConnected;

    return Results.Ok(new
    {
        postgres = true,
        redis = redisOk,
        status = "ok"
    });
});


app.Run();