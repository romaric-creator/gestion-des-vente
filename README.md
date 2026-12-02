# GestionCommerciale

Application de gestion commerciale développée en C# (.NET 8) dans le cadre du cours de Génie Logiciel — Licence 3.

## Architecture

- **GestionCommerciale.Core** : bibliothèque partagée (Models, Repositories, Services, Exceptions)
- **GestionCommerciale.ConsoleApp** : interface console MVC
- **GestionCommerciale.Api** : API REST ASP.NET Core avec Swagger

## Structure du projet

```
GestionCommerciale/
├── GestionCommerciale.Core/
│   ├── Models/           → Produit, Client, Fournisseur, Vente, LigneVente, Facture
│   ├── Exceptions/       → GestionCommercialeException, StockInsuffisantException, RessourceIntrouvableException
│   ├── Repositories/     → Interfaces + implémentations List<T>
│   └── Services/         → Logique métier + expressions LINQ
├── GestionCommerciale.ConsoleApp/
│   ├── Controllers/      → ProduitController, ClientController, FournisseurController, VenteController
│   ├── Views/            → Menus console interactifs
│   └── Program.cs        → Injection manuelle + données de test
└── GestionCommerciale.Api/
    ├── Controllers/      → ProduitsController, ClientsController, FournisseursController, VentesController
    └── Program.cs        → Injection Singleton + Swagger
```

## Lancer l'application Console

```bash
cd GestionCommerciale.ConsoleApp
dotnet run
```

## Lancer l'API REST

```bash
cd GestionCommerciale.Api
dotnet run
```

Swagger disponible sur : `https://localhost:5001/swagger`

## Endpoints API

| Méthode | Route | Description |
|---------|-------|-------------|
| GET | /api/produits | Lister tous les produits |
| GET | /api/produits/{id} | Obtenir un produit par ID |
| GET | /api/produits/recherche?terme=... | Rechercher un produit |
| GET | /api/produits/alertes | Produits en stock faible |
| POST | /api/produits | Ajouter un produit |
| PUT | /api/produits/{id} | Modifier un produit |
| DELETE | /api/produits/{id} | Supprimer un produit |
| GET | /api/clients | Lister tous les clients |
| GET | /api/fournisseurs | Lister tous les fournisseurs |
| GET | /api/ventes | Lister toutes les ventes |
| POST | /api/ventes | Enregistrer une vente |
| GET | /api/ventes/factures | Lister toutes les factures |
| GET | /api/ventes/statistiques | Statistiques commerciales |

## Technologies

- C# / .NET 8
- ASP.NET Core Web API
- LINQ / Expressions Lambda (Where, Select, OrderBy, FirstOrDefault, GroupBy)
- Architecture MVC en couches
- Collections génériques `List<T>` (in-memory)
- Swagger / OpenAPI

## Groupe

Projet réalisé en groupe de 5 — Filière Génie Logiciel, Licence 3.
