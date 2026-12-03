using System.Globalization;
using Evasion.Hebergement.Externe;

namespace Evasion.Hebergement;

public class AdaptateurHotelio : IFournisseurHebergement
{
    private readonly HotelioClient _client;

    public AdaptateurHotelio(HotelioClient client)
    {
        _client = client;
    }

    public IReadOnlyList<Offre> Rechercher(string ville, DateOnly arrivee, int nuits)
    {
        var offres = new List<Offre>();
        string date = arrivee.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        HotelioHotel[] hotels;
        try
        {
            hotels = _client.Search(ville, date, nuits);
        }
        catch (HotelioUnavailableException)
        {
            return offres;
        }

        foreach (var hotel in hotels)
        {
            decimal prixTotal = hotel.NightlyRateCents / 100m * nuits;
            offres.Add(new Offre(hotel.Name, prixTotal));
        }
        return offres;
    }
}
