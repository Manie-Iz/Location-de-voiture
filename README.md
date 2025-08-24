# Projet Location de Véhicules

## Description
Application console en C# utilisant SQLite pour gérer :
- Les véhicules (voitures, motos, camions, autobus, limousines, etc.)
- Les clients et chauffeurs
- Les permis de conduire (A, B, C, D)
- Les locations (avec ou sans chauffeur selon le type de véhicule)
- Les contrôles techniques avant/après location
- Les entretiens et réparations
- Les formations pour permis

## Fonctionnalités
- Vérification automatique du permis requis ou chauffeur obligatoire.
- Gestion des entretiens et réparations.
- Gestion des formations avec inscription des personnes.
- Affichage des listes de locations et de formations.

## Structure du projet
- `Program.cs` — Point d'entrée, démonstration complète.
- `BusinessRuleException.cs` — Exception personnalisée pour les règles métier.
- `RentalService.cs` — Implémentation du service métier avec interface `IRentalService`.
- `Schema.cs` — Création des tables SQLite.
- `Db.cs` — Gestion de la connexion SQLite.
- `DataSeeder.cs` — Remplissage initial de la base de données.

## Prérequis
- .NET 6 ou supérieur
- Microsoft.Data.Sqlite

## Installation
```bash
dotnet new console -n POO
cd POO
# Copier les fichiers .cs du projet dans le dossier
dotnet add package Microsoft.Data.Sqlite
dotnet build
```

## Exécution
```bash
dotnet run
```

## Notes
- La base de données `location.db` est créée automatiquement à l'exécution.
- Les données initiales sont insérées via `DataSeeder.Seed`.
- Tous les contrôles métier sont implémentés avec `BusinessRuleException`.
