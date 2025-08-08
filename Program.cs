using MeuTodo.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); 
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=meubanco.db"));

var app = builder.Build();

app.MapControllers(); 


app.MapGet("/", () => "Hello World!");

app.Run();