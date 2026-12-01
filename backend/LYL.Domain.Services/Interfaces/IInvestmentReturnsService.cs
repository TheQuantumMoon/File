using LYL.Api.Contracts.SecondWorkPhase;
using LYL.Domain.Model;
using LYL.Domain.Model.JsonModel;

namespace LYL.Domain.Services.Interfaces;

public interface IInvestmentReturnsService
{
    InvestmentTableResponse GetTableFor(InvestmentProfile profile);
    InvestmentTableResponse GetTableFor(InvestmentProfile profile, InvestmentData investmentData);
}
