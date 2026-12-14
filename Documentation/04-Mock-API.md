# Fonctionnement du Mock API

## Pourquoi un Mock ?

Pendant le développement, on n’a pas toujours accès à un serveur réel (calendriers Google, API métier, authentification). Un **Mock API** simule la réponse d’une API :

- mêmes données structurées qu’en production (ou proches) ;
- pas de réseau ;
- comportement contrôlé pour tester l’UI et le 3D ;
- même contrat logiciel (`IRoomsDataSource`) qu’une vraie API.

Dans Plateforme Viewer, le mock lit le fichier local `Assets/Data/rooms.json`.

---

## Contrat : `IRoomsDataSource`

```csharp
public interface IRoomsDataSource
{
    IEnumerator GetRooms(
        Action<RoomsFile> onSuccess,
        Action<string> onError
    );
}
```

- **Coroutine** (`IEnumerator`) : compatible avec `StartCoroutine`, utile aussi pour un futur appel HTTP asynchrone.
- **Succès** : callback `onSuccess` avec un `RoomsFile`.
- **Erreur** : callback `onError` avec un message (fichier manquant, JSON invalide, etc.).

---

## Implémentation : `RoomsApiMock`

Étapes internes :

1. Vérifier que le `TextAsset` `roomsJson` est assigné dans l’Inspector.
2. Parser le texte avec `JsonUtility.FromJson<RoomsFile>(roomsJson.text)`.
3. Vérifier que `data` et `data.rooms` ne sont pas nuls.
4. Appeler `onSuccess(data)` (ou `onError` en cas de problème).

Dans la scène, sur **DataManager** :

- composant `RoomsApiMock` ;
- champ `roomsJson` → `Assets/Data/rooms.json` ;
- `RoomsLoader.dataSourceComponent` pointe vers ce même composant.

---

## Chemin des données (mock → écran)

```
rooms.json
    → RoomsApiMock.GetRooms()
        → RoomsLoader.OnRoomsLoaded()
            → RoomsDatabaseSO.SetData()
                → RoomsLoaded
                    → RoomDisplayManager (panneau)
                    → RoomVisualManager (conteneurs colorés)
```

Le mock **ne connaît pas** le panneau ni les conteneurs. Il ne fait que fournir un `RoomsFile`.

---

## Contenu typique du JSON

- Métadonnées : `exportDate`, `totalRooms` (39 salles).
- Chaque salle : `id`, `name`, `floor`, `capacity`, `type`, `availability`, etc.
- Disponibilité : `"disponible"` ou `"occupé"`.

Ces valeurs alimentent :

- le badge et la liste UI ;
- le vert / rouge sur les 22 conteneurs liés.

---

## Passage à une vraie API (évolution prévue)

Sans changer `RoomsLoader`, `RoomDisplayManager` ni `RoomVisualManager` :

1. Créer par exemple `RoomsApiClient : MonoBehaviour, IRoomsDataSource`.
2. Dans `GetRooms`, utiliser `UnityWebRequest` (ou autre) vers l’URL réelle.
3. Parser la réponse JSON en `RoomsFile` (même structure, ou adapter le mapping).
4. Dans l’Inspector de `DataManager`, remplacer `RoomsApiMock` par `RoomsApiClient` comme source.

Le Mock reste utile pour :

- démos hors ligne ;
- tests sans serveur ;
- démontrer la modularité à la soutenance.

---

## Points à retenir pour la défense

1. Le Mock **imite** une API via un JSON local.
2. Il respecte **`IRoomsDataSource`** (même porte d’entrée qu’une API réelle).
3. Le reste du projet (UI, 3D) consomme la **base runtime**, pas le fichier directement.
4. Remplacer le mock = nouvelle classe + branchement Inspector, pas une réécriture du viewer.
