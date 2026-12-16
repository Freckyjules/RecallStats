using RecallStats.AcceptanceTests.Support;
using RecallStats.Application.Dtos;
using RecallStats.Application.PlayerStats;
using RecallStats.Domain.Enums;
using Reqnroll;
using Xunit;

namespace RecallStats.AcceptanceTests.Steps;

/// <summary>Étapes de la fonctionnalité « Statistiques du joueur » (US-1.2), jouées sur l'API.</summary>
/// <remarks>« Afficher » signifie ici que l'API renvoie la valeur que l'écran reprend telle quelle.</remarks>
[Binding]
public class PlayerStatsSteps
{
    private const string NoGamesText = "Aucune partie sur cette période";

    private readonly ScenarioContextApi _context;

    /// <summary>Initialise les étapes avec l'état du scénario.</summary>
    /// <param name="context">L'état du scénario, injecté par Reqnroll.</param>
    public PlayerStatsSteps(ScenarioContextApi context)
    {
        _context = context;
    }

    /// <summary>Place le compte suivi à un rang dans une file.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="rank">Le rang en français.</param>
    /// <param name="leaguePoints">Les LP.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} est classé {string} avec {int} LP en {string}")]
    public void GivenIsRanked(string riotId, string rank, int leaguePoints, string queue) => SetRank(rank, leaguePoints, queue);

    /// <summary>Retire tout classement dans une file.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} n'a pas de classement en {string}")]
    public void GivenIsUnranked(string riotId, string queue) => _context.Riot.RemoveRank(RankParser.Queue(queue));

    /// <summary>Fixe le bilan de la saison.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="losses">Défaites.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} a gagné {int} parties et perdu {int} en {string} pendant la saison en cours")]
    public void GivenSeasonRecord(string riotId, int wins, int losses, string queue) => _context.Riot.SetSeasonRecord(RankParser.Queue(queue), wins, losses);

    /// <summary>Ajoute des parties jouées il y a quelques jours.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="losses">Défaites.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} a gagné {int} parties et perdu {int} en {string} pendant les 30 derniers jours")]
    public void GivenLast30DaysRecord(string riotId, int wins, int losses, string queue)
    {
        AddMatches(RankParser.MatchQueue(queue), _context.Time.GetUtcNow().AddDays(-5), wins, losses);
    }

