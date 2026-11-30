using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(Modele Modele, string Couleur, IReadOnlyList<Option> Options,
    decimal PrixHt, decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée
public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
{
    private Modele? modeleChoisi;
    private string couleurChoisie = "blanc";
    private readonly List<Option> options = new();

    public void PourModele(Modele modele) => modeleChoisi = modele;
    public void EnCouleur(string couleur) => couleurChoisie = couleur;

    public void AvecOption(Option option)
    {
        if (!options.Any(choix => choix.Code == option.Code))
        {
            options.Add(option);
        }
    }

    public Configuration Resultat()
    {
        if (modeleChoisi == null)
        {
            throw new InvalidOperationException("Choisissez un modèle.");
        }

        decimal prixHt = modeleChoisi.PrixHt;
        foreach (Option option in options)
        {
            if (option.ReserveeA != null && option.ReserveeA != modeleChoisi.Type)
            {
                throw new InvalidOperationException($"{option.Libelle} est incompatible avec ce modèle.");
            }
            prixHt += option.PrixHt;
        }

        decimal prixTtc = Math.Round(prixHt * (1 + parametres.TauxTva), 2);
        return new Configuration(modeleChoisi, couleurChoisie, options.ToList().AsReadOnly(), prixHt, prixTtc);
    }
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    private Modele? modeleChoisi;
    private string couleurChoisie = "blanc";
    private readonly List<Option> options = new();

    public void PourModele(Modele modele) => modeleChoisi = modele;
    public void EnCouleur(string couleur) => couleurChoisie = couleur;

    public void AvecOption(Option option)
    {
        if (!options.Any(choix => choix.Code == option.Code))
        {
            options.Add(option);
        }
    }

    public string Resultat()
    {
        if (modeleChoisi == null)
        {
            throw new InvalidOperationException("Choisissez un modèle.");
        }

        string fiche = $"{modeleChoisi.Nom} · {couleurChoisie}";
        foreach (Option option in options)
        {
            fiche += $"\n+ {option.Libelle}";
        }
        return fiche;
    }
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("gris");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.Attelage);
        return configurateur.Resultat();
    }

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("blanc");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.TopCase);
        return configurateur.Resultat();
    }
}
