using ConditionalRegistrationServicesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// my condition is If app is in development then OfflineGift else OnlineGift
builder.Services.AddSingleton<IGiftService>(x =>
{
    var env = x.GetRequiredService<IWebHostEnvironment>();
    var config = x.GetRequiredService<IConfiguration>();

    if (env.IsDevelopment())
    {
        var sandboxKey = config["Settings:Message-API-Key"];
        return new OfflineGiftService(sandboxKey);
    }

    var prodKey = config["Settings:Message-API-Key"];
    return new OnlineGiftService(prodKey);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();