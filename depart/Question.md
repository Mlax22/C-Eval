Question 1
Avant : pour ajouter le ferry, je devais créer ReservationFerry et GuichetFerry, mais aussi modifier ServiceReservation pour ajouter un cas "ferry" dans le switch. Chaque nouveau transport m'obligeait donc à retoucher une classe qui marchait déjà.

Après : je crée seulement deux classes, ReservationFerry et GuichetFerry, qui redéfinit la méthode de fabrique. Je ne modifie aucune classe existante.
Le principe Respectér est le le principe ouvert fermé (le « O » de SOLID). Le code est ouvert à l'extension, puisqu'on ajoute des classes, et fermé à la modification, puisqu'on ne touche pas à ServiceReservation
Il y a une sous-classe de guichet pour chaque type de reservation ce qui crée beaucoup de sous classe pour pas grand choses.

Question 2
