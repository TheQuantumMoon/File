using System.Text.Json;
using LYL.Api.Contracts.Config;
using LYL.Api.Contracts.SecondWorkPhase;
using LYL.Domain.Model;
using LYL.Domain.Model.JsonModel;
using LYL.Domain.Model.JsonModel.Event;

namespace LYL.Api.Mapping;

public static class RoomConfigMapper
{
    public static RoomConfigDto ToDto(RoomGameConfig config, bool isLocked)
    {
        return new RoomConfigDto
        {
            IsLocked = isLocked,
            Characters = MapList(config.Characters, ToCharacterDto),
            Investments = ToInvestmentDto(config.InvestmentData),
            DossierData = ToDossierDto(config.DossierData),
            EventCards = MapList(config.EventCards, ToEventCardDto),
            Partners = MapList(config.Partners, ToPartnerDto),
            Currency = ConvertViaJson<CurrencyConfig, CurrencyConfigDto>(config.Currency)
        };
    }

    public static RoomGameConfig ApplyUpdateToNewConfig(RoomGameConfig current, RoomConfigDto dto)
    {
        var baseCopy = current.Clone();
        var existingByCharId = baseCopy.Characters.ToDictionary(
            c => c.Profile.Id,
            StringComparer.OrdinalIgnoreCase);

        return new RoomGameConfig
        {
            Characters = MapList(dto.Characters, c => FromCharacterDto(c, existingByCharId)),
            DossierData = FromDossierDto(dto.DossierData),
            EventCards = MapList(dto.EventCards, FromEventCardDto),
            Partners = dto.Partners.Count > 0 ? MapList(dto.Partners, FromPartnerDto) : baseCopy.Partners,
            InvestmentData = FromInvestmentDto(dto.Investments),
            Currency = dto.Currency != null
                ? ConvertViaJson<CurrencyConfigDto, CurrencyConfig>(dto.Currency)
                : baseCopy.Currency
        };
    }

    private static List<TTarget> MapList<TSource, TTarget>(
        IEnumerable<TSource> items,
        Func<TSource, TTarget> mapper) => items.Select(mapper).ToList();

    private static readonly JsonSerializerOptions CaseInsensitiveJson = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static TTarget ConvertViaJson<TSource, TTarget>(TSource source) where TTarget : new()
    {
        var json = JsonSerializer.Serialize(source);
        return JsonSerializer.Deserialize<TTarget>(json, CaseInsensitiveJson) ?? new TTarget();
    }

    private static CharacterConfigDto ToCharacterDto(Character character) => new()
    {
        CharacterId = character.Profile.Id,
        Name = character.Profile.Name,
        Age = character.Profile.Age,
        Education = character.Profile.EducationKey,
        Interests = character.Profile.InterestKey,
        Description = character.Profile.InfoKey,
        Experience = character.Profile.ExperienceKey,
        ParentalSupport = character.Profile.ParentalSupportKey,
        ExperienceInMonths = character.Profile.ExperienceInMonths,
        Perks = character.Career.PerksKey,
        Jobs = character.Career.AvailableJobs.Select(ToJobDto).ToList()
    };

    private static JobConfigDto ToJobDto(Job job, int idx) => new()
    {
        JobId = string.IsNullOrWhiteSpace(job.JobNameKey) ? $"job_{idx + 1}" : job.JobNameKey,
        Title = job.JobNameKey,
        BrutStart = job.StartBrut,
        NetStart = job.StartNet,
        BrutGrowth = job.AvgBrut,
        NetGrowth = job.AvgNet,
        Pension = job.Pension,
        HasBenefits = job.HasBenefits
    };

    private static Character FromCharacterDto(
        CharacterConfigDto dto,
        Dictionary<string, Character> existingByCharId)
    {
        existingByCharId.TryGetValue(dto.CharacterId, out var existing);
        var studentPhase = existing?.StudentPhase.Clone() ?? new CharacterStudentPhase { AllocatablePoints = 3 };

        return new Character
        {
            Profile = new CharacterProfile
            {
                Id = dto.CharacterId,
                Name = dto.Name,
                Age = dto.Age,
                EducationKey = dto.Education,
                InterestKey = dto.Interests,
                InfoKey = dto.Description,
                ExperienceKey = dto.Experience,
                ParentalSupportKey = dto.ParentalSupport,
                ExperienceInMonths = dto.ExperienceInMonths
            },
            StudentPhase = studentPhase,
            Career = new CharacterCareer
            {
                PerksKey = dto.Perks,
                AvailableJobs = MapList(dto.Jobs, FromJobDto)
            }
        };
    }

    private static Job FromJobDto(JobConfigDto j) => new()
    {
        JobNameKey = string.IsNullOrWhiteSpace(j.Title) ? j.JobId : j.Title,
        StartBrut = j.BrutStart,
        StartNet = j.NetStart,
        AvgBrut = j.BrutGrowth,
        AvgNet = j.NetGrowth,
        Pension = j.Pension,
        HasBenefits = j.HasBenefits
    };

