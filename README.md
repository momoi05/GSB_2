# 🧪 GSB 2 — Application de Gestion Médicale (BTS SIO SLAM)

## 📌 Présentation

GSB 2 est une application desktop développée dans le cadre de l’épreuve **E6 du BTS SIO option SLAM**.

Le projet répond aux besoins de l’entreprise fictive **Galaxy Swiss Bourdin (GSB)** en proposant une solution de gestion médicale multi-profils avec séparation des droits selon le rôle utilisateur :

- 🧬 Personnel laboratoire : gestion des médicaments
- 👨‍⚕️ Médecins : gestion des patients et ordonnances

L'application centralise les données médicales et facilite le suivi des prescriptions et traitements.

---

## 🚀 Fonctionnalités

## Espace Laboratoire

### Gestion des médicaments
- Ajouter un médicament
- Modifier un médicament
- Supprimer un médicament
- Rechercher un médicament

### Informations gérées
- Nom du médicament
- Molécule
- Descriptif
- Dosage
- Interactions médicamenteuses

---

## Espace Médecin

### Gestion des patients
- Ajouter un patient
- Modifier une fiche patient
- Supprimer un patient
- Recherche par nom/prénom

### Données patient
- Nom / prénom
- Date de naissance
- Adresse
- Historique médical

### Gestion des ordonnances
- Création d’ordonnances
- Association patient / traitements
- Ajout de médicaments prescrits
- Quantité / posologie
- Export PDF des ordonnances
- Suppression d’ordonnances

---

## 🔍 Recherche et filtres
Présents dans plusieurs modules :

- Patients
- Médicaments
- Ordonnances

Recherche dynamique par mot-clé.

---

# 🛠 Stack Technique

## Technologies utilisées

| Technologie | Usage |
|-----------|------|
| C# | Développement application |
| WinForms | Interface graphique |
| MySql | Base de données |
| Docker | Hébergement BDD |
| PDF Export | Génération ordonnances |

---

# ⚙️ Installation

## 1 Cloner le projet

```bash
git clone https://github.com/votre-repo/GSB-2.git
cd GSB-2
```

---

## 2 Lancer la base de données Docker

```bash
docker compose up -d
```

---

## 3 Création de la base

Créer une base :

```sql
GSB_2
```

Importer ensuite le script SQL fourni :

```bash
GSB_2.sql
```

---

## 4 Lancer l'application

Ouvrir la solution Visual Studio :

```bash
GSB_2.sln
```

Puis exécuter :

```bash
F5
```

---

# 🔐 Comptes de test

## Laboratoire

```text
Email : marc.bernard@example.com
Mot de passe : marcSecret2025
```

## Médecin

```text
Email : alice.martin@example.com
Mot de passe : alicePass!23
```

---

# 👥 Gestion des rôles

Le système applique une séparation des droits :

| Fonctionnalité | Laboratoire | Médecin |
|---|---|---|
Gestion médicaments | ✅ | ❌ |
Gestion patients | ❌ | ✅ |
Ordonnances | ❌ | ✅ |
Export PDF | ❌ | ✅ |

---

# 📸 Aperçus

## Connexion
- Authentification selon rôle utilisateur

## Module médicaments
- CRUD complet

## Module patients
- Gestion dossiers patients

## Ordonnances
- Création + export PDF

*(Ajouter ici tes captures d'écran)*

---

# 🎯 Objectifs pédagogiques du projet

Projet réalisé dans le cadre du BTS SIO pour mettre en pratique :

- Architecture applicative
- CRUD avancé
- Gestion des rôles
- Base de données relationnelle
- Dockerisation
- Génération de documents PDF
- Développement C# WinForms

---

# 🔒 Sécurité

- Authentification utilisateur
- Contrôle d’accès par rôle
- Isolation base de données via Docker

---

# 🧪 Tests

Scénarios testés :

- CRUD médicaments
- CRUD patients
- Création ordonnance
- Export PDF
- Connexion par rôles
- Recherche dynamique

---

# 📚 Documentation

Documentation disponible :

- Guide utilisateur
- Scripts SQL
- Docker Compose
- Documentation technique (à compléter)

---

# 👨‍💻 Auteur

Projet réalisé par **Tessa Taraschini**  
BTS SIO SLAM — Épreuve E6

---
