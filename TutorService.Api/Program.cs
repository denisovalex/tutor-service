using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TutorService.Application.Services;
using TutorService.Domain.RepositoryInterfaces;
using TutorService.Infrastructure;
using TutorService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// DbContext (Postgres)
builder.Services.AddDbContext<TutorServiceDbContext>(options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<TutorServiceUser, IdentityRole<int>>(options =>
{
	options.Password.RequiredLength = 6;
	options.Password.RequireNonAlphanumeric = false;
	options.Password.RequireUppercase = false;
})
	.AddEntityFrameworkStores<TutorServiceDbContext>()
	.AddDefaultTokenProviders();

// Добавляем аутентификацию через JWT (подробно на шаге 3)
builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = builder.Configuration["Jwt:Issuer"],
		ValidAudience = builder.Configuration["Jwt:Audience"],
		IssuerSigningKey = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
	};
});

// Регистрируем репозитории
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IPlannedLessonRepository, PlannedLessonRepository>();
builder.Services.AddScoped<ICompletedLessonRepository, CompletedLessonRepository>();

// Регистрируем сервисы приложения
builder.Services.AddScoped<StudentService>();
builder.Services.AddScoped<PlannedLessonService>();
builder.Services.AddScoped<CompletedLessonService>();

// Добавляем контроллеры и Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = Microsoft.OpenApi.Models.ParameterLocation.Header,
		Description = "Введите JWT токен с префиксом Bearer"
	});

	c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
	{
		{
			new Microsoft.OpenApi.Models.OpenApiSecurityScheme
			{
				Reference = new Microsoft.OpenApi.Models.OpenApiReference
				{
					Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
					Id = "Bearer"
				}
			},
			new string[] { }
		}
	});
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// порядок важен:
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
