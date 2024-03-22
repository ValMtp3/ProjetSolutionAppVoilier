namespace ProjetSolutionAppVoilier;

public class TypePenalite
{
    private string code;
    private int duree;

    public TypePenalite(string code, int duree)
    {
        this.code = code;
        this.duree = duree;
    }

    public string Code
    {
        get => code;
        set => code = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int Duree
    {
        get => duree;
        set => duree = value;
    }
}