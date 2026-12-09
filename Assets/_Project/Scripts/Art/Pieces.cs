using System.Collections.Generic;
using UnityEngine;

namespace WordIsland
{
    public enum ShapeType
    {
        Box,
        Cylinder,
        Cone,
        Sphere,
        Prism,
        Pyramid
    }

    /// <summary>A single primitive inside a piece. Positions are relative to the piece's ground pivot.</summary>
    public struct Part
    {
        public ShapeType shape;
        public Vector3 pos;
        public Vector3 size;
        public Vector3 euler;
        public Color color;
        public float emissive;
        public byte role;
        public int segments;
    }

    public static class Roles
    {
        public const byte None = 0;
        public const byte Grass = 1;
        public const byte Rock = 2;
        public const byte Sand = 3;
        public const byte Roof = 4;
        public const byte Roof2 = 5;
        public const byte Accent = 6;
        public const byte Prop = 7;
        public const byte Prop2 = 8;
        public const byte Water = 9;
        public const byte GrassAlt = 10;
        public const byte Wood = 11;
        public const byte Stone = 12;

        public static Color Resolve(byte role, Color explicitColor, IslandTheme theme)
        {
            if (theme == null) return explicitColor;
            switch (role)
            {
                case Grass: return theme.Grass;
                case Rock: return theme.Rock;
                case Sand: return theme.Sand;
                case Roof: return theme.RoofPrimary;
                case Roof2: return theme.RoofSecondary;
                case Accent: return theme.Accent;
                case Prop: return theme.PropPrimary;
                case Prop2: return theme.PropSecondary;
                case Water: return theme.Water;
                case GrassAlt: return theme.GrassAlt;
                case Wood: return Palette.Wood;
                case Stone: return Palette.Stone;
                default: return explicitColor;
            }
        }
    }

    /// <summary>Authoring helpers so a whole asset reads as a short table of shapes.</summary>
    public static class P
    {
        public static Part Box(Vector3 pos, Vector3 size, Color c, float emis = 0f)
            => new Part { shape = ShapeType.Box, pos = pos, size = size, color = c, emissive = emis, segments = 8 };

        public static Part BoxT(Vector3 pos, Vector3 size, byte role, float emis = 0f)
            => new Part { shape = ShapeType.Box, pos = pos, size = size, role = role, emissive = emis, segments = 8 };

        public static Part BoxR(Vector3 pos, Vector3 size, Vector3 euler, Color c, float emis = 0f)
            => new Part { shape = ShapeType.Box, pos = pos, size = size, euler = euler, color = c, emissive = emis, segments = 8 };

        public static Part Cyl(Vector3 pos, float radiusTop, float height, float radiusBottom, Color c,
            int seg = 12, float emis = 0f)
            => new Part
            {
                shape = ShapeType.Cylinder, pos = pos, size = new Vector3(radiusTop, height, radiusBottom),
                color = c, emissive = emis, segments = seg
            };

        public static Part CylT(Vector3 pos, float radiusTop, float height, float radiusBottom, byte role,
            int seg = 12, float emis = 0f)
            => new Part
            {
                shape = ShapeType.Cylinder, pos = pos, size = new Vector3(radiusTop, height, radiusBottom),
                role = role, emissive = emis, segments = seg
            };

        public static Part Cone(Vector3 basePos, float radius, float height, Color c, int seg = 10, float emis = 0f)
            => new Part { shape = ShapeType.Cone, pos = basePos, size = new Vector3(radius, height, 0), color = c, emissive = emis, segments = seg };

        public static Part ConeT(Vector3 basePos, float radius, float height, byte role, int seg = 10, float emis = 0f)
            => new Part { shape = ShapeType.Cone, pos = basePos, size = new Vector3(radius, height, 0), role = role, emissive = emis, segments = seg };

        public static Part Sph(Vector3 center, float radius, Color c, float emis = 0f, int seg = 10, int rings = 6, float jitter = 0f, int seed = 1)
            => new Part { shape = ShapeType.Sphere, pos = center, size = Vector3.one * radius, color = c, emissive = emis, segments = seg, euler = new Vector3(rings, jitter, seed) };

