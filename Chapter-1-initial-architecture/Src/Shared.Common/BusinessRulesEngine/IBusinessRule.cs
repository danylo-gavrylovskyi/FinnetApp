namespace EvolutionaryArchitecture.Shared.Common.BusinessRulesEngine;

public interface IBusinessRule
{
    bool IsMet();
    string Error { get; }
}
