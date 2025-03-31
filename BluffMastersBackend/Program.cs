using BluffMasters;
using BluffMasters.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//Configure logger
builder.Host.UseSerilog((hostingContext, loggerConfiguration) => loggerConfiguration
    .ReadFrom.Configuration(hostingContext.Configuration));
builder.Logging.ClearProviders();

// Frontend CORS
builder.Services.AddCors(o =>
{
    o.AddPolicy("MyPolicy", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowCredentials()
        );
});

builder.Services.AddSignalR();
builder.Services.AddSingleton<UserConnectionService>();
builder.Services.AddSingleton<GameService>();

var app = builder.Build();

//HTTP request pipeline
app.UseCors("MyPolicy");
app.UseHttpsRedirection();
app.MapHub<GameHub>("/gameHub");


app.Run();
