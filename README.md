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
- Arène sombre générée automatiquement
- Zombies procéduraux plus détaillés : tête, yeux, bouche, vêtements, sang, bras animés et variantes
- Sons intégrés sans fichier externe : tir, recharge, clic à vide, grognements, attaque, impact, mort, douleur du joueur et ambiance sombre
- Compatibilité avec de vrais modèles 3D et de vrais sons via `Assets/Resources`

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

Le jeu est créé au lancement par `RuntimeGameBuilder.cs`.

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

## Ajouter de vrais modèles 3D

La version actuelle fonctionne même sans asset externe. Mais elle est maintenant prête pour recevoir des modèles Unity.

### Zombies

Mets tes prefabs ici :

```text
Assets/Resources/Models/Zombies/
```

Noms reconnus :

- `Zombie.prefab`
- `Zombie_0.prefab`
- `Zombie_1.prefab`
- `Zombie_2.prefab`
- `Zombie_3.prefab`

Le jeu les charge automatiquement. Si le prefab contient un objet nommé `Head_Hitbox`, les headshots seront précis. Sinon, le jeu crée une hitbox de tête approximative automatiquement.

### Arme FPS

Mets le prefab ici :

```text
Assets/Resources/Models/Weapons/AssaultRifle.prefab
```

Ajoute dans le prefab un enfant nommé `Muzzle` au bout du canon. Le flash, le son du tir et le recul utiliseront ce point.

## Ajouter de vrais sons

Les sons procéduraux sont déjà intégrés. Pour les remplacer par de vrais fichiers audio, ajoute des fichiers `.wav`, `.ogg` ou `.mp3` dans :

```text
Assets/Resources/Audio/SFX/
```

Noms reconnus :

- `Gunshot`
- `Reload`
- `EmptyClick`
- `ZombieGroan`
- `ZombieHit`
- `ZombieDeath`
- `ZombieAttack`
- `PlayerHurt`

Pour l'ambiance :

```text
Assets/Resources/Audio/Music/Ambience
```

## Sources d'assets gratuits recommandées

Tu peux utiliser l'Asset Store Unity pour chercher des modèles et sons gratuits. Cherche :

- `free zombie animated`
- `free FPS weapon`
- `free horror ambience`
- `free gun sounds`

Attention : vérifie toujours la licence avant d'utiliser un asset dans un jeu public.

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
├── Resources/
│   ├── Audio/
│   │   ├── Music/
│   │   └── SFX/
│   └── Models/
│       ├── Weapons/
│       └── Zombies/
└── Scripts/
    ├── Bootstrap/RuntimeGameBuilder.cs
    ├── Game/
    │   ├── AssetLibrary.cs
    │   ├── GameAudio.cs
    │   ├── GameEffects.cs
    │   └── GameManager.cs
    ├── Online/SupabaseLeaderboard.cs
    ├── Player/FPSPlayer.cs
    ├── Player/WeaponController.cs
    ├── UI/HUDController.cs
    └── Zombies/
        ├── WaveManager.cs
        ├── ZombieAI.cs
        ├── ZombieHealth.cs
        └── ZombieVisualAnimator.cs
```

## Limites actuelles

- Les vrais assets 3D ne sont pas inclus dans le dépôt pour éviter les fichiers lourds et les problèmes de licence.
- Les modèles procéduraux sont meilleurs qu'avant, mais restent des modèles de prototype.
- Le score est envoyé par le client. Pour un classement compétitif, une validation serveur devra être ajoutée afin de limiter la triche.

## Prochaine version recommandée

1. Importer un pack gratuit de zombies animés dans `Assets/Resources/Models/Zombies/`.
2. Importer une vraie arme FPS dans `Assets/Resources/Models/Weapons/AssaultRifle.prefab`.
3. Ajouter un menu principal, une pause, des réglages de sensibilité et un choix de pseudo avant la partie.
4. Ajouter bonus : munitions, soins, dégâts doublés et barricades.
5. Sécuriser les scores avec une fonction serveur Supabase.
