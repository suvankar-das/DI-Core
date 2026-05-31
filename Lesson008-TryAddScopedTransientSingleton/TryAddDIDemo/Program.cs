using Microsoft.Extensions.DependencyInjection.Extensions;
using TryAddDIDemo.Services;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add services to the container.
builder.Services.TryAddKeyedScoped<INotification,EmailNotification>("EmailNotification");
builder.Services.TryAddKeyedScoped<INotification,PhoneNotification>("PhoneNotification");


var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();