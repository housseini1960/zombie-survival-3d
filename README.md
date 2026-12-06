# Zombie Survival 3D

FPS de survie contre des vagues de zombies, construit avec Unity et C#. Le classement mondial utilise Supabase.

## Contenu jouable

- Menu principal avec choix du pseudo, sauvegardé entre les parties
- Menu Paramètres : sensibilité souris et volume général, sauvegardés
- Pause avec Échap : reprendre, recommencer, quitter
- Déplacement FPS, sprint et caméra à la souris
- Fusil d'assaut : tir automatique, 30 balles, rechargement et réserve
- Dégâts localisés avec multiplicateur de tir à la tête
- Zombies de plus en plus rapides et résistants à chaque vague
- Bonus au sol : soins, munitions, dégâts x2, vitesse, avec compte à rebours à l'écran
- Récompense de fin de vague : points bonus, soin et munitions
- Score, éliminations, vie, munitions et compteur de vague
- Écran de fin de partie avec enregistrement du score en ligne
- Top 10 mondial chargé depuis Supabase
- Arène sombre générée automatiquement
- Zombies procéduraux détaillés avec variantes, bras animés et sang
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

Au lancement, le menu principal s'affiche. Tape ton pseudo, clique sur **COMMENCER LA SURVIE**, et la première vague démarre.

Le jeu est créé au lancement par `RuntimeGameBuilder.cs` et les menus par `CompleteUIBuilder.cs`.

## Commandes

| Action | Commande |
|---|---|
| Se déplacer | W A S D ou Z Q S D selon le clavier |
| Regarder | Souris |
| Tirer | Clic gauche |
| Recharger | R |
| Courir | Maj gauche |
| Pause | Échap |

Si le clavier AZERTY ne répond pas correctement, ouvre **Edit > Project Settings > Input Manager** et remplace les touches des axes Horizontal et Vertical, ou utilise les flèches directionnelles.

## Bonus au sol

Chaque zombie tué a environ 22 % de chances de laisser tomber un bonus. Cinq bonus au maximum peuvent exister en même temps, et chacun disparaît après 18 secondes.

| Bonus | Couleur | Effet |
|---|---|---|
| Soins | Vert | +35 points de vie |
| Munitions | Jaune | +45 balles en réserve |
| Dégâts x2 | Rouge | Dégâts doublés pendant 15 secondes |
| Vitesse | Bleu | Déplacement +45 % pendant 12 secondes |

Les bonus actifs affichent un compte à rebours sous le compteur de vague. La réserve de munitions est plafonnée à 300 balles.

## Fin de vague

Quand la dernière vague est nettoyée, le joueur reçoit automatiquement :

- `vague x 250` points de bonus
- 10 points de vie
- 20 balles en réserve

## Paramètres

Les réglages sont enregistrés dans les `PlayerPrefs` de Unity et rechargés à chaque lancement :

| Clé | Contenu |
|---|---|
| `PlayerName` | Dernier pseudo utilisé |
| `MouseSensitivity` | Sensibilité souris, de 0.5 à 6.0 |
| `MasterVolume` | Volume général, de 0 à 1 |

## Ajouter de vrais modèles 3D

### Zombies

```text
Assets/Resources/Models/Zombies/
```

Noms reconnus : `Zombie.prefab`, `Zombie_0.prefab`, `Zombie_1.prefab`, `Zombie_2.prefab`, `Zombie_3.prefab`.

Si le prefab contient un objet nommé `Head_Hitbox`, les headshots seront précis. Sinon, le jeu crée une hitbox de tête approximative. Si le prefab a un Animator avec les paramètres `Speed`, `Attack` et `Die`, le jeu les pilote automatiquement.

### Arme FPS

```text
Assets/Resources/Models/Weapons/AssaultRifle.prefab
```

Ajoute un enfant nommé `Muzzle` au bout du canon. Le flash, le son du tir et le recul utiliseront ce point.

## Ajouter de vrais sons

```text
Assets/Resources/Audio/SFX/
```

Noms reconnus : `Gunshot`, `Reload`, `EmptyClick`, `ZombieGroan`, `ZombieHit`, `ZombieDeath`, `ZombieAttack`, `PlayerHurt`.

Ambiance :

```text
Assets/Resources/Audio/Music/Ambience
```

## Sources d'assets gratuits recommandées

Sur l'Asset Store Unity, cherche `free zombie animated`, `free FPS weapon`, `free horror ambience`, `free gun sounds`. Vérifie toujours la licence avant d'utiliser un asset dans un jeu public.

## Créer un exécutable Windows

1. Ouvre **File > Build Settings**.
2. Choisis **PC, Mac & Linux Standalone**.
3. Cible : **Windows**, architecture : **x86_64**.
4. Vérifie que `Assets/Scenes/Main.unity` est cochée.
5. Clique sur **Build** et choisis un dossier `Builds/Windows`.

## Connexion Supabase

Le jeu utilise la table `zombie_leaderboard`.

Colonnes utilisées : `player_name`, `score`, `wave_reached`, `kills`, `created_at`.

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
    │   ├── GameManager.cs
    │   └── Pickup.cs
    ├── Online/SupabaseLeaderboard.cs
    ├── Player/FPSPlayer.cs
    ├── Player/WeaponController.cs
    ├── UI/
    │   ├── CompleteUIBuilder.cs
    │   └── HUDController.cs
    └── Zombies/
        ├── WaveManager.cs
        ├── ZombieAI.cs
        ├── ZombieHealth.cs
        └── ZombieVisualAnimator.cs
```

## Limites actuelles

- Les vrais assets 3D ne sont pas inclus dans le dépôt pour éviter les fichiers lourds et les problèmes de licence.
- Les modèles procéduraux sont des modèles de prototype.
- Le score est envoyé par le client. Pour un classement compétitif, une validation serveur devra être ajoutée afin de limiter la triche.

## Prochaine version recommandée

1. Importer un pack gratuit de zombies animés.
2. Importer une vraie arme FPS.
3. Ajouter plusieurs armes et un système d'achat entre les vagues.
4. Ajouter des barricades à réparer et des zones à ouvrir.
5. Sécuriser les scores avec une fonction serveur Supabase.
