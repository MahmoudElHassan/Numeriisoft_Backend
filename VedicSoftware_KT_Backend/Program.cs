using Microsoft.EntityFrameworkCore;
using VedicSoftware_KT_Backend;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#region ApplicationDBContext
var connectinString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectinString));
#endregion

#region Reposatories
builder.Services.AddScoped<IGeographicRepo, GeographicRepo>();
builder.Services.AddScoped<IPanchangRepo, PanchangRepo>();
builder.Services.AddScoped<IPlantsAspectsRepo, PlantsAspectsRepo>();
builder.Services.AddScoped<IPhoneNumberRepo, PhoneNumberRepo>();
builder.Services.AddScoped<IVastuRepo, VastuRepo>();
builder.Services.AddScoped<IMuhuratRepo, MuhuratRepo>();
builder.Services.AddScoped<IHealthAnalysisRepo, HealthAnalysisRepo>();
builder.Services.AddScoped<IMatchMakingRepo, MatchMakingRepo>();
#endregion

#region Allow Cors
//string allowPolicy = "AllowPolicy";

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(allowPolicy, policy =>
//    {
//        policy.AllowAnyHeader()
//        .AllowAnyOrigin()
//        .AllowAnyMethod();
//    });
//});
#endregion

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
