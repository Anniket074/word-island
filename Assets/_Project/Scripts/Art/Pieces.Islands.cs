using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// Island-specific pieces: Dino Isle, Space Base, Candy Atoll and Pirate Bay.
    /// Written as short primitive tables so each asset is one readable block.
    /// </summary>
    public static partial class Pieces
    {
        static void RegisterDino()
        {
            Register("BLD_Dino_Skeleton",
                P.BoxT(new Vector3(0, 0.55f, 0), new Vector3(2.6f, 0.16f, 0.16f), Roles.Prop2),
                P.Box(new Vector3(-0.9f, 0.9f, 0), new Vector3(0.5f, 0.55f, 0.4f), Palette.Hex("EFE6D0")),
                P.Box(new Vector3(-0.55f, 0.72f, 0), new Vector3(0.35f, 0.14f, 0.3f), Palette.Hex("EFE6D0")),
                P.Cyl(new Vector3(-0.2f, 0.85f, 0), 0.06f, 0.7f, 0.06f, Palette.Hex("EFE6D0"), 6),
                P.Cyl(new Vector3(0.15f, 0.85f, 0), 0.06f, 0.7f, 0.06f, Palette.Hex("EFE6D0"), 6),
                P.Cyl(new Vector3(0.5f, 0.85f, 0), 0.06f, 0.7f, 0.06f, Palette.Hex("EFE6D0"), 6),
                P.Cyl(new Vector3(0.85f, 0.85f, 0), 0.06f, 0.7f, 0.06f, Palette.Hex("EFE6D0"), 6),
                P.BoxT(new Vector3(0, 0.06f, 0), new Vector3(3f, 0.12f, 0.9f), Roles.Sand));

            Register("PRP_Fossil",
                P.BoxT(new Vector3(0, 0.18f, 0), new Vector3(1.4f, 0.36f, 1f), Roles.Stone),
                P.Box(new Vector3(-0.2f, 0.4f, 0.1f), new Vector3(0.7f, 0.08f, 0.12f), Palette.Hex("EFE6D0")),
                P.Cyl(new Vector3(0.35f, 0.42f, -0.1f), 0.05f, 0.5f, 0.05f, Palette.Hex("EFE6D0"), 6),
                P.Sph(new Vector3(0.6f, 0.44f, -0.1f), 0.12f, Palette.Hex("EFE6D0"), 0f, 6, 4));

            Register("FOL_Vine",
                P.Cyl(new Vector3(0, 0.7f, 0), 0.07f, 1.4f, 0.1f, Palette.WoodDark, 6),
                P.BoxR(new Vector3(0.25f, 1.1f, 0), new Vector3(0.5f, 0.06f, 0.14f), new Vector3(0, 0, -28f), Palette.Grass),
                P.BoxR(new Vector3(-0.22f, 0.85f, 0.1f), new Vector3(0.45f, 0.06f, 0.14f), new Vector3(0, 25f, 32f), Palette.GrassAlt),
                P.BoxR(new Vector3(0.2f, 0.55f, -0.1f), new Vector3(0.4f, 0.06f, 0.12f), new Vector3(0, -20f, -34f), Palette.Grass),
                P.PyrT(new Vector3(0, 1.4f, 0), new Vector3(0.5f, 0.4f, 0.5f), Roles.Grass));

            Register("ENV_Volcano",
                P.ConeT(new Vector3(0, 0, 0), 1.5f, 1.7f, Roles.Rock, 10),
                P.Cyl(new Vector3(0, 1.7f, 0), 0.5f, 0.18f, 0.42f, Palette.Ink, 10),
                P.Sph(new Vector3(0, 1.74f, 0), 0.32f, Palette.Hex("F2703C"), 0.8f, 8, 5),
                P.Box(new Vector3(0.55f, 1.05f, 0.1f), new Vector3(0.5f, 0.12f, 0.5f), Palette.Hex("E2582E"), 0.4f));

            Register("ANI_Tiger",
                P.Sph(new Vector3(0, 0.5f, 0), 0.45f, Palette.Hex("E8963C"), 0f, 8, 5),
                P.Sph(new Vector3(0.42f, 0.72f, 0), 0.26f, Palette.Hex("F0A44F"), 0f, 8, 5),
                P.Cone(new Vector3(0.56f, 0.85f, -0.12f), 0.09f, 0.14f, Palette.Hex("E8963C"), 6),
                P.Cone(new Vector3(0.56f, 0.85f, 0.12f), 0.09f, 0.14f, Palette.Hex("E8963C"), 6),
                P.Box(new Vector3(0, 0.72f, 0), new Vector3(0.5f, 0.07f, 0.5f), Palette.Ink),
                P.Box(new Vector3(0, 0.3f, 0), new Vector3(0.55f, 0.06f, 0.5f), Palette.Ink),
                P.BoxR(new Vector3(-0.42f, 0.45f, 0), new Vector3(0.5f, 0.1f, 0.1f), new Vector3(0, 0, 22f), Palette.Hex("E8963C")));

            Register("PRP_Nest",
                P.CylT(new Vector3(0, 0.12f, 0), 0.55f, 0.24f, 0.42f, Roles.Prop, 12),
                P.Sph(new Vector3(-0.16f, 0.28f, 0.05f), 0.15f, Palette.Hex("F6F1E0"), 0f, 8, 5),
                P.Sph(new Vector3(0.16f, 0.27f, -0.04f), 0.14f, Palette.Hex("F0EAD6"), 0f, 8, 5),
                P.Sph(new Vector3(0.02f, 0.3f, 0.18f), 0.13f, Palette.Hex("F6F1E0"), 0f, 8, 5));

            Register("FOL_Tree_Cocoa",
                P.Cyl(new Vector3(0, 0.6f, 0), 0.14f, 1.2f, 0.2f, Palette.WoodDark, 7),
                P.SphT(new Vector3(0, 1.5f, 0), 0.75f, Roles.Grass, 0f, 9, 6, 0.1f, 5),
                P.SphT(new Vector3(0.4f, 1.25f, 0.15f), 0.45f, Roles.GrassAlt, 0f, 7, 5, 0.12f, 9),
                P.Sph(new Vector3(-0.3f, 1.2f, 0.3f), 0.12f, Palette.Hex("B36A3A"), 0f, 6, 4),
                P.Sph(new Vector3(0.25f, 1.05f, -0.3f), 0.12f, Palette.Hex("B36A3A"), 0f, 6, 4));

            Register("ANI_Parrot",
                P.Sph(new Vector3(0, 0.42f, 0), 0.26f, Palette.Hex("E8503A"), 0f, 8, 5),
                P.Sph(new Vector3(0.16f, 0.62f, 0), 0.17f, Palette.Hex("F26F52"), 0f, 8, 4),
                P.Cone(new Vector3(0.3f, 0.62f, 0), 0.07f, 0.16f, Palette.Hex("F2B84B"), 6),
                P.BoxR(new Vector3(-0.25f, 0.5f, 0), new Vector3(0.42f, 0.08f, 0.14f), new Vector3(0, 0, 25f), Palette.Hex("3E7BC4")),
                P.Box(new Vector3(-0.1f, 0.2f, 0.1f), new Vector3(0.07f, 0.24f, 0.07f), Palette.Hex("F2B84B")),
                P.Box(new Vector3(-0.1f, 0.2f, -0.1f), new Vector3(0.07f, 0.24f, 0.07f), Palette.Hex("F2B84B")));

            Register("ENV_Waterfall",
                P.BoxT(new Vector3(0, 1.2f, 0), new Vector3(1.1f, 2.4f, 0.16f), Roles.Water),
                P.BoxT(new Vector3(-0.7f, 1f, 0.1f), new Vector3(0.4f, 2f, 0.5f), Roles.Rock),
                P.BoxT(new Vector3(0.7f, 1f, 0.1f), new Vector3(0.4f, 2f, 0.5f), Roles.Rock),
                P.CylT(new Vector3(0, 0.06f, 0), 0.9f, 0.12f, 0.9f, Roles.Water, 12));

            Register("FOL_Fern",
                P.Cyl(new Vector3(0, 0.1f, 0), 0.05f, 0.2f, 0.07f, Palette.GrassDark, 5),
                P.BoxR(new Vector3(0.25f, 0.3f, 0), new Vector3(0.6f, 0.05f, 0.16f), new Vector3(0, 0, 22f), Palette.Grass),
                P.BoxR(new Vector3(-0.25f, 0.3f, 0), new Vector3(0.6f, 0.05f, 0.16f), new Vector3(0, 0, -22f), Palette.GrassAlt),
                P.BoxR(new Vector3(0, 0.3f, 0.25f), new Vector3(0.16f, 0.05f, 0.6f), new Vector3(-22f, 0, 0), Palette.Grass),
                P.BoxR(new Vector3(0, 0.3f, -0.25f), new Vector3(0.16f, 0.05f, 0.6f), new Vector3(22f, 0, 0), Palette.GrassAlt),
                P.BoxR(new Vector3(0, 0.45f, 0), new Vector3(0.14f, 0.05f, 0.7f), new Vector3(0, 45f, 0), Palette.Grass));

            Register("ANI_Beetle",
                P.SphT(new Vector3(0, 0.16f, 0), 0.2f, Roles.Prop, 0f, 7, 4),
                P.Sph(new Vector3(0.2f, 0.18f, 0), 0.12f, Palette.Ink, 0f, 6, 4),
                P.Box(new Vector3(0, 0.28f, 0), new Vector3(0.28f, 0.05f, 0.22f), Palette.Hex("5C4632")),
                P.Box(new Vector3(0.05f, 0.06f, 0.16f), new Vector3(0.28f, 0.05f, 0.05f), Palette.Ink),
                P.Box(new Vector3(-0.05f, 0.06f, -0.16f), new Vector3(0.28f, 0.05f, 0.05f), Palette.Ink));

            Register("PRP_Chest",
                P.BoxT(new Vector3(0, 0.28f, 0), new Vector3(0.9f, 0.55f, 0.6f), Roles.Prop),
                P.PrismT(new Vector3(0, 0.55f, 0), new Vector3(0.92f, 0.28f, 0.62f), Roles.Prop2),
                P.Box(new Vector3(0, 0.3f, -0.31f), new Vector3(0.2f, 0.2f, 0.05f), Palette.Accent, 0.3f),
                P.Box(new Vector3(0, 0.42f, 0), new Vector3(0.94f, 0.06f, 0.62f), Palette.Hex("6B4A2A")));

            Register("PRP_Skull",
                P.Sph(new Vector3(0, 0.28f, 0), 0.3f, Palette.Hex("F0EAD6"), 0f, 9, 6),
                P.Box(new Vector3(0, 0.12f, -0.1f), new Vector3(0.34f, 0.16f, 0.3f), Palette.Hex("E6DEC4")),
                P.Sph(new Vector3(-0.11f, 0.3f, -0.22f), 0.08f, Palette.Ink, 0f, 6, 4),
                P.Sph(new Vector3(0.11f, 0.3f, -0.22f), 0.08f, Palette.Ink, 0f, 6, 4));

            Register("PRP_Footprint",
                P.BoxT(new Vector3(0, 0.03f, 0), new Vector3(0.42f, 0.06f, 0.3f), Roles.Sand),
                P.BoxT(new Vector3(0.5f, 0.03f, 0.35f), new Vector3(0.34f, 0.06f, 0.26f), Roles.Sand),
                P.BoxT(new Vector3(-0.35f, 0.03f, 0.5f), new Vector3(0.3f, 0.06f, 0.22f), Roles.Sand));

            Register("ENV_Cave",
                P.SphT(new Vector3(0, 0.55f, 0), 0.9f, Roles.Rock, 0f, 8, 6, 0.12f, 3),
                P.Cyl(new Vector3(0, 0.4f, -0.55f), 0.42f, 0.3f, 0.46f, Palette.Ink, 10),
                P.SphT(new Vector3(0.7f, 0.3f, 0.2f), 0.28f, Roles.Rock, 0f, 6, 4, 0.15f, 7));

            Register("ANI_Dino",
                P.SphT(new Vector3(0, 0.55f, 0), 0.55f, Roles.GrassAlt, 0f, 9, 5),
                P.CylT(new Vector3(0.4f, 0.85f, 0), 0.14f, 0.5f, 0.18f, Roles.Grass, 7),
                P.Sph(new Vector3(0.52f, 1.2f, 0), 0.24f, Palette.Hex("8CCB6B"), 0f, 8, 5),
                P.Box(new Vector3(0.7f, 1.14f, 0), new Vector3(0.22f, 0.12f, 0.18f), Palette.Hex("7CBC5C")),
                P.Cone(new Vector3(-0.45f, 0.7f, 0), 0.22f, 0.6f, Palette.Hex("7CBC5C"), 7),
                P.Box(new Vector3(-0.1f, 0.12f, 0.24f), new Vector3(0.16f, 0.24f, 0.16f), Palette.Hex("7CBC5C")),
                P.Box(new Vector3(-0.1f, 0.12f, -0.24f), new Vector3(0.16f, 0.24f, 0.16f), Palette.Hex("7CBC5C")));

            Register("PRP_Stone_Axe",
                P.Cyl(new Vector3(0.05f, 0.35f, 0), 0.05f, 0.7f, 0.06f, Palette.WoodDark, 6),
                P.BoxR(new Vector3(0.2f, 0.62f, 0), new Vector3(0.36f, 0.26f, 0.1f), new Vector3(0, 0, -22f), Palette.Stone),
                P.Box(new Vector3(0.38f, 0.6f, 0), new Vector3(0.12f, 0.2f, 0.08f), Palette.Hex("6F757E")));

            Register("ANI_Bird",
                P.Sph(new Vector3(0, 0.55f, 0), 0.22f, Palette.Hex("F6E7C8"), 0f, 8, 5),
                P.Sph(new Vector3(0.18f, 0.66f, 0), 0.13f, Palette.Hex("FBF2E0"), 0f, 7, 4),
                P.Cone(new Vector3(0.3f, 0.66f, 0), 0.05f, 0.12f, Palette.Hex("F2B84B"), 5),
                P.BoxR(new Vector3(-0.12f, 0.6f, 0.18f), new Vector3(0.3f, 0.05f, 0.2f), new Vector3(20f, 0, 15f), Palette.Hex("E6D8BC")),
                P.BoxR(new Vector3(-0.12f, 0.6f, -0.18f), new Vector3(0.3f, 0.05f, 0.2f), new Vector3(-20f, 0, 15f), Palette.Hex("E6D8BC")));

            Register("BLD_Temple",
                P.BoxT(new Vector3(0, 0.25f, 0), new Vector3(3.2f, 0.5f, 3.2f), Roles.Stone),
                P.BoxT(new Vector3(0, 0.8f, 0), new Vector3(2.6f, 0.6f, 2.6f), Roles.Stone),
                P.BoxT(new Vector3(0, 1.4f, 0), new Vector3(2f, 0.6f, 2f), Roles.Stone),
                P.BoxT(new Vector3(0, 2f, 0), new Vector3(1.3f, 0.6f, 1.3f), Roles.Sand),
                P.Box(new Vector3(0, 0.5f, -1.62f), new Vector3(0.7f, 0.8f, 0.1f), Palette.Ink),
                P.Box(new Vector3(0, 1.05f, -1.32f), new Vector3(0.55f, 0.6f, 0.1f), Palette.Ink));
        }

        static void RegisterSpace()
        {
            Register("BLD_Moon_Base",
                P.CylT(new Vector3(0, 0.2f, 0), 1.3f, 0.4f, 1.4f, Roles.Prop, 14),
                P.SphT(new Vector3(0, 0.4f, 0), 1.05f, Roles.Prop2, 0f, 12, 7),
                P.Cyl(new Vector3(0, 1.35f, 0), 0.06f, 0.7f, 0.06f, Palette.Stone, 6),
                P.Sph(new Vector3(0, 1.75f, 0), 0.12f, Palette.Cyan, 0.9f, 6, 4),
                P.Box(new Vector3(0, 0.3f, -1.15f), new Vector3(0.5f, 0.5f, 0.1f), Palette.Cyan, 0.6f));

            Register("BLD_Rocket",
                P.CylT(new Vector3(0, 1.3f, 0), 0.5f, 2.4f, 0.55f, Roles.Prop2, 12),
                P.Cone(new Vector3(0, 2.5f, 0), 0.5f, 0.9f, Palette.Hex("E8503A"), 12),
                P.BoxR(new Vector3(-0.62f, 0.5f, 0), new Vector3(0.25f, 0.9f, 0.08f), new Vector3(0, 0, 12f), Palette.Hex("E8503A")),
                P.BoxR(new Vector3(0.62f, 0.5f, 0), new Vector3(0.25f, 0.9f, 0.08f), new Vector3(0, 0, -12f), Palette.Hex("E8503A")),
                P.Cyl(new Vector3(0, 1.5f, 0), 0.52f, 0.28f, 0.52f, Palette.Hex("DDE6EC"), 12),
                P.Sph(new Vector3(0, 1.5f, -0.5f), 0.14f, Palette.Cyan, 0.9f, 6, 4),
                P.Cone(new Vector3(0, 0.1f, 0), 0.34f, 0.7f, Palette.Hex("F2B84B"), 8));

            Register("ENV_Orbit_Ring",
                P.CylT(new Vector3(0, 0.5f, 0), 0.35f, 1f, 0.45f, Roles.Rock, 10),
                P.Sph(new Vector3(0, 1.15f, 0), 0.4f, Palette.Hex("6FA8D6"), 0f, 10, 6),
                P.Box(new Vector3(0, 1.15f, 0), new Vector3(1.5f, 0.05f, 0.18f), Palette.Cyan, 0.5f),
                P.BoxR(new Vector3(0, 1.15f, 0), new Vector3(1.5f, 0.05f, 0.18f), new Vector3(0, 0, 55f), Palette.Cyan, 0.4f));

            Register("ENV_Comet",
                P.Sph(new Vector3(0.3f, 1.1f, 0), 0.34f, Palette.Hex("BFE3F2"), 0.7f, 9, 6),
                P.Cone(new Vector3(-0.15f, 1.1f, 0), 0.3f, 1.1f, Palette.Cyan, 8),
                P.Sph(new Vector3(-0.9f, 1.1f, 0), 0.14f, Palette.Hex("E8F4F2"), 0.5f, 6, 4),
                P.BoxT(new Vector3(0, 0.2f, 0), new Vector3(1.4f, 0.4f, 0.9f), Roles.Rock));

            Register("ENV_Planet",
                P.Sph(new Vector3(0, 1.5f, 0), 0.95f, Palette.Hex("6C8FD6"), 0f, 12, 8),
                P.Cyl(new Vector3(0, 1.5f, 0), 1.35f, 0.07f, 1.35f, Palette.Hex("9BB6E8"), 14),
                P.Sph(new Vector3(0.3f, 1.7f, -0.4f), 0.28f, Palette.Hex("7FA6E0"), 0f, 8, 5),
                P.CylT(new Vector3(0, 0.1f, 0), 0.5f, 0.2f, 0.6f, Roles.Rock, 10));

            Register("ANI_Alien",
                P.Sph(new Vector3(0, 0.45f, 0), 0.34f, Palette.Hex("8BDB9C"), 0f, 9, 6),
                P.Sph(new Vector3(0, 0.95f, 0), 0.3f, Palette.Hex("A6E8B4"), 0f, 9, 6),
                P.Sph(new Vector3(-0.11f, 0.98f, -0.24f), 0.07f, Palette.Ink, 0f, 6, 4),
                P.Sph(new Vector3(0.11f, 0.98f, -0.24f), 0.07f, Palette.Ink, 0f, 6, 4),
                P.Cyl(new Vector3(-0.14f, 1.22f, 0), 0.03f, 0.3f, 0.03f, Palette.Hex("8BDB9C"), 5),
                P.Cyl(new Vector3(0.14f, 1.22f, 0), 0.03f, 0.3f, 0.03f, Palette.Hex("8BDB9C"), 5),
                P.Sph(new Vector3(-0.14f, 1.38f, 0), 0.06f, Palette.Accent, 0.6f, 5, 3),
                P.Sph(new Vector3(0.14f, 1.38f, 0), 0.06f, Palette.Accent, 0.6f, 5, 3));

            Register("ANI_Robot",
                P.BoxT(new Vector3(0, 0.6f, 0), new Vector3(0.6f, 0.7f, 0.45f), Roles.Prop),
                P.Box(new Vector3(0, 1.15f, 0), new Vector3(0.45f, 0.35f, 0.4f), Palette.Hex("DDE6EC")),
                P.Box(new Vector3(0, 1.18f, -0.21f), new Vector3(0.3f, 0.1f, 0.05f), Palette.Cyan, 0.9f),
                P.Box(new Vector3(-0.4f, 0.62f, 0), new Vector3(0.14f, 0.5f, 0.16f), Palette.Stone),
                P.Box(new Vector3(0.4f, 0.62f, 0), new Vector3(0.14f, 0.5f, 0.16f), Palette.Stone),
                P.Box(new Vector3(-0.12f, 0.15f, 0), new Vector3(0.16f, 0.3f, 0.16f), Palette.Stone),
                P.Box(new Vector3(0.12f, 0.15f, 0), new Vector3(0.16f, 0.3f, 0.16f), Palette.Stone));

            Register("PRP_Laser",
                P.CylT(new Vector3(0, 0.3f, 0), 0.18f, 0.6f, 0.24f, Roles.Prop, 10),
                P.Cyl(new Vector3(0, 0.7f, 0), 0.12f, 0.5f, 0.12f, Palette.Cyan, 8, 0.9f),
                P.Box(new Vector3(0, 1.35f, 0), new Vector3(0.07f, 0.9f, 0.07f), Palette.Hex("FF6B6B"), 1f),
                P.Box(new Vector3(0.14f, 0.5f, 0), new Vector3(0.06f, 0.24f, 0.06f), Palette.Stone));

            Register("ENV_Galaxy",
                P.Sph(new Vector3(0, 0.9f, 0), 0.35f, Palette.Hex("F2C6F0"), 0.4f, 8, 5),
                P.Sph(new Vector3(-0.45f, 0.75f, 0.15f), 0.16f, Palette.Hex("CBE3F2"), 0.4f, 6, 4),
                P.Sph(new Vector3(0.45f, 1.05f, -0.1f), 0.14f, Palette.Hex("FFF4E0"), 0.4f, 6, 4),
                P.Sph(new Vector3(0.15f, 1.35f, 0.2f), 0.1f, Palette.Hex("9ADCF2"), 0.4f, 5, 3),
                P.CylT(new Vector3(0, 0.1f, 0), 0.4f, 0.2f, 0.5f, Roles.Rock, 10));

            Register("ENV_Saturn",
                P.Sph(new Vector3(0, 1.45f, 0), 0.8f, Palette.Hex("E8C48A"), 0f, 12, 8),
                P.Cyl(new Vector3(0, 1.45f, 0), 1.4f, 0.08f, 1.4f, Palette.Hex("D6AC72"), 16),
                P.CylT(new Vector3(0, 0.1f, 0), 0.45f, 0.2f, 0.55f, Roles.Rock, 10));

            Register("ENV_Meteor",
                P.SphT(new Vector3(0, 0.9f, 0), 0.55f, Roles.Rock, 0f, 7, 5, 0.24f, 7),
                P.Cone(new Vector3(-0.2f, 0.95f, 0), 0.3f, 0.9f, Palette.Hex("F2B84B"), 7),
                P.Sph(new Vector3(-0.85f, 0.95f, 0), 0.12f, Palette.Hex("FFD98A"), 0.7f, 5, 3),
                P.CylT(new Vector3(0, 0.1f, 0), 0.5f, 0.2f, 0.6f, Roles.Rock, 10));

            Register("PRP_Oxygen_Tank",
                P.Cyl(new Vector3(0, 0.45f, 0), 0.24f, 0.9f, 0.24f, Palette.Hex("DDE6EC"), 10),
                P.Sph(new Vector3(0, 0.9f, 0), 0.24f, Palette.Hex("F0F5F8"), 0f, 8, 5),
                P.Cyl(new Vector3(0, 1.05f, 0), 0.07f, 0.14f, 0.07f, Palette.Cyan, 6),
                P.Box(new Vector3(0, 0.5f, 0), new Vector3(0.5f, 0.12f, 0.5f), Palette.Hex("E8503A")));

            Register("ANI_Spacesuit",
                P.Cyl(new Vector3(0, 0.6f, 0), 0.32f, 0.9f, 0.34f, Palette.UiCream, 10),
                P.Sph(new Vector3(0, 1.2f, 0), 0.3f, Palette.Hex("E8F1F5"), 0f, 10, 6),
                P.Box(new Vector3(0, 1.2f, -0.28f), new Vector3(0.34f, 0.24f, 0.08f), Palette.Hex("9ADCF2"), 0.4f),
                P.Box(new Vector3(-0.4f, 0.7f, 0), new Vector3(0.16f, 0.5f, 0.18f), Palette.UiCream),
                P.Box(new Vector3(0.4f, 0.7f, 0), new Vector3(0.16f, 0.5f, 0.18f), Palette.UiCream),
                P.Box(new Vector3(-0.14f, 0.12f, 0), new Vector3(0.2f, 0.3f, 0.2f), Palette.Hex("E8F1F5")),
                P.Box(new Vector3(0.14f, 0.12f, 0), new Vector3(0.2f, 0.3f, 0.2f), Palette.Hex("E8F1F5")));

            Register("ENV_Nebula",
                P.Sph(new Vector3(0, 1.2f, 0), 0.8f, Palette.Hex("B48BE0"), 0.35f, 9, 6, 0.16f, 3),
                P.Sph(new Vector3(0.6f, 0.9f, 0.2f), 0.5f, Palette.Hex("8FB8E8"), 0.35f, 8, 5, 0.18f, 5),
                P.Sph(new Vector3(-0.55f, 0.85f, -0.15f), 0.45f, Palette.Hex("E8A8D6"), 0.35f, 8, 5, 0.18f, 7),
                P.Sph(new Vector3(0.1f, 1.6f, 0), 0.3f, Palette.Hex("F6E7FF"), 0.45f, 6, 4),
                P.CylT(new Vector3(0, 0.1f, 0), 0.5f, 0.2f, 0.6f, Roles.Rock, 10));

            Register("PRP_Telescope",
                P.Cyl(new Vector3(0, 0.5f, 0), 0.1f, 1f, 0.14f, Palette.Stone, 6),
                P.Cyl(new Vector3(0.05f, 1.05f, 0), 0.2f, 0.7f, 0.16f, Palette.Hex("DDE6EC"), 10),
                P.Cyl(new Vector3(0.05f, 1.42f, 0), 0.22f, 0.1f, 0.22f, Palette.Cyan, 10),
                P.BoxR(new Vector3(-0.2f, 0.3f, 0), new Vector3(0.1f, 0.5f, 0.1f), new Vector3(0, 0, 25f), Palette.Stone),
                P.BoxR(new Vector3(0.2f, 0.3f, 0), new Vector3(0.1f, 0.5f, 0.1f), new Vector3(0, 0, -25f), Palette.Stone));

            Register("ENV_Gravity_Ring",
                P.CylT(new Vector3(0, 0.4f, 0), 0.5f, 0.8f, 0.6f, Roles.Rock, 10),
                P.Cyl(new Vector3(0, 1.4f, 0), 0.95f, 0.1f, 0.95f, Palette.Cyan, 16, 0.4f),
                P.Cyl(new Vector3(0, 1.15f, 0), 0.8f, 0.1f, 0.8f, Palette.Hex("9ADCF2"), 16, 0.3f),
                P.Sph(new Vector3(0, 1.4f, 0), 0.22f, Palette.Hex("F6E7FF"), 0.5f, 7, 5));

            Register("ENV_Asteroid_Belt",
                P.SphT(new Vector3(0, 0.55f, 0), 0.4f, Roles.Rock, 0f, 6, 4, 0.22f, 3),
                P.SphT(new Vector3(0.7f, 0.45f, 0.15f), 0.28f, Roles.Rock, 0f, 6, 4, 0.22f, 5),
                P.SphT(new Vector3(-0.68f, 0.42f, 0.1f), 0.26f, Roles.Rock, 0f, 6, 4, 0.22f, 7),
                P.SphT(new Vector3(1.25f, 0.35f, -0.1f), 0.2f, Roles.Rock, 0f, 6, 4, 0.22f, 9),
                P.CylT(new Vector3(0, 0.08f, 0), 1.5f, 0.16f, 1.5f, Roles.Stone, 16));

            Register("BLD_Launch_Pad",
                P.CylT(new Vector3(0, 0.15f, 0), 1.5f, 0.3f, 1.5f, Roles.Stone, 14),
                P.Cyl(new Vector3(0, 0.3f, 0), 1.1f, 0.12f, 1.1f, Palette.Ink, 14),
                P.BoxT(new Vector3(-1.1f, 1.1f, -0.4f), new Vector3(0.3f, 2f, 0.3f), Roles.Prop2),
                P.Box(new Vector3(-0.75f, 1.9f, -0.4f), new Vector3(0.8f, 0.1f, 0.12f), Palette.Hex("E8503A")),
                P.Box(new Vector3(0.5f, 0.45f, 0.5f), new Vector3(0.2f, 0.2f, 0.2f), Palette.Cyan, 0.6f));

            Register("PRP_Satellite_Dish",
                P.CylT(new Vector3(0, 0.4f, 0), 0.1f, 0.8f, 0.14f, Roles.Prop, 8),
                P.Cone(new Vector3(0, 0.8f, 0), 0.55f, 0.4f, Palette.Hex("DDE6EC"), 12),
                P.Sph(new Vector3(0, 0.85f, 0), 0.08f, Palette.Cyan, 0.6f, 5, 3),
                P.Box(new Vector3(0.3f, 1.2f, 0), new Vector3(0.06f, 0.4f, 0.06f), Palette.Stone));

            Register("BLD_Observatory",
                P.CylT(new Vector3(0, 0.8f, 0), 1.1f, 1.6f, 1.2f, Roles.Prop2, 14),
                P.SphT(new Vector3(0, 1.6f, 0), 1.05f, Roles.Prop, 0f, 14, 7),
                P.Box(new Vector3(0.55f, 1.9f, 0), new Vector3(0.9f, 0.18f, 0.22f), Palette.Cyan, 0.6f),
                P.Cyl(new Vector3(0, 0.35f, -1.1f), 0.42f, 0.6f, 0.42f, Palette.Ink, 10),
                P.Cyl(new Vector3(0, 0.1f, 0), 1.35f, 0.2f, 1.4f, Palette.Hex("4A5560"), 14));
        }

        static void RegisterCandy()
        {
            Register("BLD_Candy_Shop",
                P.BoxT(new Vector3(0, 0.75f, 0), new Vector3(1.9f, 1.5f, 1.6f), Roles.Prop2),
                P.PrismT(new Vector3(0, 1.5f, 0), new Vector3(2.3f, 0.9f, 1.9f), Roles.Roof),
                P.Box(new Vector3(0, 0.45f, -0.82f), new Vector3(0.5f, 0.9f, 0.06f), Palette.Hex("9BE3D2")),
                P.Box(new Vector3(-0.6f, 1.0f, -0.82f), new Vector3(0.42f, 0.4f, 0.06f), Palette.Emissive(Palette.Accent, 0.8f)),
                P.Cyl(new Vector3(0.75f, 0.4f, -0.4f), 0.12f, 0.8f, 0.12f, Palette.Hex("FFFFFF"), 8),
                P.Cyl(new Vector3(-0.75f, 0.4f, -0.4f), 0.12f, 0.8f, 0.12f, Palette.Hex("FFFFFF"), 8));

            Register("BLD_Sugar_Mill",
                P.CylT(new Vector3(0, 1.1f, 0), 0.6f, 2.2f, 0.8f, Roles.Prop2, 12),
                P.ConeT(new Vector3(0, 2.23f, 0), 0.75f, 0.9f, Roles.Roof),
                P.BoxR(new Vector3(0.9f, 1.6f, 0), new Vector3(1.5f, 0.14f, 0.14f), new Vector3(0, 0, 30f), Palette.Hex("FFFFFF")),
                P.BoxR(new Vector3(-0.9f, 1.6f, 0), new Vector3(1.5f, 0.14f, 0.14f), new Vector3(0, 0, -30f), Palette.Hex("9BE3D2")),
                P.Box(new Vector3(0, 0.5f, -0.8f), new Vector3(0.45f, 0.8f, 0.06f), Palette.Hex("EF5C8E")));

            Register("PRP_Lollipop",
                P.Cyl(new Vector3(0, 0.5f, 0), 0.04f, 1f, 0.05f, Palette.Hex("FFFFFF"), 6),
                P.Cyl(new Vector3(0, 1.15f, 0), 0.38f, 0.12f, 0.38f, Palette.Hex("F27FA5"), 14),
                P.Cyl(new Vector3(0, 1.22f, 0), 0.24f, 0.05f, 0.24f, Palette.Hex("FFFFFF"), 12),
                P.Cyl(new Vector3(0, 1.26f, 0), 0.12f, 0.04f, 0.12f, Palette.Hex("9BE3D2"), 10));

            Register("PRP_Cookie",
                P.CylT(new Vector3(0, 0.16f, 0), 0.5f, 0.32f, 0.5f, Roles.Sand, 14),
                P.Sph(new Vector3(-0.18f, 0.32f, 0.12f), 0.08f, Palette.Hex("6B4A2A"), 0f, 6, 4),
                P.Sph(new Vector3(0.16f, 0.32f, -0.1f), 0.08f, Palette.Hex("6B4A2A"), 0f, 6, 4),
                P.Sph(new Vector3(0.05f, 0.32f, 0.24f), 0.07f, Palette.Hex("6B4A2A"), 0f, 6, 4));

            Register("PRP_Cupcake",
                P.Cyl(new Vector3(0, 0.25f, 0), 0.32f, 0.5f, 0.26f, Palette.Hex("E8C48A"), 12),
                P.Sph(new Vector3(0, 0.62f, 0), 0.36f, Palette.Hex("F7C9DE"), 0f, 10, 6),
                P.Sph(new Vector3(0, 0.92f, 0), 0.13f, Palette.Hex("EF5C8E"), 0f, 6, 4),
                P.Cyl(new Vector3(0, 0.02f, 0), 0.3f, 0.06f, 0.3f, Palette.Hex("D6AC72"), 12));

            Register("PRP_Jelly",
                P.BoxT(new Vector3(0, 0.3f, 0), new Vector3(0.8f, 0.6f, 0.8f), Roles.Prop2),
                P.Box(new Vector3(0, 0.64f, 0), new Vector3(0.7f, 0.12f, 0.7f), Palette.Hex("EF5C8E"), 0.2f),
                P.Sph(new Vector3(0.18f, 0.68f, 0.14f), 0.1f, Palette.Hex("FFD1E6"), 0f, 6, 4));

            Register("PRP_Donut",
                P.Cyl(new Vector3(0, 0.22f, 0), 0.42f, 0.28f, 0.42f, Palette.Hex("E8C48A"), 14),
                P.Cyl(new Vector3(0, 0.38f, 0), 0.4f, 0.08f, 0.4f, Palette.Hex("F27FA5"), 14),
                P.Sph(new Vector3(0, 0.42f, 0), 0.14f, Palette.Hex("F8EEDC"), 0f, 8, 5),
                P.Sph(new Vector3(0.18f, 0.42f, 0.1f), 0.05f, Palette.Hex("FFFFFF"), 0f, 5, 3),
                P.Sph(new Vector3(-0.15f, 0.42f, -0.12f), 0.05f, Palette.Cyan, 0f, 5, 3));

            Register("PRP_Caramel_Apple",
                P.Sph(new Vector3(0, 0.55f, 0), 0.34f, Palette.Hex("D98A3C"), 0f, 10, 6),
                P.Cyl(new Vector3(0, 0.92f, 0), 0.04f, 0.4f, 0.04f, Palette.WoodDark, 5),
                P.BoxR(new Vector3(0.12f, 1.0f, 0), new Vector3(0.24f, 0.04f, 0.12f), new Vector3(0, 0, 18f), Palette.Grass),
                P.CylT(new Vector3(0, 0.3f, 0), 0.26f, 0.3f, 0.28f, Roles.Prop, 10));

            Register("PRP_Candy_Cane",
                P.Cyl(new Vector3(0, 0.85f, 0), 0.12f, 1.7f, 0.12f, Palette.Hex("FFFFFF"), 8),
                P.Cyl(new Vector3(0, 1.2f, 0), 0.13f, 0.1f, 0.13f, Palette.Hex("EF5C8E"), 8),
                P.Cyl(new Vector3(0, 0.75f, 0), 0.13f, 0.1f, 0.13f, Palette.Hex("EF5C8E"), 8),
                P.Cyl(new Vector3(0, 0.4f, 0), 0.13f, 0.1f, 0.13f, Palette.Hex("EF5C8E"), 8),
                P.Cyl(new Vector3(0.16f, 1.72f, 0), 0.12f, 0.16f, 0.12f, Palette.Hex("FFFFFF"), 8,
                    0f),
                P.Cyl(new Vector3(0.34f, 1.68f, 0), 0.12f, 0.16f, 0.12f, Palette.Hex("FFFFFF"), 8),
                P.Sph(new Vector3(0.42f, 1.6f, 0), 0.13f, Palette.Hex("FFFFFF"), 0f, 7, 4));

            Register("PRP_Cotton_Candy",
                P.Cyl(new Vector3(0, 0.35f, 0), 0.04f, 0.7f, 0.04f, Palette.Hex("FFFFFF"), 6),
                P.Sph(new Vector3(0, 0.95f, 0), 0.46f, Palette.Hex("F7C9DE"), 0f, 12, 8, 0.1f, 6),
                P.Sph(new Vector3(0.18f, 1.15f, 0.12f), 0.24f, Palette.Hex("FFE3F0"), 0f, 8, 5, 0.12f, 8));

            Register("PRP_Muffin",
                P.Cyl(new Vector3(0, 0.22f, 0), 0.32f, 0.44f, 0.26f, Palette.Hex("C9A06A"), 12),
                P.Sph(new Vector3(0, 0.56f, 0), 0.36f, Palette.Hex("E8C48A"), 0f, 9, 5),
                P.Sph(new Vector3(-0.12f, 0.72f, 0.08f), 0.08f, Palette.Hex("6B4A2A"), 0f, 5, 3),
                P.Sph(new Vector3(0.16f, 0.7f, -0.06f), 0.07f, Palette.Hex("6B4A2A"), 0f, 5, 3));

            Register("PRP_Waffle",
                P.BoxT(new Vector3(0, 0.18f, 0), new Vector3(1.1f, 0.2f, 1.1f), Roles.Sand),
                P.Box(new Vector3(0, 0.3f, 0), new Vector3(1.12f, 0.04f, 0.1f), Palette.Hex("C9A06A")),
                P.Box(new Vector3(0, 0.3f, 0), new Vector3(0.1f, 0.04f, 1.12f), Palette.Hex("C9A06A")),
                P.Sph(new Vector3(0, 0.42f, 0), 0.16f, Palette.Hex("F2B84B"), 0f, 7, 4),
                P.Sph(new Vector3(0.15f, 0.45f, 0.1f), 0.1f, Palette.Hex("FFFFFF"), 0f, 6, 4));

            Register("BLD_Popcorn_Cart",
                P.BoxT(new Vector3(0, 0.55f, 0), new Vector3(1.4f, 0.8f, 0.9f), Roles.Prop),
                P.BoxR(new Vector3(0, 0.6f, 0), new Vector3(1.45f, 0.16f, 0.95f), new Vector3(0, 0, 0), Palette.Hex("EF5C8E")),
                P.Cyl(new Vector3(-0.45f, 0.22f, 0.5f), 0.22f, 0.1f, 0.22f, Palette.Ink, 10),
                P.Cyl(new Vector3(0.45f, 0.22f, 0.5f), 0.22f, 0.1f, 0.22f, Palette.Ink, 10),
                P.Sph(new Vector3(0, 1.0f, 0), 0.3f, Palette.Hex("FFFFFF"), 0f, 8, 5, 0.14f, 3),
                P.Cyl(new Vector3(0, 1.35f, 0), 0.32f, 0.08f, 0.32f, Palette.Hex("FFFFFF"), 10),
                P.Sph(new Vector3(0.1f, 1.05f, 0.1f), 0.12f, Palette.Hex("FFF4E0"), 0f, 6, 4));

            Register("PRP_IceCream",
                P.Cone(new Vector3(0, 0, 0), 0.24f, 0.6f, Palette.Hex("D6AC72"), 9),
                P.Sph(new Vector3(0, 0.66f, 0), 0.3f, Palette.Hex("F7C9DE"), 0f, 10, 6),
                P.Sph(new Vector3(0, 0.94f, 0), 0.22f, Palette.Hex("9BE3D2"), 0f, 9, 5),
                P.Sph(new Vector3(0, 1.16f, 0), 0.08f, Palette.Hex("EF5C8E"), 0f, 5, 3));

            Register("PRP_Sprinkle",
                P.BoxR(new Vector3(-0.2f, 0.2f, 0), new Vector3(0.3f, 0.06f, 0.06f), new Vector3(0, 0, 20f), Palette.Hex("EF5C8E")),
                P.BoxR(new Vector3(0.15f, 0.28f, 0.1f), new Vector3(0.28f, 0.06f, 0.06f), new Vector3(0, 30f, -15f), Palette.Cyan),
                P.BoxR(new Vector3(0.05f, 0.14f, -0.15f), new Vector3(0.26f, 0.06f, 0.06f), new Vector3(0, -25f, 30f), Palette.Accent),
                P.BoxR(new Vector3(-0.15f, 0.36f, -0.1f), new Vector3(0.24f, 0.06f, 0.06f), new Vector3(0, 40f, 0f), Palette.Hex("FFFFFF")));

            Register("BLD_Carousel",
                P.CylT(new Vector3(0, 0.35f, 0), 1.4f, 0.7f, 1.4f, Roles.Prop, 14),
                P.Cyl(new Vector3(0, 0.75f, 0), 1.25f, 0.1f, 1.25f, Palette.Hex("EF5C8E"), 14),
                P.Cyl(new Vector3(0, 0.85f, 0), 0.12f, 1.4f, 0.12f, Palette.Hex("FFFFFF"), 8),
                P.Cone(new Vector3(0, 2.25f, 0), 1.3f, 0.8f, Palette.Hex("EF5C8E"), 14),
                P.Sph(new Vector3(0, 3.1f, 0), 0.14f, Palette.Accent, 0.5f, 6, 4),
                P.Box(new Vector3(0.7f, 1.1f, 0), new Vector3(0.4f, 0.4f, 0.2f), Palette.Hex("FFFFFF")),
                P.Box(new Vector3(-0.7f, 1.1f, 0), new Vector3(0.4f, 0.4f, 0.2f), Palette.Hex("9BE3D2")));

            Register("PRP_Balloon",
                P.Sph(new Vector3(0, 1.1f, 0), 0.34f, Palette.Hex("EF5C8E"), 0f, 10, 6),
                P.Cyl(new Vector3(0, 0.55f, 0), 0.02f, 0.6f, 0.02f, Palette.Hex("FFFFFF"), 4),
                P.Box(new Vector3(0, 0.74f, 0), new Vector3(0.12f, 0.08f, 0.12f), Palette.Hex("F2B84B")),
                P.Sph(new Vector3(0.4f, 1.5f, 0.1f), 0.2f, Palette.Cyan, 0f, 8, 5),
                P.Cyl(new Vector3(0.4f, 1.1f, 0.1f), 0.02f, 0.4f, 0.02f, Palette.Hex("FFFFFF"), 4));

            Register("BLD_Candy_Castle",
                P.BoxT(new Vector3(0, 0.9f, 0), new Vector3(3.4f, 1.8f, 3f), Roles.Prop2),
                P.CylT(new Vector3(-1.1f, 1.8f, 0.8f), 0.45f, 1.8f, 0.5f, Roles.Prop2, 10),
                P.CylT(new Vector3(1.1f, 1.8f, 0.8f), 0.45f, 1.8f, 0.5f, Roles.Prop2, 10),
                P.ConeT(new Vector3(-1.1f, 2.73f, 0.8f), 0.62f, 0.9f, Roles.Roof),
                P.ConeT(new Vector3(1.1f, 2.73f, 0.8f), 0.62f, 0.9f, Roles.Roof),
                P.ConeT(new Vector3(0, 1.8f, 0), 0.95f, 1.4f, Roles.Roof2),
                P.Box(new Vector3(0, 0.7f, -1.52f), new Vector3(0.7f, 1.2f, 0.08f), Palette.Hex("9BE3D2")),
                P.Sph(new Vector3(0, 3.2f, 0), 0.16f, Palette.Accent, 0.5f, 6, 4));
        }

        static void RegisterPirate()
        {
            Register("BLD_Pirate_Ship",
                P.BoxT(new Vector3(0, 0.4f, 0), new Vector3(3.4f, 0.6f, 1.2f), Roles.Prop),
                P.Box(new Vector3(0.2f, 1.9f, 0), new Vector3(0.1f, 2.4f, 0.1f), Palette.WoodDark),
                P.BoxR(new Vector3(0.82f, 2.1f, 0), new Vector3(1.2f, 1.5f, 0.05f), new Vector3(0, 0, 0), Palette.Hex("F6E7C8")),
                P.Box(new Vector3(0.2f, 2.85f, 0.14f), new Vector3(0.5f, 0.3f, 0.04f), Palette.Ink),
                P.Box(new Vector3(-1.2f, 0.97f, 0), new Vector3(0.5f, 0.5f, 0.9f), Palette.WoodDark),
                P.Box(new Vector3(0, 0.36f, -0.6f), new Vector3(3f, 0.14f, 0.16f), Palette.WoodDark));

            Register("PRP_Pirate_Flag",
                P.Cyl(new Vector3(0, 0.9f, 0), 0.05f, 1.8f, 0.05f, Palette.WoodDark, 6),
                P.Box(new Vector3(0.42f, 1.55f, 0), new Vector3(0.8f, 0.55f, 0.04f), Palette.Ink),
                P.Sph(new Vector3(0.42f, 1.58f, -0.04f), 0.09f, Palette.UiCream, 0f, 6, 4),
                P.Box(new Vector3(0.42f, 1.42f, -0.04f), new Vector3(0.4f, 0.05f, 0.03f), Palette.UiCream));

            Register("PRP_Anchor",
                P.Cyl(new Vector3(0, 0.7f, 0), 0.06f, 1.1f, 0.06f, Palette.Stone, 8),
                P.Cyl(new Vector3(0, 1.22f, 0), 0.26f, 0.06f, 0.26f, Palette.Stone, 10),
                P.BoxR(new Vector3(-0.22f, 0.35f, 0), new Vector3(0.5f, 0.1f, 0.1f), new Vector3(0, 0, 30f), Palette.Stone),
                P.BoxR(new Vector3(0.22f, 0.35f, 0), new Vector3(0.5f, 0.1f, 0.1f), new Vector3(0, 0, -30f), Palette.Stone),
                P.Sph(new Vector3(-0.38f, 0.45f, 0), 0.08f, Palette.Stone, 0f, 5, 3),
                P.Sph(new Vector3(0.38f, 0.45f, 0), 0.08f, Palette.Stone, 0f, 5, 3));

            Register("PRP_Cannon",
                P.Cyl(new Vector3(0, 0.4f, 0), 0.18f, 0.9f, 0.24f, Palette.Ink, 10),
                P.Cyl(new Vector3(0, 0.4f, -0.5f), 0.16f, 0.3f, 0.2f, Palette.Hex("3A3A3A"), 8),
                P.Cyl(new Vector3(-0.24f, 0.16f, 0), 0.16f, 0.1f, 0.16f, Palette.WoodDark, 8),
                P.Cyl(new Vector3(0.24f, 0.16f, 0), 0.16f, 0.1f, 0.16f, Palette.WoodDark, 8),
                P.BoxT(new Vector3(0, 0.06f, 0), new Vector3(1f, 0.12f, 0.7f), Roles.Prop));

            Register("PRP_Captains_Hat",
                P.BoxT(new Vector3(0, 0.15f, 0), new Vector3(0.9f, 0.3f, 0.7f), Roles.Prop2),
                P.Box(new Vector3(0, 0.34f, 0), new Vector3(0.94f, 0.08f, 0.74f), Palette.Ink),
                P.Box(new Vector3(0.1f, 0.2f, -0.36f), new Vector3(0.3f, 0.18f, 0.04f), Palette.Accent, 0.3f),
                P.Sph(new Vector3(0, 0.3f, 0), 0.12f, Palette.Ink, 0f, 6, 4));

            Register("ANI_Mermaid",
                P.ConeT(new Vector3(0, 0, 0.1f), 0.3f, 0.9f, Roles.Water, 9),
                P.Box(new Vector3(0, 1.0f, 0), new Vector3(0.4f, 0.5f, 0.3f), Palette.Hex("F2C6A0")),
                P.Sph(new Vector3(0, 1.45f, 0), 0.22f, Palette.Hex("F2C6A0"), 0f, 8, 5),
                P.Cyl(new Vector3(0, 1.6f, 0), 0.24f, 0.3f, 0.2f, Palette.Hex("C46A3C"), 8),
                P.BoxR(new Vector3(-0.34f, 1.05f, 0), new Vector3(0.3f, 0.1f, 0.1f), new Vector3(0, 0, 25f), Palette.Hex("F2C6A0")),
                P.BoxR(new Vector3(0.34f, 1.05f, 0), new Vector3(0.3f, 0.1f, 0.1f), new Vector3(0, 0, -25f), Palette.Hex("F2C6A0")));

            Register("ANI_Kraken",
                P.Sph(new Vector3(0, 1.05f, 0), 0.75f, Palette.Hex("7A4E8C"), 0f, 10, 6, 0.08f, 4),
                P.Sph(new Vector3(-0.26f, 1.2f, -0.45f), 0.14f, Palette.UiCream, 0f, 6, 4),
                P.Sph(new Vector3(0.26f, 1.2f, -0.45f), 0.14f, Palette.UiCream, 0f, 6, 4),
                P.Cone(new Vector3(-0.55f, 0.05f, 0.2f), 0.16f, 0.8f, Palette.Hex("6A4278"), 6),
                P.Cone(new Vector3(-0.15f, 0.02f, 0.45f), 0.15f, 0.9f, Palette.Hex("6A4278"), 6),
                P.Cone(new Vector3(0.3f, 0.03f, 0.35f), 0.16f, 0.85f, Palette.Hex("6A4278"), 6),
                P.Cone(new Vector3(0.6f, 0.05f, 0.05f), 0.15f, 0.8f, Palette.Hex("6A4278"), 6));

            Register("PRP_Compass",
                P.CylT(new Vector3(0, 0.12f, 0), 0.42f, 0.24f, 0.42f, Roles.Prop, 14),
                P.Cyl(new Vector3(0, 0.26f, 0), 0.34f, 0.06f, 0.34f, Palette.UiCream, 14),
                P.BoxR(new Vector3(0, 0.3f, 0), new Vector3(0.5f, 0.04f, 0.1f), new Vector3(0, 30f, 0), Palette.Hex("E8503A")),
                P.BoxR(new Vector3(0, 0.3f, 0), new Vector3(0.3f, 0.04f, 0.08f), new Vector3(0, 210f, 0), Palette.Stone));

            Register("ENV_Lagoon",
                P.CylT(new Vector3(0, 0.08f, 0), 1.5f, 0.12f, 1.5f, Roles.Water, 16),
                P.CylT(new Vector3(0.4f, 0.1f, 0.3f), 0.9f, 0.14f, 0.9f, Roles.Sand, 14),
                P.Cyl(new Vector3(-0.9f, 0.9f, -0.4f), 0.1f, 1.8f, 0.14f, Palette.WoodDark, 7),
                P.SphT(new Vector3(-0.9f, 1.85f, -0.4f), 0.45f, Roles.Grass, 0f, 8, 5),
                P.SphT(new Vector3(-0.4f, 0.3f, -0.2f), 0.28f, Roles.Rock, 0f, 6, 4, 0.2f, 6));

            Register("PRP_Gold_Pile",
                P.Sph(new Vector3(0, 0.14f, 0), 0.2f, Palette.Accent, 0.35f, 7, 4),
                P.Sph(new Vector3(0.22f, 0.12f, 0.1f), 0.17f, Palette.Hex("FFD98A"), 0.35f, 7, 4),
                P.Sph(new Vector3(-0.2f, 0.12f, 0.12f), 0.16f, Palette.Accent, 0.35f, 7, 4),
                P.Sph(new Vector3(0.06f, 0.3f, -0.02f), 0.15f, Palette.Hex("FFE6A8"), 0.35f, 7, 4),
                P.CylT(new Vector3(0, 0.04f, 0), 0.45f, 0.08f, 0.45f, Roles.Sand, 12));

            Register("ENV_Storm_Cloud",
                P.Sph(new Vector3(0, 1.5f, 0), 0.6f, Palette.Hex("8A93A6"), 0f, 8, 5, 0.12f, 3),
                P.Sph(new Vector3(-0.55f, 1.35f, 0.1f), 0.45f, Palette.Hex("9AA3B5"), 0f, 8, 5, 0.12f, 5),
                P.Sph(new Vector3(0.55f, 1.4f, -0.1f), 0.48f, Palette.Hex("7E8799"), 0f, 8, 5, 0.12f, 7),
                P.Box(new Vector3(-0.3f, 0.7f, 0), new Vector3(0.06f, 0.5f, 0.06f), Palette.Hex("9ADCF2"), 0.5f),
                P.Box(new Vector3(0.15f, 0.6f, 0.1f), new Vector3(0.06f, 0.4f, 0.06f), Palette.Hex("9ADCF2"), 0.5f),
                P.CylT(new Vector3(0, 0.1f, 0), 0.4f, 0.2f, 0.5f, Roles.Rock, 10));

            Register("PRP_Cutlass",
                P.Cyl(new Vector3(0, 0.2f, 0), 0.06f, 0.4f, 0.06f, Palette.WoodDark, 6),
                P.BoxR(new Vector3(0.02f, 0.75f, 0), new Vector3(0.14f, 0.8f, 0.05f), new Vector3(0, 0, 6f), Palette.Hex("C9D4DC")),
                P.Box(new Vector3(0, 0.42f, 0), new Vector3(0.32f, 0.06f, 0.1f), Palette.Accent),
                P.BoxR(new Vector3(0.06f, 1.15f, 0), new Vector3(0.12f, 0.3f, 0.05f), new Vector3(0, 0, 30f), Palette.Hex("E0E8EE")));

            Register("PRP_Cannonball",
                P.Sph(new Vector3(0, 0.16f, 0), 0.16f, Palette.Hex("3A3A3A"), 0f, 7, 4),
                P.Sph(new Vector3(0.24f, 0.14f, 0.1f), 0.14f, Palette.Hex("4A4A4A"), 0f, 7, 4),
                P.Sph(new Vector3(-0.2f, 0.14f, 0.14f), 0.14f, Palette.Hex("3A3A3A"), 0f, 7, 4),
                P.BoxT(new Vector3(0, 0.03f, 0), new Vector3(0.8f, 0.06f, 0.6f), Roles.Wood));
        }
    }
}
