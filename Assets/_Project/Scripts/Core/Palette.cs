using UnityEngine;

namespace WordIsland
{
    /// <summary>
    /// The single colour source for the whole game, taken from GDD section 10.2.
    /// Nothing in the project should hard-code a colour outside this file.
    /// </summary>
    public static class Palette
    {
        public static readonly Color Sky = Hex("BFE3F2");
        public static readonly Color SkyLow = Hex("E8F4F2");
        public static readonly Color Sea = Hex("4FA3C7");
        public static readonly Color Grass = Hex("8CCB6B");
        public static readonly Color Sand = Hex("F2D49B");
        public static readonly Color Wood = Hex("A97142");
        public static readonly Color Stone = Hex("8A8F98");
        public static readonly Color Roof = Hex("D96C5F");
        public static readonly Color Accent = Hex("F2B84B");
        public static readonly Color UiCream = Hex("FFF4E0");
        public static readonly Color Ink = Hex("2E2A27");
        public static readonly Color Success = Hex("6FCF97");
        public static readonly Color Error = Hex("EB5757");
        public static readonly Color Warning = Hex("E2A33C");
        public static readonly Color Cyan = Hex("53D8E8");

        public static readonly Color WoodDark = Hex("8A5A33");
        public static readonly Color WoodLight = Hex("C0895B");
        public static readonly Color GrassDark = Hex("6FAE52");
        public static readonly Color GrassAlt = Hex("7CBC5C");
        public static readonly Color SeaDeep = Hex("2F7FA1");
        public static readonly Color SandLight = Hex("FBE7BC");
        public static readonly Color White = new Color(1f, 1f, 1f, 1f);

        public static Color Hex(string hex)
        {
            if (hex.StartsWith("#")) hex = hex.Substring(1);
            byte r = System.Convert.ToByte(hex.Substring(0, 2), 16);
            byte g = System.Convert.ToByte(hex.Substring(2, 2), 16);
            byte b = System.Convert.ToByte(hex.Substring(4, 2), 16);
            byte a = hex.Length >= 8 ? System.Convert.ToByte(hex.Substring(6, 2), 16) : (byte)255;
            return new Color32(r, g, b, a);
        }

        public static Color Lerp(Color a, Color b, float t) => Color.Lerp(a, b, t);

        public static Color Darken(Color c, float amount) => Color.Lerp(c, Ink, amount);

        public static Color Lighten(Color c, float amount) => Color.Lerp(c, White, amount);

        /// <summary>Vertex colour with an emissive mask baked into alpha.</summary>
        public static Color Emissive(Color c, float strength = 1f)
        {
            c.a = Mathf.Clamp01(strength);
            return c;
        }
    }

    /// <summary>Per-island look. Keeps the five islands visually distinct without new assets.</summary>
    public class IslandTheme
    {
        public string Id;
        public string DisplayName;
        public Color SkyTop;
        public Color SkyBottom;
        public Color Water;
        public Color Grass;
        public Color GrassAlt;
        public Color Rock;
        public Color Sand;
        public Color RoofPrimary;
        public Color RoofSecondary;
        public Color Accent;
        public Color PropPrimary;
        public Color PropSecondary;
        public int UnlockStars;

        public Color Get(Color baseColor) => baseColor;
    }

    public static class Themes
    {
        public static readonly IslandTheme Cozy = new IslandTheme
        {
            Id = "cozy",
            DisplayName = "Cozy Cove",
            SkyTop = Palette.Hex("BFE3F2"),
            SkyBottom = Palette.Hex("E8F4F2"),
            Water = Palette.Hex("4FA3C7"),
            Grass = Palette.Hex("8CCB6B"),
            GrassAlt = Palette.Hex("7CBC5C"),
            Rock = Palette.Hex("8A8F98"),
            Sand = Palette.Hex("F2D49B"),
            RoofPrimary = Palette.Hex("D96C5F"),
            RoofSecondary = Palette.Hex("5C8FA8"),
            Accent = Palette.Hex("F2B84B"),
            PropPrimary = Palette.Hex("A97142"),
            PropSecondary = Palette.Hex("FFF4E0"),
            UnlockStars = 0
        };

