namespace EvolutionaryArchitecture.Shared.Common.BusinessRulesEngine;

public class BusinessRuleValidationException(string message) : InvalidOperationException(message);
