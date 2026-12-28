var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run();

// Visible para WebApplicationFactory en las pruebas.
public partial class Program;
