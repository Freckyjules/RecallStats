using RecallStats.Domain.Entities;
using RecallStats.Domain.Enums;
using RecallStats.Domain.Repositories;

namespace RecallStats.Application.Tests.Fakes;

/// <summary>Débriefs gardés en mémoire.</summary>
public class FakeGameDebriefRepository : IGameDebriefRepository
{
    private readonly List<GameDebrief> _debriefs;

    /// <summary>Débriefs enregistrés.</summary>
    public List<GameDebrief> Debriefs
    {
        get { return _debriefs; }
    }

    /// <summary>Initialise un dépôt vide.</summary>
    public FakeGameDebriefRepository()
    {
        _debriefs = new List<GameDebrief>();
    }

    /// <inheritdoc />
    public Task<IReadOnlyList<GameDebrief>> GetMatchupAsync(string puuid, string championId, string opponentId, LaneRole role, CancellationToken ct)
    {
        IReadOnlyList<GameDebrief> result = _debriefs
            .Where(d => d.Puuid == puuid && d.ChampionId == championId && d.OpponentId == opponentId && d.Role == role)
            .OrderByDescending(d => d.OccurredAt)
            .ToList();
        return Task.FromResult(result);
    }

    /// <inheritdoc />
    public Task<GameDebrief?> FindAsync(string puuid, string matchId, CancellationToken ct)
    {
        return Task.FromResult(_debriefs.FirstOrDefault(d => d.Puuid == puuid && d.MatchId == matchId));
    }

    /// <inheritdoc />
    public Task AddAsync(GameDebrief debrief, CancellationToken ct)
    {
        debrief.Id = _debriefs.Count + 1;
        _debriefs.Add(debrief);
        return Task.CompletedTask;
    }
}
