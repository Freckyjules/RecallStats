namespace RecallStats.Infrastructure.Riot;

/// <summary>Configuration de l'accès à l'API Riot (section <c>Riot</c>).</summary>
public class RiotOptions
{
    /// <summary>Nom de la section de configuration.</summary>
    public const string SectionName = "Riot";

    private string _apiKey;
    private int _timeoutSeconds;

    /// <summary>Clé d'API Riot ; secret, jamais dans <c>appsettings.json</c> (user-secrets en développement).</summary>
    public string ApiKey
    {
        get { return _apiKey; }
        set { _apiKey = value; }
    }

    /// <summary>Délai maximal d'attente d'une réponse de Riot, en secondes.</summary>
    public int TimeoutSeconds
    {
        get { return _timeoutSeconds; }
        set { _timeoutSeconds = value; }
    }

    /// <summary>Initialise une configuration vide, avec un délai de 10 secondes.</summary>
    public RiotOptions()
    {
        _apiKey = string.Empty;
        _timeoutSeconds = 10;
    }
}
