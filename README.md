# RzCore (site + serveur + scanner)

## Dossiers
- `WEBSITE/`  site (index.html = landing + login, dashboard.html = dashboard) au design RzCore-red
- `server/`   serveur Node 18+ (sans npm install) : Discord OAuth, PIN, rapports
- `client/`   scanner RzCore.exe (RzCore.cs, build.bat)


## IMPORTANT : sauvegarde des membres / rôles (fix "ça ne save pas")
Render gratuit **efface le disque à chaque redémarrage**. Avant, `db.json` disparaissait donc avec tes users, founders, partners et scores.
Maintenant le serveur écrit dans **Upstash Redis (gratuit)** avant de répondre, et te dit clairement si la sauvegarde a échoué.
1. upstash.com > Create Database (Redis, gratuit) > onglet REST API.
2. Dans Render > Environment : `UPSTASH_REDIS_REST_URL` et `UPSTASH_REDIS_REST_TOKEN` (les 2 valeurs copiées).
3. Redeploy. Les logs doivent afficher `storage upstash (loaded)`. Dans Members, le bandeau jaune "Temporary storage" disparaît.
Sans ces 2 variables le bandeau jaune reste affiché : tes rôles seront perdus au prochain redémarrage.
Owner > Members > **Backup** télécharge un fichier de secours, **Restore** le remet.
Le site doit être ouvert depuis l'adresse Render (le serveur), pas depuis un hébergement statique type Netlify : il n'y a pas d'API là-bas.

## Players (trust rate)
Menu **Players** : cherche un joueur par ID Discord ou pseudo, voir son trust rate, ajouter un joueur avec son ID. Il faut être connecté (Discord) avec un plan actif.
Chaque joueur connecté voit son propre rate dans Account. `DISCORD_BOT_TOKEN` (optionnel) affiche pseudo + avatar même si le joueur ne s'est jamais connecté.

## Support
Lien Discord support : https://discord.gg/uGrWkMn9QU (site, login, dashboard, Account).

## Sécurité
`start.bat` ne contient plus de secret. Copie `config.example.bat` en `config.bat` et remplis-le (ignoré par git).
L'ancien secret Discord était écrit en clair dans l'ancien start.bat : **régénère-le** (Discord Developer Portal > OAuth2 > Reset Secret) et mets le nouveau dans Render.

## 1. Discord
discord.com/developers > OAuth2 > redirect `http://localhost:3000/auth/discord/callback` (ton https en prod).

## 2. Serveur
    cd server
    (ou simplement start.bat après avoir rempli config.bat)
    set DISCORD_CLIENT_ID=...
    set DISCORD_CLIENT_SECRET=...
    set SESSION_SECRET=texte-long-aleatoire
    set BASE_URL=http://localhost:3000
    node server.js

