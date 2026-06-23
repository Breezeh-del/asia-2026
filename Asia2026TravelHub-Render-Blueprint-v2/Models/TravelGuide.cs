namespace Asia2026TravelHub.Models;

public sealed class TravelGuide
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Introduction { get; init; } = string.Empty;
    public List<GuideBlock> Blocks { get; init; } = [];
}

public sealed class GuideBlock
{
    public string Type { get; init; } = string.Empty;
    public int? Level { get; init; }
    public string? Text { get; init; }
    public List<string>? Headers { get; init; }
    public List<List<string>>? Rows { get; init; }
}

public sealed class GuideSection
{
    public required string Title { get; init; }
    public List<GuideBlock> Blocks { get; init; } = [];
}

public sealed class TripDay
{
    public required string Country { get; set; }
    public required string Title { get; set; }
    public string Base { get; set; } = string.Empty;
    public string Transport { get; set; } = string.Empty;
    public List<DayGroup> Groups { get; init; } = [];
}

public sealed class DayGroup
{
    public required string Title { get; init; }
    public List<string> Items { get; init; } = [];
}

public sealed class TravelGuideViewModel
{
    public required TravelGuide Guide { get; init; }
    public required IReadOnlyList<GuideSection> Sections { get; init; }
    public required IReadOnlyList<TripDay> Days { get; init; }
    public GuideBlock? TripSummary { get; init; }
    public GuideBlock? BudgetSummary { get; init; }
    public GuideBlock? HotelCosts { get; init; }
    public GuideBlock? Flights { get; init; }
    public GuideBlock? Hotels { get; init; }
    public GuideBlock? PendingTransport { get; init; }
}
