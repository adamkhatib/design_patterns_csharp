namespace AutoNova.Structure.Tarifs;

public interface IServiceTarifs
{
    decimal PrixDuJour(string modele);
}

/// <summary>Le sujet réel : le service distant du constructeur, lent et facturé à l'appel.</summary>
public class ServiceTarifsConstructeur : IServiceTarifs
{
    public int NombreAppels { get; private set; }

    public decimal PrixDuJour(string modele)
    {
        NombreAppels++;
        return modele switch
        {
            "Aster E" => 24_900m,
            "Volt" => 31_500m,
            "Lynx" => 18_900m,
            _ => throw new KeyNotFoundException(modele),
        };
    }
}

// Bonus : le proxy cache
public class ProxyTarifsEnCache(IServiceTarifs reel, TimeProvider horloge) : IServiceTarifs
{
    public static readonly TimeSpan Validite = TimeSpan.FromHours(1);
    private readonly Dictionary<string, (decimal Prix, DateTimeOffset Expiration)> cache = new();

    public decimal PrixDuJour(string modele)
    {
        if (cache.TryGetValue(modele, out var tarif) && horloge.GetUtcNow() < tarif.Expiration)
        {
            return tarif.Prix;
        }

        decimal prix = reel.PrixDuJour(modele);
        cache[modele] = (prix, horloge.GetUtcNow() + Validite);
        return prix;
    }
}
