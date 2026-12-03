namespace Evasion.Reservations;

// Écrit à la hâte : chaque guichet passe son type en texte, et Reserver choisit la réservation
// avec un switch. Pour vendre un nouveau type de transport, il faut modifier cette classe.
// À REFACTORER (partie A).
public abstract class ServiceReservation
{
    protected abstract IReservation CreerReservation(string destination, int voyageurs);

    public string Reserver(string destination, int voyageurs)
    {
        if (voyageurs < 1)
            throw new ArgumentOutOfRangeException(nameof(voyageurs), "Il faut au moins un voyageur.");

        IReservation reservation = CreerReservation(destination, voyageurs);
        return $"{reservation.Description} · {reservation.Prix} € · frais de dossier {reservation.FraisDossier} €";
    }
}

public class GuichetVol : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs)
        => new ReservationVol(destination, voyageurs);
}

public class GuichetHotel : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs)
        => new ReservationHotel(destination, voyageurs);
}

public class GuichetTrain : ServiceReservation
{
    protected override IReservation CreerReservation(string destination, int voyageurs)
        => new ReservationTrain(destination, voyageurs);
}
