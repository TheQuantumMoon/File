using System.Text.Json.Serialization;
using LYL.Api.Contracts.SecondWorkPhase;

namespace LYL.Api.Contracts.Config;

public class RoomConfigDto
{
    [JsonPropertyName("isLocked")] public bool IsLocked { get; set; }
    [JsonPropertyName("characters")] public List<CharacterConfigDto> Characters { get; set; } = [];
    [JsonPropertyName("investments")] public InvestmentDataConfigDto Investments { get; set; } = new();
    [JsonPropertyName("dossierData")] public DossierConfigDto DossierData { get; set; } = new();
    [JsonPropertyName("eventCards")] public List<EventCardConfigDto> EventCards { get; set; } = [];
    [JsonPropertyName("partners")] public List<PartnerConfigDto> Partners { get; set; } = [];
    [JsonPropertyName("currency")] public CurrencyConfigDto? Currency { get; set; }
}

public class CurrencyConfigDto
{
    [JsonPropertyName("code")] public string Code { get; set; } = "EUR";
    [JsonPropertyName("symbol")] public string Symbol { get; set; } = "€";
    [JsonPropertyName("exchangeRate")] public decimal ExchangeRate { get; set; } = 1.0m;
}

public class CharacterConfigDto
{
    [JsonPropertyName("characterId")] public string CharacterId { get; set; } = string.Empty;
    [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("age")] public int Age { get; set; }
    [JsonPropertyName("education")] public string Education { get; set; } = string.Empty;
    [JsonPropertyName("interests")] public string Interests { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
    [JsonPropertyName("experience")] public string Experience { get; set; } = string.Empty;
    [JsonPropertyName("parentalSupport")] public string ParentalSupport { get; set; } = string.Empty;
    [JsonPropertyName("experienceInMonths")] public int ExperienceInMonths { get; set; }
    [JsonPropertyName("perks")] public string Perks { get; set; } = string.Empty;
    [JsonPropertyName("jobs")] public List<JobConfigDto> Jobs { get; set; } = [];
}

public class JobConfigDto
{
    [JsonPropertyName("jobId")] public string JobId { get; set; } = string.Empty;
    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
    [JsonPropertyName("brutStart")] public int BrutStart { get; set; }
    [JsonPropertyName("netStart")] public int NetStart { get; set; }
    [JsonPropertyName("brutGrowth")] public int BrutGrowth { get; set; }
    [JsonPropertyName("netGrowth")] public int NetGrowth { get; set; }
    [JsonPropertyName("pension")] public int Pension { get; set; }
    [JsonPropertyName("hasBenefits")] public bool HasBenefits { get; set; }
}

public class InvestmentDataConfigDto
{
    [JsonPropertyName("config")] public InvestmentConfigDto Config { get; set; } = new();
    [JsonPropertyName("profiles")] public List<InvestmentProfileConfigDto> Profiles { get; set; } = [];
    [JsonPropertyName("principalAmounts")] public List<decimal> PrincipalAmounts { get; set; } = [];
}

public class InvestmentProfileConfigDto : NamedOptionDto
{
    [JsonPropertyName("rate")] public decimal Rate { get; set; }
    [JsonPropertyName("bullModifier")] public decimal BullModifier { get; set; }
    [JsonPropertyName("bearModifier")] public decimal BearModifier { get; set; }
}

public class PartnerConfigDto : IdentifiableOptionDto
{
    [JsonPropertyName("wage")] public decimal Wage { get; set; }
    [JsonPropertyName("savings")] public decimal Savings { get; set; }
    [JsonPropertyName("wageKey")] public string WageKey { get; set; } = string.Empty;
    [JsonPropertyName("savingsKey")] public string SavingsKey { get; set; } = string.Empty;
}

public class EventCardConfigDto : IdentifiableOptionDto
{
    [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
    [JsonPropertyName("description")] public string Description { get; set; } = string.Empty;
    [JsonPropertyName("type")] public string Type { get; set; } = "Fixed";
    [JsonPropertyName("relatedSkill")] public string? RelatedSkill { get; set; }
    [JsonPropertyName("requiredInsurance")] public string? RequiredInsurance { get; set; }
    [JsonPropertyName("imageName")] public string? ImageName { get; set; }
    [JsonPropertyName("options")] public List<EventCardOptionConfigDto> Options { get; set; } = [];
}

public class EventCardOptionConfigDto
{
    [JsonPropertyName("conditionId")] public string ConditionId { get; set; } = string.Empty;
    [JsonPropertyName("amount")] public decimal? Amount { get; set; }
    [JsonPropertyName("usesFranchise")] public bool? UsesFranchise { get; set; }
    [JsonPropertyName("multiplier")] public string? Multiplier { get; set; }
    [JsonPropertyName("labelKey")] public string LabelKey { get; set; } = string.Empty;
    [JsonPropertyName("valueKey")] public string ValueKey { get; set; } = string.Empty;
}
