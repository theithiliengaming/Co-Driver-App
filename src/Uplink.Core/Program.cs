using System.Text.Json.Serialization;
using Uplink.Core;
using Uplink.Core.Api;
using Uplink.Core.Broker;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Standings;

var builder = WebApplication.CreateBuilder(args);

var options = builder.Configuration.GetSection("Core").Get<CoreOptions>() ?? new CoreOptions();
Directory.CreateDirectory(options.PathIn());

builder.Services.AddSingleton(options);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<CertificateStore>();
builder.Services.AddSingleton(sp => new RacerRegistry(options, () => sp.GetRequiredService<CertificateStore>().Fingerprint));
builder.Services.AddSingleton<LobbyStore>();
builder.Services.AddSingleton<MapLibrary>();
builder.Services.AddSingleton<ResultStore>();
builder.Services.AddSingleton<EventStore>();
builder.Services.AddSingleton<CoreHub>();
builder.Services.AddSingleton<LiveFeed>();
builder.Services.AddSingleton<BrokerHost>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<BrokerHost>());
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(cors => cors.AddDefaultPolicy(p => p.WithOrigins(options.CorsOrigins).AllowAnyHeader().WithMethods("GET")));

var app = builder.Build();
app.UseCors();
WebsiteApi.Map(app);
app.Services.GetRequiredService<LiveFeed>(); // subscribe to frames from the start

if (string.IsNullOrEmpty(options.AdminApiKey))
	app.Logger.LogWarning("Core:AdminApiKey is empty - the website cannot register racers until it is set.");

app.Run();
