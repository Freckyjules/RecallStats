using System.Globalization;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Entities;

namespace RecallStats.Application.MatchupNotes;

/// <summary>Règles d'écriture et d'affichage des notes.</summary>
public static class NoteTexts
{
    /// <summary>Longueur maximale d'une note, en caractères.</summary>
    public const int MaxLength = 500;

    /// <summary>Prépare un texte saisi : espaces autour retirés, coupé à la longueur maximale.</summary>
    /// <param name="text">Le texte saisi.</param>
    /// <returns>Le texte à enregistrer, vide si rien n'a été écrit.</returns>
    /// <remarks>L'écran empêche déjà de dépasser la limite ; la coupe protège la base.</remarks>
    public static string Clean(string? text)
    {
        string trimmed = (text ?? string.Empty).Trim();
        return trimmed.Length <= MaxLength ? trimmed : trimmed[..MaxLength];
    }

    /// <summary>Prépare une note pour l'affichage.</summary>
    /// <param name="note">La note.</param>
    /// <param name="timeProvider">Le fuseau du joueur.</param>
    /// <returns>La note avec son entête, ex. « 11/12/2026 · Défaite ».</returns>
    public static MatchupNoteDto ToDto(MatchupNote note, TimeProvider timeProvider)
    {
        string date = StatsPeriodRange.LocalDate(note.OccurredAt, timeProvider).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        string origin = note.Win == true ? "Victoire" : "Défaite";
        return new MatchupNoteDto { Id = note.Id, Heading = $"{date} · {origin}", Win = note.Win, Text = note.Text };
    }
}
