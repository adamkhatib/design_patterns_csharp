# TP 1 · Réponses

Binôme : adam khatib

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  %% à compléter
  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  Conseiller ..> IFinancement
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
```

| Participant | Classe(s) |
|---|---|
| Creator | "Conseiller" |
| ConcreteCreator | "ConseillerParticulier", "ConseillerSociete", "ConseillerLoa" |
| Product | "IFinancement" |
| ConcreteProduct | "PaiementComptant", "CreditClassique", "LocationAvecOptionAchat" |

2. j"ai ajouté la loa dans "Financements.cs" et son conseiller dans "Conseillers.cs". "Proposer" reste pareil (principe ouvert/fermé).

3. le client appelle "Proposer". seuls les conseillers ont besoin de choisir le financement, donc "protected" suffit.

## Partie B · Builder

4.

| Participant | Classe(s) |
|---|---|
| Builder | "IConfigurateur\<TResultat>" |
| ConcreteBuilder | "ConfigurationBuilder", "FicheTexteBuilder" |
| Director | "Packs" |
| Product | "Configuration" et "string" |

5. rien à changer dans "Packs". pour avoir la fiche, je lui passe "FicheTexteBuilder".

6. "ConfigurationBuilder" refuse l"attelage parce que le zip est un scooter. "Packs" sert juste à choisir les options du pack.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

au premier essai, les 8 threads ont créé 8 objets. chacun a vu "null" avant que le premier ait fini et a créé son objet. avec "Lazy\<T>", les 8 utilisent le même.

7. si on partage le builder, le deuxième client risque de récupérer le gps du premier. on peut partager "Packs" car il ne garde aucune option.

8. avec la tva fixée à 20 %, le test à 10 % est impossible. dans asp.net core, je préfère passer les paramètres au constructeur pour pouvoir choisir le taux dans le test.

## Bonus · Abstract Factory

9. pour la belgique, il faut trois classes (marché, paramètres et affichage du prix). pour la livraison, il faut ajouter une méthode à "IMarche" et écrire le calcul de chaque pays.
