using MerfitApi.Business.Common.Pagination;
using MerfitApi.Domain.Entities.Enums;

namespace MerfitApi.Business.Dtos.Admin.Ai;

public class AdminAiRequestListItemDto
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Model { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminAiRequestDetailDto : AdminAiRequestListItemDto
{
    public string Prompt { get; set; } = string.Empty;
    public bool HasResult { get; set; }
}

public class AdminAiRequestListRequest : PagedRequest
{
    public long? UserId { get; set; }
    public AiRequestType? Type { get; set; }
    public AiGenerationStatus? Status { get; set; }
    public string? Model { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

public class AdminAiResultListItemDto
{
    public long Id { get; set; }
    public long RequestId { get; set; }
    public long UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class AdminAiResultDetailDto : AdminAiResultListItemDto
{
    public string ResultJson { get; set; } = string.Empty;
}

public class AdminAiResultListRequest : PagedRequest
{
    public long? RequestId { get; set; }
}

public class AdminAiStatisticsDto
{
    public long TotalRequests { get; set; }
    public long SuccessfulRequests { get; set; }
    public long FailedRequests { get; set; }
    public long PendingRequests { get; set; }

    /// <summary>StartedAt ve CompletedAt'i dolu olan (tamamlanmis) isteklerin ortalama sureleri (saniye).</summary>
    public double AverageDurationSeconds { get; set; }

    public List<AdminAiDistributionItemDto> ModelDistribution { get; set; } = new();
    public List<AdminAiDistributionItemDto> RequestTypeDistribution { get; set; } = new();
}

public class AdminAiDistributionItemDto
{
    public string Key { get; set; } = string.Empty;
    public long Count { get; set; }
}

/// <summary>GET /api/admin/ai/food-analysis/costs sorgusu. Tarih verilmezse son 30 gun.</summary>
public class AdminFoodAnalysisCostRequest : PagedRequest
{
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
    public long? UserId { get; set; }
}

/// <summary>Fotograf analizi maliyet raporu: toplamlar, model dagilimi ve kullanici bazli maliyet.</summary>
public class AdminFoodAnalysisCostReportDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public long TotalAnalyses { get; set; }
    public long ConfirmedAnalyses { get; set; }
    public long FailedAnalyses { get; set; }
    public long TotalInputTokens { get; set; }
    public long TotalOutputTokens { get; set; }
    /// <summary>Fiyati bilinen analizlerin toplam tahmini maliyeti (USD).</summary>
    public decimal TotalEstimatedCostUsd { get; set; }
    /// <summary>Model fiyati yapilandirilmadigi icin maliyeti hesaplanamayan analiz sayisi.</summary>
    public long UnpricedAnalyses { get; set; }
    /// <summary>Ucretsiz katmanla (maliyet 0, veriler Google urun gelistirmede kullanilabilir) yapilan analiz sayisi.</summary>
    public long FreeTierAnalyses { get; set; }
    public List<AdminFoodAnalysisModelCostDto> Models { get; set; } = new();
    /// <summary>Maliyete gore azalan sirali kullanicilar.</summary>
    public PagedResult<AdminFoodAnalysisUserCostDto> Users { get; set; } = null!;
}

public class AdminFoodAnalysisModelCostDto
{
    public string Model { get; set; } = string.Empty;
    public bool IsPaidTier { get; set; }
    public long Analyses { get; set; }
    public long InputTokens { get; set; }
    public long OutputTokens { get; set; }
    public decimal EstimatedCostUsd { get; set; }
}

public class AdminFoodAnalysisUserCostDto
{
    public long UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public long Analyses { get; set; }
    public long ConfirmedAnalyses { get; set; }
    public long FailedAnalyses { get; set; }
    public long InputTokens { get; set; }
    public long OutputTokens { get; set; }
    public decimal EstimatedCostUsd { get; set; }
    public DateTime LastAnalysisAt { get; set; }
}
