# Graphe du code

Généré depuis le commit `369e452`. **Ne pas modifier : cette branche est réécrite à chaque changement de la branche principale.**

Une flèche va du code qui utilise vers le code utilisé. Son nombre compte les liens entre fichiers.

## Modules

```mermaid
flowchart TD
  n0["LMU-DeltaRacing"]
  n1["LMU-DeltaRacing.Benchmarks"]
  n2["LMU-DeltaRacing.Application"]
  n3["LMU-DeltaRacing.Domain"]
  n4["LMU-DeltaRacing.Infrastructure"]
  n5["LMU-DeltaRacing.Presentation"]
  n6["LMU-DeltaRacing.UI"]
  n7["LMU-DeltaRacing.Application.Tests"]
  n8["LMU-DeltaRacing.Architecture.Tests"]
  n9["LMU-DeltaRacing.Domain.Tests"]
  n10["LMU-DeltaRacing.Infrastructure.Tests"]
  n11["LMU-DeltaRacing.Presentation.Tests"]
  n12["LMU-DeltaRacing.UI.Tests"]
  n0 -->|1| n5
  n2 -->|4| n3
  n7 -->|2| n2
  n7 -->|2| n4
  n8 -->|1| n2
  n8 -->|1| n3
  n8 -->|1| n4
  n8 -->|1| n5
  n8 -.-> n6
  n1 -->|1| n2
  n1 -->|3| n3
  n1 -->|6| n4
  n1 -->|19| n5
  n1 -->|2| n6
  n9 -->|5| n3
  n4 -->|5| n2
  n4 -->|7| n3
  n10 -->|4| n2
  n10 -->|6| n3
  n10 -->|5| n4
  n5 -->|5| n2
  n5 -->|61| n3
  n5 -->|1| n4
  n11 -->|3| n2
  n11 -->|60| n3
  n11 -->|12| n4
  n11 -->|68| n5
  n6 -->|4| n2
  n6 -->|12| n3
  n6 -->|2| n4
  n6 -->|118| n5
  n12 -->|8| n3
  n12 -->|14| n5
  n12 -->|17| n6
  classDef test stroke-dasharray: 4 4
  class n0,n7,n8,n9,n10,n11,n12 test
```

En pointillés : modules de tests, et dépendances déclarées sans usage repéré.

## LMU-DeltaRacing.Application

```mermaid
flowchart TD
  n0["Abstractions"]
  n1["Models"]
  n2["Services"]
  n0 -->|1| n1
  n2 -->|3| n0
  n2 -->|2| n1
```

## LMU-DeltaRacing.Presentation

```mermaid
flowchart TD
  n0["Localization"]
  n1["Models"]
  n2["Models/DriversRanking"]
  n3["Models/DrivingProfile"]
  n4["Models/Home"]
  n5["Models/Laps"]
  n6["Models/MyRaces"]
  n7["Models/Progression"]
  n8["Models/RaceDetails"]
  n9["Models/RaceNotes"]
  n10["Models/Rating"]
  n11["Services"]
  n1 -->|1| n0
  n1 -->|1| n4
  n1 -->|1| n10
  n2 -->|2| n1
  n2 -->|1| n3
  n2 -->|1| n10
  n3 -->|2| n0
  n3 -->|3| n1
  n3 -->|2| n8
  n4 -->|2| n0
  n4 -->|7| n1
  n4 -->|1| n8
  n4 -->|2| n10
  n5 -->|4| n1
  n6 -->|8| n1
  n6 -->|2| n4
  n7 -->|2| n0
  n7 -->|5| n1
  n8 -->|1| n0
  n8 -->|6| n1
  n8 -->|2| n3
  n8 -->|1| n4
  n8 -->|1| n6
  n9 -->|1| n0
  n9 -->|1| n1
  n9 -->|1| n6
  n10 -->|1| n0
  n10 -->|4| n1
  n10 -->|2| n4
  n10 -->|1| n8
  n11 -->|8| n1
  n11 -->|1| n7
  n11 -->|2| n9
```

## LMU-DeltaRacing.UI

```mermaid
flowchart TD
  n0["(racine)"]
  n1["Components"]
  n2["Components/Layout"]
  n3["Components/Pages"]
  n4["Components/Shared"]
  n5["Logging"]
  n6["Models"]
  n7["Services"]
  n8["wwwroot"]
  n0 -->|1| n1
  n0 -->|1| n5
  n0 -->|2| n6
  n0 -->|3| n7
  n1 -->|1| n2
  n2 -->|3| n6
  n2 -->|1| n7
  n3 -->|24| n4
  n3 -->|12| n6
  n3 -->|1| n7
  n4 -->|5| n6
  n4 -->|1| n7
  n7 -->|2| n6
```

## Fichiers les plus utilisés

Les modifier touche le plus de code.

| Fichier | Module | Utilisé par | Dont tests |
| --- | --- | ---: | ---: |
| [`Session.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Domain/Entities/Session.cs) | LMU-DeltaRacing.Domain | 57 | 23 |
| [`Texts.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Localization/Texts.cs) | LMU-DeltaRacing.Presentation | 29 | 1 |
| [`DisplayFormat.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/DisplayFormat.cs) | LMU-DeltaRacing.Presentation | 29 | 3 |
| [`DriverResults.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/DriverResults.cs) | LMU-DeltaRacing.Presentation | 25 | 3 |
| [`SessionKind.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Domain/Entities/SessionKind.cs) | LMU-DeltaRacing.Domain | 23 | 5 |
| [`Driver.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Domain/Entities/Driver.cs) | LMU-DeltaRacing.Domain | 38 | 21 |
| [`DriverProfile.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/DriverProfile.cs) | LMU-DeltaRacing.Presentation | 19 | 3 |
| [`DashboardPage.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.UI/Components/Shared/DashboardPage.cs) | LMU-DeltaRacing.UI | 10 | 0 |
| [`Lap.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Domain/Entities/Lap.cs) | LMU-DeltaRacing.Domain | 25 | 16 |
| [`HomeDashboard.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/Home/HomeDashboard.cs) | LMU-DeltaRacing.Presentation | 14 | 5 |
| [`SessionEvent.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Domain/Entities/SessionEvent.cs) | LMU-DeltaRacing.Domain | 14 | 6 |
| [`DriverRatingPresentation.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/Rating/DriverRatingPresentation.cs) | LMU-DeltaRacing.Presentation | 12 | 4 |
| [`ResultsGate.razor`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.UI/Components/Shared/ResultsGate.razor) | LMU-DeltaRacing.UI | 8 | 0 |
| [`CarCategory.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/CarCategory.cs) | LMU-DeltaRacing.Presentation | 9 | 2 |
| [`MyRaceRecord.cs`](https://github.com/Fugeekies/LMU-DeltaRacing/blob/369e452aa23ce203ba4cab178148705cf18b4d62/src/LMU-DeltaRacing.Presentation/Models/MyRaces/MyRaceRecord.cs) | LMU-DeltaRacing.Presentation | 10 | 3 |

## Pour les outils et les IA

[`code-graph.json`](code-graph.json) donne une ligne par fichier : ce qu'il déclare (`declares`), ce qu'il utilise (`uses`) et ce qui l'utilise (`used_by`). Sans changer de branche :

```sh
git fetch origin code-graph
git show FETCH_HEAD:code-graph.json | grep "NomCherché"
```

## Limites

L'analyse lit le texte sans compiler. Elle ne voit pas les appels par réflexion ou par injection, et un nom déclaré à plusieurs endroits peut être mal rattaché. Vérifier dans le code avant de supprimer quelque chose.
