namespace ProjetSolutionAppVoilier;

public class Course
{
    private string nom;
    private DateTime date;
    private List<VoilierInscrit> listeVoilierInscrits;
    private List<VoilierEnCourse> listeVoilierEnCourse;

    public Course(string nom, DateTime date, List<VoilierInscrit> listeVoilierInscrits, List<VoilierEnCourse> listeVoilierEnCourse)
    {
        this.nom = nom;
        this.date = date;
        this.listeVoilierInscrits = listeVoilierInscrits;
        this.listeVoilierEnCourse = listeVoilierEnCourse;
    }

    public string Nom
    {
        get => nom;
        set => nom = value ?? throw new ArgumentNullException(nameof(value));
    }

    public DateTime Date
    {
        get => date;
        set => date = value;
    }

    public List<VoilierInscrit> ListeVoilierInscrits
    {
        get => listeVoilierInscrits;
        set => listeVoilierInscrits = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<VoilierEnCourse> ListeVoilierEnCourse
    {
        get => listeVoilierEnCourse;
        set => listeVoilierEnCourse = value ?? throw new ArgumentNullException(nameof(value));
    }
}