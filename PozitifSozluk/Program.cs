using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using PozitifSozluk.Business.Abstract;
using PozitifSozluk.Business.Concrete; // Make sure to include this for concrete service classes
using PozitifSozluk.Models.Configurations;
using PozitifSozluk.DataAccess.Abstract;
using PozitifSozluk.DataAccess.Concrete;
using PozitifSozluk.Models;
using PozitifSozluk.Models.Configurations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? string.Empty))
        };
    });

builder.Services.Configure<JwtAyarlari>(builder.Configuration.GetSection("Jwt"));

builder.Services.AddControllers();

// Register all business services correctly
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITitleService, TitleService>(); // Added this
builder.Services.AddScoped<IEntryService, EntryService>(); // Added this

// Register all DataAccess repositories correctly
builder.Services.Configure<DatabaseAyarlari>(builder.Configuration.GetSection("MongoDbSettings"));
 // Changed this from IRepository<Entry>
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting(); // Eðer varsa bu satýr UseCors'tan önce gelmeli

app.UseCors("AllowAngularApp"); // CORS, diðer middleware'lerden önce gelir.

app.UseAuthentication(); // Önce kimlik doðrulamasý yapýlýr.
app.UseAuthorization();  // Sonra yetkilendirme yapýlýr.

app.MapControllers(); // Controller'larý haritalar.

app.Run();