namespace ProjetSolutionAppVoilier;

public class Personne
{
    private string nom;
    private string prenom;
    private string role;

    public Personne(string nom, string prenom, string role)
    {
        this.nom = nom;
        this.prenom = prenom;
        this.role = role;
    }

    public string Nom
    {
        get => nom;
        set => nom = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Prenom
    {
        get => prenom;
        set => prenom = value ?? throw new ArgumentNullException(nameof(value));
    }

    public string Role
    {
        get => role;
        set => role = value ?? throw new ArgumentNullException(nameof(value));
    }
}