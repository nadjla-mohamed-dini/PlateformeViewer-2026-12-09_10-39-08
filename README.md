# Plateforme Viewer

Application **Unity 6** qui visualise le bâtiment **La Plateforme Hangar** et permet de consulter les salles : nom, étage, capacité, type et disponibilité (**disponible** / **occupé**).

Les données sont chargées via un **Mock API** (fichier JSON local), affichées dans une interface, puis reliées à la maquette 3D (coloration des conteneurs).

---

## Objectif

Offrir une expérience interactive pour :

- parcourir la liste des salles ;
- voir le statut de disponibilité ;
- repérer les salles liées dans le modèle 3D ;
- naviguer autour du hangar avec la caméra.

Projet réalisé dans le cadre d’une formation / soutenance (architecture, UI, données, assets 3D, gestion de projet).

---

## Fonctionnalités

- Chargement de **39 salles** depuis `Assets/Data/rooms.json`
- Panneau UI : sélection d’une salle et affichage des infos
- **22 conteneurs** 3D colorés selon la disponibilité (Vert / Bleu / Rouge)
- Maquette Hangar (+ éléments associés, ex. Salle des sucres)
- Contrôle caméra : rotation et zoom
- Build Windows testé

---

## Stack technique

| Élément          | Détail                               |
| ---------------- | ------------------------------------ |
| Moteur           | Unity **6000.3.9f1** (Unity 6)       |
| Pipeline         | URP                                  |
| Langage          | C#                                   |
| Données          | JSON + ScriptableObject              |
| Scène principale | `Assets/Scenes/PlateformScene.unity` |

---

## Architecture (résumé)

```
JSON / Mock API (IRoomsDataSource)
        ↓
   RoomsLoader → RoomsDatabaseSO
        ↓
   ┌────┴────┐
   UI        3D (RoomMarker / conteneurs)
```

Principe : la source de données est interchangeable. Remplacer le mock par une vraie API ne nécessite pas de réécrire l’UI ni la coloration 3D.

Documentation détaillée : dossier [`Documentation/`](Documentation/).

---

## Démarrage rapide

1. Cloner le dépôt et ouvrir le projet avec **Unity 6** (version ci-dessus).
2. Ouvrir la scène **`Assets/Scenes/PlateformScene.unity`** (pas `SampleScene`).
3. Lancer **Play**.
4. Vérifier :
   - le panneau **Salles** à gauche ;
   - la coloration des conteneurs ;
   - l’absence d’erreurs dans la Console.

### Build

1. **File → Build Profiles / Build Settings**
2. Inclure **`PlateformScene`** (index 0), retirer ou désactiver `SampleScene`
3. Plateforme **Windows** → **Build**

---

## Structure utile du dépôt

```
Assets/
  Data/rooms.json          # Données des salles
  Scripts/                 # Logique C#
  Scenes/PlateformScene    # Scène de démo
  Maquette/                # Modèles 3D (FBX)
Documentation/             # Architecture, classes, SOLID, Mock API
```

---

## Scripts principaux

| Script                             | Rôle                                        |
| ---------------------------------- | ------------------------------------------- |
| `IRoomsDataSource`                 | Contrat pour recevoir les salles            |
| `RoomsApiMock`                     | Mock API (lecture du JSON)                  |
| `RoomsLoader`                      | Charge les données dans le ScriptableObject |
| `RoomsDatabaseSO`                  | Stockage runtime des salles                 |
| `RoomDisplayManager`               | Panneau UI des salles                       |
| `RoomVisualManager` / `RoomMarker` | Lien ID ↔ objets 3D + couleurs              |
| `CameraController`                 | Navigation caméra                           |
| `RoomClick` / `RoomInfoDisplay`    | Infos au clic sur certains objets 3D        |

---

## Branches (organisation)

| Branche                     | Usage                                   |
| --------------------------- | --------------------------------------- |
| `main`                      | Travail équipe (maquette, caméra, etc.) |
| `feature/plateforme-viewer` | Données, UI, liaison 3D                 |
| `plateforme-viewer-final`   | Fusion pour tests / démo                |

---

## Documentation

| Document                                                             | Contenu               |
| -------------------------------------------------------------------- | --------------------- |
| [Documentation/01-Architecture.md](Documentation/01-Architecture.md) | Architecture et flux  |
| [Documentation/02-Classes.md](Documentation/02-Classes.md)           | Rôle des classes      |
| [Documentation/03-SOLID.md](Documentation/03-SOLID.md)               | Principes SOLID       |
| [Documentation/04-Mock-API.md](Documentation/04-Mock-API.md)         | Mock API et évolution |

---

## Équipe / répartition

| Étapes | Contenu                                      |
| ------ | -------------------------------------------- |
| 1      | Mock JSON                                    |
| 2      | UI                                           |
| 4      | Liaison données ↔ 3D                         |
| 4      | Modèle Hangar                                |
| 4      | Caméra                                       |
| 6      | Documentation et préparation à la soutenance |

---

## Licence / contexte

Projet pédagogique — La Plateforme. Données de salles à usage démo (mock).
