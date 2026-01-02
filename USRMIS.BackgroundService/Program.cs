var configuration = new ConfigurationBuilder()
	.SetBasePath(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location))
	.AddJsonFile("appsettings.json")
	.Build();

IHost host = Host.CreateDefaultBuilder(args)
   .ConfigureServices((hostContext, services) =>
   {
	   services.AddHostedService<BackgroundLoopProcessingService>();
	   services.AddSingleton<IGenericService, GenericService>();
   }).UseWindowsService(options =>
   {
	   options.ServiceName = "CCTPMIS-ECITIZEN Background Service";
   })
   .Build();

await host.RunAsync();
