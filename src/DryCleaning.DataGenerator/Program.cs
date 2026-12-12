using DryCleaning.DataGenerator;
using DryCleaning.ServiceDefaults;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHttpClient("drycleaning-api", client =>
{
    client.BaseAddress = new Uri("https+http://drycleaning-api");
});

builder.Services.AddHostedService<GeneratorWorker>();

var host = builder.Build();
host.Run();