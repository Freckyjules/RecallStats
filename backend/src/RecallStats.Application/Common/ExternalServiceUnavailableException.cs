namespace RecallStats.Application.Common;

/// <summary>Levée quand un service externe (l'API Riot) ne répond pas ou refuse la demande : c'est une panne, pas une erreur métier.</summary>
public class ExternalServiceUnavailableException : Exception
{
    private readonly string _serviceName;

    /// <summary>Nom du service indisponible, pour le message affiché et les logs.</summary>
    public string ServiceName
    {
        get { return _serviceName; }
    }

    /// <summary>Initialise l'exception pour un service et une cause donnés.</summary>
    /// <param name="serviceName">Nom du service indisponible (ex. « Riot »).</param>
    /// <param name="message">Description technique de la panne, pour les logs.</param>
    /// <param name="innerException">L'exception d'origine, s'il y en a une.</param>
    public ExternalServiceUnavailableException(string serviceName, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        _serviceName = serviceName;
    }
}
