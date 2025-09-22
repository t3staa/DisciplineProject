using DisciplineProject.Data;
using DisciplineProject.Services.Task;
using DisciplineProject.Services.User;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Pegar string de conexão do appsettings.json e passar para o AppDbContext
builder.Services.AddDbContext<AppDbContext>(options =>
{   // Aqui eu disse que estava utilizando o Postgres e pegando de Configuration (appsettings.json) a minha string de conexão
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Informando que a implementação dos metodos da interface estarão em services
builder.Services.AddScoped<IUserInterface, UserService>();
builder.Services.AddScoped<ITaskInterface, TaskService>();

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
