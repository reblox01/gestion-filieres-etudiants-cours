# Contrôle 4IIR 2026 - Gestion des filières, étudiants et cours

Application web de gestion développée avec **ASP.NET Core MVC 9** et **Entity Framework Core 9** selon
l'approche **Code First**, dans le cadre du contrôle 4IIR 2026.

**Nom du projet** - l'énoncé impose que le projet porte le nom de la machine de l'étudiant :
le dossier, le fichier `DESKTOP-KYCGNOQA.csproj` et le namespace `DESKTOP_KYCGNOQA` correspondent
à la machine **DESKTOP-KYCGNOQA**. Aucun renommage n'est nécessaire pour cette machine.

---

## 1. Fonctionnalités

| Module | Contenu |
|---|---|
| **Filières** | Liste, détail (avec les étudiants et les cours rattachés), ajout, modification, suppression |
| **Étudiants** | Liste, détail, ajout, modification, suppression |
| **Cours** | Liste avec **recherche avancée sur les 9 attributs** (12 critères), détail, ajout, modification, suppression |

Règles métier appliquées et vérifiées en base :

- une filière qui contient des étudiants ne peut pas être supprimée (`DeleteBehavior.Restrict`) ;
- les codes filière, matricule et code cours sont **uniques** (index SQL uniques) ;
- la suppression d'une filière détache ses cours sans les supprimer (`DeleteBehavior.SetNull`).

---

## 2. Correspondance avec le cahier des charges

| # | Exigence | Réalisation |
|---|---|---|
| 1 | Projet MVC Core, approche Code First | `dotnet new mvc`, `AppDbContext` enregistré dans `Program.cs` |
| 2 | Template Bootstrap pour tout le site | `Views/Shared/_Layout.cshtml` (navbar, cartes, tableaux, alertes) appliqué à toutes les vues, Bootstrap 5 en local |
| 3 | Deux classes de modèle | `Models/Filiere.cs`, `Models/Etudiant.cs` (relation 1-N) |
| 4 | Interface graphique : ajout / modification / suppression / détail | 5 actions + 5 vues par entité, formulaires factorisés dans un partial |
| 5 | Troisième classe + mise à jour de la base **avec historique** | `Models/Cours.cs` ajoutée par la migration `AjoutClasseCours` (2 migrations conservées) |
| 6 | Contrôleur + vues de la 3e classe, recherche avancée sur **tous** les attributs | `CoursController.Index(CoursSearchViewModel)` - 12 critères couvrant les 9 attributs (dont `Id`) |
| 7 | Gestion des exceptions `try/catch` | `try/catch` sur toutes les actions, `DbUpdateException`, `DbUpdateConcurrencyException`, `ILogger`, gestionnaire global |

---

## 3. Démarrage rapide

### Prérequis

- [.NET SDK 9.0](https://dotnet.microsoft.com/download)
- SQL Server (**SQL Server 2022 Express**, instance `.\SQLEXPRESS`) ou LocalDB

### Lancer l'application

```bash
dotnet restore
dotnet run
```

Puis ouvrir <http://localhost:5249>.

Au démarrage, `Program.cs` applique automatiquement les migrations en attente
(`Database.MigrateAsync()`) puis insère un jeu de données de démonstration si la base est vide
(3 filières, 6 étudiants, 5 cours).
Aucune commande `dotnet ef` n'est nécessaire pour une première utilisation.

### Chaîne de connexion

`appsettings.json` :

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=Controle4IIR2026_Filieres;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Variante LocalDB si l'instance `SQLEXPRESS` n'est pas disponible :

```
Server=(localdb)\MSSQLLocalDB;Database=Controle4IIR2026_Filieres;Trusted_Connection=True
```

---

## 4. Recherche avancée (classe `Cours`)

Tous les attributs sont interrogeables, seuls les critères renseignés restreignent le résultat :

| Critère | Type de filtre |
|---|---|
| `Id` | égalité |
| `Code` | contient (`LIKE`) |
| `Intitule` | contient (`LIKE`) |
| `DateDebutDu` / `DateDebutAu` | intervalle sur la date de début |
| `DateFinDu` / `DateFinAu` | intervalle sur la date de fin |
| `VolumeHoraireMin` / `VolumeHoraireMax` | intervalle sur le volume horaire |
| `Statut` | égalité (liste déroulante) |
| `Description` | contient (`LIKE`) |
| `FiliereId` | égalité (liste déroulante) |

La requête est composée dynamiquement sur un `IQueryable` puis exécutée **une seule fois** par SQL Server.

---

## 5. Base de données et migrations

Deux migrations successives, historique conservé dans `__EFMigrationsHistory` :

| Migration | Contenu |
|---|---|
| `20261202010000_InitialCreate` | tables `Filieres` et `Etudiants`, index uniques, contrainte `Restrict` |
| `20261202020000_AjoutClasseCours` | table `Cours`, clé étrangère vers `Filieres`, `SetNull`, index unique sur `Code` |

```bash
dotnet ef migrations list        # état des migrations
dotnet ef migrations script      # script SQL complet
```

---

## 6. Structure du projet

```
DESKTOP-KYCGNOQA/                    nom du projet (machine de l'étudiant)
├── Controllers/
│   ├── HomeController.cs            tableau de bord + page d'erreur
│   ├── FilieresController.cs        CRUD Filière
│   ├── EtudiantsController.cs       CRUD Étudiant
│   └── CoursController.cs           CRUD + recherche avancée
├── Data/
│   ├── AppDbContext.cs              DbContext + Fluent API
│   └── DbSeeder.cs                  jeu de données de démonstration
├── Migrations/                      2 migrations + snapshot
├── Models/
│   ├── Filiere.cs
│   ├── Etudiant.cs
│   ├── Cours.cs
│   └── ViewModels/CoursSearchViewModel.cs
├── Views/
│   ├── Filieres/  Etudiants/  Cours/
│   ├── Home/Index.cshtml
│   └── Shared/_Layout.cshtml
├── wwwroot/                         Bootstrap 5, jQuery, validation, css/site.css
├── appsettings.json                 chaîne de connexion
└── Program.cs                       configuration et démarrage
```

---

## 7. Environnement de référence

| Composant | Version |
|---|---|
| Machine / projet | `DESKTOP-KYCGNOQA` |
| SDK .NET | 9.0 |
| ASP.NET Core MVC | net9.0 |
| Entity Framework Core | 9.0.23 (`SqlServer`, `Tools`, `Design`) |
| SGBD | SQL Server 2022 Express (`.\SQLEXPRESS`) |
| Base | `Controle4IIR2026_Filieres` |
| Interface | Bootstrap 5 (servi en local depuis `wwwroot/lib`) |
