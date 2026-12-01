namespace AutoNova.Structure.Options;

// Partie B.4 : appliquer les options choisies sur le site, à partir de leurs codes
public static class Configurateur
{
    private static readonly Dictionary<string, Func<IVehicule, IVehicule>> options = new()
    {
        ["GPS"] = v => new Gps(v),
        ["TOIT"] = v => new ToitOuvrant(v),
        ["ATT"] = v => new Attelage(v),
        ["GAR5"] = v => new ExtensionGarantie(v)
    };

    public static IVehicule Appliquer(IVehicule vehicule, IEnumerable<string> codes)
    {
        foreach (string code in codes)
        {
            if (!options.TryGetValue(code, out var ajouter))
                throw new ArgumentException($"Option inconnue : {code}");

            vehicule = ajouter(vehicule);
        }
        return vehicule;
    }
}
