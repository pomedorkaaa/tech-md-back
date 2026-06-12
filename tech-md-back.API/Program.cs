using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using tech_md_back.API.Hubs;
using tech_md_back.BusinessLogic.Mapping;
using tech_md_back.BusinessLogic.Interface;
using tech_md_back.BusinessLogic.Functions.Auth;
using tech_md_back.BusinessLogic.Functions.Company;
using tech_md_back.BusinessLogic.Functions.Job;
using tech_md_back.BusinessLogic.Functions.Task;
using tech_md_back.BusinessLogic.Functions.Application;
using tech_md_back.BusinessLogic.Functions.Conversation;
using tech_md_back.BusinessLogic.Functions.Message;
using tech_md_back.BusinessLogic.Functions.TestResult;
using tech_md_back.BusinessLogic.Functions.SavedSnippet;
using tech_md_back.BusinessLogic.Functions.ActivityLog;
using tech_md_back.BusinessLogic.Functions.Notification;
using tech_md_back.BusinessLogic.Functions.Admin;
using tech_md_back.BusinessLogic.Functions.Sandbox;
using tech_md_back.BusinessLogic.Structure;
using tech_md_back.DataAccess.Context;
using tech_md_back.DataAccess.Repositories;
using tech_md_back.Domain.Entities;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning)));

// Repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IConversationRepository, ConversationRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<ITestResultRepository, TestResultRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
// Services (Action / Flow)
builder.Services.AddScoped<IUserAction, UserFlow>();
builder.Services.AddScoped<ICompanyAction, CompanyFlow>();
builder.Services.AddScoped<IJobAction, JobFlow>();
builder.Services.AddScoped<ITaskAction, TaskFlow>();
builder.Services.AddScoped<IApplicationAction, ApplicationFlow>();
builder.Services.AddScoped<IConversationAction, ConversationFlow>();
builder.Services.AddScoped<IMessageAction, MessageFlow>();
builder.Services.AddScoped<ITestResultAction, TestResultFlow>();
builder.Services.AddScoped<ISavedSnippetAction, SavedSnippetFlow>();
builder.Services.AddScoped<IActivityLogAction, ActivityLogFlow>();
builder.Services.AddScoped<IEmailAction, EmailFlow>();
builder.Services.AddScoped<INotificationAction, NotificationFlow>();
builder.Services.AddScoped<IAdminAction, AdminFlow>();
builder.Services.AddScoped<ICodeRunnerAction, CodeRunnerFlow>();
builder.Services.AddScoped<IOAuthAction, OAuthFlow>();

// Auth options
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

// Email and OAuth options
builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
builder.Services.Configure<OAuthOptions>(builder.Configuration.GetSection("OAuth"));
builder.Services.AddHttpClient();

// AutoMapper
builder.Services.AddAutoMapper(_ => { }, typeof(UserProfile).Assembly);

// Authentication
var jwtSection = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwtSection["Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddSignalR();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v2.0", new Microsoft.OpenApi.OpenApiInfo { Title = "tech-md-back.API", Version = "v2.0" });
    c.UseInlineDefinitionsForEnums();
    c.UseAllOfToExtendReferenceSchemas();

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    c.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
    {
        [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
    });
});

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins(allowedOrigins ?? Array.Empty<string>())
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
        });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (app.Environment.IsDevelopment())
    {
        // In Development: if migration fails (schema mismatch), recreate DB from scratch
        try
        {
            db.Database.Migrate();
        }
        catch (Microsoft.Data.SqlClient.SqlException)
        {
            db.Database.EnsureDeleted();
            db.Database.Migrate();
        }
    }
    else
    {
        db.Database.Migrate();
    }

    // Seed default admin user
    if (!db.Users.Any(u => u.Role == tech_md_back.Domain.Enums.UserRole.Admin))
    {
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        db.Users.Add(new User
        {
            Username = "admin",
            Email = "admin@techmoldova.md",
            Password = hasher.Hash("Admin123!"),
            Role = tech_md_back.Domain.Enums.UserRole.Admin,
            Verified = true,
            RegisteredOn = DateTime.UtcNow
        });
        db.SaveChanges();
    }

    // Seed sandbox challenges (English-only canonical copy).
    tech_md_back.DataAccess.Repositories.SandboxTaskSeeder.Seed(db);

    // Seed companies, jobs, and tasks (Russian-language demo copy).
    tech_md_back.DataAccess.Repositories.DatabaseSeeder.Seed(db);
}

app.UseCors("AllowReactApp");

app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        var exceptionHandlerFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
        if (exceptionHandlerFeature == null) return;

        var ex = exceptionHandlerFeature.Error;
        var statusCode = ex switch
        {
            ArgumentException => StatusCodes.Status400BadRequest,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            DbUpdateException => StatusCodes.Status400BadRequest,
            AutoMapper.AutoMapperMappingException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        context.Response.StatusCode = statusCode;

        var response = new
        {
            Message = statusCode == 400 ? "Bad request" : "An unexpected error occurred",
            Detail = ex.InnerException?.Message ?? ex.Message
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v2.0/swagger.json", "tech-md-back.API v2.0"));
}
else
{
    // HTTPS redirection breaks CORS preflight (browsers don't follow redirects on OPTIONS),
    // so enable it only outside of local development.
    app.UseHttpsRedirection();
}

// Authentication BEFORE Authorization (order matters!)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
