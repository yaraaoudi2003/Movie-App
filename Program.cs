using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MovieProject.Repository;
using MyMoviesApi.Repositories;
using System.Data;
using System.Text;
using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

// ≈⁄œ«œ CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy(name: MyAllowSpecificOrigins,
		policy =>
		{
			policy.AllowAnyOrigin()
				  .AllowAnyMethod()
				  .AllowAnyHeader();
		});
});
builder.Services.AddHttpContextAccessor();

// Ã·» «·‹ ConnectionString „‰ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//  ”ÃÌ· IDbConnection Õ Ï Ì „ Õﬁ‰Â ›Ì «·‹ Repositories
builder.Services.AddScoped<IDbConnection>(sp =>
	new SqlConnection(connectionString));

//  ”ÃÌ· «·‹ Repositories
builder.Services.AddScoped<IProfileRepository>(provider =>
	new ProfileRepository(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IMovieRepository, SqlMovieRepository>();
builder.Services.AddScoped<ISnackRepository, SqlSnackRepository>();
builder.Services.AddScoped<IVendorRepository, SqlVendorRepository>();
builder.Services.AddScoped<IReservationRepository, SqlReservationRepository>();
builder.Services.AddScoped<IPaymentRepository, SqlPaymentRepository>();
builder.Services.AddScoped<IPaymentService, StripePaymentService>();



//  ”ÃÌ· «·Œœ„« 
builder.Services.AddScoped<FileService>();

// ≈⁄œ«œ «·‹ JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		var jwtSettings = builder.Configuration.GetSection("JwtSettings");
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = jwtSettings["Issuer"],
			ValidAudience = jwtSettings["Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]))
		};
	});

builder.Services.AddAuthorization();

builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
	var webRootPath = app.Environment.WebRootPath;
	if (string.IsNullOrEmpty(webRootPath))
	{
		app.Environment.WebRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
	}

	await next();
});
app.UseStaticFiles();

//  — Ì» «·‹ Middleware „Â„
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();

app.MapControllers();

app.Run();
