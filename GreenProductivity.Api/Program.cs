var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Наш эндпоинт, который будет отвечать при заходе на сервер
app.MapGet("/", () => $"Привет! Это серверная часть Green Productivity. ID контейнера: {Guid.NewGuid()}");

app.Run();