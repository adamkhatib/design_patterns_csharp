# Réponses

## 1. Factory Method

il faut créer la réservation et le guichet puis ajouter un cas dans le "switch" de "ServiceReservation".
avec la nouvelle version, il faut créer "ReservationFerry" et "GuichetFerry".
c’est le principe ouvert/fermé parce qu’on peut ajouter un transport sans retoucher le service.
la limite que je vois, c’est que chaque nouveau transport demande malgés tout deux classes.

## 2. Builder

je pourrais inverser le prix de l’hôtel et celui du transport.
grace à "AvecHotel" et "AvecTransport", je vois mieux ce que je remplis.
je peux aussi laisser de côté les options inutiles et vérifier les dates à la fin.
par contre un constructeur normal me suffirait si c'était un billet avec juste un nom et un prix.

## 3. Adapter

je changerais seulement "AdaptateurHotelio" pour convertir les dollars en euros.
le comparateur recevrait toujours des offres en euros.
le souci avec une liste vide, c’est qu’on ne sait pas si tous les hôtels sont complets ou si Hotelio est en panne.

## 4. Decorator

avec trois options qu’on peut prendre ou laisser, je compte huit combinaisons, séjour sans option compris.
Avec les décorateurs, je ferais trois classes d’options, une pour chacune.
L’ordre change le prix. Dans l’exemple, si je mets le transfert avant l’assurance, les 4 % portent aussi sur les 80 € de transfert. Ça donne 884 € au lieu de 880,80 €.
Pour avoir le même calcul partout, je mettrais les options dans l’ordre choisi à un seul endroit.

## 5. Observer

je créerais un observateur pour le service client et je l’inscrirais grace à "Abonner". le vol sait déjà prévenir ses abonnés.
si un abonné lance une exception, la boucle s’arrête et les suivants ratent le message.
je mettrais un "try/catch" autour de chaque appel à "SurRetard" pour pouvoir noter l’erreur et passer au suivant.


## 6. Location de voitures

je ferais un adaptateur par loueur pour que l’agence puisse appeler les trois de la même façon.
pour le GPS, le siège enfant et le conducteur en plus, je prendrais des décorateurs pour pouvoir combiner leurs prix.
pour prévenir le client si la voiture devient indisponible, je reprendrais le principe des observateurs.
je modifierais l’endroit où l’agence propose ses réservations pour y ajouter les voitures. Les classes des vols et des hôtels pourraient rester comme elles sont.
