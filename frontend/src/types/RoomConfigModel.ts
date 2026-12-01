import type { EventCardType } from "./EventCardType";

export interface CurrencyConfigDto {
  code: string;
  symbol: string;
  exchangeRate: number;
}

export interface JobConfigDto {
  jobId: string;
  title: string;
  brutStart: number;
  netStart: number;
  brutGrowth: number;
  netGrowth: number;
  pension: number;
  hasBenefits: boolean;
}

export interface CharacterConfigDto {
  characterId: string;
  name: string;
  age: number;
  education: string;
  interests: string;
  description: string;
  experience: string;
  parentalSupport: string;
  experienceInMonths: number;
  perks: string;
  jobs: JobConfigDto[];
}

export interface InvestmentProfileConfigDto {
  id: string;
  nameKey: string;
  rate: number;
  bullModifier: number;
  bearModifier: number;
}

export interface InvestmentDataConfigDto {
  config: {
    timeHorizonYears: number;
    inflationRate: number;
    savingsRate: number;
  };
  profiles: InvestmentProfileConfigDto[];
  principalAmounts: number[];
}

export interface RentOptionConfigDto {
  id: string;
  nameKey: string;
  spaceKey: string;
  space: number;
  mobilityKey: string;
  needsCar: boolean;
  monthly: number;
}

export interface SocialHousingConditionConfigDto {
  childDeduction: number;
  maxIncome: number;
  exampleIncome: number;
  exampleChildren: number;
}

export interface BuyOptionConfigDto {
  id: string;
  nameKey: string;
  spaceKey: string;
  space: number;
  mobilityKey: string;
  needsCar: boolean;
  price: number;
  maxLoan: number;
  oneTimeCosts: number;
  startBudget: number;
  monthlyLoan: number;
}

export interface LivingCostOptionConfigDto {
  id: string;
  nameKey: string;
  no_children: number | null;
  one_child: number | null;
  two_children: number | null;
  three_children: number | null;
}

export interface TransportOptionConfigDto {
  id: string;
  nameKey: string;
  infoKey: string;
  purchasePrice: number;
  monthlyPurchase: number;
  monthlyCost: number;
  space: number;
}

export interface AutoInsuranceOptionConfigDto {
  id: string;
  nameKey: string;
  descKey: string;
  coverageKey: string;
  franchise: number;
  yearlyCost: number;
  monthlyCost: number;
  monthlyCostSports: number;
}

export interface GeneralInsuranceOptionConfigDto {
  id: string;
  nameKey: string;
  infoKey: string;
  costsKey: string;
  franchise: number;
  costs: Record<string, number | undefined>;
}

export interface SavingsOptionConfigDto {
  id: string;
  nameKey: string;
  amountKey: string;
  returnKey: string;
  infoKey: string;
}

export interface DossierConfigDto {
  housing: {
    rent: {
      options: RentOptionConfigDto[];
      social_housing_conditions: SocialHousingConditionConfigDto;
    };
    buy: {
      options: BuyOptionConfigDto[];
    };
  };
  living_costs: {
    options: LivingCostOptionConfigDto[];
  };
  mobility: {
    transport: {
      options: TransportOptionConfigDto[];
    };
    auto_insurance: {
      options: AutoInsuranceOptionConfigDto[];
    };
  };
  general_insurance: {
    options: GeneralInsuranceOptionConfigDto[];
  };
  savings: {
    options: SavingsOptionConfigDto[];
  };
}

export interface EventCardOptionConfigDto {
  conditionId: string;
  labelKey: string;
  valueKey: string;
  amount?: number | null;
  usesFranchise?: boolean | null;
  multiplier?: string | null;
}

export interface EventCardConfigDto {
  id: string;
  title: string;
  description: string;
  type: EventCardType;
  relatedSkill?: string | null;
  requiredInsurance?: string | null;
  imageName?: string | null;
  options: EventCardOptionConfigDto[];
}

export interface PartnerConfigDto {
  id: string;
  wageKey: string;
  wage: number;
  savingsKey: string;
  savings: number;
}

export interface RoomConfigDto {
  isLocked: boolean;
  characters: CharacterConfigDto[];
  investments: InvestmentDataConfigDto;
  dossierData: DossierConfigDto;
  eventCards: EventCardConfigDto[];
  partners: PartnerConfigDto[];
  currency?: CurrencyConfigDto | null;
}
