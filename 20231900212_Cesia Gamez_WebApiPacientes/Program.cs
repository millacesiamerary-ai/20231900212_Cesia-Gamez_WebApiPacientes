var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


// Singleton
builder.Services.AddSingleton<PacienteDomainService>();
builder.Services.AddSingleton<PacienteAppService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    
}

app.UseAuthorization();
app.MapControllers();
app.Run();