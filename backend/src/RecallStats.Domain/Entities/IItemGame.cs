namespace RecallStats.Domain.Entities;

/// <summary>Partie dont on connaît les objets achetés, quel que soit le joueur.</summary>
public interface IItemGame
{
    /// <summary>Indique que le joueur a gagné.</summary>
    bool Win { get; }

    /// <summary>Identifiants des objets achetés, dans l'ordre ; <c>null</c> tant qu'ils ne sont pas lus.</summary>
    List<int>? PurchasedItems { get; }
}
