# Identité visuelle : « toile cirée et capsules »

Refonte du 4 décembre 2026 (branche `claude/identite-*`). L'interface (accueil, nouvelle donne, règles, pause, Valet,
fins de tour et de partie, carnet, historique, HUD) quitte le « verre sombre et laiton » du Dernier Métro pour la table
d'un café : toile cirée à carreaux, cartes à jouer crème posées de travers, capsules de bière comme jetons et compteurs.
Le décor 3D (wagon peint, personnages, cartes de l'atlas) ne change pas.

Le code de l'identité est rassemblé dans `Assets/Check/Game/UI/Theme/` :

| Fichier | Rôle |
|---|---|
| `TablePalette.cs` | Palette, contrastes WCAG, texte par surface, rôle d'une couleur héritée (code pur, testé) |
| `TableVocabulary.cs` | Verbes et libellés, glyphes de la police, chemin de la police et de sa licence (code pur, testé) |
| `TableMotion.cs` | Mouvement au repos : la capsule pichenettée (code pur, testé) |
| `TableRichText.cs` | Recoloration des balises `<color>` des textes riches, dont ceux du Core (code pur, testé) |
| `TableKit.cs` | Matières générées (face et cadre de carte, ombre, capsule à 21 dents, toile vichy), capsule-compteur, `TableText`, `CapFlick` |

`UIKit` s'appuie dessus : un panneau est une carte posée (face crème, double filet, ombre), un bouton une carte de travers
(rouge pour l'action principale), un choix retenu une carte jaune capsule ; les écrans gardent leurs appels.

## Les cinq choix

| Choix | Décision | Où |
|---|---|---|
| Matière | Toile cirée vichy vert et crème sous l'accueil ; cartes à jouer crème (coins arrondis, double filet, ombre portée) pour toutes les fenêtres | `TableKit.Oilcloth`, `TableKit.Face`, `UIKit.Panel` |
| Lettrage | **Dela Gothic One** (SIL OFL 1.1), sous-ensemble latin de 36 Ko embarqué avec sa licence (`Resources/DelaGothicOne-OFL.txt`) ; les textes longs et les symboles ♠ ♥ ♦ ♣ gardent la police système | `TableType.Display`, `UIKit.DisplayFont` |
| Forme des boutons | Cartes posées de travers (inclinaison stable de ±1,6° tirée du nom) ; l'accueil n'a plus de fenêtre : ses boutons sont des cartes jetées sur la toile cirée | `UIKit.Button`, `Hud.BuildHome` |
| Vocabulaire | « Distribuer ! » à la place de « Jouer », « On distribue ! », « Reprendre la donne », « Nouvelle donne » | `TableVocabulary` |
| Mouvement au repos | Une capsule posée sur la carte de titre est pichenettée toutes les 6 s : elle tourne sur sa tranche en ralentissant puis retombe en vibrant | `TableMotion`, `CapFlick` |

Les capsules servent aussi de compteurs : nombre de cartes en main sur chaque plaque de joueur (rouge quand il n'en reste
qu'une), bouton des interrupteurs Son et Vibrations.

## Palette

| Rôle | Couleur | Texte posé dessus |
|---|---|---|
| Vert toile cirée | `#0F6B4A` | crème (5,9:1) ; accents et cadres |
| Rouge capsule | `#D7262B` | crème (4,5:1) ; action principale, Check, pénalités, couleurs rouges |
| Jaune capsule | `#F6C431` | encre (11,3:1) ; choix retenu, compteurs ; jamais en texte sur crème |
| Crème carte | `#FAF4E3` | encre (16,8:1), encre adoucie (≥ 4,5:1) |

Les écrans passent encore des couleurs de l'ancienne interface : `TablePalette.RoleOf` les ramène à un rôle (verre sombre =
carte, texte clair = encre, or = rouge en texte et jaune en fond, pétrole = vert). Les textes riches du Core gardent leurs
balises : `TableText` les recolore à l'affectation. Un test vérifie que toute balise de couleur du code est connue.

## Coût

Matières générées une fois au premier affichage. Le mouvement ne touche que l'échelle et la rotation d'un élément, et rien
quand la capsule est immobile.

## Captures

`~/dev/_identites/check-avant-apres.png` (avant en haut, après en bas).
