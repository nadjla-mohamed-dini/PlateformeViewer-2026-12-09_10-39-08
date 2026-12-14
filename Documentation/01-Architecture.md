# Architecture du projet Plateforme Viewer

## Objectif

Application Unity qui visualise le bâtiment **La Plateforme Hangar** et affiche l’état des salles (disponible / occupé) à partir de données structurées. Les données viennent pour l’instant d’un **Mock API** (fichier JSON local). L’architecture permet de remplacer ce mock par une vraie API sans réécrire l’UI ni le 3D.

## Couches logiques

Le projet sépare clairement quatre responsabilités :

```
┌─────────────────────────────────────────────────────────┐
│  SOURCE DE DONNÉES                                      │
│  IRoomsDataSource  ←  RoomsApiMock (JSON local)         │
│  (plus tard : vraie API HTTP)                           │
└──────────────────────────┬──────────────────────────────┘
                           │ RoomsFile
                           ▼
┌─────────────────────────────────────────────────────────┐
│  CHARGEMENT & STOCKAGE                                  │
│  RoomsLoader  →  RoomsDatabaseSO (runtime)              │
│  RoomData / RoomsFile (structures)                      │
└──────────────────────────┬──────────────────────────────┘
                           │ événement RoomsLoaded
              ┌────────────┴────────────┐
              ▼                         ▼
┌─────────────────────┐    ┌─────────────────────────────┐
│  INTERFACE (UI)     │    │  VISUEL 3D                  │
│  RoomDisplayManager │    │  RoomVisualManager          │
│  panneau Salles     │    │  RoomMarker + conteneurs    │
└─────────────────────┘    └─────────────────────────────┘
```

En parallèle (équipe étapes 4–5) :

- **Maquette 3D** : `Plateforme_Hangar`, `Plateforme_Sucre`, objets Hierarchy.
- **Caméra** : `CameraController` (orbite / zoom autour d’une cible).
- **Clic local** : `RoomClick` + `RoomInfoDisplay` (panneau TMP pour certains objets, ex. Salle des sucres).

Ces éléments coexistent avec le flux données → UI → coloration des conteneurs, sans être mélangés dans les mêmes classes.

## Flux au lancement (Play)

1. L’objet **DataManager** démarre.
2. `RoomsLoader` récupère `IRoomsDataSource` (`RoomsApiMock`).
3. `RoomsApiMock` lit `Assets/Data/rooms.json` et renvoie un `RoomsFile`.
4. `RoomsLoader` remplit un `RoomsDatabaseSO` créé à l’exécution, puis déclenche `RoomsLoaded`.
5. `RoomDisplayManager` construit le panneau et liste les 39 salles.
6. `RoomVisualManager` lie **22 conteneurs** (`Container 1` … `Container 22`) aux salles Vert / Bleu / Rouge et les colore selon `availability`.

## Modularité

| Module | Peut changer sans casser le reste |
|--------|-----------------------------------|
| Source de données | Nouvelle classe `IRoomsDataSource` |
| Affichage UI | `RoomDisplayManager` seul |
| Coloration 3D | `RoomVisualManager` + bindings |
| Caméra / maquette | Objets scène + scripts équipe |

**DataManager** regroupe les scripts de données / UI / 3D liés aux salles. La caméra et la maquette restent des objets séparés dans `PlateformScene`.

## Données

Fichier : `Assets/Data/rooms.json`

- `exportDate`, `totalRooms`
- Tableau `rooms` : `id`, `name`, `floor`, `capacity`, `type`, `availability` (`disponible` / `occupé`), etc.

Statuts utilisés dans le projet : **disponible** et **occupé** (français).
