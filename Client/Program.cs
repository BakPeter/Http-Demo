using Client;
using Client.Users.Services;
using Microsoft.Extensions.DependencyInjection;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddOptions<UserImporterOptions>()
    .Bind(builder.Configuration.GetSection(UserImporterOptions.SectionName));

builder.Services.AddHttpClient<IUserImporter, HttpUserImporter>((sp, http) =>
{
    var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<UserImporterOptions>>().Value;
    http.BaseAddress = new Uri(options.BaseAddress);
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
