# Asset provenance review

This is a preparation checklist, not a license grant. Verify permissions and attribution before publishing the source or redistributing the assets.

- `Assets/Art/Tala/` and `Assets/Tala/`: Tala character art, animation frames, controller and scripts; verify the character pack's author and redistribution terms, including the generated climbing sprite sheet.
- `Assets/Art/Tidewatch/`, `Assets/Art/Backgrounds/`, `Assets/Art/Collectibles/`, `Assets/Art/DrainageArtPack/`, `Assets/Art/TideshiftLevel/`, `Assets/Art/MudSample/` and `Assets/Art/EnvironmentV1/`: project art derived from supplied TIDESHIFT packs and other assets. Confirm creation/ownership and permission to share the source images, not just use them in a game.
- `Assets/SourceFiles/`, `Assets/Tutorials/`, `Assets/TextMesh Pro/`: Unity tutorial/sample files, fonts and other third-party material. Identify their original terms, distinguish assets required by the game from unused tutorials, and remove or replace anything that cannot be redistributed publicly. Respect any required notices.
- `Assets/Audio/` and any audio referenced by scenes: identify sources and check redistribution and credit requirements.
- Unity packages in `Packages/manifest.json` are resolved by Unity Package Manager; their own licenses and terms apply.

The supplied packs did not include an explicit redistribution license in the files reviewed. Do not assume that a reference pack or asset used in a playable build may be republished as raw source. After verifying rights, add the appropriate attribution and a code license selected by the rights holder.
