using LYL.Api.Contracts.Config;

namespace LYL.Api.Validation;

public static class RoomConfigValidator
{
    public const decimal MinRate = -0.50m;
    public const decimal MaxRate = 1.00m;
    public const int MinTimeHorizonYears = 1;
    public const int MaxTimeHorizonYears = 100;

    public static Dictionary<string, string[]> Validate(RoomConfigDto? dto)
    {
        var errors = new Dictionary<string, List<string>>();
        if (dto == null)
        {
            AddError(errors, "config", "Configuratie mag niet leeg zijn.");
            return ToArrayMap(errors);
        }

        ValidateCharacters(dto.Characters, errors);
        ValidateInvestments(dto.Investments, errors);
        ValidateDossierData(dto.DossierData, errors);
        ValidateList(dto.EventCards, "eventCards", ValidateEventCard, errors);
        ValidateList(dto.Partners, "partners", ValidatePartner, errors);
        ValidateCurrency(dto.Currency, errors);

        return ToArrayMap(errors);
    }

    private static void ValidateCharacters(List<CharacterConfigDto>? characters, Dictionary<string, List<string>> errors)
    {
        if (characters == null || characters.Count == 0)
        {
            AddError(errors, "characters", "Er moet minstens één personage aanwezig zijn.");
            return;
        }

        ValidateList(characters, "characters", ValidateCharacter, errors);
    }

    private static void ValidateCharacter(CharacterConfigDto c, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireText(c.CharacterId, $"{prefix}.characterId", "CharacterId mag niet leeg zijn.", errors);
        RequireText(c.Name, $"{prefix}.name", "Naam van het personage mag niet leeg zijn.", errors);
        RequireText(c.Description, $"{prefix}.description", "Beschrijving van het personage mag niet leeg zijn.", errors);
        RequireNonNegative(c.Age, $"{prefix}.age", "Leeftijd mag niet negatief zijn.", errors);
        RequireNonNegative(c.ExperienceInMonths, $"{prefix}.experienceInMonths", "Ervaring in maanden mag niet negatief zijn.", errors);

        if (c.Jobs == null || c.Jobs.Count == 0)
        {
            AddError(errors, $"{prefix}.jobs", "Elk personage moet minstens één job bevatten.");
            return;
        }

        ValidateList(c.Jobs, $"{prefix}.jobs", ValidateJob, errors);
    }

    private static void ValidateJob(JobConfigDto job, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireText(job.Title, $"{prefix}.title", "Jobtitel mag niet leeg zijn.", errors);
        RequireNonNegative(job.BrutStart, $"{prefix}.brutStart", "Start-brutoloon mag niet negatief zijn.", errors);
        RequireNonNegative(job.NetStart, $"{prefix}.netStart", "Start-nettoloon mag niet negatief zijn.", errors);
        RequireNonNegative(job.BrutGrowth, $"{prefix}.brutGrowth", "Gemiddeld brutoloon mag niet negatief zijn.", errors);
        RequireNonNegative(job.NetGrowth, $"{prefix}.netGrowth", "Gemiddeld nettoloon mag niet negatief zijn.", errors);
        RequireNonNegative(job.Pension, $"{prefix}.pension", "Pensioen mag niet negatief zijn.", errors);
    }

    private static void ValidateInvestments(InvestmentDataConfigDto? investments, Dictionary<string, List<string>> errors)
    {
        if (investments?.Config == null)
        {
            AddError(errors, "investments.config", "Beleggingsconfiguratie is verplicht.");
            return;
        }

        var cfg = investments.Config;
        RequireRange(cfg.TimeHorizonYears, MinTimeHorizonYears, MaxTimeHorizonYears,
            "investments.config.timeHorizonYears", $"Looptijd moet tussen {MinTimeHorizonYears} en {MaxTimeHorizonYears} jaar liggen.", errors);
        RequireRange(cfg.InflationRate, MinRate, MaxRate,
            "investments.config.inflationRate", "Inflatiepercentage moet tussen -50% (-0.50) en +100% (1.00) liggen.", errors);
        RequireRange(cfg.SavingsRate, MinRate, MaxRate,
            "investments.config.savingsRate", "Spaarrente moet tussen -50% (-0.50) en +100% (1.00) liggen.", errors);

        ValidateInvestmentProfiles(investments.Profiles, errors);
        ValidatePrincipalAmounts(investments.PrincipalAmounts, errors);
    }

    private static void ValidateInvestmentProfiles(List<InvestmentProfileConfigDto>? profiles, Dictionary<string, List<string>> errors)
    {
        if (profiles == null || profiles.Count == 0)
        {
            AddError(errors, "investments.profiles", "Er moet minstens één beleggingsprofiel aanwezig zijn.");
            return;
        }

        ValidateList(profiles, "investments.profiles", ValidateInvestmentProfile, errors);
    }

