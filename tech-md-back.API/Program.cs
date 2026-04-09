var builder = WebApplication.CreateBuilder(args);

tech_md_back.DataAccess.DbSession.ConnectionString =
  builder.Configuration.GetConnectionString("DefaultConnection");

//добавление сервисов
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

//app.MapGet("/", () => "Hello World!");

app.Run();
