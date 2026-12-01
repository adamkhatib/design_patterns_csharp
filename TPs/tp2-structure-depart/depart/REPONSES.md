# TP 2 · Réponses

Binôme : adam khatib

## Partie A · Adapter

1. Diagramme de classes et participants :

```mermaid
classDiagram
  %% à compléter
  Caisse --> IServicePaiement : utilise
  IServicePaiement <|.. AdaptateurPayFlux
  IServicePaiement <|.. AdaptateurStripo
  AdaptateurPayFlux --> PayFluxClient
  AdaptateurStripo --> StripoGateway
```

| Participant | Classe(s) |
|---|---|
| Target | "IServicePaiement" |
| Client | "Caisse" |
| Adaptee | "PayFluxClient" et "StripoGateway" |
| Adapter | "AdaptateurPayFlux" et "AdaptateurStripo" |

2. en cas de panne, la caisse reçoit le résultat "Indisponible". elle peut afficher le message sans avoir à connaître les erreurs de payflux.

3. un "double" ne représente pas exactement tous les prix, par exemple 0,10 €. je garde le "decimal" pour les calculs et je convertis juste avant de passer le montant à stripo.

## Partie B · Decorator

4. avec ou sans chacune des 4 options, ça donne 16 combinaisons par modèle, donc 48 pour les 3 modèles. ici, il suffit de 4 classes pour les options et de leur classe de base.

5. si on met la garantie après le gps, on paie aussi 5 % sur les 450 € du gps, soit 22,50 € de plus. pour couvrir toutes les options, le site doit envoyer le code "GAR5" en dernier.

6. dans "Options.cs", il faut ajouter une classe "Jantes" qui ajoute 1 200 € et le texte " + jantes 19 pouces". dans "Configurateur.cs", il faut relier son code à cette classe.

## Partie C · Composite

7.

8.

9.

## Bonus · Proxy

10.