    private static void ValidateInvestmentProfile(InvestmentProfileConfigDto p, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(p, prefix, "Profiel", errors);
        RequireRange(p.Rate, MinRate, MaxRate, $"{prefix}.rate", "Rendementspercentage moet tussen -50% (-0.50) en +100% (1.00) liggen.", errors);
        RequireRange(p.BullModifier, -1.00m, 1.00m, $"{prefix}.bullModifier", "Bull-modifier moet tussen -100% en +100% liggen.", errors);
        RequireRange(p.BearModifier, -1.00m, 1.00m, $"{prefix}.bearModifier", "Bear-modifier moet tussen -100% en +100% liggen.", errors);
    }

    private static void ValidatePrincipalAmounts(List<decimal>? amounts, Dictionary<string, List<string>> errors)
    {
        if (amounts == null) return;
        for (var i = 0; i < amounts.Count; i++)
            RequireNonNegative(amounts[i], $"investments.principalAmounts[{i}]", "Startbedrag mag niet negatief zijn.", errors);
    }

    private static void ValidateDossierData(DossierConfigDto? dossier, Dictionary<string, List<string>> errors)
    {
        if (dossier == null)
        {
            AddError(errors, "dossierData", "Dossierdata is verplicht.");
            return;
        }

        ValidateList(dossier.Housing?.Rent?.Options, "dossierData.housing.rent.options", ValidateRentOption, errors);
        ValidateSocialHousing(dossier.Housing?.Rent?.SocialHousingConditions, errors);
        ValidateList(dossier.Housing?.Buy?.Options, "dossierData.housing.buy.options", ValidateBuyOption, errors);
        ValidateList(dossier.LivingCosts?.Options, "dossierData.living_costs.options", ValidateLivingCostOption, errors);
        ValidateList(dossier.Mobility?.Transport?.Options, "dossierData.mobility.transport.options", ValidateTransportOption, errors);
        ValidateList(dossier.Mobility?.AutoInsurance?.Options, "dossierData.mobility.auto_insurance.options", ValidateAutoInsuranceOption, errors);
        ValidateList(dossier.GeneralInsurance?.Options, "dossierData.general_insurance.options", ValidateGeneralInsuranceOption, errors);
        ValidateList(dossier.Savings?.Options, "dossierData.savings.options", (o, p, e) => RequireNamedOption(o, p, "Spaaroptie", e), errors);
    }

    private static void ValidateRentOption(RentOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Huur", errors);
        RequireNonNegative(opt.Monthly, $"{prefix}.monthly", "Maandelijkse huur mag niet negatief zijn.", errors);
        RequireNonNegative(opt.Space, $"{prefix}.space", "Ruimte mag niet negatief zijn.", errors);
    }

    private static void ValidateSocialHousing(SocialHousingConditionConfigDto? sh, Dictionary<string, List<string>> errors)
    {
        if (sh == null) return;
        const string prefix = "dossierData.housing.rent.social_housing_conditions";
        RequireNonNegative(sh.ChildDeduction, $"{prefix}.childDeduction", "Kinderaftrek mag niet negatief zijn.", errors);
        RequireNonNegative(sh.MaxIncome, $"{prefix}.maxIncome", "Maximuminkomen mag niet negatief zijn.", errors);
        RequireNonNegative(sh.ExampleIncome, $"{prefix}.exampleIncome", "Voorbeeldinkomen mag niet negatief zijn.", errors);
        RequireNonNegative(sh.ExampleChildren, $"{prefix}.exampleChildren", "Aantal voorbeeldkinderen mag niet negatief zijn.", errors);
    }

