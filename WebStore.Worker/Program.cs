using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebStore.Worker.BackgroundJobs;
using WebStore.Worker.Messaging;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<RabbitMqOptions>(
    builder.Configuration.GetSection(RabbitMqOptions.SectionName));

builder.Services.AddSingleton<RabbitMqMessagePublisher>();
builder.Services.AddHostedService<HangfireHostedService>();
builder.Services.AddHostedService<RabbitMqConsumerService>();
builder.Services.AddHostedService<StartupMessageService>();

await builder.Build().RunAsync();
