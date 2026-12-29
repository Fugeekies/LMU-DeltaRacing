# LMU-DeltaRacing — Guide développeur

Documentation technique du projet (structure, commandes, packaging). Le guide d’utilisation est dans [`docs/guide/`](guide/fr/README.md), une page par sujet en cinq langues (anglais, français, allemand, italien, espagnol), avec une page d’accueil multilingue dans le [README](../README.md).

La [feuille de route](roadmap.md) présente les jalons envisagés et une liste d'idées à prioriser.

## État actuel

Le socle métier, le monitoring et le dashboard sont en place : le parser transforme les fichiers XML LMU en entités métier (`Session`, `Driver`, `Lap`, `Sector`), le dépôt conserve les sessions en mémoire, et le dashboard Blazor, seule interface de l'application, affiche les calculs du projet `Presentation`. La console Spectre.Console a été supprimée le 10/11/2026 (voir la [feuille de route](roadmap.md)). Les tests MSTest et l'application utilisent le jeu de résultats anonymisés unique de `assets/demo-results`.

## Projets

- `src/LMU-DeltaRacing.Domain` : entités métier sans dépendance externe.
- `src/LMU-DeltaRacing.Application` : contrats du parser et du dépôt.
- `src/LMU-DeltaRacing.Infrastructure` : parser XML, dépôt en mémoire et surveillance dynamique du dossier de résultats.
- `src/LMU-DeltaRacing.Presentation` : calculs des vues, service de données, réglages et détection du dossier de résultats, utilisés par l'UI.
- `src/LMU-DeltaRacing.UI` : dashboard Blazor local avec historique des sessions, classements et surveillance dynamique des nouveaux résultats.
- `src/LMU-DeltaRacing.UI/appsettings.json` : valeurs initiales pour la configuration de l'application.
- `tests/LMU-DeltaRacing.<Projet>.Tests` : tests MSTest et FluentAssertions, un projet par projet de `src/` ; `tests/LMU-DeltaRacing.Architecture.Tests` vérifie le sens des dépendances entre couches et le guide utilisateur.
- `docs/benchmarks/2026-10-16-import-dynamique.md` : résultats du test de charge de la surveillance sur 50 fichiers XML simultanés.
- `benchmarks/LMU-DeltaRacing.Benchmarks` : projet MSTest dédié aux benchmarks : parsing de XML synthétiques et de lots temporaires, chaîne d'import sur les fichiers réels et calculs de chaque page.
- `Directory.Build.props` (racine) : framework cible, usings implicites et types nullables communs. `src/Directory.Build.props` : documentation XML obligatoire et avertissements traités comme des erreurs pour les projets de l'application. `Directory.Packages.props` : version de chaque paquet NuGet. `global.json` : SDK .NET 10.

## Traductions

Le dashboard est en cinq langues (proposition : [`adr/0004-multilingual-interface.md`](adr/0004-multilingual-interface.md)) :

