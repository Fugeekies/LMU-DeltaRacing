# AGENTS.md — LMU-DeltaRacing

Application locale .NET 10 d'analyse des fichiers XML de résultats de *Le Mans Ultimate* (LMU) : dashboard Blazor Server, distribué via installeur. La console Spectre.Console a été supprimée le 10/11/2026 : ne pas la recréer ni ajouter d'autre interface sans décision. Persistance **en mémoire uniquement** pour les sessions, relues dans les XML à chaque lancement ; seules les données saisies par le joueur sont écrites sur disque (`appsettings.json`, `race-notes.json`). La documentation est en **français**, l'interface du dashboard en cinq langues (anglais, français, allemand, italien, espagnol ; le **français** fait référence), le code et les commentaires XML en **anglais**.

Ce fichier est la **source unique** des instructions pour les agents IA : GitHub Copilot le lit directement, Claude Code via l'import `@AGENTS.md` de `CLAUDE.md`. Ne pas recréer de `.github/copilot-instructions.md`, qui dupliquerait ces règles dans Copilot.

## Commandes

```powershell
dotnet build LMU-DeltaRacing.slnx
dotnet test LMU-DeltaRacing.slnx        # tous les tests, sans les benchmarks
dotnet test tests/LMU-DeltaRacing.Presentation.Tests --filter "FullyQualifiedName~MyRacesPresentationTests"
dotnet run --project src/LMU-DeltaRacing.UI/LMU-DeltaRacing.UI.csproj        # ouvre le navigateur sur deltaracing.localhost:<port aléatoire> (serveur limité à 127.0.0.1)
dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj -c Release --filter "TestCategory=Short"   # benchmarks, série courte (celle de la CI)
dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj -c Release -p:BenchmarkYears=2 --filter "TestCategory=Load"   # série longue (éviter sauf demande)
dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj -c Release --filter "TestCategory=Views" --logger "console;verbosity=detailed"   # calculs des vues seuls (TestCategory=Import : chaîne d'import)
dotnet publish src/LMU-DeltaRacing.UI/LMU-DeltaRacing.UI.csproj -c Release -p:PublishProfile=win-x64 -o publish_output
```

`dotnet test` sur la solution ne lance pas les benchmarks : ils se lancent sur leur propre projet.

## Architecture

