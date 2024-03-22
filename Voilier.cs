namespace ProjetSolutionAppVoilier;

public class Voilier
{
    private int numero;
    private string nom;
    private double longueur;

    public Voilier(int numero, string nom, double longueur)
    {
        this.numero = numero;
        this.nom = nom;
        this.longueur = longueur;
    }

    public int Numero
    {
        get => numero;
        set => numero = value;
    }

    public string Nom
    {
        get => nom;
        set => nom = value ?? throw new ArgumentNullException(nameof(value));
    }

    public double Longueur
    {
        get => longueur;
        set => longueur = value;
    }
}