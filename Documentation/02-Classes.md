# Attribution des classes

Fichiers principaux dans `Assets/Scripts/`.

## Données (structures)

### `RoomData`

Représente **une salle**.

Champs utiles : `id`, `name`, `email`, `type`, `capacity`, `building`, `floor`, `category`, `features`, `generatedResourceName`, `availability`.

Sérialisable pour `JsonUtility` et le ScriptableObject.

### `RoomsFile`

Représente **tout le fichier JSON** : `exportDate`, `totalRooms`, tableau `rooms` de `RoomData`.

---

## Source de données

### `IRoomsDataSource`

Interface commune pour obtenir les salles.

Méthode : `GetRooms(onSuccess, onError)` — coroutine, succès avec `RoomsFile`, erreur avec message texte.

Le chargeur dépend de **cette interface**, pas d’une classe concrète.

### `RoomsApiMock`

Implémentation temporaire de `IRoomsDataSource`.

- Lit un `TextAsset` (`rooms.json`).
- Parse avec `JsonUtility.FromJson`.
- Appelle `onSuccess` ou `onError`.

Simule une API sans réseau. Remplaçable plus tard par une classe HTTP réelle.

---

## Chargement et stockage

### `RoomsLoader`

Orchestrateur du chargement.

- Demande les salles à `IRoomsDataSource`.
- Crée / remplit un `RoomsDatabaseSO` runtime.
- Journalise le nombre de salles et les disponibilités.
- Publie l’événement `RoomsLoaded` pour l’UI et le 3D.
- Assure la présence de `RoomDisplayManager` et `RoomVisualManager` si besoin.

### `RoomsDatabaseSO`

ScriptableObject : base de salles en mémoire.

- `SetData(RoomsFile)`
- `GetRoomById`, `GetRoomAt`, `RoomCount`

Sépare le stockage des données du chargement et de l’affichage.

---

## Interface utilisateur

### `RoomDisplayManager`

Construit et gère le panneau **Salles** (uGUI).

- Liste des salles, sélection.
- Affiche nom, étage, capacité, type, statut (disponible / occupé).
- Événement `RoomSelected` pour synchroniser le 3D.
- Méthode `SelectRoomById` (clic sur un conteneur).

### `RoomListRow`

Aide visuelle pour une ligne de la liste (survol / sélection). Définie avec le panneau.

---

## Liaison 3D

### `RoomMarker`

Composant placé sur un objet 3D lié à une salle via `roomId`.

Applique la couleur (disponible / occupé) avec `MaterialPropertyBlock` (sans casser les matériaux partagés).

### `RoomVisualManager`

Relie données et maquette.

- Table `containerBindings` : `Container N` ↔ `roomId` (22 salles Vert / Bleu / Rouge).
- Trouve les objets sous `Shipping Container`.
- Colore selon `availability`, met en avant la salle sélectionnée.
- Les autres salles restent dans le panneau sans couleur 3D tant qu’il n’y a pas d’objet dédié.

### `RoomMarkerClick`

Sur un conteneur : clic souris → sélection dans le panneau (`SelectRoomById`).

---

## Classes de l’équipe (étapes 4–5)

### `CameraController`

Contrôle de la caméra : rotation (clic droit), zoom (molette), distance min/max autour d’une cible.

### `RoomClick`

Sur un objet 3D (ex. `Plateforme_Sucre`) : au clic, envoie des infos locales vers un panneau TMP.

### `RoomInfoDisplay`

Affiche nom, type, statut, événement dans un panel TextMeshPro. Complète le panneau dynamique des salles JSON.

---

## Objet scène central

**DataManager** (`PlateformScene`) : `RoomsLoader`, `RoomsApiMock`, `RoomDisplayManager`, `RoomVisualManager`.

La caméra et la maquette sont des objets séparés (modularité scène).