        public static Part SphT(Vector3 center, float radius, byte role, float emis = 0f, int seg = 10, int rings = 6, float jitter = 0f, int seed = 1)
            => new Part { shape = ShapeType.Sphere, pos = center, size = Vector3.one * radius, role = role, emissive = emis, segments = seg, euler = new Vector3(rings, jitter, seed) };

        public static Part Prism(Vector3 basePos, Vector3 size, Color c)
            => new Part { shape = ShapeType.Prism, pos = basePos, size = size, color = c };

        public static Part PrismT(Vector3 basePos, Vector3 size, byte role)
            => new Part { shape = ShapeType.Prism, pos = basePos, size = size, role = role };

        public static Part Pyr(Vector3 basePos, Vector3 size, Color c)
            => new Part { shape = ShapeType.Pyramid, pos = basePos, size = size, color = c };

        public static Part PyrT(Vector3 basePos, Vector3 size, byte role)
            => new Part { shape = ShapeType.Pyramid, pos = basePos, size = size, role = role };
    }

    /// <summary>
    /// Every 3D piece in the game, described as a short list of primitives.
    /// Adding an asset means adding one entry here.
    /// </summary>
    public static partial class Pieces
    {
        static readonly Dictionary<string, Part[]> Specs = new Dictionary<string, Part[]>();
        static readonly Dictionary<string, Mesh> Cache = new Dictionary<string, Mesh>();

        static Pieces()
        {
            RegisterCozy();
            RegisterDino();
            RegisterSpace();
            RegisterCandy();
            RegisterPirate();
        }

        public static void Register(string id, params Part[] parts) => Specs[id] = parts;

        public static bool Has(string id) => Specs.ContainsKey(id);

        public static IEnumerable<string> AllIds => Specs.Keys;

        public static Mesh GetMesh(string id, IslandTheme theme)
        {
            string key = id + "|" + (theme != null ? theme.Id : "cozy");
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;

            if (!Specs.TryGetValue(id, out var parts))
            {
                Debug.LogWarning("[Pieces] Unknown piece id: " + id);
                parts = Fallback();
            }

            var mb = new MeshBuilder();
            for (int i = 0; i < parts.Length; i++) BuildPart(mb, parts[i], theme);
            var mesh = mb.Build("MESH_" + id);
            Cache[key] = mesh;
            return mesh;
        }

        static Part[] Fallback() => new[]
        {
            P.BoxT(new Vector3(0, 0.4f, 0), new Vector3(1f, 0.8f, 1f), Roles.Prop)
        };

        static void BuildPart(MeshBuilder mb, Part part, IslandTheme theme)
        {
            Color c = Roles.Resolve(part.role, part.color, theme);
            if (part.emissive > 0f) c = Color.Lerp(c, Palette.White, Mathf.Clamp01(part.emissive * 0.45f));
            Quaternion rot = Quaternion.Euler(part.euler.x, 0f, 0f);

            // Roofs and cones are sunk into the part below so their base faces never sit exactly
            // on another surface; coplanar faces are what makes edges flicker.
            Vector3 pos = part.pos;
            if (part.shape == ShapeType.Prism || part.shape == ShapeType.Pyramid || part.shape == ShapeType.Cone)
                pos.y -= 0.012f;

            switch (part.shape)
            {
                case ShapeType.Box:
                    mb.AddBox(part.pos, part.size, c, Quaternion.Euler(part.euler));
                    break;
                case ShapeType.Cylinder:
                    mb.AddCylinder(part.pos, part.size.x, part.size.z, part.size.y, Mathf.Max(4, part.segments), c);
                    break;
                case ShapeType.Cone:
                    mb.AddCone(pos, part.size.x, part.size.y, Mathf.Max(4, part.segments), c);
                    break;
                case ShapeType.Sphere:
                    mb.AddSphere(part.pos, part.size, Mathf.RoundToInt(part.euler.x), Mathf.Max(4, part.segments), c,
                        part.euler.y, Mathf.RoundToInt(part.euler.z));
                    break;
                case ShapeType.Prism:
                    mb.AddPrism(pos, part.size, c);
                    break;
                case ShapeType.Pyramid:
                    mb.AddPyramid(pos, part.size, c);
                    break;
            }
        }

