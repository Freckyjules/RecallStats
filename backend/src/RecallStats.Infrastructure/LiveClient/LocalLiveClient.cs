using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using RecallStats.Application.Dtos;
using RecallStats.Application.Interfaces;
using RecallStats.Infrastructure.Riot;

namespace RecallStats.Infrastructure.LiveClient;

/// <summary>Lecture de l'API « Live Client Data » que le jeu expose sur la machine du joueur pendant une partie.</summary>
public class LocalLiveClient : ILiveClient
{
    /// <summary>Adresse fixe de l'API du jeu, accessible seulement depuis cette machine.</summary>
    public const string BaseAddress = "https://127.0.0.1:2999";

    private const string ChampionKeyPrefix = "game_character_displayname_";

    private readonly HttpClient _httpClient;
    private readonly ILogger<LocalLiveClient> _logger;

    /// <summary>Initialise le client ; le <see cref="HttpClient"/> porte déjà l'adresse, le délai court et le certificat du jeu.</summary>
    /// <param name="httpClient">Le client HTTP configuré pour le jeu.</param>
    /// <param name="logger">Le journal des lectures.</param>
    public LocalLiveClient(HttpClient httpClient, ILogger<LocalLiveClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<LiveClientGameDto?> GetGameAsync(CancellationToken ct)
    {
        try
        {
            // Pendant le chargement, le jeu répond par une erreur : la partie n'a pas encore commencé.
            using HttpResponseMessage response = await _httpClient.GetAsync("/liveclientdata/allgamedata", ct);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            LiveClientResponse? game = await response.Content.ReadFromJsonAsync<LiveClientResponse>(ct);
            return game is null ? null : ToDto(game);
        }
        catch (HttpRequestException)
        {
            // Jeu fermé : c'est la situation normale entre deux parties.
            return null;
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Réponse illisible du client de jeu");
            return null;
        }
    }

    private static LiveClientGameDto ToDto(LiveClientResponse game)
    {
        LiveClientGameDto dto = new LiveClientGameDto
        {
            GameMode = game.GameData.GameMode,
            GameTimeSeconds = game.GameData.GameTime,
            ActiveRiotId = game.ActivePlayer?.RiotId ?? game.ActivePlayer?.SummonerName
        };
        foreach (LiveClientPlayerResponse player in game.AllPlayers)
        {
            dto.Players.Add(new LiveClientPlayerDto
            {
                RiotId = player.RiotId ?? player.SummonerName ?? string.Empty,
                ChampionId = ChampionId(player),
                Team = player.Team,
                Role = RiotQueues.FromPosition(player.Position)
            });
        }

        return dto;
    }

    // championName est traduit dans la langue du jeu ; rawChampionName porte l'identifiant stable.
    private static string ChampionId(LiveClientPlayerResponse player)
    {
        return player.RawChampionName.StartsWith(ChampionKeyPrefix, StringComparison.OrdinalIgnoreCase)
            ? player.RawChampionName[ChampionKeyPrefix.Length..]
            : player.ChampionName;
    }
}
