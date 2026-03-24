using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NZWalksApi.Data;
using NZWalksApi.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;// this is added to see the navigation property detils. when hitting the controller 
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add fluent validatin this i the nuget package and this is used to delete 


builder.Services.AddFluentValidation(options=>options.RegisterValidatorsFromAssemblyContaining<Program>());





//injected our dbcontext class 
builder.Services.AddDbContext<NZWalksDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("NZWalks"));
});

builder.Services.AddScoped<IRegionRepo, RegionRepo>();// this is the dependency injection 
builder.Services.AddScoped<IWalksRepos, WalksRepos>();// after creating the repos and interface inject in the service builder so that we can have and use this by the controller


builder.Services.AddScoped<IWalkDifficultyRepo,WalkDifficultyReposcs>();// here injecting the interface for the walksdifficulty

builder.Services.AddAutoMapper(typeof(Program).Assembly); ;// this is how we injected auto mapper 

builder.Services.AddSingleton<IUserRepository, StaticUserRepo>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:key"]))
    });

// now inject the AuthHhandeler that you have created
builder.Services.AddScoped<ITokenHandler, JwtTokenHandler>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();// Add this before the UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
