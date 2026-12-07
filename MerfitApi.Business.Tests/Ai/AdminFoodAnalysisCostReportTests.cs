using MerfitApi.Business.Dtos.Admin.Ai;
using MerfitApi.Business.Services.Admin;
using MerfitApi.Business.Tests.Notifications;
using MerfitApi.Domain.Entities;
using MerfitApi.Domain.Entities.Enums;
using MerfitApi.Domain.Exceptions;
using MerfitApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MerfitApi.Business.Tests.Ai;

/// <summary>
/// MerfitCustomerApi'nin yazdigi nutrition."FoodAnalysis" kayitlarindan kullanici bazli maliyet raporu.
/// Tablo MerfitCustomerApi semasiyla olusturulmus test veritabaninda bulunmalidir.
/// </summary>
public class AdminFoodAnalysisCostReportTests
{
    private static AppDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(Environment.GetEnvironmentVariable(PostgresNotificationJobStoreTests.ConnectionVariable)).Options);

    [PostgresFact]
    public async Task CostReport_SumsTokensAndCost_PerUserAndModel()
    {
        var now = DateTime.UtcNow;
        long heavyUser, lightUser;
        await using (var db = CreateContext())
        {
            heavyUser = await AddUserAsync(db);
            lightUser = await AddUserAsync(db);
            // Admin eslemesi salt-okunurdur (gorsel ozeti vb. kolonlar eslenmez); kayitlar MerfitCustomerApi gibi SQL ile yazilir.
            foreach (var a in new[]
            {
                Analysis(heavyUser, "Confirmed", "gemini-2.5-flash-lite", true, 1200, 300, 0.00024m, now.AddHours(-3)),
                Analysis(heavyUser, "Analyzed", "gemini-2.5-flash-lite", true, 1000, 200, 0.00018m, now.AddHours(-2)),
                Analysis(heavyUser, "Failed", "gemini-unknown", true, 900, 0, null, now.AddHours(-1)),
                Analysis(lightUser, "Confirmed", "gemini-2.5-flash-lite", false, 1100, 250, 0m, now.AddHours(-1)),
                // Aralik disi: rapora girmez.
                Analysis(heavyUser, "Confirmed", "gemini-2.5-flash-lite", true, 5000, 5000, 1m, now.AddDays(-40)),
            })
            {
                await db.Database.ExecuteSqlInterpolatedAsync($"""
                    INSERT INTO nutrition."FoodAnalysis" ("UserId", "Status", "ImageSha256", "ImageMimeType", "ImageWidth", "ImageHeight",
                        "ImageBytes", "Provider", "Model", "IsPaidTier", "InputTokens", "OutputTokens", "EstimatedCostUsd", "DurationMs",
                        "UnidentifiedItems", "CreatedAt")
                    VALUES ({a.UserId}, {a.Status}, {Guid.NewGuid().ToString("N")}, 'image/jpeg', 1280, 960, 150000, {a.Provider}, {a.Model},
                        {a.IsPaidTier}, {a.InputTokens}, {a.OutputTokens}, {a.EstimatedCostUsd}, {a.DurationMs}, {Array.Empty<string>()}, {a.CreatedAt})
                    """);
            }
        }

        await using var read = CreateContext();
        var service = new AdminAiService(new UnitOfWork(read));

        var report = await service.GetFoodAnalysisCostsAsync(new AdminFoodAnalysisCostRequest { UserId = heavyUser });
        Assert.Equal(3, report.TotalAnalyses);
        Assert.Equal(1, report.ConfirmedAnalyses);
        Assert.Equal(1, report.FailedAnalyses);
        Assert.Equal(1, report.UnpricedAnalyses);
        Assert.Equal(3100, report.TotalInputTokens);
        Assert.Equal(500, report.TotalOutputTokens);
        Assert.Equal(0.00042m, report.TotalEstimatedCostUsd);
        var user = Assert.Single(report.Users.Items);
        Assert.Equal(heavyUser, user.UserId);
        Assert.Contains("@test.local", user.UserEmail);
        Assert.Equal(2, report.Models.Count);
        Assert.Equal("gemini-2.5-flash-lite", report.Models[0].Model);

        var free = await service.GetFoodAnalysisCostsAsync(new AdminFoodAnalysisCostRequest { UserId = lightUser });
        Assert.Equal(1, free.FreeTierAnalyses);
        Assert.Equal(0m, free.TotalEstimatedCostUsd);

        // Tum kullanicilar: maliyete gore sirali; agir kullanici hafif olandan once gelir.
        var all = await service.GetFoodAnalysisCostsAsync(new AdminFoodAnalysisCostRequest { From = now.AddHours(-4), To = now.AddMinutes(1), PageSize = 100 });
        var ids = all.Users.Items.Select(x => x.UserId).ToList();
        Assert.True(ids.IndexOf(heavyUser) < ids.IndexOf(lightUser));
    }

    [Fact]
    public async Task CostReport_RejectsInvertedRange()
    {
        var service = new AdminAiService(null!);
        await Assert.ThrowsAsync<AppValidationException>(() => service.GetFoodAnalysisCostsAsync(
            new AdminFoodAnalysisCostRequest { From = DateTime.UtcNow, To = DateTime.UtcNow.AddDays(-1) }));
    }

    private static async Task<long> AddUserAsync(AppDbContext db)
    {
        var email = $"cost-{Guid.NewGuid():N}@test.local";
        var user = new ApplicationUser
        {
            Email = email, NormalizedEmail = email.ToUpperInvariant(), UserName = email, NormalizedUserName = email.ToUpperInvariant(),
            PasswordHash = "x", IsActive = true, Role = UserRole.User, CreatedAt = DateTime.UtcNow,
        };
        db.Set<ApplicationUser>().Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    private static FoodPhotoAnalysis Analysis(long userId, string status, string model, bool paid, int input, int output, decimal? cost, DateTime createdAt) => new()
    {
        UserId = userId, Status = status, Provider = "gemini", Model = model, IsPaidTier = paid,
        InputTokens = input, OutputTokens = output, EstimatedCostUsd = cost, DurationMs = 1500, CreatedAt = createdAt,
    };
}
