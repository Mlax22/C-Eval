namespace Evasion.Formules;

// Une classe par combinaison d'options, par héritage. Chaque nouvelle option double le nombre de
// classes, et les calculs sont recopiés d'une classe à l'autre. À REFACTORER (partie D).
public abstract class OptionFormule : IFormule
{
    protected readonly IFormule _formule; // la formule enveloppée

    protected OptionFormule(IFormule formule) => _formule = formule;

    // Par défaut, on reprend ce que dit la formule enveloppée
    public virtual string Description => _formule.Description;
    public int Nuits => _formule.Nuits;
    public int Voyageurs => _formule.Voyageurs;
    public virtual decimal Prix() => _formule.Prix();
}

// + 4 % du séjour, arrondi au centime
public class Assurance : OptionFormule
{
    public Assurance(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(_formule.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40 € par voyageur
public class Transfert : OptionFormule
{
    public Transfert(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + transfert aéroport";
    public override decimal Prix() => _formule.Prix() + 40m * Voyageurs;
}

// + 22 € par nuit et par voyageur
public class DemiPension : OptionFormule
{
    public DemiPension(IFormule formule) : base(formule) { }

    public override string Description => _formule.Description + " + demi-pension";
    public override decimal Prix() => _formule.Prix() + 22m * Nuits * Voyageurs;
}