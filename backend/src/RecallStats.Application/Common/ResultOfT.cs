namespace RecallStats.Application.Common;

/// <summary>Issue d'un cas d'usage qui produit une valeur : la valeur en cas de succès, ou une <see cref="Common.Error"/> métier.</summary>
/// <typeparam name="T">Type de la valeur produite.</typeparam>
public class Result<T> : Result
{
    private readonly T? _value;

    /// <summary>La valeur produite ; n'existe qu'en cas de succès.</summary>
    /// <exception cref="InvalidOperationException">Le résultat est en échec.</exception>
    public T Value
    {
        get
        {
            if (IsFailure)
            {
                throw new InvalidOperationException("Un résultat en échec n'a pas de valeur.");
            }

            // La valeur est forcément affectée quand le résultat est en succès.
            return _value!;
        }
    }

    private Result(T value)
        : base(true, Error.None)
    {
        _value = value;
    }

    private Result(Error error)
        : base(false, error)
    {
        _value = default;
    }

    /// <summary>Crée un résultat en succès portant une valeur.</summary>
    /// <param name="value">La valeur produite.</param>
    /// <returns>Le résultat en succès.</returns>
    public static Result<T> Success(T value) => new Result<T>(value);

    /// <summary>Crée un résultat en échec.</summary>
    /// <param name="error">L'erreur métier rencontrée.</param>
    /// <returns>Le résultat en échec.</returns>
    public static new Result<T> Failure(Error error) => new Result<T>(error);

    /// <summary>Permet d'écrire <c>return valeur;</c> dans un cas d'usage.</summary>
    /// <param name="value">La valeur produite.</param>
    public static implicit operator Result<T>(T value) => Success(value);

    /// <summary>Permet d'écrire <c>return XxxErrors.Yyy;</c> dans un cas d'usage.</summary>
    /// <param name="error">L'erreur métier rencontrée.</param>
    public static implicit operator Result<T>(Error error) => Failure(error);
}
