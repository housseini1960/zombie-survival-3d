# Zombie Survival 3D

Prototype FPS de survie contre des vagues de zombies, construit avec Unity et C#. Le classement mondial utilise Supabase.

## Contenu jouable

- Déplacement FPS, sprint et caméra à la souris
- Fusil d'assaut : tir automatique, 30 balles, rechargement et réserve
- Dégâts localisés avec multiplicateur de tir à la tête
- Zombies de plus en plus rapides et résistants à chaque vague
- Score, éliminations, vie, munitions et compteur de vague
- Écran de fin de partie avec enregistrement du score en ligne
- Top 10 mondial chargé depuis Supabase
- Arène sombre générée automatiquement, sans asset externe

## Installation sur PC

1. Installe **Unity Hub**.
2. Dans Unity Hub, installe **Unity 2022.3 LTS**, idéalement `2022.3.62f1`.
3. Clone le dépôt :

```bash
git clone https://github.com/housseini1960/zombie-survival-3d.git
```

4. Dans Unity Hub, clique sur **Add > Add project from disk**.
5. Choisis le dossier `zombie-survival-3d`.
6. Attends la fin de l'importation des packages.
7. Dans Unity, ouvre le menu **Zombie Survival > Créer la scène principale**.
8. Clique sur le bouton **Play**.

Le jeu est créé au lancement par `RuntimeGameBuilder.cs`. Aucun modèle 3D externe n'est requis pour cette première version.

## Commandes

| Action | Commande |
|---|---|
| Se déplacer | W A S D ou Z Q S D selon le clavier |
| Regarder | Souris |
| Tirer | Clic gauche |
| Recharger | R |
| Courir | Maj gauche |
| Quitter le mode souris capturée | Échap |

Si le clavier AZERTY ne répond pas correctement, ouvre **Edit > Project Settings > Input Manager** et remplace les touches négatives/positives des axes Horizontal et Vertical, ou utilise temporairement les flèches directionnelles.

## Créer un exécutable Windows

1. Ouvre **File > Build Settings**.
2. Choisis **PC, Mac & Linux Standalone**.
3. Cible : **Windows**, architecture : **x86_64**.
4. Vérifie que `Assets/Scenes/Main.unity` est cochée.
5. Clique sur **Build** et choisis un dossier `Builds/Windows`.

## Connexion Supabase

Le jeu utilise le projet Supabase `catalogue-jeux-apk` et la table `zombie_leaderboard`.

Colonnes utilisées :

- `player_name`
- `score`
- `wave_reached`
- `kills`
- `created_at`

La clé incluse dans le client est une clé **publishable**, prévue pour être publique. La clé `service_role` ne doit jamais être ajoutée au projet Unity. Les règles RLS autorisent uniquement la lecture publique du classement et l'ajout de scores.

## Structure

```text
Assets/
├── Editor/
│   └── ZombieProjectSetup.cs
└── Scripts/
    ├── Bootstrap/RuntimeGameBuilder.cs
    ├── Game/GameManager.cs
    ├── Online/SupabaseLeaderboard.cs
    ├── Player/FPSPlayer.cs
    ├── Player/WeaponController.cs
    ├── UI/HUDController.cs
    └── Zombies/
        ├── WaveManager.cs
        ├── ZombieAI.cs
        └── ZombieHealth.cs
```

## Limites de cette première version

- Les graphismes sont faits avec des primitives Unity pour rester 100 % autonome.
- Il n'y a pas encore d'animations, de sons, de menu principal, de sauvegarde locale ni de multijoueur.
- Le score est envoyé par le client. Pour un classement compétitif, une validation serveur devra être ajoutée afin de limiter la triche.

## Prochaine version recommandée

1. Importer un pack de zombies animés et une arme FPS.
2. Ajouter sons, musique, recul, particules et éclairage URP.
3. Créer trois cartes et des objectifs secondaires.
4. Ajouter des bonus : munitions, soins, dégâts doublés et barricades.
5. Sécuriser les scores avec une fonction serveur Supabase.
