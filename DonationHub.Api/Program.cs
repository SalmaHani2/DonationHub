
using DonationHub.Api.DependencyInjection;
using DonationHub.Infrastructure.Seed;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Register API, Application and Infrastructure Services
builder.Services.AddApiServices(builder.Configuration);


var app = builder.Build();

// Seed Admin
using (var scope = app.Services.CreateScope())
{
    var seeder =
        scope.ServiceProvider.GetRequiredService<AdminSeeder>();

    await seeder.SeedAsync(app.Services);
}

// OpenAPI and Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().WithDocumentPerVersion();

    app.MapScalarApiReference(options =>
    {
        var descriptions = app.DescribeApiVersions();

        for (var i = 0; i < descriptions.Count; i++)
        {
            var description = descriptions[i];

            var isDefault =
                i == descriptions.Count - 1;

            options.AddDocument(
                description.GroupName,
                description.GroupName,
                isDefault: isDefault);
        }
    });
}

// Middleware
app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseRouting();
app.UseRequestLocalization();

app.UseCors("DonationHubCors");

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.MapControllers();

app.Run();
