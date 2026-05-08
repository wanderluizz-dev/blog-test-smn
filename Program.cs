// Importação de namespaces
using Microsoft.EntityFrameworkCore;
using BlogTestSmn.Data;


//---------- Criação do builder para configurar a aplicação (Trecho criado automaticamente pelo template do ASP.NET Core) -----------//
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//----------------------------------------------------------------------------------------------------------------------------------//

// Adiciona os serviços necessários para o funcionamento do ASP.NET Core, como controladores e o DbContext
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
   options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")
));

var app = builder.Build();

// Habilita o middleware do Swagger para gerar a documentação da API e o Swagger UI para visualizar e testar os endpoints da API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection(); // Redireciona todas as requisições HTTP para HTTPS
app.UseAuthorization(); // Habilita a autorização (protege rotas específicas)
app.MapControllers(); // Mapeia os controladores para as rotas

// Executa automaticamente as migrations ao iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();