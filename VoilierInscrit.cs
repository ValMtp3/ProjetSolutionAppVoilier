namespace ProjetSolutionAppVoilier;

public class VoilierInscrit
{
    private Voilier voilier;
    private Course course;
    private List<Personne> listePersonnes;
    private List<Entreprise> listeSpnosors;

    public VoilierInscrit(Voilier voilier, Course course, List<Personne> listePersonnes, List<Entreprise> listeSpnosors)
    {
        this.voilier = voilier;
        this.course = course;
        this.listePersonnes = listePersonnes;
        this.listeSpnosors = listeSpnosors;
    }

    public Voilier Voilier
    {
        get => voilier;
        set => voilier = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Course Course
    {
        get => course;
        set => course = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<Personne> ListePersonnes
    {
        get => listePersonnes;
        set => listePersonnes = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<Entreprise> ListeSpnosors
    {
        get => listeSpnosors;
        set => listeSpnosors = value ?? throw new ArgumentNullException(nameof(value));
    }
}