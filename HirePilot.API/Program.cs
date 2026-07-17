using HirePilot.API.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using HirePilot.Application.Validators.Candidate;
using HirePilot.Application.Interfaces;
using HirePilot.Application.Interfaces.Services;
using HirePilot.Application.Mapping;
using HirePilot.Infrastructure.Data;
using HirePilot.Infrastructure.Repositories;
using HirePilot.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using HirePilot.Application.DTOs.Candidates;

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
builder.Services.AddScoped<IRecruiterRepository, RecruiterRepository>();

//AutoMapper
builder.Services.AddAutoMapper(typeof(CandidateProfile));

//Services
builder.Services.AddScoped<ICandidateService, CandidateService>();
builder.Services.AddScoped<IRecruiterService, RecruiterService>();

//FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateCandidateDtoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Middleware
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
