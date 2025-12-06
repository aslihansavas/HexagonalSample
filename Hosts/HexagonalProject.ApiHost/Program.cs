using HexagonalSample.Application.DependencyResolvers;
using HexagonalSample.Persistence.DependencyResolvers;
using HexagonalSample.WebApi.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection - Single Responsibility uygulandı
builder.Services.AddDbContextService(builder.Configuration);  // Persistence katmanından
builder.Services.AddRepositoryService();                       // Persistence katmanından
builder.Services.AddUseCaseService();                          // Application katmanından

// Controller assembly'sini tanıt
builder.Services.AddControllers().AddApplicationPart(typeof(CategoryController).Assembly);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
