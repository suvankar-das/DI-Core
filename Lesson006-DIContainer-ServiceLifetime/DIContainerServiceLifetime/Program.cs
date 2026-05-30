using DIContainerServiceLifetime.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//adding swagger starts===
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// adding swagger ends ==

builder.Services.AddTransient<IGiftService,GiftService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();