namespace RecallStats.Application.Common;

/// <summary>Issue d'un cas d'usage sans valeur de retour : un succès, ou une <see cref="Common.Error"/> métier.</summary>
public class Result
{
    private readonly bool _isSuccess;
    private readonly Error _error;

    /// <summary>Indique que le cas d'usage a abouti.</summary>
    public bool IsSuccess
    {
        get { return _isSuccess; }
    }

    /// <summary>Indique que le cas d'usage a échoué sur une erreur métier.</summary>
    public bool IsFailure => !_isSuccess;

    /// <summary>L'erreur métier en cas d'échec, <see cref="Error.None"/> en cas de succès.</summary>
    public Error Error
    {
        get { return _error; }
    }

    /// <summary>Initialise un résultat ; réservé aux fabriques et aux classes dérivées.</summary>
    /// <param name="isSuccess">Indique si le cas d'usage a abouti.</param>
    /// <param name="error">L'erreur en cas d'échec, <see cref="Error.None"/> sinon.</param>
    protected Result(bool isSuccess, Error error)
    {
        _isSuccess = isSuccess;
        _error = error;
    }

    /// <summary>Crée un résultat en succès.</summary>
    /// <returns>Le résultat en succès.</returns>
    public static Result Success() => new Result(true, Error.None);

    /// <summary>Crée un résultat en échec.</summary>
    /// <param name="error">L'erreur métier rencontrée.</param>
    /// <returns>Le résultat en échec.</returns>
    public static Result Failure(Error error) => new Result(false, error);

    /// <summary>Permet d'écrire <c>return XxxErrors.Yyy;</c> dans un cas d'usage.</summary>
    /// <param name="error">L'erreur métier rencontrée.</param>
    public static implicit operator Result(Error error) => Failure(error);
}
