namespace ProjetSolutionAppVoilier;

public class Entreprise
{
    private string nom;
    private string adresse;

    public Entreprise(string nom, string adresse)
    {
        this.nom = nom;
        this.adresse = adresse;
    }

    public string Nom
    {
        get => nom;
        set => nom = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Adresse
    {
        get => adresse;
        set => adresse = value ?? throw new ArgumentNullException(nameof(value));
    }
}