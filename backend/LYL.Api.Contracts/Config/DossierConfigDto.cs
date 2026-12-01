using System.Text.Json.Serialization;

namespace LYL.Api.Contracts.Config;

public abstract class IdentifiableOptionDto
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
}

public abstract class NamedOptionDto : IdentifiableOptionDto
{
    [JsonPropertyName("nameKey")] public string NameKey { get; set; } = string.Empty;
}

public abstract class HousingOptionDto : NamedOptionDto
{
    [JsonPropertyName("spaceKey")] public string SpaceKey { get; set; } = string.Empty;
    [JsonPropertyName("space")] public int Space { get; set; }
    [JsonPropertyName("mobilityKey")] public string MobilityKey { get; set; } = string.Empty;
    [JsonPropertyName("needsCar")] public bool NeedsCar { get; set; }
}

public abstract class InsuranceOptionDto : NamedOptionDto
{
    [JsonPropertyName("franchise")] public decimal Franchise { get; set; }
}

public class DossierConfigDto
{
    [JsonPropertyName("housing")] public HousingConfigDto Housing { get; set; } = new();
    [JsonPropertyName("living_costs")] public LivingCostsConfigDto LivingCosts { get; set; } = new();
    [JsonPropertyName("mobility")] public MobilityConfigDto Mobility { get; set; } = new();
    [JsonPropertyName("general_insurance")] public GeneralInsuranceConfigDto GeneralInsurance { get; set; } = new();
    [JsonPropertyName("savings")] public SavingsConfigDto Savings { get; set; } = new();
}

public class HousingConfigDto
{
    [JsonPropertyName("rent")] public RentConfigDto Rent { get; set; } = new();
    [JsonPropertyName("buy")] public BuyConfigDto Buy { get; set; } = new();
}

public class RentConfigDto
{
    [JsonPropertyName("options")] public List<RentOptionConfigDto> Options { get; set; } = [];
    [JsonPropertyName("social_housing_conditions")] public SocialHousingConditionConfigDto SocialHousingConditions { get; set; } = new();
}

public class RentOptionConfigDto : HousingOptionDto
{
    [JsonPropertyName("monthly")] public decimal Monthly { get; set; }
}

public class SocialHousingConditionConfigDto
{
    [JsonPropertyName("childDeduction")] public decimal ChildDeduction { get; set; }
    [JsonPropertyName("maxIncome")] public decimal MaxIncome { get; set; }
    [JsonPropertyName("exampleIncome")] public int ExampleIncome { get; set; }
    [JsonPropertyName("exampleChildren")] public int ExampleChildren { get; set; }
}

public class BuyConfigDto
{
    [JsonPropertyName("options")] public List<BuyOptionConfigDto> Options { get; set; } = [];
}

public class BuyOptionConfigDto : HousingOptionDto
{
    [JsonPropertyName("monthlyLoan")] public decimal MonthlyLoan { get; set; }
    [JsonPropertyName("startBudget")] public decimal StartBudget { get; set; }
    [JsonPropertyName("oneTimeCosts")] public decimal OneTimeCosts { get; set; }
    [JsonPropertyName("maxLoan")] public decimal MaxLoan { get; set; }
    [JsonPropertyName("price")] public decimal Price { get; set; }
}

public class LivingCostsConfigDto
{
    [JsonPropertyName("options")] public List<LivingCostOptionConfigDto> Options { get; set; } = [];
}

public class LivingCostOptionConfigDto : NamedOptionDto
{
    [JsonPropertyName("no_children")] public decimal? NoChildren { get; set; }
    [JsonPropertyName("one_child")] public decimal? OneChild { get; set; }
    [JsonPropertyName("two_children")] public decimal? TwoChildren { get; set; }
    [JsonPropertyName("three_children")] public decimal? ThreeChildren { get; set; }
}

public class MobilityConfigDto
{
    [JsonPropertyName("transport")] public TransportConfigDto Transport { get; set; } = new();
    [JsonPropertyName("auto_insurance")] public AutoInsuranceConfigDto AutoInsurance { get; set; } = new();
}

public class TransportConfigDto
{
    [JsonPropertyName("options")] public List<TransportOptionConfigDto> Options { get; set; } = [];
}

public class TransportOptionConfigDto : NamedOptionDto
{
    [JsonPropertyName("space")] public int Space { get; set; }
    [JsonPropertyName("monthlyCost")] public decimal MonthlyCost { get; set; }
    [JsonPropertyName("monthlyPurchase")] public decimal MonthlyPurchase { get; set; }
    [JsonPropertyName("purchasePrice")] public decimal PurchasePrice { get; set; }
    [JsonPropertyName("infoKey")] public string InfoKey { get; set; } = string.Empty;
}

public class AutoInsuranceConfigDto
{
    [JsonPropertyName("options")] public List<AutoInsuranceOptionConfigDto> Options { get; set; } = [];
}

public class AutoInsuranceOptionConfigDto : InsuranceOptionDto
{
    [JsonPropertyName("monthlyCostSports")] public decimal MonthlyCostSports { get; set; }
    [JsonPropertyName("monthlyCost")] public decimal MonthlyCost { get; set; }
    [JsonPropertyName("yearlyCost")] public decimal YearlyCost { get; set; }
    [JsonPropertyName("coverageKey")] public string CoverageKey { get; set; } = string.Empty;
    [JsonPropertyName("descKey")] public string DescKey { get; set; } = string.Empty;
}

public class GeneralInsuranceConfigDto
{
    [JsonPropertyName("options")] public List<GeneralInsuranceOptionConfigDto> Options { get; set; } = [];
}

public class GeneralInsuranceOptionConfigDto : InsuranceOptionDto
{
    [JsonPropertyName("costs")] public Dictionary<string, decimal> Costs { get; set; } = [];
    [JsonPropertyName("costsKey")] public string CostsKey { get; set; } = string.Empty;
    [JsonPropertyName("infoKey")] public string InfoKey { get; set; } = string.Empty;
}

public class SavingsConfigDto
{
    [JsonPropertyName("options")] public List<SavingsOptionConfigDto> Options { get; set; } = [];
}

public class SavingsOptionConfigDto : NamedOptionDto
{
    [JsonPropertyName("infoKey")] public string InfoKey { get; set; } = string.Empty;
    [JsonPropertyName("returnKey")] public string ReturnKey { get; set; } = string.Empty;
    [JsonPropertyName("amountKey")] public string AmountKey { get; set; } = string.Empty;
}
