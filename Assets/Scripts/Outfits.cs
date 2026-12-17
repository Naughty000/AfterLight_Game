using System.Collections.Generic;
using UnityEngine;

// IMPROVEMENT 4: Outfits
// Cosmetic body colours + hats + trails. Bought with energy from the shop.
// Equipped outfit is applied to the runner via PlayerGlow + SpriteRenderer.
public class Outfits : MonoBehaviour
{
    public static Outfits Instance { get; private set; }

    public static event System.Action OutfitChanged;

    [System.Serializable]
    public class OutfitDef
    {
        public string id;
        public string name;
        public Color bodyColor;
        public Color glowColor;
        public int cost;
    }

    [System.Serializable]
    public class HatDef
    {
        public string id;
        public string name;
        public Color color;
        public int cost;
    }

    [System.Serializable]
    public class TrailDef
    {
        public string id;
        public string name;
        public Color color;
        public int cost;
    }

    public OutfitDef[] outfitPool =
    {
        new OutfitDef { id = "cyan",    name = "Cyan",    bodyColor = new Color(0.2f, 0.9f, 0.9f),   glowColor = new Color(0.2f, 0.95f, 1f),   cost = 0 },
        new OutfitDef { id = "amber",   name = "Amber",   bodyColor = new Color(1.0f, 0.75f, 0.3f),  glowColor = new Color(1f, 0.75f, 0.3f),   cost = 80 },
        new OutfitDef { id = "green",   name = "Jungle",  bodyColor = new Color(0.3f, 0.9f, 0.4f),   glowColor = new Color(0.4f, 1f, 0.5f),    cost = 120 },
        new OutfitDef { id = "magenta", name = "Magenta", bodyColor = new Color(0.95f, 0.4f, 0.9f),  glowColor = new Color(1f, 0.45f, 0.95f),  cost = 160 },
        new OutfitDef { id = "gold",    name = "Gold",    bodyColor = new Color(1f, 0.85f, 0.3f),    glowColor = new Color(1f, 0.9f, 0.4f),    cost = 250 },
        new OutfitDef { id = "white",   name = "White",   bodyColor = new Color(0.95f, 0.95f, 1f),   glowColor = new Color(0.9f, 0.95f, 1f),   cost = 200 },
    };

    public HatDef[] hatPool =
    {
        new HatDef { id = "none",   name = "None",   color = new Color(0, 0, 0, 0),          cost = 0 },
        new HatDef { id = "cap",    name = "Cap",    color = new Color(1f, 0.3f, 0.3f),        cost = 100 },
        new HatDef { id = "crown",  name = "Crown",  color = new Color(1f, 0.9f, 0.3f),        cost = 300 },
        new HatDef { id = "halo",   name = "Halo",   color = new Color(1f, 0.95f, 0.5f),       cost = 500 },
    };

    public TrailDef[] trailPool =
    {
        new TrailDef { id = "cyan",   name = "Cyan Trail",   color = new Color(0.35f, 1f, 1f),     cost = 0 },
        new TrailDef { id = "gold",   name = "Gold Trail",   color = new Color(1f, 0.9f, 0.4f),    cost = 100 },
        new TrailDef { id = "fire",   name = "Fire Trail",   color = new Color(1f, 0.5f, 0.2f),    cost = 180 },
        new TrailDef { id = "ice",    name = "Ice Trail",    color = new Color(0.7f, 0.95f, 1f),   cost = 180 },
        new TrailDef { id = "purple", name = "Purple Trail", color = new Color(0.85f, 0.4f, 1f),   cost = 220 },
    };

    void Awake() { Instance = this; }

    // ---------- Owned / Equipped state ----------

    public bool IsOutfitOwned(string id) => PlayerPrefs.GetInt("Outfit_" + id, 0) == 1 || GetOutfit(id).cost == 0;
    public bool IsHatOwned(string id) => PlayerPrefs.GetInt("Hat_" + id, 0) == 1 || GetHat(id).cost == 0;
    public bool IsTrailOwned(string id) => PlayerPrefs.GetInt("Trail_" + id, 0) == 1 || GetTrail(id).cost == 0;

