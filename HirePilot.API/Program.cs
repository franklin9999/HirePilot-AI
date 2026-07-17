using HirePilot.Application.Interfaces;
using HirePilot.Application.Interfaces.Services;
using HirePilot.Application.Mapping;
using HirePilot.Infrastructure.Data;
using HirePilot.Infrastructure.Repositories;
using HirePilot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
//DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

//Repositories
builder.Services.AddScoped<ICandidateRepository, CandidateRepository>();

//AutoMapper
builder.Services.AddAutoMapper(typeof(CandidateProfile));

//Services
builder.Services.AddScoped<ICandidateService, CandidateService>();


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
