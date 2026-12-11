 
# Escape Room

Projet interactif **Escape Room** développé sous **Unity 6** (`6000.6.9f1`) en C#, avec gestion des interactions, de l'inventaire, des objets interactifs et de la porte de sortie.

## Structure du projet
- `Assets/` : scènes (`Scenes`), scripts C# (`Scripts`), prefabs (`Prefabs`), objets scriptables (`ScriptableObjects`), réglages (`Settings`) et interface (`UI`).
- `Packages/` : dépendances et packages Unity du projet.
- `ProjectSettings/` : configuration de l'éditeur, des entrées et du rendu.

## Scripts principaux
- `FPSInput.cs` & `MouseLook.cs` : déplacement joueur et caméra.
- `Interactor.cs` & `IInteractable.cs` : détection et déclenchement des interactions.
- `Inventory.cs`, `PlayerInventory.cs` & `InventoryUI.cs` : gestion de l'inventaire et de l'affichage.
- `BadgePickup.cs`, `Armoire.cs`, `Coffre.cs` & `ExitDoor.cs` : objets interactifs, badge et ouverture de la sortie.
- `EscapeRoomController_New.cs` : coordination générale de la progression dans la salle.

## Checklist de test
- [ ] Le projet s'ouvre dans Unity 6 sans erreur de compilation dans la Console.
- [ ] Le déplacement (`FPSInput`) et la vue (`MouseLook`) fonctionnent fluide dans la scène principale.
- [ ] L'interaction (`Interactor`) détecte les objets (`Armoire`, `Coffre`, `BadgePickup`).
- [ ] Le ramassage du badge met à jour l'inventaire (`Inventory` / `InventoryUI`).
- [ ] La porte de sortie (`ExitDoor`) s'ouvre lorsque la condition / l'objet requis est validé.

## Démonstration vidéo
- [Vidéo de démonstration — Escape Room (720p)].https://drive.google.com/file/d/1ixuat3PiIwlLBvv20V1sEWfwcgomAIOa/view?usp=sharing
