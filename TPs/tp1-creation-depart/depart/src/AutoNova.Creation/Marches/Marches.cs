using System.Globalization;
using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Marches;

// Bonus : Abstract Factory. À vous de concevoir la fabrique abstraite et ses produits.
public interface IParametresMarche
{
    decimal TauxTva { get; }
}

public class ParametresFrance : ParametresVente, IParametresMarche
{
}

public interface IFormatPrix
{
    string Formater(decimal prixTtc);
}

public class FormatPrixFrance : IFormatPrix
{
    public string Formater(decimal prixTtc) =>
        prixTtc.ToString("F2", CultureInfo.GetCultureInfo("fr-FR")) + " €";
}

public class FormatPrixSuisse : IFormatPrix
{
    public string Formater(decimal prixTtc) =>
        "CHF " + prixTtc.ToString("F2", CultureInfo.InvariantCulture);
}

public class ParametresSuisse : IParametresMarche
{
    public decimal TauxTva => 0.081m;
}

public interface IMarche
{
    IParametresMarche CreerParametres();
    IFormatPrix CreerFormatPrix();
}

public class MarcheFrance : IMarche
{
    public IParametresMarche CreerParametres() => new ParametresFrance();
    public IFormatPrix CreerFormatPrix() => new FormatPrixFrance();
}

public class MarcheSuisse : IMarche
{
    public IParametresMarche CreerParametres() => new ParametresSuisse();
    public IFormatPrix CreerFormatPrix() => new FormatPrixSuisse();
}

public class Vitrine(IMarche marche)
{
    public string PrixAffiche(Modele modele)
    {
        IParametresMarche parametres = marche.CreerParametres();
        IFormatPrix format = marche.CreerFormatPrix();
        decimal prixTtc = Math.Round(modele.PrixHt * (1 + parametres.TauxTva), 2);
        return format.Formater(prixTtc);
    }
}