    private static void ValidateBuyOption(BuyOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Koop", errors);
        RequireNonNegative(opt.Price, $"{prefix}.price", "Aankoopprijs mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MaxLoan, $"{prefix}.maxLoan", "Maximale lening mag niet negatief zijn.", errors);
        RequireNonNegative(opt.OneTimeCosts, $"{prefix}.oneTimeCosts", "Eenmalige kosten mogen niet negatief zijn.", errors);
        RequireNonNegative(opt.StartBudget, $"{prefix}.startBudget", "Startbudget mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MonthlyLoan, $"{prefix}.monthlyLoan", "Maandelijkse aflossing mag niet negatief zijn.", errors);
        RequireNonNegative(opt.Space, $"{prefix}.space", "Ruimte mag niet negatief zijn.", errors);
    }

    private static void ValidateLivingCostOption(LivingCostOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Leefkosten", errors);
        RequireNonNegative(opt.NoChildren, $"{prefix}.no_children", "Leefkosten (0 kinderen) mogen niet negatief zijn.", errors);
        RequireNonNegative(opt.OneChild, $"{prefix}.one_child", "Leefkosten (1 kind) mogen niet negatief zijn.", errors);
        RequireNonNegative(opt.TwoChildren, $"{prefix}.two_children", "Leefkosten (2 kinderen) mogen niet negatief zijn.", errors);
        RequireNonNegative(opt.ThreeChildren, $"{prefix}.three_children", "Leefkosten (3 kinderen) mogen niet negatief zijn.", errors);
    }

    private static void ValidateTransportOption(TransportOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Transport", errors);
        RequireNonNegative(opt.PurchasePrice, $"{prefix}.purchasePrice", "Aankoopprijs mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MonthlyPurchase, $"{prefix}.monthlyPurchase", "Maandelijkse aankoopkost mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MonthlyCost, $"{prefix}.monthlyCost", "Maandelijkse gebruikskost mag niet negatief zijn.", errors);
        RequireNonNegative(opt.Space, $"{prefix}.space", "Aantal zitplaatsen mag niet negatief zijn.", errors);
    }

    private static void ValidateAutoInsuranceOption(AutoInsuranceOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Autoverzekering", errors);
        RequireNonNegative(opt.Franchise, $"{prefix}.franchise", "Franchise mag niet negatief zijn.", errors);
        RequireNonNegative(opt.YearlyCost, $"{prefix}.yearlyCost", "Jaarlijkse kost mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MonthlyCost, $"{prefix}.monthlyCost", "Maandelijkse kost mag niet negatief zijn.", errors);
        RequireNonNegative(opt.MonthlyCostSports, $"{prefix}.monthlyCostSports", "Maandelijkse kost (sportwagen) mag niet negatief zijn.", errors);
    }

    private static void ValidateGeneralInsuranceOption(GeneralInsuranceOptionConfigDto opt, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireNamedOption(opt, prefix, "Verzekering", errors);
        RequireNonNegative(opt.Franchise, $"{prefix}.franchise", "Franchise mag niet negatief zijn.", errors);

        if (opt.Costs == null) return;
        foreach (var kv in opt.Costs)
            RequireNonNegative(kv.Value, $"{prefix}.costs.{kv.Key}", $"Verzekeringskost '{kv.Key}' mag niet negatief zijn.", errors);
    }

    private static void ValidateEventCard(EventCardConfigDto card, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireText(card.Id, $"{prefix}.id", "EventCard-ID mag niet leeg zijn.", errors);
        RequireText(card.Title, $"{prefix}.title", "EventCard-titel mag niet leeg zijn.", errors);
        RequireText(card.Description, $"{prefix}.description", "EventCard-beschrijving mag niet leeg zijn.", errors);
        ValidateList(card.Options, $"{prefix}.options", (opt, p, e) => RequireText(opt.ConditionId, $"{p}.conditionId", "ConditionId mag niet leeg zijn.", e), errors);
    }

    private static void ValidatePartner(PartnerConfigDto partner, string prefix, Dictionary<string, List<string>> errors)
    {
        RequireText(partner.Id, $"{prefix}.id", "Partner-ID mag niet leeg zijn.", errors);
        RequireNonNegative(partner.Wage, $"{prefix}.wage", "Partnerloon mag niet negatief zijn.", errors);
        RequireNonNegative(partner.Savings, $"{prefix}.savings", "Spaargeld van partner mag niet negatief zijn.", errors);
    }

    private static void ValidateCurrency(CurrencyConfigDto? currency, Dictionary<string, List<string>> errors)
    {
        if (currency == null) return;
        RequireText(currency.Code, "currency.code", "Munteenheidscode mag niet leeg zijn.", errors);
        RequireText(currency.Symbol, "currency.symbol", "Munteenheidssymbool mag niet leeg zijn.", errors);
        if (currency.ExchangeRate <= 0)
            AddError(errors, "currency.exchangeRate", "Wisselkoers moet groter zijn dan 0.");
    }

    private static void ValidateList<T>(
        List<T>? items,
        string path,
        Action<T, string, Dictionary<string, List<string>>> validator,
        Dictionary<string, List<string>> errors)
    {
        if (items == null) return;
        for (var i = 0; i < items.Count; i++)
            validator(items[i], $"{path}[{i}]", errors);
    }

    private static void RequireNamedOption(NamedOptionDto opt, string prefix, string label, Dictionary<string, List<string>> errors)
    {
        RequireText(opt.Id, $"{prefix}.id", $"{label}-ID mag niet leeg zijn.", errors);
        RequireText(opt.NameKey, $"{prefix}.nameKey", $"{label}naam mag niet leeg zijn.", errors);
    }

    private static void RequireText(string? value, string key, string message, Dictionary<string, List<string>> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
            AddError(errors, key, message);
    }

    private static void RequireNonNegative(decimal? value, string key, string message, Dictionary<string, List<string>> errors)
    {
        if (value < 0)
            AddError(errors, key, message);
    }

    private static void RequireRange(decimal value, decimal min, decimal max, string key, string message, Dictionary<string, List<string>> errors)
    {
        if (value < min || value > max)
            AddError(errors, key, message);
    }

    private static void AddError(Dictionary<string, List<string>> errors, string key, string message)
    {
        if (!errors.TryGetValue(key, out var list))
        {
            list = [];
            errors[key] = list;
        }
        list.Add(message);
    }

    private static Dictionary<string, string[]> ToArrayMap(Dictionary<string, List<string>> errors) =>
        errors.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray());
}
