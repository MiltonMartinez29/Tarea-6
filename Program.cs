using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DiLifetimesDemo.Services;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddTransient<ITransientService,TransientService>();
builder.Services.AddScoped<IScopedService,ScopedService>();
builder.Services.AddSingleton<ISingletonService,SingletonService>();
var app=builder.Build();
if(app.Environment.IsDevelopment()){
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.Run();