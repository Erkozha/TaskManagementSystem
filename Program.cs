using TaskService.Repositories;
using TaskService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();
builder.Services.AddLogging(config =>
{
    config.AddConsole();
    config.AddDebug();
});

var app = builder.Build();

// Исправлено: добавлен if
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Добавляем тестовые данные
using (var scope = app.Services.CreateScope())
{
    var repository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
    repository.Add(new BugReportTask("Критическая ошибка входа", "High"));
    repository.Add(new BugReportTask("Незначительная ошибка интерфейса", "Low"));
    repository.Add(new FeatureRequestTask("Добавить темную тему", 40));
    repository.Add(new FeatureRequestTask("Экспорт в PDF", 20));
    repository.Add(new BugReportTask("Проблема с производительностью", "High"));
    repository.Add(new FeatureRequestTask("Интеграция с Telegram", 60));
}

app.Run();