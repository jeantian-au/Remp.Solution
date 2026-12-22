using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Remp.DataAccess.Data;
using Remp.Models.Entities;
using Remp.API.Middlewares;
using Remp.Service.Interfaces;
using Remp.Service.Services;
using Remp.Service.Validators;
using FluentValidation;
using Remp.Service.Mappers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RempDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RempDb")));

builder.Services.AddIdentity<User, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<RempDbContext>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestDtoValidator>();
builder.Services.AddAutoMapper(cfg => { }, typeof(AuthMappingProfile));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Agent", "PhotographyCompany" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Seed a test photography company account (A1): no API exists to create one
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var companyEmail = app.Configuration["SeedCompany:Email"];
    var companyPassword = app.Configuration["SeedCompany:Password"];

    if (!string.IsNullOrEmpty(companyEmail) && !string.IsNullOrEmpty(companyPassword)
        && await userManager.FindByEmailAsync(companyEmail) is null)
    {
        var company = new User
        {
            UserName = companyEmail,
            Email = companyEmail,
            PhotographyCompany = new PhotographyCompany
            {
                PhotographyCompanyName = "Demo Photography"
            }
        };

        var result = await userManager.CreateAsync(company, companyPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(company, "PhotographyCompany");
        }
        else
        {
            app.Logger.LogWarning("Seeding the company account failed: {Errors}",
                string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
