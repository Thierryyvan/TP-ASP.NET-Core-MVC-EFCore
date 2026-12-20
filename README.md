# TP ASP.NET Core MVC avec Entity Framework Core

Application web de gestion d'une liste de courses, réalisée dans le cadre d'un travail pratique de Master 2 MIASHS à l'Université Grenoble Alpes.

## Présentation

Ce projet met en œuvre une architecture ASP.NET Core MVC avec Entity Framework Core et SQL Server. Il permet de gérer les éléments d'une liste de courses à travers les opérations CRUD.

## Fonctionnalités

- Afficher la liste des courses.
- Ajouter un élément à la liste.
- Consulter les détails d'un élément.
- Modifier un élément existant.
- Supprimer un élément.
- Valider les données saisies.
- Afficher des messages de confirmation après certaines opérations.

## Architecture du projet

La solution est organisée en plusieurs projets :

- **ListeCourses.AppWebAspNetCoreMvcAvecEfCore** : application web ASP.NET Core MVC (contrôleurs et vues).
- **ListeCourses.Models** : classes métier et modèles de données.
- **ListeCourses.DataAccess** : accès aux données et configuration Entity Framework Core.

## Technologies utilisées

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Razor
- Visual Studio 2022

## Base de données

Le projet utilise une base de données SQL Server nommée `CoursM2`.

La chaîne de connexion est configurée localement dans les paramètres de l'application. Adaptez-la à votre environnement SQL Server avant d'exécuter le projet.

## Installation et exécution

1. Cloner le dépôt :

   ```bash
   git clone https://github.com/Thierryyvan/TP-ASP.NET-Core-MVC-EFCore.git
   ```

2. Ouvrir la solution dans Visual Studio 2022.
3. Vérifier et adapter la chaîne de connexion SQL Server dans la configuration locale de l'application.
4. Restaurer les packages NuGet.
5. Vérifier que SQL Server est démarré et que la base de données nécessaire est disponible.
6. Définir le projet web comme projet de démarrage, puis lancer l'application.

## Objectif pédagogique

Ce TP permet de mettre en pratique le développement d'une application web avec le modèle MVC, la séparation des responsabilités, l'accès aux données avec Entity Framework Core et la persistance dans SQL Server.

---

Projet réalisé dans le cadre du Master 2 MIASHS – Université Grenoble Alpes.