    private static InvestmentDataConfigDto ToInvestmentDto(InvestmentData data) => new()
    {
        Config = ConvertViaJson<InvestmentConfig, InvestmentConfigDto>(data.Config),
        Profiles = MapList(data.Profiles, p => new InvestmentProfileConfigDto
        {
            Id = p.Id,
            NameKey = p.NameKey,
            Rate = p.Rate,
            BullModifier = p.MarketModifiers.Bull,
            BearModifier = p.MarketModifiers.Bear
        }),
        PrincipalAmounts = [.. data.PrincipalAmounts]
    };

    private static InvestmentData FromInvestmentDto(InvestmentDataConfigDto dto) => new()
    {
        Config = ConvertViaJson<InvestmentConfigDto, InvestmentConfig>(dto.Config),
        Profiles = MapList(dto.Profiles, p => new InvestmentProfileOption
        {
            Id = p.Id,
            NameKey = p.NameKey,
            Rate = p.Rate,
            MarketModifiers = new MarketModifiers { Bull = p.BullModifier, Bear = p.BearModifier }
        }),
        PrincipalAmounts = [.. dto.PrincipalAmounts]
    };

    private static DossierConfigDto ToDossierDto(RootConfig dossier) => new()
    {
        Housing = ConvertViaJson<Housing, HousingConfigDto>(dossier.Housing),
        LivingCosts = ToLivingCostsDto(dossier.LivingCosts),
        Mobility = ConvertViaJson<Mobility, MobilityConfigDto>(dossier.Mobility),
        GeneralInsurance = ConvertViaJson<GeneralInsurance, GeneralInsuranceConfigDto>(dossier.GeneralInsurance),
        Savings = ConvertViaJson<Savings, SavingsConfigDto>(dossier.Savings)
    };

    private static RootConfig FromDossierDto(DossierConfigDto dto) => new()
    {
        Housing = ConvertViaJson<HousingConfigDto, Housing>(dto.Housing),
        LivingCosts = FromLivingCostsDto(dto.LivingCosts),
        Mobility = ConvertViaJson<MobilityConfigDto, Mobility>(dto.Mobility),
        GeneralInsurance = ConvertViaJson<GeneralInsuranceConfigDto, GeneralInsurance>(dto.GeneralInsurance),
        Savings = ConvertViaJson<SavingsConfigDto, Savings>(dto.Savings)
    };

    private static LivingCostsConfigDto ToLivingCostsDto(LivingCosts livingCosts) => new()
    {
        Options = MapList(livingCosts.LivingCostsOptions, o => new LivingCostOptionConfigDto
        {
            Id = o.Id,
            NameKey = o.NameKey,
            NoChildren = o.NoChildren,
            OneChild = ParseOptionalDecimal(o.OneChild),
            TwoChildren = ParseOptionalDecimal(o.TwoChildren),
            ThreeChildren = ParseOptionalDecimal(o.ThreeChildren)
        })
    };

    private static LivingCosts FromLivingCostsDto(LivingCostsConfigDto dto) => new()
    {
        LivingCostsOptions = MapList(dto.Options, o => new LivingCostOption
        {
            Id = o.Id,
            NameKey = o.NameKey,
            NoChildren = o.NoChildren.HasValue ? (int)Math.Round(o.NoChildren.Value) : null,
            OneChild = ToLivingCostObject(o.OneChild),
            TwoChildren = ToLivingCostObject(o.TwoChildren),
            ThreeChildren = ToLivingCostObject(o.ThreeChildren)
        })
    };

    private static EventCardConfigDto ToEventCardDto(EventCard card) => new()
    {
        Id = card.Id,
        Title = card.TitleKey,
        Description = card.DescriptionKey,
        Type = card.Type.ToString(),
        RelatedSkill = card.RelatedSkill,
        RequiredInsurance = card.RequiredInsurance,
        ImageName = card.ImageName,
        Options = MapList(card.Options, ConvertViaJson<EventCardOption, EventCardOptionConfigDto>)
    };

    private static EventCard FromEventCardDto(EventCardConfigDto dto) => new()
    {
        Id = dto.Id,
        TitleKey = dto.Title,
        DescriptionKey = dto.Description,
        Type = Enum.TryParse<EventCardType>(dto.Type, true, out var parsed) ? parsed : EventCardType.Fixed,
        RelatedSkill = dto.RelatedSkill,
        RequiredInsurance = dto.RequiredInsurance,
        ImageName = dto.ImageName,
        Options = MapList(dto.Options, ConvertViaJson<EventCardOptionConfigDto, EventCardOption>)
    };

    private static PartnerConfigDto ToPartnerDto(Partner partner) =>
        ConvertViaJson<Partner, PartnerConfigDto>(partner);

    private static Partner FromPartnerDto(PartnerConfigDto dto) =>
        ConvertViaJson<PartnerConfigDto, Partner>(dto);

    private static decimal? ParseOptionalDecimal(object? value) => value switch
    {
        decimal d => d,
        int i => i,
        long l => l,
        double dbl => (decimal)dbl,
        JsonElement el when el.ValueKind == JsonValueKind.Number && el.TryGetDecimal(out var dec) => dec,
        string s when decimal.TryParse(s, out var parsed) => parsed,
        _ => null
    };

    private static object ToLivingCostObject(decimal? value) =>
        value.HasValue ? JsonSerializer.SerializeToElement(value.Value) : "/";
}