        /// <summary>Creates a visible piece GameObject at a world position.</summary>
        public static GameObject Spawn(string id, IslandTheme theme, Transform parent, Vector3 position)
        {
            var mesh = GetMesh(id, theme);
            var go = ArtLibrary.MeshObject("PIECE_" + id, mesh, parent);
            go.transform.localPosition = position;
            return go;
        }

        /// <summary>Radius the piece covers on the ground at the given uniform scale.</summary>
        public static float Footprint(string id, IslandTheme theme, float scale)
        {
            var mesh = GetMesh(id, theme);
            Vector3 extents = mesh.bounds.extents;
            return Mathf.Max(extents.x, extents.z) * scale * 0.9f;
        }

        static void RegisterCozy()
        {
            Register("BLD_Cottage_A",
                P.BoxT(new Vector3(0, 0.75f, 0), new Vector3(1.9f, 1.5f, 1.5f), Roles.Prop2),
                P.PrismT(new Vector3(0, 1.5f, 0), new Vector3(2.25f, 0.95f, 1.8f), Roles.Roof),
                P.Box(new Vector3(0.35f, 0.45f, -0.76f), new Vector3(0.45f, 0.9f, 0.06f), Palette.WoodDark),
                P.Box(new Vector3(-0.45f, 0.95f, -0.76f), new Vector3(0.42f, 0.4f, 0.06f), Palette.Emissive(Palette.Accent, 0.75f)),
                P.Box(new Vector3(0.75f, 0.95f, 0.1f), new Vector3(0.06f, 0.4f, 0.42f), Palette.Emissive(Palette.Accent, 0.75f)),
                P.Box(new Vector3(0.55f, 1.85f, 0.25f), new Vector3(0.3f, 0.7f, 0.3f), Palette.Darken(Palette.Roof, 0.15f)),
                P.BoxT(new Vector3(0, 0.06f, 0), new Vector3(2.05f, 0.12f, 1.65f), Roles.Stone));

            Register("BLD_Cottage_B",
                P.BoxT(new Vector3(0, 0.7f, 0), new Vector3(1.6f, 1.4f, 1.8f), Roles.Prop2),
                P.PyrT(new Vector3(0, 1.4f, 0), new Vector3(2f, 1.1f, 2.2f), Roles.Roof2),
                P.Box(new Vector3(0, 0.42f, -0.92f), new Vector3(0.4f, 0.84f, 0.06f), Palette.WoodDark),
                P.Box(new Vector3(0.5f, 0.95f, -0.92f), new Vector3(0.45f, 0.42f, 0.06f), Palette.Emissive(Palette.Accent, 0.7f)),
                P.BoxT(new Vector3(0, 0.05f, 0), new Vector3(1.75f, 0.1f, 1.95f), Roles.Stone));

            Register("BLD_Cottage_C",
                P.BoxT(new Vector3(0, 0.65f, 0), new Vector3(2.2f, 1.3f, 1.3f), Roles.Prop2),
                P.PrismT(new Vector3(0, 1.3f, 0), new Vector3(2.55f, 0.8f, 1.55f), Roles.Roof),
                P.PrismT(new Vector3(0, 1.3f, 0), new Vector3(2.4f, 0.95f, 1.45f), Roles.Roof2),
                P.Box(new Vector3(-0.5f, 0.4f, -0.66f), new Vector3(0.42f, 0.8f, 0.06f), Palette.WoodDark),
                P.Box(new Vector3(0.55f, 0.85f, -0.66f), new Vector3(0.4f, 0.38f, 0.06f), Palette.Emissive(Palette.Accent, 0.7f)));

            Register("FOL_Tree_Round",
                P.Cyl(new Vector3(0, 0.5f, 0), 0.13f, 1.0f, 0.17f, Palette.WoodDark, 8),
                P.SphT(new Vector3(0, 1.55f, 0), 0.85f, Roles.Grass, 0f, 10, 6, 0.12f, 3),
                P.SphT(new Vector3(0.38f, 1.25f, 0.2f), 0.55f, Roles.GrassAlt, 0f, 8, 5, 0.15f, 7),
                P.SphT(new Vector3(-0.35f, 1.3f, -0.15f), 0.5f, Roles.Grass, 0f, 8, 5, 0.15f, 11));

            Register("FOL_Tree_Pine",
                P.Cyl(new Vector3(0, 0.45f, 0), 0.12f, 0.9f, 0.16f, Palette.WoodDark, 8),
                P.ConeT(new Vector3(0, 0.8f, 0), 0.95f, 1.3f, Roles.GrassAlt),
                P.ConeT(new Vector3(0, 1.6f, 0), 0.75f, 1.2f, Roles.Grass),
                P.ConeT(new Vector3(0, 2.35f, 0), 0.5f, 1.0f, Roles.GrassAlt));

            Register("FOL_Tree_Palm",
                P.Cyl(new Vector3(0, 0.95f, 0), 0.1f, 1.9f, 0.16f, Palette.WoodDark, 7),
                P.SphT(new Vector3(0, 1.95f, 0), 0.18f, Roles.Grass, 0f, 8, 4),
                P.BoxR(new Vector3(0.55f, 1.95f, 0), new Vector3(1.3f, 0.06f, 0.34f), new Vector3(0, 0, 18f), Palette.Darken(Palette.Grass, 0.1f)),
                P.BoxR(new Vector3(-0.55f, 1.95f, 0), new Vector3(1.3f, 0.06f, 0.34f), new Vector3(0, 0, -18f), Palette.Darken(Palette.Grass, 0.1f)),
                P.BoxR(new Vector3(0, 1.95f, 0.55f), new Vector3(0.34f, 0.06f, 1.3f), new Vector3(16f, 0, 0), Palette.Grass),
                P.BoxR(new Vector3(0, 1.95f, -0.55f), new Vector3(0.34f, 0.06f, 1.3f), new Vector3(-16f, 0, 0), Palette.Grass));

            Register("ROC_Rock_A",
                P.SphT(new Vector3(0, 0.35f, 0), 0.55f, Roles.Rock, 0f, 6, 4, 0.2f, 5),
                P.SphT(new Vector3(0.35f, 0.22f, 0.2f), 0.32f, Roles.Rock, 0f, 6, 4, 0.25f, 9));

            Register("ROC_Rock_B",
                P.SphT(new Vector3(0, 0.45f, 0), 0.72f, Roles.Rock, 0f, 6, 4, 0.18f, 13),
                P.SphT(new Vector3(-0.3f, 0.2f, 0.35f), 0.3f, Roles.Stone, 0f, 6, 4, 0.2f, 17));

            Register("FOL_Bush_A",
                P.SphT(new Vector3(0, 0.32f, 0), 0.42f, Roles.Grass, 0f, 8, 5, 0.16f, 8),
                P.SphT(new Vector3(0.22f, 0.28f, 0.16f), 0.3f, Roles.GrassAlt, 0f, 8, 4, 0.18f, 12));

            Register("FOL_Flower_A",
                P.Box(new Vector3(0, 0.16f, 0), new Vector3(0.03f, 0.32f, 0.03f), Palette.GrassDark),
                P.Sph(new Vector3(0, 0.34f, 0), 0.09f, Palette.Hex("F27FA5"), 0f, 6, 4));

            Register("FOL_Flower_B",
                P.Box(new Vector3(0, 0.16f, 0), new Vector3(0.03f, 0.32f, 0.03f), Palette.GrassDark),
                P.Sph(new Vector3(0, 0.34f, 0), 0.09f, Palette.Hex("EDE07A"), 0f, 6, 4));

            Register("FOL_Flower_C",
                P.Box(new Vector3(0, 0.16f, 0), new Vector3(0.03f, 0.32f, 0.03f), Palette.GrassDark),
                P.Sph(new Vector3(0, 0.34f, 0), 0.09f, Palette.Hex("B9A6F2"), 0f, 6, 4));

            Register("FOL_Grass_A",
                P.Cone(new Vector3(0, 0, 0), 0.12f, 0.32f, Palette.GrassDark, 4),
                P.Cone(new Vector3(0.09f, 0, 0.05f), 0.1f, 0.26f, Palette.Grass, 4),
                P.Cone(new Vector3(-0.08f, 0, 0.02f), 0.1f, 0.22f, Palette.GrassAlt, 4));

            Register("PRP_Bench",
                P.Box(new Vector3(0, 0.36f, 0), new Vector3(1.3f, 0.09f, 0.36f), Palette.Wood),
                P.Box(new Vector3(0, 0.62f, 0.16f), new Vector3(1.3f, 0.26f, 0.07f), Palette.WoodLight),
                P.Box(new Vector3(-0.5f, 0.18f, 0), new Vector3(0.08f, 0.36f, 0.3f), Palette.WoodDark),
                P.Box(new Vector3(0.5f, 0.18f, 0), new Vector3(0.08f, 0.36f, 0.3f), Palette.WoodDark));

            Register("ENV_Dock_Straight",
                P.Box(new Vector3(0, 0.1f, 0), new Vector3(2.2f, 0.12f, 0.9f), Palette.WoodLight),
                P.Box(new Vector3(-0.95f, 0.38f, 0), new Vector3(0.12f, 0.7f, 0.12f), Palette.WoodDark),
                P.Box(new Vector3(0.95f, 0.38f, 0), new Vector3(0.12f, 0.7f, 0.12f), Palette.WoodDark),
                P.Box(new Vector3(0, 0.2f, -0.39f), new Vector3(2.2f, 0.1f, 0.1f), Palette.Wood));

            Register("ENV_Dock_Corner",
                P.Box(new Vector3(0, 0.1f, 0), new Vector3(1.2f, 0.12f, 1.2f), Palette.WoodLight),
                P.Box(new Vector3(0.5f, 0.38f, 0.5f), new Vector3(0.12f, 0.7f, 0.12f), Palette.WoodDark),
                P.Box(new Vector3(0, 0.2f, -0.5f), new Vector3(1.2f, 0.1f, 0.1f), Palette.Wood),
                P.Box(new Vector3(-0.5f, 0.2f, 0), new Vector3(0.1f, 0.1f, 1.2f), Palette.Wood));

            Register("BLD_Sailboat",
                P.BoxT(new Vector3(0, 0.22f, 0), new Vector3(2.1f, 0.44f, 0.8f), Roles.Wood),
                P.Box(new Vector3(0, 1.25f, 0), new Vector3(0.08f, 2.1f, 0.08f), Palette.WoodDark),
                P.BoxR(new Vector3(0.42f, 1.5f, 0), new Vector3(0.85f, 1.5f, 0.05f), new Vector3(0, 0, 0), Palette.UiCream),
                P.BoxR(new Vector3(-0.35f, 1.15f, 0.014f), new Vector3(0.7f, 0.9f, 0.05f), new Vector3(0, 0, 0), Palette.Hex("F6E7C8")),
                P.Box(new Vector3(0, 2.35f, 0), new Vector3(0.06f, 0.18f, 0.3f), Palette.Hex("D96C5F")));

            Register("BLD_Lighthouse",
                P.CylT(new Vector3(0, 0.9f, 0), 0.55f, 1.8f, 0.72f, Roles.Prop2, 14),
                P.CylT(new Vector3(0, 1.95f, 0), 0.78f, 0.12f, 0.78f, Roles.Roof, 14),
                P.Cyl(new Vector3(0, 2.35f, 0), 0.45f, 0.7f, 0.45f, Palette.Emissive(Palette.Accent, 1.1f), 12),
                P.ConeT(new Vector3(0, 2.73f, 0), 0.62f, 0.55f, Roles.Roof2),
                P.Box(new Vector3(0, 0.45f, 0), new Vector3(0.8f, 0.9f, 0.05f), Palette.Hex("D96C5F")),
                P.BoxT(new Vector3(0, 0.05f, 0), new Vector3(1.9f, 0.16f, 1.9f), Roles.Stone, 0f));

            Register("ENV_Path_Stone",
                P.BoxT(new Vector3(0, 0.04f, 0), new Vector3(1.1f, 0.08f, 0.7f), Roles.Stone),
                P.BoxT(new Vector3(0.75f, 0.04f, 0.25f), new Vector3(0.8f, 0.08f, 0.6f), Roles.Stone),
                P.BoxT(new Vector3(-0.7f, 0.04f, -0.3f), new Vector3(0.7f, 0.08f, 0.55f), Roles.Stone));

            Register("ENV_Beach",
                P.CylT(new Vector3(0, 0.04f, 0), 1.4f, 0.08f, 1.4f, Roles.Sand, 16),
                P.Box(new Vector3(0.5f, 0.5f, 0.2f), new Vector3(0.05f, 0.9f, 0.05f), Palette.UiCream),
                P.Cone(new Vector3(0.5f, 0.9f, 0.2f), 0.7f, 0.45f, Palette.Hex("F27FA5"), 8),
                P.Sph(new Vector3(-0.6f, 0.14f, 0.3f), 0.14f, Palette.Hex("F2B84B"), 0f, 6, 4));

            Register("PRP_Pearl",
                P.CylT(new Vector3(0, 0.06f, 0), 0.4f, 0.12f, 0.5f, Roles.Sand, 10),
                P.Sph(new Vector3(0, 0.28f, 0), 0.22f, Palette.Hex("F6F1E4"), 0.35f, 12, 8),
                P.Sph(new Vector3(0, 0.28f, 0), 0.28f, Palette.Hex("FFFFFF"), 0.12f, 8, 6));

            Register("FOL_Garden",
                P.BoxT(new Vector3(0, 0.15f, 0), new Vector3(1.9f, 0.3f, 1.2f), Roles.Wood),
                P.SphT(new Vector3(-0.5f, 0.42f, 0), 0.4f, Roles.Grass, 0f, 8, 5, 0.12f, 21),
                P.SphT(new Vector3(0.35f, 0.4f, 0.1f), 0.34f, Roles.GrassAlt, 0f, 8, 5, 0.12f, 22),
                P.Sph(new Vector3(0.75f, 0.42f, -0.2f), 0.1f, Palette.Hex("F27FA5"), 0f, 6, 4),
                P.Sph(new Vector3(-0.9f, 0.42f, 0.2f), 0.09f, Palette.Hex("EDE07A"), 0f, 6, 4));

            Register("FOL_Flowerbed",
                P.BoxT(new Vector3(0, 0.14f, 0), new Vector3(1.6f, 0.28f, 0.9f), Roles.Prop, 0f),
                P.Sph(new Vector3(-0.45f, 0.34f, 0), 0.1f, Palette.Hex("F27FA5"), 0f, 6, 4),
                P.Sph(new Vector3(-0.1f, 0.34f, 0.15f), 0.1f, Palette.Hex("EDE07A"), 0f, 6, 4),
                P.Sph(new Vector3(0.3f, 0.34f, -0.1f), 0.1f, Palette.Hex("B9A6F2"), 0f, 6, 4),
                P.Sph(new Vector3(0.6f, 0.34f, 0.12f), 0.1f, Palette.Hex("FFFFFF"), 0f, 6, 4));

            Register("BLD_Bakery",
                P.BoxT(new Vector3(0, 0.8f, 0), new Vector3(2.1f, 1.6f, 1.6f), Roles.Prop2),
                P.PrismT(new Vector3(0, 1.6f, 0), new Vector3(2.4f, 0.9f, 1.9f), Roles.Roof),
                P.Box(new Vector3(0, 0.5f, -0.82f), new Vector3(0.6f, 1f, 0.06f), Palette.WoodDark),
                P.Box(new Vector3(-0.75f, 1.15f, -0.82f), new Vector3(0.6f, 0.5f, 0.06f), Palette.Emissive(Palette.Accent, 1.4f)),
                P.Box(new Vector3(0.7f, 2.05f, 0.2f), new Vector3(0.35f, 0.8f, 0.35f), Palette.Darken(Palette.Roof, 0.2f)),
                P.Box(new Vector3(0, 2.35f, -0.7f), new Vector3(1.4f, 0.12f, 0.5f), Palette.Hex("F27FA5")));

            Register("PRP_Oven",
                P.BoxT(new Vector3(0, 0.55f, 0), new Vector3(1.1f, 1.1f, 1.1f), Roles.Stone),
                P.Cyl(new Vector3(0, 1.1f, 0), 0.5f, 0.3f, 0.56f, Palette.Stone, 10),
                P.Box(new Vector3(0, 0.55f, -0.56f), new Vector3(0.4f, 0.4f, 0.08f), Palette.Emissive(Palette.Hex("F2994A"), 1.6f)),
                P.Box(new Vector3(0, 1.4f, 0.3f), new Vector3(0.3f, 0.6f, 0.3f), Palette.Darken(Palette.Stone, 0.2f)));

            Register("BLD_Market_Stall",
                P.Box(new Vector3(0, 0.45f, 0), new Vector3(1.7f, 0.15f, 0.9f), Palette.WoodLight),
                P.Box(new Vector3(-0.75f, 0.9f, -0.35f), new Vector3(0.08f, 1.5f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(0.75f, 0.9f, -0.35f), new Vector3(0.08f, 1.5f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(-0.75f, 0.9f, 0.35f), new Vector3(0.08f, 1.5f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(0.75f, 0.9f, 0.35f), new Vector3(0.08f, 1.5f, 0.08f), Palette.WoodDark),
                P.BoxR(new Vector3(0, 1.65f, 0), new Vector3(1.9f, 0.1f, 1.2f), new Vector3(0, 0, 0), Palette.Hex("F27FA5")),
                P.Box(new Vector3(-0.4f, 0.62f, 0), new Vector3(0.3f, 0.2f, 0.3f), Palette.Hex("E8864A")),
                P.Box(new Vector3(0.1f, 0.62f, 0.15f), new Vector3(0.3f, 0.2f, 0.3f), Palette.Hex("9BCB6B")));

            Register("PRP_Lantern",
                P.Box(new Vector3(0, 0.65f, 0), new Vector3(0.08f, 1.3f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(0.16f, 1.32f, 0), new Vector3(0.3f, 0.05f, 0.05f), Palette.WoodDark),
                P.Box(new Vector3(0.3f, 1.2f, 0), new Vector3(0.22f, 0.3f, 0.22f), Palette.Emissive(Palette.Hex("FFD98A"), 1.6f)),
                P.Pyr(new Vector3(0.3f, 1.35f, 0), new Vector3(0.3f, 0.16f, 0.3f), Palette.Ink));

            Register("ENV_Bridge_Wood",
                P.Box(new Vector3(0, 0.18f, 0), new Vector3(2.4f, 0.12f, 0.8f), Palette.WoodLight),
                P.Box(new Vector3(0, 0.5f, -0.38f), new Vector3(2.4f, 0.08f, 0.07f), Palette.WoodDark),
                P.Box(new Vector3(0, 0.5f, 0.38f), new Vector3(2.4f, 0.08f, 0.07f), Palette.WoodDark),
                P.Box(new Vector3(-1.15f, 0.34f, -0.38f), new Vector3(0.08f, 0.68f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(1.15f, 0.34f, -0.38f), new Vector3(0.08f, 0.68f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(-1.15f, 0.34f, 0.38f), new Vector3(0.08f, 0.68f, 0.08f), Palette.WoodDark),
                P.Box(new Vector3(1.15f, 0.34f, 0.38f), new Vector3(0.08f, 0.68f, 0.08f), Palette.WoodDark));

            Register("PRP_Barrel",
                P.Cyl(new Vector3(0, 0.4f, 0), 0.32f, 0.8f, 0.28f, Palette.Wood, 10),
                P.Cyl(new Vector3(0, 0.2f, 0), 0.34f, 0.07f, 0.34f, Palette.Stone, 10),
                P.Cyl(new Vector3(0, 0.6f, 0), 0.34f, 0.07f, 0.34f, Palette.Stone, 10));

            Register("PRP_Crate",
                P.Box(new Vector3(0, 0.35f, 0), new Vector3(0.7f, 0.7f, 0.7f), Palette.WoodLight),
                P.Box(new Vector3(0, 0.35f, 0), new Vector3(0.74f, 0.1f, 0.74f), Palette.WoodDark));

            Register("BLD_Dock_House",
                P.BoxT(new Vector3(0, 0.6f, 0), new Vector3(1.5f, 1.2f, 1.3f), Roles.Prop2),
                P.PrismT(new Vector3(0, 1.2f, 0), new Vector3(1.8f, 0.7f, 1.5f), Roles.Roof2),
                P.Box(new Vector3(0.3f, 0.4f, -0.68f), new Vector3(0.4f, 0.8f, 0.06f), Palette.WoodDark),
                P.Box(new Vector3(-0.4f, 0.85f, -0.68f), new Vector3(0.35f, 0.3f, 0.06f), Palette.Emissive(Palette.Accent, 0.8f)));
        }
    }
}
