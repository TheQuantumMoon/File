using System.Text.Json;
using LYL.Domain.Model.JsonModel;
using LYL.Domain.Model.JsonModel.Event;

namespace LYL.Domain.Model;

public class RoomGameConfig
{
    public List<Character> Characters { get; set; } = [];
    public RootConfig DossierData { get; set; } = new();
    public List<EventCard> EventCards { get; set; } = [];
    public List<Partner> Partners { get; set; } = [];
    public InvestmentData InvestmentData { get; set; } = new();
    public CurrencyConfig Currency { get; set; } = new();

    public static RoomGameConfig CreateDeepCopy(
        IEnumerable<Character>? characters,
        RootConfig? dossierData,
        IEnumerable<EventCard>? eventCards,
        IEnumerable<Partner>? partners,
        InvestmentData? investmentData,
        CurrencyConfig? currency = null)
    {
        return new RoomGameConfig
        {
            Characters = characters?.Select(c => c.Clone()).ToList() ?? [],
            DossierData = DeepCopyRootConfig(dossierData),
            EventCards = eventCards?.Select(e => e.Clone()).ToList() ?? [],
            Partners = partners?.Select(p => p.Clone()).ToList() ?? [],
            InvestmentData = investmentData?.Clone() ?? new InvestmentData(),
            Currency = currency?.Clone() ?? new CurrencyConfig()
        };
    }

    public RoomGameConfig Clone()
    {
        return CreateDeepCopy(
            Characters,
            DossierData,
            EventCards,
            Partners,
            InvestmentData,
            Currency);
    }

    private static RootConfig DeepCopyRootConfig(RootConfig? source)
    {
        if (source == null)
        {
            return new RootConfig();
        }

        var serialized = JsonSerializer.Serialize(source);
        return JsonSerializer.Deserialize<RootConfig>(serialized) ?? new RootConfig();
    }
}