## 3. Scanner
1. Mets ton URL https publique dans `SERVER` en haut de `client/RzCore.cs`.
2. Lance `client/build.bat` (Windows). Il crée RzCore.exe et le copie dans `server/public/`.
(Le RzCore.exe fourni est compilé avec SERVER=http://localhost:3000 : pour tests locaux seulement.)

## Ce que le scanner lit (affiché au joueur, il doit accepter)
Noms de fichiers de tous les disques (jamais le contenu), Corbeille, journal de suppression Windows (USN),
processus, Recent, Prefetch, traces d'exécution (registre), historique Chrome/Edge/Brave/Opera/Firefox, cache DNS,
logs Windows (journaux effacés, drivers installés depuis un dossier utilisateur, alertes et arrêt de Defender),
réglages de sécurité (exclusions Defender, test-signing, blocklist de drivers, drivers chargés).
Seules les correspondances suspectes sont envoyées, automatiquement à la fin du scan, au dashboard.
Le joueur ne voit pas la liste dans l'exe : il voit seulement "Scan complete / Report sent".

## Flux
Dashboard > New scan > PIN > le joueur lance RzCore.exe (admin), entre le PIN, accepte > scan > rapport envoyé et visible dans le dashboard.
Listes de mots-clés : tableaux `R` (fichiers) et `WB` (web/DNS) en haut de RzCore.cs.

## Plans, rôles et accès (nouveau)
- Un seul plan donne accès à **tous les jeux** (FiveM, RedM, CS:GO, Roblox, DayZ, Rust, RageMP).
- Prix affichés sur le site : cherche `PRICES` dans `WEBSITE/index.html` (1 mois 9,99 €, 2 mois 16,99 €, 1 an 49,99 €, lifetime 99,99 €). Ce sont des valeurs par défaut, change-les.
- Pas de paiement automatique : le client paie, envoie son ID Discord (visible sur sa page Account), et l'owner active son plan dans le dashboard > **Members**.
- Rôles : `owner` (variable `OWNER_ID`), `founder` (mêmes droits que l'owner, sans expiration), `partner`, `user`. Durées : 1 mois, 2 mois, 1 an, lifetime.
- L'owner peut retirer un founder. Un founder **ne peut pas** retirer l'owner (mets `FOUNDER_CAN_REMOVE_OWNER=1` si tu veux que ce soit permis).
- Sans plan actif, un compte ne peut pas créer de PIN. `REQUIRE_PLAN=0` désactive cette règle.
- Un ID Discord peut être ajouté avant que la personne se connecte : son rôle l'attend.

## Score de confiance du joueur
Dans un rapport : tu saisis l'ID Discord du joueur, puis **Mark as cheater**. Son score part de 100 % et baisse de 5 % à chaque rapport marqué (un seul clic par rapport). Rien ne baisse automatiquement.

## PC timeline
Chaque rapport affiche la date d'installation de Windows (alerte si moins de 14 jours), les derniers démarrages du PC et les programmes désinstallés.

## Détection ajoutée
CS:GO / CS2 (Aimware, Neverlose, Gamesense...), exécuteurs Roblox (Synapse X, Fluxus, JJSploit...), signatures de cheats dans les exécutables des dossiers utilisateur (même renommés), mémoire du navigateur et du service DNS, fichiers aux noms suspects (à vérifier à la main), pilotes .sys dans un dossier utilisateur.
Rien n'a été testé sur un vrai Windows : lance un scan et dis ce qui sort.

## Game banners and payment

- The Games section on the home page has one animated banner per game (FiveM, RedM, CS:GO, Roblox, DayZ, Rust, RageMP). They are drawn in code, so nothing to download.
- To use your own picture for a game, drop a file in `WEBSITE/games/` named `fivem.jpg`, `redm.jpg`, `csgo.jpg`, `roblox.jpg`, `dayz.jpg`, `rust.jpg` or `ragemp.jpg`. It is shown on top of the drawn banner. Use images you have the right to use.
- Payment is done in the Discord server: every "Get ... on Discord" button and the "Pay on Discord" block open https://discord.gg/uGrWkMn9QU. The owner then activates the plan from Members.
- There is only one design now: `/`, `/app` and `/index.html` all serve `WEBSITE/index.html`, and the dashboard is `WEBSITE/dashboard.html`. The old `server/public/index.html` was removed.

## Security (what the server does)

- `SESSION_SECRET` must be a long random value (24+ characters). If it is missing, the server uses a random one and warns in the logs.
- Sessions expire after 7 days and are signed; cookies are HttpOnly, SameSite=Lax and Secure on https.
- PINs are checked as exactly 6 digits, and wrong PIN tries are rate limited (also on `/dl/`, `/api/progress`, `/api/scan`).
- Email login is locked for 15 minutes after 6 wrong tries; sign-ups are limited per IP.
- POST requests from another website (wrong `Origin`) are refused.
- Security headers are sent on every page: CSP, X-Frame-Options, nosniff, HSTS on https.
- Report text from scanners is only ever shown as plain text in the dashboard.
- Never put secrets in the repo. If a secret was ever shown or committed, regenerate it (Discord secret, Upstash token, SESSION_SECRET).

## Access durations

In Members you can pick a preset (1 day, 3 days, 1 week, 1 month, 3 months, 1 year, Lifetime) or type your own number in hours, days, weeks, months or years (up to 10 years). It works for users and partners. Giving time to someone who is still active adds it on top. The time left counts down live (days, hours, minutes, seconds) in Members and in Account.

## Free trial (1 day) and Server Pack (v4)

- **Trial**: a signed-in Discord user with no plan sees "Start free trial" (banner, Account page, "No active plan" popup, home page). It gives 24 h on every game.
  One trial per Discord ID **and** per network: the server stores the Discord ID and a SHA-256 hash of the IP in `trials` (saved in Upstash too), and refuses a second trial from either.
  Email accounts cannot start a trial (too easy to multiply). Trial plans cannot use Crew, so a trial can never become several accounts.
  Behind a shared network (school, mobile carrier) a second honest user can be refused: give them a plan from Members.
- **Server Pack**: price is on `WEBSITE/index.html` (`id="home-pack"`, default EUR 14.99 / 30 days, change it). In Members > Give access pick "Server pack": that plan gets 10 Crew seats instead of 3.
- PIN page (`/go/...`) now uses the same card as the RzCore.exe window. `rzlogo.js` loads `/lt.png` and `/lp.png` from the site root.
