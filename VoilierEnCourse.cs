namespace ProjetSolutionAppVoilier;

public class VoilierEnCourse
{
    private VoilierInscrit voilierInscrit;
    private double tempsBrut;
    private double tempsReel;
    private List<TypePenalite> listePenalites;

    public VoilierEnCourse(VoilierInscrit voilierInscrit, double tempsBrut, double tempsReel, List<TypePenalite> listePenalites)
    {
        this.voilierInscrit = voilierInscrit;
        this.tempsBrut = tempsBrut;
        this.tempsReel = tempsReel;
        this.listePenalites = listePenalites;
    }

    public VoilierInscrit VoilierInscrit
    {
        get => voilierInscrit;
        set => voilierInscrit = value ?? throw new ArgumentNullException(nameof(value));
    }

    public double TempsBrut
    {
        get => tempsBrut;
        set => tempsBrut = value;
    }

    public double TempsReel
    {
        get => tempsReel;
        set => tempsReel = value;
    }

    public List<TypePenalite> ListePenalites
    {
        get => listePenalites;
        set => listePenalites = value ?? throw new ArgumentNullException(nameof(value));
    }
}