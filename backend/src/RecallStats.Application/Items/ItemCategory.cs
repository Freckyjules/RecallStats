namespace RecallStats.Application.Items;

/// <summary>Place d'un objet dans un build.</summary>
public enum ItemCategory
{
    /// <summary>Composant, objet de départ, potion, balise ou bottes simples : ne compte pas.</summary>
    Other,

    /// <summary>Objet terminé, qui compte dans l'ordre du build.</summary>
    Finished,

    /// <summary>Chaussures terminées, comptées à part.</summary>
    Boots
}
