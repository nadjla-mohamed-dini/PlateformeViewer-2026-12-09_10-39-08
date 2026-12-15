# API HTTP et données live

Document ajouté sur la branche `feature/api-data`.  
Il décrit **uniquement les nouveautés** par rapport à la version stable (`plateforme-viewer-final`).  
Les documents 01 à 04 restent valables pour l’architecture de base.

---

## Objectif du changement

Avant : une seule source mock (`rooms.json` via `RoomsApiMock`).

Maintenant : le **Hangar reste la base**, et l’on y ajoute :

1. un second JSON live (`room-live.json`) ;
2. un client HTTP vers l’API campus (`GET /api/v1/rooms`) ;
3. un **merge** (jamais un remplacement du catalogue Hangar).

Principe (comme l’exemple web plateforme-viewer) :

> Maquette Hangar = liste des salles  
> Live / API = statut + événements collés sur ces mêmes salles

---

## Nouveaux fichiers

| Fichier                                | Rôle                                                                     |
| -------------------------------------- | ------------------------------------------------------------------------ |
| `Assets/Data/room-live.json`           | Statut live mock : `roomCode`, `isOccupied`, `currentEvent`, `nextEvent` |
| `Assets/Scripts/RoomLiveModels.cs`     | Structures C# pour `room-live.json`                                      |
| `Assets/Scripts/ApiRoomModels.cs`      | Structures C# pour la réponse HTTP `GET /rooms`                          |
| `Assets/Scripts/RoomsDataMapper.cs`    | Conversion API → local, merge catalogue + live / API                     |
| `Assets/Scripts/RoomsLiveMock.cs`      | Source `IRoomsDataSource` : catalogue + live seulement                   |
| `Assets/Scripts/RoomsHttpApiClient.cs` | Source principale : catalogue + live + HTTP (fallback)                   |

Champs ajoutés à `RoomData` : `roomCode`, `currentEvent`, `nextEvent`.

UI : le panneau **Salles** affiche aussi **Événement** et **Prochain**.

---

## Comment ça fonctionne au Play

Sur `DataManager`, `RoomsLoader` pointe vers **`RoomsHttpApiClient`**.

Ordre d’exécution :

```
1. Lire rooms.json          → 39 salles Hangar (ids, noms, capacité…)
2. Fusionner room-live.json → statut / événements (ex. Bleu, Vert, Sucres)
3. Si preferHttp = true :
     GET http://localhost:8080/api/v1/rooms
     → si OK : mettre à jour seulement les salles dont le nom/code matche
     → si échec : garder Hangar + room-live (log warning)
4. Remplir RoomsDatabaseSO → UI + couleurs conteneurs
```

### Correspondance `room-live.json` → Hangar

| `roomCode`         | Salles concernées        |
| ------------------ | ------------------------ |
| `SALLE_DES_SUCRES` | nom contenant « Sucres » |
| `CONTENEUR_BLEU`   | nom commençant par Bleu  |
| `CONTENEUR_ROUGE`  | nom commençant par Rouge |
| `CONTENEUR_VERT`   | nom commençant par Vert  |
| `CONTENEUR_JAUNE`  | nom commençant par Jaune |

### Correspondance API HTTP → Hangar

Match **strict** sur :

- nom API = nom Hangar, ou
- code API = nom / id / `roomCode` Hangar

Si l’API renvoie Amphithéâtre A / Labo (démo) et que le Hangar a Vert-01 / Bleu-17 → **0 salle mise à jour par HTTP**, mais le Hangar reste affiché grâce à `room-live.json`.

Exemple de logs Console :

```
Live merge: 27 Hangar rooms updated.
HTTP API: 3 rooms received, 0 Hangar rooms updated.
Rooms loaded: 39
Containers colored: 22
```

→ API joignable ; couleurs / événements issus surtout du live mock.

---

## Mapping des statuts API

| Statut API                | Dans le projet |
| ------------------------- | -------------- |
| `available`, `upcoming`   | `disponible`   |
| `occupied`, `maintenance` | `occupé`       |

Événements API (`current_event` / `next_event`) : titre (+ horaire si présent) → `currentEvent` / `nextEvent`.

---

## Ce qui n’a pas changé

- `IRoomsDataSource` / `RoomsLoader` / `RoomsDatabaseSO`
- Panneau gauche + lien conteneurs (`RoomVisualManager` / `RoomMarker`)
- Caméra, maquette, `RoomClick` / `RoomInfoDisplay` (équipe)
- Branche `plateforme-viewer-final` (version sans cette couche API)

`RoomsApiMock` reste dans la scène (ancien mock catalogue seul), mais n’est plus la source active du loader.

---

## Comment tester

**Sans API (Docker arrêté)**  
Play → Hangar + `room-live` → couleurs et clics OK.

**Avec API**

1. `docker compose up --build` dans `campus-room-status-API`
2. Vérifier `http://localhost:8080/api/v1/rooms`
3. Play sur `feature/api-data` / `PlateformScene`
4. Lire la Console (`HTTP API: … Hangar rooms updated`)

**Build**  
Même logique : l’exe tente `localhost` ; sinon fallback live. Pour une démo API, lancer Docker **avant** l’exe sur la même machine.

---

## Limites actuelles (volontaires)

- Pas d’appel `GET /rooms/{code}` dédié
- Pas de 2ᵉ client HTTP (autre groupe)
- Pas de programme journée (`schedule_today`) dans l’UI
- Pas de bouton Rafraîchir
- Mise à jour API utile seulement si les **noms** Hangar existent côté API

---

## Résumé pour la soutenance

Sur `feature/api-data` : **catalogue Hangar + calque live JSON + client HTTP avec fallback**.  
Modularité conservée : changer de source = autre composant `IRoomsDataSource` ou autre JSON, sans réécrire l’UI ni la maquette.
