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
| Builder | |
| ConcreteBuilder | |
| Director | |
| Product | |

5.

6.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

7.

8.

## Bonus · Abstract Factory

9.
