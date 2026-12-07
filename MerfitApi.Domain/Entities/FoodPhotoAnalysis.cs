using MerfitApi.Domain.Common;

namespace MerfitApi.Domain.Entities;

/// <summary>
/// MerfitCustomerApi'nin fotograf analizi kaydi (nutrition."FoodAnalysis"). Tablo MerfitCustomerApi
/// migration'lariyla yonetilir; admin tarafinda yalnizca maliyet ve kullanim raporu icin okunur.
/// Gorsel saklanmaz; burada yalnizca model, token ve maliyet alanlari eslenir.
/// </summary>
public class FoodPhotoAnalysis : BaseEntity
{
    public long UserId { get; set; }

    public long? AiGenerationRequestId { get; set; }

    /// <summary>"Analyzed" | "Confirmed" | "Failed".</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Saglayici (orn. "gemini").</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>Yaniti ureten model (orn. "gemini-2.5-flash-lite").</summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>Istek ucretli (paid tier) anahtarla mi yapildi? Ucretsiz katmanda maliyet 0 kaydedilir.</summary>
    public bool IsPaidTier { get; set; }

    public int InputTokens { get; set; }

    public int OutputTokens { get; set; }

    /// <summary>Yapilandirilmis fiyatlarla tahmini maliyet (USD). Model fiyati bilinmiyorsa null.</summary>
    public decimal? EstimatedCostUsd { get; set; }

    public int DurationMs { get; set; }

    public string? FailureReason { get; set; }

    public DateTime? ConfirmedAt { get; set; }
}
