using AeroTool_API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CORS Policy Setup (NEW) ---
builder.Services.AddCors(options =>
{
    // Defines a policy named 'AngularClient'
    options.AddPolicy("AngularClient", cfg =>
    {
        // Allows requests originating from the Angular development port
        cfg.WithOrigins("http://localhost:4200")
           // Allows any header to be sent
           .AllowAnyHeader()
           // Allows GET, POST, PUT, DELETE, etc. requests
           .AllowAnyMethod();
    });
});
// ----------------------------------

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- 2. Database & Repository Setup ---
// BEST PRACTICE:Configure DbContext using the ConnectionString section
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString)
);

// Register the Repositories using the Scoped lifetime
builder.Services.AddScoped<IToolRepository, SqlToolRepository>();
builder.Services.AddScoped<IAuthRepository, SqlAuthRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- 3. Applying the CORS Policy (NEW) ---
// MUST be called before app.UseAuthorization() and app.MapControllers()
app.UseCors("AngularClient");
// ----------------------------------------

app.UseAuthorization();

app.MapControllers();

app.Run();
