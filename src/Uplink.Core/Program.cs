using System.Text.Json.Serialization;
using Uplink.Core;
using Uplink.Core.Api;
using Uplink.Core.Broadcast;
using Uplink.Core.Broker;
using Uplink.Core.Discord;
using Uplink.Core.Events;
using Uplink.Core.Lobbies;
using Uplink.Core.Maps;
using Uplink.Core.Racers;
using Uplink.Core.Sheets;
using Uplink.Core.Standings;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
	Args = args,
	WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot") // the stream overlays, next to the dll
});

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
builder.Services.AddSingleton<CoordinatorKeyStore>();
builder.Services.AddSingleton<Uplink.Core.Racers.TeamStore>();
builder.Services.AddSingleton<Uplink.Core.Support.SupportStore>();
builder.Services.AddSingleton<Uplink.Core.Industry.IndustryStore>();
builder.Services.AddSingleton<Uplink.Core.News.NewsStore>();
builder.Services.AddSingleton<Uplink.Core.Community.CommunityStore>();
builder.Services.AddSingleton<EventFiles>();
builder.Services.AddSingleton<CoreHub>();
builder.Services.AddSingleton<LiveFeed>();
builder.Services.AddSingleton<BrokerHost>();
builder.Services.AddSingleton<BroadcastService>();
builder.Services.AddSingleton(sp => new SheetsSync(options, sp.GetRequiredService<RacerRegistry>(), sp.GetRequiredService<EventStore>(),
	sp.GetRequiredService<ResultStore>(), sp.GetRequiredService<MapLibrary>(), sp.GetRequiredService<ILogger<SheetsSync>>()));
builder.Services.AddHostedService(sp => sp.GetRequiredService<SheetsSync>());
builder.Services.AddSingleton(sp => new DiscordNotifier.MapsFacade(id => id is { } m ? sp.GetRequiredService<MapLibrary>().Find(m)?.Map.Name : null));
builder.Services.AddSingleton<DiscordNotifier>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<DiscordNotifier>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<BroadcastService>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<BrokerHost>());
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// The public API is read-only data, so "*" (any website, Wix embeds included) is allowed; admin calls need the key anyway.
builder.Services.AddCors(cors => cors.AddDefaultPolicy(p =>
{
	if (options.CorsOrigins.Length == 0 || options.CorsOrigins.Contains("*")) p.AllowAnyOrigin(); else p.WithOrigins(options.CorsOrigins);
	p.AllowAnyHeader().WithMethods("GET");
}));

var app = builder.Build();
app.UseCors();
app.UseDefaultFiles();
// wwwroot: the stream overlays (/overlay/) and the app downloads. v2.0: the Linux downloads too, whose types
// ASP.NET doesn't know by itself (it serves only known types).
var downloadTypes = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
downloadTypes.Mappings[".AppImage"] = "application/vnd.appimage";
downloadTypes.Mappings[".gz"] = "application/gzip";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = downloadTypes });
WebsiteApi.Map(app);
app.Services.GetRequiredService<LiveFeed>(); // subscribe to frames from the start

if (string.IsNullOrEmpty(options.AdminApiKey))
	app.Logger.LogWarning("Core:AdminApiKey is empty - the website cannot register racers until it is set.");

app.Run();
