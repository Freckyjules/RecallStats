namespace RecallStats.Application.Dtos;

/// <summary>Repère de l'axe vertical de la courbe : une division ou un palier.</summary>
public class RankAxisMarkDto
{
    private string _label;
    private int _score;

    /// <summary>Libellé affiché (ex. « Or II »).</summary>
    public string Label
    {
        get { return _label; }
        set { _label = value; }
    }

    /// <summary>Position du repère sur l'échelle des rangs.</summary>
    public int Score
    {
        get { return _score; }
        set { _score = value; }
    }

    /// <summary>Initialise un repère vide, pour la désérialisation.</summary>
    public RankAxisMarkDto()
    {
        _label = string.Empty;
        _score = 0;
    }

    /// <summary>Initialise un repère.</summary>
    /// <param name="label">Libellé affiché.</param>
    /// <param name="score">Position sur l'échelle.</param>
    public RankAxisMarkDto(string label, int score)
    {
        _label = label;
        _score = score;
    }
}
