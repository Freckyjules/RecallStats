using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Notes de matchup, en mémoire.</summary>
public class FakeMatchupNoteRepository : IMatchupNoteRepository
{
    private readonly List<MatchupNote> _notes;

    /// <summary>Toutes les notes, tous comptes confondus.</summary>
    public List<MatchupNote> Notes
    {
        get { return _notes; }
    }

    /// <summary>Initialise un stockage vide.</summary>
    public FakeMatchupNoteRepository()
    {
        _notes = new List<MatchupNote>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MatchupNote>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        IReadOnlyList<MatchupNote> result = _notes
            .Where(n => n.Puuid == puuid && n.ChampionId == championId && n.OpponentId == opponentId && n.Role == role)
            .OrderByDescending(n => n.OccurredAt)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MatchupNote>> GetAllAsync(string puuid, CancellationToken ct)
    {
        return Task.FromResult<IReadOnlyList<MatchupNote>>(_notes.Where(n => n.Puuid == puuid).ToList());
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<MatchupNote>> GetByMatchesAsync(string puuid, IReadOnlyCollection<string> matchIds, CancellationToken ct)
    {
        IReadOnlyList<MatchupNote> result = _notes.Where(n => n.Puuid == puuid && n.MatchId is not null && matchIds.Contains(n.MatchId)).ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<MatchupNote?> FindAsync(string puuid, int id, CancellationToken ct) => Task.FromResult(_notes.FirstOrDefault(n => n.Puuid == puuid && n.Id == id));

    /// <inheritdoc />
    public Task AddAsync(MatchupNote note, CancellationToken ct)
    {
        note.Id = _notes.Count + 1;
        _notes.Add(note);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateTextAsync(int id, string text, CancellationToken ct)
    {
        _notes.Single(n => n.Id == id).Text = text;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(int id, CancellationToken ct)
    {
        _notes.RemoveAll(n => n.Id == id);
        return Task.CompletedTask;
    }
}
