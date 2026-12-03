namespace Evasion.Sejours;

// Partie B : complétez ce constructeur de séjours.
// Chaque étape mémorise sa valeur et renvoie le constructeur lui-même, pour enchaîner les appels :
//     new ConstructeurSejour().Vers("Porto").Du(depart, retour).Pour(2).AvecAssurance().Construire()
// Construire vérifie les règles de l'énoncé, puis crée le Sejour.
public class ConstructeurSejour
{
    // Déclarez ici les champs qui mémorisent les valeurs en cours de construction.
    // Par défaut : 1 voyageur, pas d'hôtel (prix de la nuit 0), pas de transport (0), pas d'assurance.
    private string _destination = "";
    private DateOnly? _depart;
    private DateOnly? _retour;
    private int _voyageurs = 1;
    private string? _hotel;
    private decimal _prixNuit;
    private decimal _prixTransport;
    private bool _assurence;

    public ConstructeurSejour Vers(string destination)
    {
        _destination = destination;
        return this;
    }

    public ConstructeurSejour Du(DateOnly depart, DateOnly retour)
    {
        _depart = depart;
        _retour = retour;
        return this;
    }

    public ConstructeurSejour Pour(int voyageurs)
    {
        _voyageurs = voyageurs;
        return this;
    }

    public ConstructeurSejour AvecHotel(string nom, decimal prixNuit)
    {
        _hotel = nom;
        _prixNuit = prixNuit;
        return this;
    }

    public ConstructeurSejour AvecTransport(decimal prixParVoyageur)
    {
        _prixTransport = prixParVoyageur;
        return this;
    }

    public ConstructeurSejour AvecAssurance()
    {
        _assurence = true;
        return this;
    }

    public Sejour Construire()
    {
        if (_destination == null || _destination.Trim() == "")
            throw new InvalidOperationException("Il manque la destination.");
        if (_depart == null || _retour == null)
            throw new InvalidOperationException("Il manque les dates de départ et de retour.");
        if (_retour.Value <= _depart.Value)
            throw new InvalidOperationException("Le retour doit être après le départ.");

        return new Sejour(_destination, _depart.Value, _retour.Value, _voyageurs,
            _hotel, _prixNuit, _prixTransport, _assurence);
    }
}
