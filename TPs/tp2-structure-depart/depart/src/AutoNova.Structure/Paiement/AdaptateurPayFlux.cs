using PayFlux.Sdk;

namespace AutoNova.Structure.Paiement;

// Partie A.1
public class AdaptateurPayFlux(PayFluxClient payFlux) : IServicePaiement
{
    public ResultatPaiement Payer(string moyen, decimal montantEuros)
    {
        long centimes = (long)Math.Round(montantEuros * 100m, MidpointRounding.AwayFromZero);
        try
        {
            int code = payFlux.Debit(moyen, centimes, "EUR");
            if (code == 0)
                return new ResultatPaiement(StatutPaiement.Accepte, "Paiement accepté");
            if (code == 51)
                return new ResultatPaiement(StatutPaiement.Refuse, "Plafond de la carte dépassé");

            return new ResultatPaiement(StatutPaiement.Refuse, $"Paiement refusé (code {code})");
        }
        catch (PayFluxException)
        {
            return new ResultatPaiement(StatutPaiement.Indisponible, "Service de paiement indisponible");
        }
    }
}