        public static readonly IslandTheme Dino = new IslandTheme
        {
            Id = "dino",
            DisplayName = "Dino Isle",
            SkyTop = Palette.Hex("9FD6C8"),
            SkyBottom = Palette.Hex("E6F3D6"),
            Water = Palette.Hex("3E9A8C"),
            Grass = Palette.Hex("4F9B4A"),
            GrassAlt = Palette.Hex("3F8039"),
            Rock = Palette.Hex("7A6A58"),
            Sand = Palette.Hex("DCB886"),
            RoofPrimary = Palette.Hex("C46A3C"),
            RoofSecondary = Palette.Hex("8B5A2B"),
            Accent = Palette.Hex("E8A33D"),
            PropPrimary = Palette.Hex("9C6B3F"),
            PropSecondary = Palette.Hex("F3E2B8"),
            UnlockStars = 25
        };

        public static readonly IslandTheme Space = new IslandTheme
        {
            Id = "space",
            DisplayName = "Space Base",
            SkyTop = Palette.Hex("1E2A50"),
            SkyBottom = Palette.Hex("39547F"),
            Water = Palette.Hex("2C4A78"),
            Grass = Palette.Hex("6C7C8C"),
            GrassAlt = Palette.Hex("57646F"),
            Rock = Palette.Hex("4A5560"),
            Sand = Palette.Hex("B8C2CC"),
            RoofPrimary = Palette.Hex("E0762F"),
            RoofSecondary = Palette.Hex("DDE6EC"),
            Accent = Palette.Hex("53D8E8"),
            PropPrimary = Palette.Hex("C9D4DC"),
            PropSecondary = Palette.Hex("2E3D5C"),
            UnlockStars = 65
        };

        public static readonly IslandTheme Candy = new IslandTheme
        {
            Id = "candy",
            DisplayName = "Candy Atoll",
            SkyTop = Palette.Hex("F7C9DE"),
            SkyBottom = Palette.Hex("FFF0F5"),
            Water = Palette.Hex("7FD3D8"),
            Grass = Palette.Hex("C7E59B"),
            GrassAlt = Palette.Hex("B2D982"),
            Rock = Palette.Hex("E7B7C8"),
            Sand = Palette.Hex("FFF1D6"),
            RoofPrimary = Palette.Hex("F27FA5"),
            RoofSecondary = Palette.Hex("9BE3D2"),
            Accent = Palette.Hex("F2B84B"),
            PropPrimary = Palette.Hex("FFFFFF"),
            PropSecondary = Palette.Hex("EF5C8E"),
            UnlockStars = 115
        };

        public static readonly IslandTheme Pirate = new IslandTheme
        {
            Id = "pirate",
            DisplayName = "Pirate Bay",
            SkyTop = Palette.Hex("8FC9C4"),
            SkyBottom = Palette.Hex("EAF2E4"),
            Water = Palette.Hex("2E8B92"),
            Grass = Palette.Hex("A8C46B"),
            GrassAlt = Palette.Hex("93B057"),
            Rock = Palette.Hex("8C7B63"),
            Sand = Palette.Hex("F0DDB4"),
            RoofPrimary = Palette.Hex("8B5A2B"),
            RoofSecondary = Palette.Hex("3F6F73"),
            Accent = Palette.Hex("F2B84B"),
            PropPrimary = Palette.Hex("A97142"),
            PropSecondary = Palette.Hex("2E2A27"),
            UnlockStars = 175
        };

        public static readonly IslandTheme[] All = { Cozy, Dino, Space, Candy, Pirate };

        public static IslandTheme ById(string id)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].Id == id) return All[i];
            return Cozy;
        }

        public static IslandTheme ByIndex(int index)
        {
            if (index < 0 || index >= All.Length) return Cozy;
            return All[index];
        }
    }
}
