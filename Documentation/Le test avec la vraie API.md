Voici le test avec la vraie API, 

A. Lancer l’API (obligatoire avant Unity)  
1\. Vérifier Docker  
Docker Desktop doit être démarré (icône baleine active).  
2\. Ouvrir le dépôt de l’API  
Dans un terminal :  
cd C:\\Users\\Abricot\\Desktop  
git clone https\://github.com/sergey-chukhno/campus-room-status-API.git  
cd campus-room-status-API  
(Si le dossier existe déjà : cd dedans seulement.)  
3\. Démarrer l’API  
docker compose up \--build  
Attends que ça soit prêt (plus d’erreurs rouges qui bloquent).  
Laisse ce terminal ouvert.  
4\. Vérifier que l’API répond  
Dans un autre terminal, ou dans le navigateur :  
http\://localhost:8080/api/v1/health  
ou  
http\://localhost:8080/api/v1/rooms  
ou la doc Swagger :  
http\://localhost:8080/docs  
Si tu vois du JSON / la page docs → l’API tourne.

B. Tester dans Unity  
5\. Branche et scène  
Branche Git : feature/api-data  
Ouvre le projet Unity  
Ouvre Assets/Scenes/PlateformScene  
Sur DataManager → composant Rooms Http Api Client :  
Base Url \= http\://localhost:8080/api/v1  
Prefer Http \= coché  
6\. Play  
Lance Play.  
7\. Console — succès  
Tu dois voir quelque chose comme :  
HTTP API: rooms received (XX).  
Pas le message de fallback live mock.  
8\. Game View  
Le panneau Salles se remplit avec les salles de l’API  
Statuts \+ Événement / Prochain si l’API les envoie  
(Les noms peuvent différer de ton Hangar : données démo API, pas forcément Vert-01 / Bleu-11.)

C. Si ça ne marche pas :

| Problème | Que faire |
| ----- | ----- |
| Docker refuse de démarrer | Ouvre Docker Desktop, attends qu’il soit vert, relance docker compose up \--build |
| Port 5433 / 8080 déjà pris | Suis le README API (POSTGRES\_PORT=...) ou ferme l’autre programme |
| Console : HTTP API unavailable, fallback... | L’API n’est pas joignable : vérifie l’étape 4 |
| Erreur HTTP insecure | Edit → Project Settings → Player → Allow downloads over HTTP \= Development Only (déjà mis à 2 dans le projet) |

D. Test sans API (pour comparer)  
Arrête Docker (Ctrl+C dans le terminal API)  
Play dans Unity  
Console : fallback → rooms.json \+ room-live.json  
Tu revois tes salles Hangar (Vert, Bleu, Sucres, etc.)

Ordre minimal (résumé)  
Docker Desktop ON  
docker compose up \--build dans campus-room-status-API  
Navigateur : http\://localhost:8080/api/v1/rooms OK  
Unity, branche feature/api-data, PlateformScene, Play  
Console : HTTP API: rooms received  
Dis-moi ce que tu vois à l’étape 4 (navigateur) et dans la Console Unity après Play.

