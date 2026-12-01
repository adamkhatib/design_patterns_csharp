using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1
#pragma warning disable CS9113 // retirer cette ligne quand le paramètre est utilisé
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
#pragma warning restore CS9113
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros) => throw new NotImplementedException();
}