    public string EquippedOutfit => PlayerPrefs.GetString("Equipped_Outfit", "cyan");
    public string EquippedHat => PlayerPrefs.GetString("Equipped_Hat", "none");
    public string EquippedTrail => PlayerPrefs.GetString("Equipped_Trail", "cyan");

    public OutfitDef GetOutfit(string id) { foreach (var o in outfitPool) if (o.id == id) return o; return outfitPool[0]; }
    public HatDef GetHat(string id) { foreach (var h in hatPool) if (h.id == id) return h; return hatPool[0]; }
    public TrailDef GetTrail(string id) { foreach (var t in trailPool) if (t.id == id) return t; return trailPool[0]; }

    public bool BuyOutfit(string id) { if (IsOutfitOwned(id)) return false; var o = GetOutfit(id); if (!HighScoreStorage.SpendEnergy(o.cost)) return false; PlayerPrefs.SetInt("Outfit_" + id, 1); PlayerPrefs.Save(); return true; }
    public bool BuyHat(string id) { if (IsHatOwned(id)) return false; var h = GetHat(id); if (!HighScoreStorage.SpendEnergy(h.cost)) return false; PlayerPrefs.SetInt("Hat_" + id, 1); PlayerPrefs.Save(); return true; }
    public bool BuyTrail(string id) { if (IsTrailOwned(id)) return false; var t = GetTrail(id); if (!HighScoreStorage.SpendEnergy(t.cost)) return false; PlayerPrefs.SetInt("Trail_" + id, 1); PlayerPrefs.Save(); return true; }

    public void EquipOutfit(string id) { PlayerPrefs.SetString("Equipped_Outfit", id); PlayerPrefs.Save(); OutfitChanged?.Invoke(); ApplyNow(); }
    public void EquipHat(string id) { PlayerPrefs.SetString("Equipped_Hat", id); PlayerPrefs.Save(); OutfitChanged?.Invoke(); ApplyNow(); }
    public void EquipTrail(string id) { PlayerPrefs.SetString("Equipped_Trail", id); PlayerPrefs.Save(); OutfitChanged?.Invoke(); ApplyNow(); }

    // ---------- Apply to player visuals ----------

    void Start() { ApplyNow(); }

    public void ApplyNow()
    {
        if (PlayerController.Instance == null) return;
        ApplyBodyColor();
        ApplyHat();
    }

    void ApplyBodyColor()
    {
        var player = PlayerController.Instance;
        if (player == null) return;
        var o = GetOutfit(EquippedOutfit);
        // Find the runner sprite — RunnerSkin draws limbs so we tint the base body
        var sr = player.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            // RunnerSkin might override; set on the PlayerGlow's owner
        }
        // Update PlayerGlow's colour
        var glow = player.GetComponentInChildren<PlayerGlow>();
        if (glow != null)
        {
            var field = typeof(PlayerGlow).GetField("glowColor");
            if (field != null) field.SetValue(glow, o.glowColor);
        }
        // Set tint on the PlayerController's own body
        var bodySr = player.GetComponent<SpriteRenderer>();
        if (bodySr != null) bodySr.color = o.bodyColor;
    }

    void ApplyHat()
    {
        var player = PlayerController.Instance;
        if (player == null) return;
        // Remove any existing hat
        var existing = player.transform.Find("OutfitHat");
        if (existing != null) Destroy(existing.gameObject);

        var h = GetHat(EquippedHat);
        if (h.id == "none") return;

        // Draw hat above the player's head
        Vector2 hatPos = h.id == "halo" ? new Vector2(0f, 1.15f) : new Vector2(0f, 1.05f);
        Vector2 hatSize = h.id == "crown" ? new Vector2(0.55f, 0.35f) : new Vector2(0.45f, 0.25f);
        var hatGO = Art.Box("OutfitHat", Vector2.zero, hatSize, h.color, 5);
        hatGO.transform.SetParent(player.transform, false);
        hatGO.transform.localPosition = hatPos;
    }
}