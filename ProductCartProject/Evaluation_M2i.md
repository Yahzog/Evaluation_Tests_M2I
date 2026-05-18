r# Evaluation tester son code - M2i
- Si le sujet est respecté, vous pouvez avoir jusqu'à 17 / 20
- Pour aller au delà, il faut aller plus loin comme : 
    - Faire une CI complète
    - Réaliser des tests de performances (durée d'exécution des méthodes par exemple), montée en charge (en implementant un endpoint d'api à tester en montée en charge), ou interface (mais y'a pas vraiment d'interface ici, alors il faudrait la développer), ...
    - Avoir une plus grande complétude de tests que ceux explicitement demandés

## Objectif initial de cette évaluation
- Travailler les tests unitaires (avec des Mock)
- Travailler les tests d'intégrations (En gérant les dépendances correctement)

## Tests unitaires à réaliser :
- Sur CartCalculator, tester à minima, avec des Mocks quand nécessaire (Attention, je n'ai pas tout mis, **à vous de détecter tous les chemins d'éxection possible de cette classe**) : 
    - panier vide retourne 0
    - panier sans réduction retourne le bon total
    - code WELCOME10 applique 10%
    - ... (Ces 3 petits points font partie de la notation sur 17, donc faites TOUT LES TESTS UNITAIRES)
- Les autres classes ne sont pas à tester unitairement (Mais ça peut faire des points bonus comme énoncé plus haut)

## Tests d'intégration à réaliser :
- Sur InvoiceGenerator, tester à minima (Avec les vraies classes cette fois ci !) :
    - une facture est bien créée
    - le fichier contient le nom des produits
    - le fichier contient le total calculé
    - le fichier contient le code promo
- Ici, pas besoin d'en faire plus que ces 4 proposés pour le 17 / 20.
- Pour le chemin du fichier, vous devriez pouvoir utiliser quelque chose comme ça : 
```cs
_filePath = Path.Combine(Path.GetTempPath(), $"invoice-{Guid.NewGuid()}.txt");
```
- ça génèrera la facture dans qqch comme : "C:\Users\Cedric\AppData\Local\Temp\invoice-8f3c1d2a.txt"
