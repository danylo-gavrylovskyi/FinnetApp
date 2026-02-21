namespace EvolutionaryArchitecture.Fitnet.Contracts.SignContract;

using FluentValidation;
using Modules.Contracts.Presentation;

internal sealed class SignContractRequestValidator : AbstractValidator<SignContractRequest>
{
    public SignContractRequestValidator() => RuleFor(signContractRequest => signContractRequest.SignedAt)
            .NotEmpty();
}
