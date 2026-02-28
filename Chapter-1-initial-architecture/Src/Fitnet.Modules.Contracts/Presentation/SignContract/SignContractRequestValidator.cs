namespace EvolutionaryArchitecture.Fitnet.Modules.Contracts.Presentation.SignContract;

using FluentValidation;

internal sealed class SignContractRequestValidator : AbstractValidator<SignContractRequest>
{
    public SignContractRequestValidator() => RuleFor(signContractRequest => signContractRequest.SignedAt)
            .NotEmpty();
}
