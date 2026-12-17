namespace RecallStats.Application.Items;

/// <summary>Place d'un objet dans un build.</summary>
public enum ItemCategory
{
    /// <summary>Composant, objet de départ ou bottes simples : ne compte pas dans le build.</summary>
    Other,

    /// <summary>Potion, élixir, balise ou trinket : ne compte ni dans le build ni comme objet de départ.</summary>
    Consumable,

    /// <summary>Objet terminé, qui compte dans l'ordre du build.</summary>
    Finished,

    /// <summary>Chaussures terminées, comptées à part.</summary>
    Boots
}
