# Principes SOLID dans Plateforme Viewer

Les principes SOLID aident à garder un code modulaire, testable et évolutif. Voici comment ils s’appliquent dans ce projet.

---

## S — Single Responsibility (responsabilité unique)

Chaque classe a **un rôle principal** :

| Classe | Une responsabilité |
|--------|-------------------|
| `RoomData` / `RoomsFile` | Structure des données |
| `RoomsApiMock` | Fournir les données (mock) |
| `RoomsLoader` | Charger et remplir la base |
| `RoomsDatabaseSO` | Stocker et interroger les salles |
| `RoomDisplayManager` | Afficher l’UI |
| `RoomVisualManager` | Colorer / lier le 3D |
| `RoomMarker` | Appliquer une couleur sur un objet |
| `CameraController` | Déplacer la caméra |

Exemple : `RoomsLoader` ne dessine pas le panneau ; `RoomDisplayManager` ne parse pas le JSON.

---

## O — Open / Closed (ouvert à l’extension, fermé à la modification)

On peut **ajouter** une nouvelle source de données sans modifier `RoomsLoader` :

1. Créer `RoomsApiHttp : MonoBehaviour, IRoomsDataSource`.
2. Brancher ce composant sur `DataManager` à la place de `RoomsApiMock`.

`RoomsLoader` continue d’appeler `GetRooms` via l’interface. Même idée pour de nouveaux objets 3D : ajouter des bindings ou des `RoomMarker`, sans réécrire le chargeur.

---

## L — Liskov Substitution

Toute classe qui implémente `IRoomsDataSource` doit pouvoir remplacer `RoomsApiMock` sans casser le chargeur.

Contrat respecté :

- en succès → `onSuccess(RoomsFile)` avec des salles valides ;
- en échec → `onError(string)` ;
- comportement asynchrone via `IEnumerator` (coroutine).

Un futur client HTTP qui respecte ce contrat se branche de la même façon.

---

## I — Interface Segregation

`IRoomsDataSource` est **petite** : une seule méthode `GetRooms`.

On n’oblige pas le mock (ni une future API) à connaître l’UI, la caméra ou les matériaux. Les consommateurs ne dépendent que de ce dont ils ont besoin.

---

## D — Dependency Inversion

`RoomsLoader` dépend de **l’abstraction** `IRoomsDataSource`, pas de `RoomsApiMock` en dur dans la logique métier.

Dans la scène, on assigne un `MonoBehaviour` qui implémente l’interface (`dataSourceComponent`). Le loader fait :

```csharp
dataSource = dataSourceComponent as IRoomsDataSource;
```

Avantage : changer de source = changer la référence dans l’Inspector, pas réécrire le pipeline UI / 3D.

Les événements `RoomsLoaded` et `RoomSelected` inversent aussi les dépendances : l’UI et le 3D **écoutent** le chargeur / le panneau, au lieu que le chargeur connaisse chaque vue en détail.

---

## Lien avec la modularité (soutenance)

- **Modularité** = découpage en modules indépendants (données, UI, 3D, caméra).
- **SOLID** = règles qui rendent ce découpage fiable (surtout S, O, D via `IRoomsDataSource`).

Phrase utile à l’oral :

> « Le Mock API et une future vraie API partagent la même interface. Le loader, le panneau et la coloration 3D ne changent pas. »
