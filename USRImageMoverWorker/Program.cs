using USRImageMoverWorker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        // default config already loads appsettings.json
    })
    .ConfigureServices((context, services) =>
    {
        services.Configure<ImageWorkerSettings>(context.Configuration.GetSection("ImageWorkerSettings"));
        services.AddHostedService<Worker>();
    })
    .Build();

await host.RunAsync();
