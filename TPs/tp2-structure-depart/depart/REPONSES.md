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

7. un lot demande à ses enfants leur prix, leur nombre de véhicules et leurs lignes. un sous-lot fait pareil. si un lot contenait son parent, le calcul tournerait en boucle.

8. on peut ajouter un véhicule dans un lot, jamais dans un autre véhicule. pour appeler "Ajouter", le client doit donc avoir une variable de type "Lot".

9. le composite utilise le décorateur. par exemple, "VehiculeVendu" peut contenir une volt avec son gps. le lot récupère directement le prix avec le gps.

## Bonus · Proxy

10. le test avance son horloge de 59 minutes, puis de 1 minute. avec "DateTime.Now", il faudrait attendre une vraie heure ou changer la façon de lire le temps.