    /// <summary>Ajoute des parties jouées entre deux dates.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="wins">Victoires.</param>
    /// <param name="losses">Défaites.</param>
    /// <param name="queue">La file.</param>
    /// <param name="from">Premier jour, JJ/MM/AAAA.</param>
    /// <param name="to">Dernier jour, JJ/MM/AAAA.</param>
    [Given("{string} a gagné {int} parties et perdu {int} en {string} entre le {word} et le {word}")]
    public void GivenCustomPeriodRecord(string riotId, int wins, int losses, string queue, string from, string to)
    {
        DateOnly first = RankParser.Date(from);
        DateOnly middle = first.AddDays((RankParser.Date(to).DayNumber - first.DayNumber) / 2);
        DateTimeOffset gameEndAt = new DateTimeOffset(middle.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
        AddMatches(RankParser.MatchQueue(queue), gameEndAt, wins, losses);
    }

    /// <summary>Aucune partie dans la file : rien à déclarer chez le faux Riot.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} n'a joué aucune partie en {string} pendant les 30 derniers jours")]
    public void GivenNoGamesLast30Days(string riotId, string queue)
    {
    }

    /// <summary>Le rang a changé depuis le dernier chargement des statistiques.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    /// <param name="rank">Le nouveau rang.</param>
    /// <param name="leaguePoints">Les nouveaux LP.</param>
    /// <param name="queue">La file.</param>
    [Given("{string} est passé {string} avec {int} LP en {string} depuis la dernière ouverture")]
    [Given("{string} est passé {string} avec {int} LP en {string} depuis le dernier affichage")]
    public async Task GivenRankChangedSinceLastLoadAsync(string riotId, string rank, int leaguePoints, string queue)
    {
        if (!_context.Riot.HasRank(RankParser.Queue(queue)))
        {
            SetRank("Or II", 45, queue);
        }

        await _context.LoadStatsAsync();
        SetRank(rank, leaguePoints, queue);
    }

    /// <summary>Les statistiques ont été chargées il y a quelques heures.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="display">Le rang affiché, ex. « Or II 45 LP ».</param>
    /// <param name="hours">Il y a combien d'heures.</param>
    [Given("la file {string} affiche {string}, mis à jour il y a {int} heures")]
    public async Task GivenStatsLoadedHoursAgoAsync(string queue, string display, int hours)
    {
        string[] words = display.Split(' ');
        int leaguePoints = int.Parse(words[^2]);
        SetRank(string.Join(' ', words[..^2]), leaguePoints, queue);
        await _context.LoadStatsAsync();
        _context.Time.Advance(TimeSpan.FromHours(hours));
    }

    /// <summary>Rien n'a encore été chargé : c'est l'état de départ.</summary>
    /// <param name="riotId">Le compte suivi.</param>
    [Given("aucune statistique de {string} n'a encore été chargée")]
    public void GivenNoStatsLoaded(string riotId)
    {
    }

    /// <summary>Ouvre l'écran des statistiques, sur la période par défaut.</summary>
    [When("j'ouvre mes statistiques")]
    public async Task WhenIOpenMyStatsAsync() => await _context.LoadStatsAsync(string.Empty);

    /// <summary>Choisit une période prédéfinie.</summary>
    /// <param name="period">« Saison en cours » ou « 30 derniers jours ».</param>
    [When("je choisis la période {string}")]
    public async Task WhenIChoosePeriodAsync(string period)
    {
        StatsPeriod value = period == "30 derniers jours" ? StatsPeriod.Last30Days : StatsPeriod.Season;
        await _context.LoadStatsAsync($"period={value}");

        // Le filtre de période est partagé : la courbe d'évolution, les stats par rôle et par champion suivent.
        await _context.LoadHistoryAsync();
        await _context.LoadRoleStatsAsync();
        await _context.LoadChampionStatsAsync();
    }

    /// <summary>Choisit une période entre deux dates.</summary>
    /// <param name="from">Premier jour, JJ/MM/AAAA.</param>
    /// <param name="to">Dernier jour, JJ/MM/AAAA.</param>
    [When("je choisis une période du {word} au {word}")]
    public async Task WhenIChooseCustomPeriodAsync(string from, string to)
    {
        await _context.LoadStatsAsync($"period={StatsPeriod.Custom}&from={RankParser.Date(from):yyyy-MM-dd}&to={RankParser.Date(to):yyyy-MM-dd}");
    }

    /// <summary>Termine une partie gagnée ; l'écran se met à jour de lui-même.</summary>
    /// <param name="queue">La file.</param>
    [When("je termine une partie classée {string} par une victoire")]
    public async Task WhenIWinAGameAsync(string queue)
    {
        RankedQueue rankedQueue = RankParser.Queue(queue);
        QueueStatsDto before = Queue(await _context.CurrentStatsAsync(), queue);
        _context.Riot.SetSeasonRecord(rankedQueue, before.Wins + 1, before.Losses);
        _context.Riot.AddMatch(RankParser.MatchQueue(queue), _context.Time.GetUtcNow(), true);
        await _context.LoadStatsAsync();
    }

    /// <summary>Demande une mise à jour des statistiques, sur la période affichée.</summary>
    [When("j'appuie sur \"Actualiser\"")]
    public async Task WhenIRefreshAsync() => await _context.LoadStatsAsync();

    /// <summary>Vérifie ce qu'affiche une file : rang et LP, « Non classé » ou « Aucune partie sur cette période ».</summary>
    /// <param name="queue">La file.</param>
    /// <param name="text">Le texte attendu.</param>
    [Then("la file {string} affiche {string}")]
    [Then("la file {string} affiche toujours {string}")]
    public async Task ThenQueueDisplaysAsync(string queue, string text)
    {
        QueueStatsDto stats = Queue(await _context.CurrentStatsAsync(), queue);

        if (text == NoGamesText)
        {
            Assert.Equal(0, stats.Games);
        }
        else if (text == RankLabels.Unranked)
        {
            Assert.False(stats.IsRanked);
            Assert.Equal(RankLabels.Unranked, stats.RankLabel);
        }
        else
        {
            Assert.Equal(text, $"{stats.RankLabel} {stats.LeaguePoints} LP");
        }
    }

    /// <summary>Vérifie l'ordre des files.</summary>
    /// <param name="first">La file attendue en premier.</param>
    /// <param name="second">La file attendue ensuite.</param>
    [Then("la file {string} est affichée avant la file {string}")]
    public async Task ThenQueueIsDisplayedBeforeAsync(string first, string second)
    {
        List<string> labels = (await _context.CurrentStatsAsync()).Queues.Select(q => q.QueueLabel).ToList();

        Assert.True(labels.IndexOf(first) < labels.IndexOf(second));
    }

    /// <summary>Vérifie la période sélectionnée.</summary>
    /// <param name="period">Le libellé de la période.</param>
    [Then("la période sélectionnée est {string}")]
    public async Task ThenSelectedPeriodIsAsync(string period)
    {
        StatsPeriod expected = period == "30 derniers jours" ? StatsPeriod.Last30Days : StatsPeriod.Season;

        Assert.Equal(expected, (await _context.CurrentStatsAsync()).Period);
    }

    /// <summary>Vérifie le bilan d'une file sur la période.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="wins">Victoires attendues.</param>
    /// <param name="losses">Défaites attendues.</param>
    [Then("la file {string} affiche {int} victoires et {int} défaites")]
    public async Task ThenQueueRecordIsAsync(string queue, int wins, int losses)
    {
        QueueStatsDto stats = Queue(await _context.CurrentStatsAsync(), queue);

        Assert.Equal(wins, stats.Wins);
        Assert.Equal(losses, stats.Losses);
    }

    /// <summary>Vérifie le pourcentage de victoires, écrit comme à l'écran.</summary>
    /// <param name="queue">La file.</param>
    /// <param name="percentage">Le pourcentage attendu (« 66,7 % »).</param>
    [Then("la file {string} affiche un pourcentage de victoires de {string}")]
    public async Task ThenQueueWinRateIsAsync(string queue, string percentage)
    {
        QueueStatsDto stats = Queue(await _context.CurrentStatsAsync(), queue);

        Assert.Equal(percentage, RankParser.Percentage(stats.WinRate));
    }

    /// <summary>Vérifie que la mise à jour est signalée en échec.</summary>
    [Then("le message \"La mise à jour a échoué\" est affiché à côté du bouton \"Actualiser\"")]
    public async Task ThenRefreshFailureIsShownAsync() => Assert.True((await _context.CurrentStatsAsync()).RefreshFailed);

    /// <summary>Vérifie l'ancienneté des statistiques affichées, écrite comme à l'écran.</summary>
    /// <param name="text">Le texte attendu, ex. « Dernière mise à jour : il y a 2 h ».</param>
    [Then("le texte {string} est affiché")]
    public async Task ThenTextIsDisplayedAsync(string text)
    {
        if (text.StartsWith(RankHistorySteps.HistoryStartText, StringComparison.Ordinal))
        {
            RankHistoryDto history = await _context.CurrentHistoryAsync();
            Assert.Equal(text, $"{RankHistorySteps.HistoryStartText}{history.HistoryStart:dd/MM/yyyy}");
            return;
        }

        MatchupDto? matchup = _context.MatchupPage ?? (_context.HasLive ? _context.LastLive.Matchup : null);
        if (text == TopPlayerItemsSteps.NoGamesText)
        {
            Assert.Equal(0, _context.TopItems?.Items.Games);
            return;
        }

        if (text == MatchupItemsSteps.NoItemsText)
        {
            Assert.Equal(0, matchup?.Items.Games);
            return;
        }

        if (matchup is not null)
        {
            Assert.Equal(text, MatchupSteps.HistoryText(matchup));
            return;
        }

        PlayerStatsDto stats = await _context.CurrentStatsAsync();
        int hours = (int)(_context.Time.GetUtcNow() - stats.UpdatedAt).TotalHours;

        Assert.Equal(text, $"Dernière mise à jour : il y a {hours} h");
    }

    private void SetRank(string rank, int leaguePoints, string queue)
    {
        (string tier, string division) = RankParser.Rank(rank);
        _context.Riot.SetRank(RankParser.Queue(queue), tier, division, leaguePoints);
    }

    private void AddMatches(MatchQueue queue, DateTimeOffset gameEndAt, int wins, int losses)
    {
        for (int i = 0; i < wins + losses; i++)
        {
            _context.Riot.AddMatch(queue, gameEndAt.AddMinutes(-40 * i), i < wins);
        }
    }

    private static QueueStatsDto Queue(PlayerStatsDto stats, string label) => stats.Queues.Single(q => q.QueueLabel == label);
}
