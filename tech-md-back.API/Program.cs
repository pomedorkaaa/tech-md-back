using Microsoft.EntityFrameworkCore;
using tech_md_back.BusinessLogic.Mapping;
using tech_md_back.BusinessLogic.Services;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<IConversationService, ConversationService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<ITestResultService, TestResultService>();
builder.Services.AddScoped<ISavedSnippetService, SavedSnippetService>();
builder.Services.AddScoped<IActivityLogService, ActivityLogService>();

builder.Services.AddAutoMapper(_ => { }, typeof(UserProfile).Assembly);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1.3", new Microsoft.OpenApi.OpenApiInfo { Title = "tech-md-back.API", Version = "v1.3" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1.3/swagger.json", "tech-md-back.API v1.3"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
