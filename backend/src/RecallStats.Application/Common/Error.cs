namespace RecallStats.Application.Common;

/// <summary>Erreur métier attendue, renvoyée dans un <see cref="Result"/> plutôt que levée en exception.</summary>
public class Error
{
    /// <summary>Absence d'erreur, portée par un résultat en succès.</summary>
    public static readonly Error None = new Error(string.Empty, string.Empty, ErrorType.None);

    private readonly string _code;
    private readonly string _message;
    private readonly ErrorType _type;

    /// <summary>Identifiant stable de l'erreur, sur lequel le front s'appuie (ex. <c>TrackedAccount.PlayerNotFound</c>).</summary>
    public string Code
    {
        get { return _code; }
    }

    /// <summary>Message en français, destiné à être affiché à l'utilisateur.</summary>
    public string Message
    {
        get { return _message; }
    }

    /// <summary>Nature de l'erreur, qui détermine le code HTTP renvoyé.</summary>
    public ErrorType Type
    {
        get { return _type; }
    }

    private Error(string code, string message, ErrorType type)
    {
        _code = code;
        _message = message;
        _type = type;
    }

    /// <summary>Crée une erreur de demande invalide.</summary>
    /// <param name="code">Identifiant stable de l'erreur.</param>
    /// <param name="message">Message affiché à l'utilisateur.</param>
    /// <returns>L'erreur de type <see cref="ErrorType.Validation"/>.</returns>
    public static Error Validation(string code, string message) => new Error(code, message, ErrorType.Validation);

    /// <summary>Crée une erreur d'appelant non authentifié.</summary>
    /// <param name="code">Identifiant stable de l'erreur.</param>
    /// <param name="message">Message affiché à l'utilisateur.</param>
    /// <returns>L'erreur de type <see cref="ErrorType.Unauthorized"/>.</returns>
    public static Error Unauthorized(string code, string message) => new Error(code, message, ErrorType.Unauthorized);

    /// <summary>Crée une erreur d'action interdite.</summary>
    /// <param name="code">Identifiant stable de l'erreur.</param>
    /// <param name="message">Message affiché à l'utilisateur.</param>
    /// <returns>L'erreur de type <see cref="ErrorType.Forbidden"/>.</returns>
    public static Error Forbidden(string code, string message) => new Error(code, message, ErrorType.Forbidden);

    /// <summary>Crée une erreur de ressource introuvable.</summary>
    /// <param name="code">Identifiant stable de l'erreur.</param>
    /// <param name="message">Message affiché à l'utilisateur.</param>
    /// <returns>L'erreur de type <see cref="ErrorType.NotFound"/>.</returns>
    public static Error NotFound(string code, string message) => new Error(code, message, ErrorType.NotFound);

    /// <summary>Crée une erreur de conflit avec l'état actuel.</summary>
    /// <param name="code">Identifiant stable de l'erreur.</param>
    /// <param name="message">Message affiché à l'utilisateur.</param>
    /// <returns>L'erreur de type <see cref="ErrorType.Conflict"/>.</returns>
    public static Error Conflict(string code, string message) => new Error(code, message, ErrorType.Conflict);
}
