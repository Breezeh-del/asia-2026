using System.Text.Json;
using Asia2026TravelHub.Models;

namespace Asia2026TravelHub.Services;

public sealed class TravelGuideService
{
    private readonly Lazy<TravelGuideViewModel> _guide;

    public TravelGuideService(IWebHostEnvironment environment)
    {
        var path = Path.Combine(environment.ContentRootPath, "Data", "travel-guide.json");
        _guide = new Lazy<TravelGuideViewModel>(() => Load(path));
    }

    public TravelGuideViewModel GetGuide() => _guide.Value;

    private static TravelGuideViewModel Load(string path)
    {
        var json = File.ReadAllText(path);
        var guide = JsonSerializer.Deserialize<TravelGuide>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? throw new InvalidOperationException("No se pudo cargar la guía de viaje.");

        var sections = BuildSections(guide.Blocks);
        return new TravelGuideViewModel
        {
            Guide = guide,
            Sections = sections,
            Days = BuildDays(sections),
            TripSummary = sections.FirstOrDefault()?.Blocks.FirstOrDefault(block => block.Type == "table"),
            BudgetSummary = FindTables(sections, "2.").ElementAtOrDefault(0),
            HotelCosts = FindTables(sections, "2.").ElementAtOrDefault(1),
            Flights = FindTables(sections, "3.").FirstOrDefault(),
            Hotels = FindTables(sections, "4.").FirstOrDefault(),
            PendingTransport = FindTables(sections, "8.").FirstOrDefault()
        };
    }

    private static List<GuideSection> BuildSections(IEnumerable<GuideBlock> blocks)
    {
        var sections = new List<GuideSection>();
        GuideSection current = new() { Title = "Resumen del viaje" };
        sections.Add(current);

        foreach (var block in blocks)
        {
            if (block is { Type: "heading", Level: 1 })
            {
                current = new GuideSection { Title = block.Text ?? "Sección" };
                sections.Add(current);
                continue;
            }

            current.Blocks.Add(block);
        }

        return sections;
    }

    private static List<TripDay> BuildDays(IEnumerable<GuideSection> sections)
    {
        var days = new List<TripDay>();
        foreach (var section in sections.Where(section => section.Title.StartsWith("5.") || section.Title.StartsWith("6.") || section.Title.StartsWith("7.")))
        {
            var country = section.Title.Contains("Vietnam") ? "Vietnam" : section.Title.Contains("Taiwan") ? "Taiwan" : "Japón";
            TripDay? day = null;
            DayGroup? group = null;

            foreach (var block in section.Blocks)
            {
                if (block is { Type: "heading", Level: 3 })
                {
                    var title = block.Text ?? string.Empty;
                    var date = title.Split(" - ", 2)[0];
                    day = days.LastOrDefault(existing => existing.Title.StartsWith(date, StringComparison.OrdinalIgnoreCase));
                    if (day is null)
                    {
                        day = new TripDay { Country = country, Title = title };
                        days.Add(day);
                    }
                    else
                    {
                        var addition = title.Split(" - ", 2).ElementAtOrDefault(1);
                        if (!string.IsNullOrWhiteSpace(addition) && !day.Title.Contains(addition, StringComparison.OrdinalIgnoreCase))
                        {
                            day.Title += $" · {addition}";
                        }
                        day.Country = country;
                    }
                    group = null;
                    continue;
                }

                if (day is null || string.IsNullOrWhiteSpace(block.Text))
                {
                    continue;
                }

                if (block.Type == "paragraph")
                {
                    if (block.Text.StartsWith("Base:"))
                    {
                        day.Base = block.Text[5..].Trim();
                    }
                    else if (block.Text.StartsWith("Transporte / logística:"))
                    {
                        day.Transport = block.Text[23..].Trim();
                    }
                    else if (block.Text.EndsWith(':'))
                    {
                        group = new DayGroup { Title = block.Text.TrimEnd(':') };
                        day.Groups.Add(group);
                    }
                }
                else if (block.Type == "listItem")
                {
                    group ??= new DayGroup { Title = "Plan" };
                    if (!day.Groups.Contains(group))
                    {
                        day.Groups.Add(group);
                    }
                    group.Items.Add(block.Text);
                }
            }
        }

        return days;
    }

    private static IEnumerable<GuideBlock> FindTables(IEnumerable<GuideSection> sections, string prefix) =>
        sections.FirstOrDefault(section => section.Title.StartsWith(prefix))?.Blocks.Where(block => block.Type == "table") ?? [];
}