- **Ajouter ou modifier un texte :** l'écrire en français dans `src/LMU-DeltaRacing.Presentation/Resources/Texts.resx` (clé en anglais par page et rôle, `MyRaces.Title`), puis sa traduction dans `Texts.en.resx`, `Texts.de.resx`, `Texts.it.resx` et `Texts.es.resx`, avec les mêmes paramètres `{0}`. Un pluriel a deux clés, `.One` et `.Other`, lues par `Texts.Plural`.
- **L'afficher :** `@T["Clé"]` ou `@T["Clé", valeur]` dans une page Razor, `Texts.Get`, `Texts.Format` ou `Texts.Plural` en C#. Jamais dans un champ `static readonly`, figé à la première lecture.
- **Vérifier :** `TextsTests` échoue sur une clé utilisée absente, un texte inutilisé, une traduction manquante ou des paramètres différents, et un format invalide. Pour voir une page dans une langue : `LMU__Language=de dotnet run --project src/LMU-DeltaRacing.UI/LMU-DeltaRacing.UI.csproj`.
- **Langue et dates :** `UiLanguage` (langue de l'interface, appliquée par `CultureInfo.DefaultThreadCurrentUICulture`) et `DisplayFormat` (`Position`, `Date`, réglage `DateFormat`). Les nombres gardent la culture de Windows. Les tests forcent le français.
- **Installeur :** `packaging/windows/installer.iss` est en cinq langues (fichiers de messages d'Inno Setup) et écrit la langue choisie dans `LMU:Language` à la première installation.
- **Guide d'utilisation :** une page par sujet et par langue dans `docs/guide/<langue>/`, qui cite les libellés de l'écran dans sa langue ; `UserGuideTests` vérifie que les cinq langues ont les mêmes pages et des liens valides.

## Hooks Git

`.githooks/` contient deux hooks copiés depuis [CI-Tools](https://github.com/Fugeekies/CI-Tools#hooks), à modifier là-bas. `pre-commit` arrête un commit qui contient un secret, un conflit de fusion oublié ou un fichier de plus de 5 Mo. `commit-msg` vérifie que le message suit [Conventional Commits](https://www.conventionalcommits.org/fr/v1.0.0/), par exemple `fix: corrige la date`. La CI applique la même norme au titre des PR.

À activer sur chaque PC :

1. Une fois par PC : `winget install -e --id Gitleaks.Gitleaks`
2. Après chaque clone, à la racine du dépôt : `git config core.hooksPath .githooks`

En cas de fausse alerte : `git commit --no-verify`.

## Commandes

- `dotnet build`
- `dotnet test` (tous les tests, sans les benchmarks)
- `dotnet run --project src/LMU-DeltaRacing.UI/LMU-DeltaRacing.UI.csproj`
- `dotnet publish src/LMU-DeltaRacing.UI/LMU-DeltaRacing.UI.csproj -c Release -p:PublishProfile=win-x64`
- `pwsh -File scripts/Prepare-PackageAssets.ps1 -SourceDirectory "$env:USERPROFILE\Documents\Le Mans Ultimate\UserData\Log\Results" -OutputDirectory assets/demo-results -MergeSingleRaceDrivers`
- `Copy-Item assets/demo-results -Destination publish_output/TestAssets/Results -Recurse`
- `pwsh -File scripts/Test-PublishedApp.ps1 -PublishDirectory publish_output` (ajouter `-ExpectedVersion 1.0.0` pour contrôler la version affichée, après un `dotnet publish` avec `-p:Version=1.0.0`)
- `iscc /DAppVersion=1.0.0 packaging/windows/installer.iss`
- `dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj --configuration Release --filter "TestCategory=Short" --logger "console;verbosity=detailed"` (série courte, celle de la CI)
- `dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj --configuration Release -p:BenchmarkYears=2 --filter "TestCategory=Load" --logger "console;verbosity=detailed"` (série longue)
- `dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj --configuration Release --filter "TestCategory=Import" --logger "console;verbosity=detailed"`
- `dotnet test benchmarks/LMU-DeltaRacing.Benchmarks/LMU-DeltaRacing.Benchmarks.csproj --configuration Release --filter "TestCategory=Views" --logger "console;verbosity=detailed"`

Un build local de l'UI est en version `0.0.0-dev` et ne vérifie pas les mises à jour. Pour tester la fenêtre de nouvelle version, publier avec un numéro inférieur à la dernière release (`-p:Version=0.0.1`) et lancer l'exécutable publié.

Les logs sont écrits par `JsonFileLoggerProvider` dans `lmu-deltaracing.log`, à côté de l'exécutable, sous forme de JSON Lines : chaque ligne est un objet JSON structuré. Le fichier reste disponible après la fermeture de l'application et est écrasé au démarrage suivant.

Les réglages sont enregistrés dans `appsettings.json` à côté de l'exécutable et rechargés à chaud. Par défaut, le dossier des XML est détecté automatiquement, le log se nomme `lmu-deltaracing.log` à côté de l'exécutable et son niveau minimal (`LMU:FileMinimumLogLevel`) est `Debug`.

Le dashboard Blazor s'ouvre sur la page Accueil (`/`), tableau de bord de la carrière du pilote sélectionné. Au premier démarrage, il sélectionne automatiquement le pilote le plus fréquent dans les résultats importés et enregistre son nom dans `LMU:UserName`. À la fin de chaque import complet, si ce pilote n'apparaît dans aucune session (dossier changé, pseudo modifié), le plus fréquent le remplace et un encadré « Pilote principal remplacé » le signale (`DashboardState.UserNameReplacement`). Le pilote peut ensuite être changé dans Options, où les candidats sont triés par fréquence d'apparition. Les vues de résultats n'affichent que les sessions contenant le pilote sélectionné. La page Options permet aussi de saisir ou choisir le dossier de résultats avec le sélecteur Windows, de le valider, de le sauvegarder et de recharger son watcher. L'état des imports et les erreurs y sont affichés sous la configuration. La préférence `LMU:WatchResultsOnStartup` permet de désactiver la surveillance automatique au lancement. L'application s'ouvre dans le navigateur par défaut et n'écoute que sur l'interface locale (`127.0.0.1`) avec un port attribué automatiquement.

Le profil `win-x64` produit une publication autonome et à fichier unique. L'élagage est désactivé afin de préserver la sérialisation d'état utilisée par les composants Blazor interactifs. Le jeu unique de résultats de démonstration anonymisés est versionné dans `assets/demo-results`; le workflow le copie vers la destination d'installation `TestAssets/Results` sans le régénérer. Pour renouveler ce jeu de données depuis un autre dossier de résultats LMU, exécutez `Prepare-PackageAssets.ps1` vers `assets/demo-results` et incluez les fichiers XML mis à jour dans la modification. Pour construire et vérifier manuellement l'installeur, publiez d'abord l'UI avec ce profil dans `publish_output`, copiez les fixtures vers `publish_output/TestAssets`, exécutez `Test-PublishedApp.ps1`, puis compilez `packaging/windows/installer.iss` avec Inno Setup. Les fixtures utilisent des alias de pilotes stables entre fichiers; les noms des résultats LMU de l'utilisateur ne sont pas modifiés. L'installeur choisit un dossier de résultats LMU détecté ou, en l'absence de résultats, les fixtures anonymisées installées avec l'application. La configuration existante est conservée lors des mises à niveau.

Le workflow `.github/workflows/ci.yml` compile la solution en Release (les avertissements de `src/` sont des erreurs) et lance tous les projets de tests sur chaque PR prête à être relue et sur `main` après fusion. Les PR en brouillon sont ignorées : la CI se lance quand la PR passe en « Ready for review », puis à chaque push ; en cas d'échec, les résultats de tests (`.trx`) sont joints au run. Un job à part lance la série courte des benchmarks et place le rapport dans le résumé du run ; aucun seuil ne le fait échouer.

Dependabot vérifie chaque mois les actions GitHub et les paquets NuGet (`.github/dependabot.yml`), et ne propose une nouvelle version qu'après 7 jours, sauf un correctif de sécurité. Les mises à jour mineures et les correctifs des paquets NuGet sont fusionnés automatiquement quand les contrôles obligatoires de `main` sont verts (`.github/workflows/dependabot-merge.yml`, workflow commun de [CI-Tools](https://github.com/Fugeekies/CI-Tools#dependabot-mergeyml), décision du 29/12/2026). Les mises à jour majeures et celles des actions GitHub se fusionnent à la main. Pour mettre une de ces PR à jour avec `main`, commenter `@dependabot rebase`, pas « Update branch ».

Le workflow `.github/workflows/pages.yml` publie le dossier `site/` (page de présentation en anglais, captures, image d'aperçu) sur GitHub Pages, à `https://fugeekies.github.io/LMU-DeltaRacing/`, à chaque fusion sur `main` qui le modifie, ou à la demande depuis l'onglet Actions. Seul `site/` est publié. Cette page existe pour le référencement : contrairement à `github.com`, elle peut être déclarée dans Google Search Console, avec son `sitemap.xml`. Les captures sont prises sur les fixtures anonymisées, interface en anglais ; à refaire quand l'interface change nettement.

Le workflow manuel `.github/workflows/release.yml` construit et vérifie l'application, lance les tests unitaires, puis publie `LMU-DeltaRacing-Setup.exe` dans une release GitHub. Depuis l'onglet Actions, choisissez « Release », la branche `main` (seule autorisée), puis le type de version : **Majeur**, **Mineur** ou **Patch** (par défaut). Le workflow incrémente le dernier tag `vX.Y.Z` (par exemple `v0.0.8` donne `v1.0.0`, `v0.1.0` ou `v0.0.9`), crée le tag sur la révision construite et nomme la release « LMU-DeltaRacing vX.Y.Z ». Les notes de la release listent une ligne par PR fusionnée depuis le tag précédent (titre et numéro de la PR), suivies du lien de comparaison entre les deux tags : un titre de PR clair sert donc directement de changelog. `CHANGELOG.md` n'est pas modifié par le workflow.

**Signature de code (SignPath Foundation).** Le workflow de release signe l'exécutable `LMU-DeltaRacing.UI.exe` avant de construire le setup Inno, puis le setup lui-même, avec l'action `signpath/github-action-submit-signing-request` : chaque fichier est envoyé comme artefact GitHub, attend l'approbation manuelle de la demande sur app.signpath.io (une heure au plus), puis remplace le fichier non signé. Ces étapes ne s'exécutent que si la variable de dépôt `SIGNPATH_ORGANIZATION_ID` est définie : avant l'acceptation du projet par SignPath, les releases restent publiées sans signature. Configuration attendue côté GitHub (Settings → Secrets and variables → Actions) : variable `SIGNPATH_ORGANIZATION_ID` et secret `SIGNPATH_API_TOKEN` (jeton d'un utilisateur CI SignPath ayant le rôle Submitter). Côté SignPath : projet `LMU-DeltaRacing` relié au dépôt GitHub (trusted build system GitHub.com), signing policy `release-signing` et deux artifact configurations, `executable` et `installer` :

```xml
<!-- executable -->
<artifact-configuration xmlns="http://signpath.io/artifact-configuration/v1">
  <zip-file>
    <pe-file path="LMU-DeltaRacing.UI.exe" product-name="LMU-DeltaRacing">
      <authenticode-sign />
    </pe-file>
  </zip-file>
</artifact-configuration>

<!-- installer -->
<artifact-configuration xmlns="http://signpath.io/artifact-configuration/v1">
  <zip-file>
    <pe-file path="LMU-DeltaRacing-Setup.exe" product-name="LMU-DeltaRacing">
      <authenticode-sign />
    </pe-file>
  </zip-file>
</artifact-configuration>
```

La publication est en fichier unique : seul l'exécutable de l'application est signé, les bibliothèques tierces restent à l'intérieur. Le nom de produit des métadonnées (`<Product>` du projet UI, `AppName` de l'installeur) vaut `LMU-DeltaRacing`, comme l'exige SignPath Foundation. La politique de signature et la déclaration de confidentialité exigées sont dans la section « Code signing policy » du `README.md`, liée depuis le pied de la page de présentation.

Le projet de benchmarks génère des entrées XML synthétiques et les analyse depuis des streams en mémoire, sans conserver les sessions analysées. Par défaut, il simule 10 courses par jour pendant 10 ans, avec Practice, Qualifying et Race (109 500 analyses). La charge peut être réduite à 5 ou 2 ans avec `-p:BenchmarkYears=5` ou `-p:BenchmarkYears=2`. Il génère aussi temporairement des lots de 10 à 5 000 fichiers sur disque puis les supprime. Il mesure ensuite la chaîne d'import sur les fichiers réels de `assets/demo-results` (parsing par type de session, import disque, chargement complet de `DashboardDataService` avec ou sans essais, fusions et journal JSON) et les calculs de chaque page sur l'historique réel répété ×1, ×10 et ×50. Tout cela est la série longue (catégorie `Load`). La série courte (catégorie `Short`), lancée par la CI, se limite aux fichiers réels une seule fois et aux calculs des vues ×1 et ×10 ; les catégories `Import` et `Views` mesurent une partie seule. Chaque mesure est préchauffée et donne la médiane, le P95, le minimum et la mémoire allouée.

Chaque série écrit `benchmarks/LMU-DeltaRacing.Benchmarks/artifacts/mesures-<série>.json` (`short`, `load`, `import`, `views`), au format commun de [CI-Tools](https://github.com/Fugeekies/CI-Tools/tree/main/actions/benchmark-report). Pour en faire un rapport sur son PC (Git Bash) :

```bash
curl -fsSL https://raw.githubusercontent.com/Fugeekies/CI-Tools/v2/actions/benchmark-report/report.pl | perl - benchmarks/LMU-DeltaRacing.Benchmarks/artifacts/mesures-short.json > rapport.md
```

Une PR ne committe un rapport que si elle vise les performances : `docs/benchmarks/AAAA-MM-JJ-sujet.md`, avec l'avant et l'après mesurés à la suite sur le même PC (décision du 28/12/2026). Deux exécutions du même code peuvent varier du simple au double : comparer des rapports éloignés ne prouve rien.

Le [rapport général du 10/11/2026](benchmarks/2026-11-10-rapport-general.md) est le dernier rapport complet à l'ancien format. Ses mesures reflètent l'environnement et la charge de cette exécution.

Le [rapport de charge de l'import dynamique](benchmarks/2026-10-16-import-dynamique.md) décrit le test d'injection simultanée de 50 fichiers XML.

L'[audit de performance d'octobre 2026](benchmarks/2026-10-29-audit-performance.md) compare les mesures avant et après le parser en flux et l'import parallèle.

Le parser est verrouillé par un test qui compare l'empreinte SHA-256 de toutes les valeurs lues dans les 342 fixtures à une valeur de référence (`XmlResultParserTests.Parse_reads_every_fixture_as_the_reference_snapshot`). Si une évolution voulue du parser change ces valeurs (nouveau champ lu, par exemple), le message d'échec donne la nouvelle empreinte à reporter dans le test, après avoir vérifié la différence.