| Projet | Rôle |
|---|---|
| `src/LMU-DeltaRacing.Domain` | Entités immuables `Session`, `Driver`, `Lap`, `Sector`, `SessionEvent` (contacts, limites de piste et pénalités du `Stream`), sans dépendance. `Session.Kind` (essais/qualif/course) et `Driver.BestLap` calculés à la création. |
| `src/LMU-DeltaRacing.Application` | Contrats (`IResultXmlParser`, `ISessionRepository`, `ISessionImportService`), `SessionImportService` (retries sur fichier verrouillé). |
| `src/LMU-DeltaRacing.Infrastructure` | `XmlResultParser` (en flux, `XmlReader`), `InMemorySessionRepository`, `ResultsDirectoryWatcher` (`FileSystemWatcher` + `Channel`, déduplication par chemin). |
| `src/LMU-DeltaRacing.Presentation` | Code métier des vues, séparé des composants Razor pour être testé sans l'UI. `Services/DashboardDataService` (hosted service : import initial, watcher, état partagé via `StateChanged`), `DashboardSettingsStore` (écriture des réglages), `RaceNotesStore` (notes de course), `ResultsDirectoryResolver`. Calculs des vues dans `Models/<Page>/*Presentation.cs` (`Home`, `MyRaces`, `Progression`, `RaceDetails`, `Laps`, `Rating`…) ; ce que plusieurs pages partagent est directement dans `Models/`. |
| `src/LMU-DeltaRacing.UI` | Blazor Server : composants Razor, `WindowsFolderPicker`, géométrie du graphique Progression (`ProgressionChartLayout`), vérification de la dernière release (`UpdateCheckService`, version dans `ApplicationVersion`). |
| `tests/LMU-DeltaRacing.<Projet>.Tests` | MSTest + FluentAssertions, un projet de tests par projet de `src/`. `tests/LMU-DeltaRacing.Architecture.Tests` vérifie le sens des dépendances entre couches et la cohérence du guide utilisateur. |
| `benchmarks/LMU-DeltaRacing.Benchmarks` | Parser (synthétique et fichiers réels), chargement complet, calculs de chaque page ×1/×10/×50 ; mesures dans `artifacts/mesures-<série>.json`, au format commun de CI-Tools (`benchmark-report`). |
| `packaging/windows/` | `installer.iss` (Inno Setup). |
| `scripts/` | `Prepare-PackageAssets.ps1` (anonymisation des fixtures), `Repair-StreamNames.ps1` (noms du `Stream` des fixtures), `Test-PublishedApp.ps1`. |
| `docs/` | `architecture.md`, `development.md`, `roadmap.md`, `adr/` (décisions, une par fichier numéroté ; une nouvelle remplace l'ancienne), `domain/` (`driver-rating.md`, `lmu-xml-format.md`), `design/` (`design-system.md`, une spécification par écran dans `screens/`), guide utilisateur `guide/<langue>/` (en, fr, de, it, es), `benchmarks/`. |
| `site/` | Page de présentation publiée sur GitHub Pages (`fugeekies.github.io/LMU-DeltaRacing`) par `.github/workflows/pages.yml`, en anglais : seul ce dossier est publié. Captures du tableau de bord sur les fixtures anonymisées, image d'aperçu `social-preview.png` (1280×640), `sitemap.xml`. |

Points d'attention :
- Les calculs, les formats (`DisplayFormat`) et le service de données sont dans `Presentation`, les pages Razor ne font que les afficher. Logging : `JsonFileLoggerProvider`.
- `appsettings.json` est lu et écrit **à côté de l'exécutable** (`AppContext.BaseDirectory`), section `LMU`.
- Notes de course : `race-notes.json`, à côté d'`appsettings.json`, lu et écrit par `RaceNotesStore` seul. Une note par session, rattachée à `Session.Id` (stable entre deux lancements) ; une note vide est supprimée. Le fichier n'est pas publié, donc ni écrasé par une mise à jour ni supprimé à la désinstallation. Un fichier illisible n'est jamais réécrit (`IsUnreadable`, enregistrement refusé) pour ne pas perdre de notes.
- Les fusions de pilotes (`LMU:DriverMerges`, `Presentation/Models/DriverMerges.cs`) sont appliquées **en mémoire** par `DashboardDataService` : le dépôt garde les noms d'origine, ce qui permet d'annuler une fusion et de détecter les pilotes qui se sont croisés.
- Un `Incident` n'est pas un contact : compter avec `DrivingConductPresentation` (regroupement à 5 s, chaque pilote impliqué) ; la page Profil de conduite est centrée sur le pilote sélectionné (`DrivingProfilePresentation`), et le coût d'un contact se mesure contre le tour médian de la course (`RaceStoryPresentation`). Une nouvelle copie de `Session` doit reporter `Events`.
- Cote pilote : une seule source, `DriverRatings.Calculate` (Elo multijoueur sur les courses, par classe, classe sans aucun pilote arrivé écartée). Ne pas recalculer une cote ailleurs : lire `DriverRatingHistory` (`FindRace`, `FindDriver`). Règles et paramètres dans `docs/design/screens/driver-rating.md`.
- Nature d'une session : lire `Session.Kind`, jamais `SessionType.Contains(...)`. Rang en classe, nom de voiture et catégorie d'un pilote : `DriverResults` (`ClassRank()`, `CarName()`, `Category()`). Pages Razor de résultats : dériver de `DashboardPage` et envelopper le contenu dans `ResultsGate`.
- `UpdateCheckService` envoie la **seule requête sortante** de l'application (dernier tag GitHub, désactivable par `LMU:CheckForUpdates`). Aucune autre donnée ne quitte le PC : aucune donnée n'est collectée. La version vient de `-p:Version` à la publication ; un build local reste en `0.0.0-dev`.
- Le parser est verrouillé par l'empreinte SHA-256 des 342 fixtures (`XmlResultParserTests`) : ne mettre à jour la référence qu'après avoir vérifié et justifié la différence.
- `src/Directory.Build.props` traite les avertissements comme des erreurs et exige la documentation `///` des membres publics.
- Les projets s'appellent `LMU-DeltaRacing.*` et leurs namespaces C# `LMU_DeltaRacing.*`, mais l'exécutable reste `LMU-DeltaRacing.UI.exe` (`AssemblyName` du projet UI) : les raccourcis, la signature et les mises à jour en dépendent. Ne pas le renommer.
- Versions des paquets : `Directory.Packages.props` seulement, jamais dans un `.csproj`.

## Format XML LMU

Les faits vérifiés sur les 342 fichiers de `assets/demo-results` (balises, dates, tours, arrêts, événements du `Stream`, anonymisation) sont dans `docs/domain/lmu-xml-format.md`. **Le lire avant de toucher au parser, à l'import ou à un calcul qui dépend du XML**, et s'appuyer dessus plutôt que de les redéduire.

## Graphe du code

La branche [`code-graph`](https://github.com/Fugeekies/LMU-DeltaRacing/tree/code-graph), générée à chaque changement de `main`, donne les diagrammes des modules (`README.md`) et, pour chaque fichier, ce qu'il déclare (`declares`), utilise (`uses`) et ce qui l'utilise (`used_by`). Avant de modifier du code partagé, chercher ce qui en dépend : `git fetch origin code-graph`, puis `git show FETCH_HEAD:code-graph.json | grep "NomCherché"`. L'analyse est textuelle et date du dernier `main` : vérifier dans le code. Ne jamais modifier cette branche à la main.

## Règles Git & PR

- **Jamais de commit direct sur `main`** : branche dédiée (`feature/…`, `fix/…`), puis PR.
- **Commits et titres de PR selon [Conventional Commits](https://www.conventionalcommits.org/fr/v1.0.0/)** : type en anglais, description en français (`fix: corrige la date`). Hooks à activer après chaque clone : `git config core.hooksPath .githooks` (`docs/development.md`, « Hooks Git »).
- Une modification terminée (build sans avertissement, tests verts) est committée et poussée sur sa branche sans attendre de demande, sauf si l'utilisateur précise « sans commiter ». Une nouvelle évolution part sur sa propre branche, avec une PR en brouillon.
- **PR créées en brouillon** (`gh pr create --draft`) : la CI (`ci.yml`) ignore les brouillons, ce qui évite un run à chaque commit pendant le travail. Passer la PR en « Ready for review » (`gh pr ready`) quand elle est terminée, ce qui lance la CI, puis attendre qu'elle soit verte avant d'annoncer la PR prête.
- Toute PR touchant `src/`, `tests/`, la configuration ou les fonctionnalités met à jour `CHANGELOG.md` sous `## [Unreleased]`, catégories Keep a Changelog : `Added`, `Changed`, `Fixed`, `Performance`, `Security`. Entrées en français, concises, orientées utilisateur/développeur.
- La série courte des benchmarks tourne dans la CI de chaque PR prête, rapport dans le résumé du run : rien à committer. Seule une PR qui **vise les performances** committe un rapport, `docs/benchmarks/AAAA-MM-JJ-sujet.md`, avec l'avant et l'après mesurés à la suite sur la même machine (décision du 28/12/2026, `docs/development.md`).

## Méthode de travail

1. **Zéro invention.** Ne jamais extrapoler une balise XML, une règle métier, un comportement UI ou un choix d'architecture non documenté. En cas d'ambiguïté (spec contradictoire, cas limite XML, gestion d'erreur), **s'arrêter et poser la question** avant de coder. Les specs de `docs/` se contredisent parfois : signaler la contradiction au lieu de choisir silencieusement.
2. **TDD.** Écrire d'abord le test (MSTest + FluentAssertions), le voir échouer, puis implémenter. Préférer les vrais XML de `assets/demo-results/` (ne pas les copier dans `tests/`) aux données synthétiques pour les règles métier.
3. **Après chaque modification de code :** `dotnet build` sans avertissement et tests verts avant d'annoncer que c'est terminé.
4. **Garder la doc synchronisée** : guide utilisateur (`README.md` et `docs/guide/`), `docs/development.md` (guide développeur), `docs/architecture.md` et `docs/roadmap.md` (cocher un jalon seulement quand il est réellement implémenté).
5. **Guide utilisateur multilingue** : `README.md` est une courte page d'accueil avec une section par langue ; le guide est dans `docs/guide/<langue>/` (`en`, `fr`, `de`, `it`, `es`), une page courte par sujet, avec les mêmes noms de fichiers dans chaque langue. Toute modification d'une page se reporte **dans les cinq langues** (le français sert de référence). Chaque page commence par le sélecteur de langue vers la même page ; chaque guide cite les libellés de l'écran dans sa langue, tels que les donnent les traductions de `Texts.resx`. `UserGuideTests` vérifie les pages, le sélecteur et les liens. Les autres documents de `docs/` restent en français.

## Conventions de code

- Commentaires XML `///` sur chaque type et membre public. Commentaires inline pour expliquer le **pourquoi** (raison métier ou technique), pas le comment.
- Style existant : constructeurs qui valident (`ArgumentNullException.ThrowIfNull`, …), entités immuables, `CultureInfo.InvariantCulture` pour parser et formater les temps, `StringComparison.OrdinalIgnoreCase` pour les noms de pilotes.
- Textes affichés : jamais en dur. Le dashboard et le code partagé de `Presentation` lisent `Presentation/Resources/Texts.resx` (français, langue de référence ; clés en anglais par page et rôle, `MyRaces.Title`) : `@T["Clé"]` et `@T["Clé", valeur]` dans les pages Razor, `Texts.Get`, `Texts.Format` et `Texts.Plural` (clés `.One` / `.Other`) en C#. Pas de texte dans un champ `static readonly` : il ne suivrait pas la langue. `TextsTests` vérifie que chaque clé utilisée existe, que chaque texte sert et que chaque format est valide. Toute modification d’un texte se reporte dans les quatre traductions (`Texts.en.resx`, `Texts.de.resx`, `Texts.it.resx`, `Texts.es.resx`) : `TextsTests` vérifie qu’elles ont les mêmes clés et les mêmes paramètres `{0}`. La langue s’applique par la culture d’interface seule (`UiLanguage.Apply`, `CurrentUICulture`) : les nombres gardent la culture de Windows. Les tests forcent le français. Proposition : `docs/adr/0004-multilingual-interface.md`.
- Logs via `Microsoft.Extensions.Logging` uniquement, messages structurés (`{SourceFile}`, jamais d'interpolation). Niveaux :
  - `Trace`/`Debug` : détails internes, boucles, valeurs brutes lues dans le XML.
  - `Information` : événements métier normaux (session importée, watcher démarré).
  - `Warning` : anomalie non bloquante (fichier verrouillé, nouvelle tentative).
  - `Error`/`Critical` : échec d'import, XML illisible, exception non gérée.
- Ne logger que le **nom** du fichier XML, jamais son chemin absolu (données personnelles).
- Logs fichier en **JSON Lines** (un objet par ligne).
- UI : respecter `docs/design/design-system.md` (palette, couleurs WEC violet/vert/jaune/rouge, badges de catégorie) et les maquettes `docs/design/screens/*.md`.
