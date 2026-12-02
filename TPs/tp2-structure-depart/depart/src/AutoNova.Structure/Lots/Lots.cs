using AutoNova.Structure.Options;

namespace AutoNova.Structure.Lots;

/// <summary>Le composant : ce qu'on peut mettre dans une commande d'entreprise.</summary>
public interface IElementVendable
{
    string Nom { get; }
    decimal PrixHt { get; }
    int NombreVehicules { get; }
    IEnumerable<string> Lignes(int niveau = 0);
    bool Contient(IElementVendable element) => ReferenceEquals(this, element);
}

// Partie C.1 : la feuille
public class VehiculeVendu(IVehicule vehicule) : IElementVendable
{
    public string Nom => vehicule.Description;
    public decimal PrixHt => vehicule.PrixHt;
    public int NombreVehicules => 1;
    public IEnumerable<string> Lignes(int niveau = 0)
    {
        string retrait = new string(' ', niveau * 2);
        yield return $"{retrait}{Nom} : {PrixHt:0.##} €";
    }
}

// Partie C.2 : le composite
public class Lot(string nom) : IElementVendable
{
    private readonly List<IElementVendable> _elements = [];

    public string Nom => nom;

    public IReadOnlyList<IElementVendable> Elements => _elements;

    public Lot Ajouter(IElementVendable element)
    {
        if (element.Contient(this))
            throw new InvalidOperationException("Un lot ne peut pas se contenir lui-même.");

        _elements.Add(element);
        return this;
    }

    public bool Contient(IElementVendable element)
    {
        if (ReferenceEquals(this, element))
            return true;

        foreach (var enfant in _elements)
        {
            if (enfant.Contient(element))
                return true;
        }
        return false;
    }

    public Lot Ajouter(IVehicule vehicule) => Ajouter(new VehiculeVendu(vehicule));

    public decimal PrixHt => _elements.Sum(element => element.PrixHt);

    public int NombreVehicules => _elements.Sum(element => element.NombreVehicules);

    // Partie C.3
    public IEnumerable<string> Lignes(int niveau = 0)
    {
        string retrait = new string(' ', niveau * 2);
        yield return $"{retrait}{Nom} ({NombreVehicules} véhicules) : {PrixHt:0.##} €";
        foreach (var element in _elements)
        {
            foreach (string ligne in element.Lignes(niveau + 1))
                yield return ligne;
        }
    }
}
