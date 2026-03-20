using FluentValidation;
using ExpertUnis.Models;

namespace ExpertUnis.Validators;

/// <summary>
/// Validateur pour le modèle Client
/// </summary>
public class ClientValidator : AbstractValidator<Client>
{
    public ClientValidator()
    {
        RuleFor(c => c.NomSociete)
            .NotEmpty().WithMessage("Le nom de l'entreprise est obligatoire")
            .Length(1, 255).WithMessage("Le nom de l'entreprise doit contenir entre 1 et 255 caractères");

        RuleFor(c => c.ClientResponsables)
            .NotEmpty().WithMessage("Au moins un utilisateur responsable doit être assigné");

        RuleFor(c => c.NomContact)
            .MaximumLength(100).WithMessage("Le nom d'utilisateur ne peut pas dépasser 100 caractères")
            .When(c => !string.IsNullOrEmpty(c.NomContact));

        RuleFor(c => c.PrenomContact)
            .MaximumLength(100).WithMessage("Le prénom ne peut pas dépasser 100 caractères")
            .When(c => !string.IsNullOrEmpty(c.PrenomContact));
    }
}

/// <summary>
/// Validateur pour le modèle Tache
/// </summary>
public class TacheValidator : AbstractValidator<Tache>
{
    public TacheValidator()
    {
        RuleFor(t => t.Titre)
            .NotEmpty().WithMessage("Le titre de la tâche est obligatoire")
            .Length(1, 500).WithMessage("Le titre doit contenir entre 1 et 500 caractères");

        RuleFor(t => t.ClientId)
            .NotEmpty().WithMessage("Un client doit être associé à la tâche");

        RuleFor(t => t.Deadline)
            .GreaterThan(DateTime.UtcNow).WithMessage("La date limite doit être dans le futur");

        RuleFor(t => t.TacheResponsables)
            .NotEmpty().WithMessage("Au moins un utilisateur responsable doit être assigné");

        // Service is now a separate entity, validate the collection
        RuleFor(t => t.TacheServices)
            .NotEmpty().WithMessage("Au moins un service est obligatoire");

        RuleFor(t => t.Priorite)
            .IsInEnum().WithMessage("La priorité doit être un type valide");

        RuleFor(t => t.Statut)
            .IsInEnum().WithMessage("Le statut doit être un type valide");
    }
}

/// <summary>
/// Validateur pour le modèle User
/// </summary>
public class UserValidator : AbstractValidator<User>
{
    public UserValidator()
    {
        RuleFor(u => u.UserName)
            .NotEmpty().WithMessage("Le nom d'utilisateur est obligatoire")
            .Length(2, 256).WithMessage("Le nom d'utilisateur doit contenir entre 2 et 256 caractères");

        RuleFor(u => u.Email)
            .NotEmpty().WithMessage("L'email est obligatoire")
            .EmailAddress().WithMessage("L'email doit être valide");

        RuleFor(u => u.Role)
            .IsInEnum().WithMessage("Le rôle doit être un type valide");
    }
}
