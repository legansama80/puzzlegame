using UnityEngine;

public class TowerDef
{
    public string Name;
    public int Cost;
    public float Range;
    public float FireRate;
    public float Damage;
    public Color BaseColor;
    public Color BarrelColor;
    public float BarrelLength;
}

public static class TowerCatalog
{
    public static readonly TowerDef[] All = new[]
    {
        new TowerDef
        {
            Name = "Basic", Cost = 50, Range = 2.5f, FireRate = 1f, Damage = 5f,
            BaseColor = new Color(0.25f, 0.25f, 0.28f),
            BarrelColor = new Color(0.45f, 0.45f, 0.5f),
            BarrelLength = 0.45f
        },
        new TowerDef
        {
            Name = "Sniper", Cost = 100, Range = 5f, FireRate = 0.5f, Damage = 12f,
            BaseColor = new Color(0.15f, 0.25f, 0.45f),
            BarrelColor = new Color(0.35f, 0.55f, 0.85f),
            BarrelLength = 0.7f
        }
    };

    public static TowerDef Get(int index)
    {
        if (index < 0 || index >= All.Length) return null;
        return All[index];
    }

    public static GameObject Build(TowerDef def, Vector3 position, Transform parent)
    {
        var root = new GameObject(def.Name + "Tower");
        root.transform.SetParent(parent);
        root.transform.position = position;

        var baseSr = root.AddComponent<SpriteRenderer>();
        baseSr.sprite = SpriteFactory.Square(def.BaseColor, 32);
        baseSr.sortingOrder = 2;
        root.transform.localScale = Vector3.one * 0.85f;

        var barrelGo = new GameObject("Barrel");
        barrelGo.transform.SetParent(root.transform, false);
        var barrelSr = barrelGo.AddComponent<SpriteRenderer>();
        barrelSr.sprite = SpriteFactory.Square(def.BarrelColor, 8);
        barrelSr.sortingOrder = 3;
        barrelGo.transform.localScale = new Vector3(0.25f, def.BarrelLength, 1f);
        barrelGo.transform.localPosition = new Vector3(0f, def.BarrelLength * 0.4f, 0f);

        var tower = root.AddComponent<Tower>();
        tower.Range = def.Range;
        tower.FireRate = def.FireRate;
        tower.Damage = def.Damage;
        tower.Barrel = barrelGo.transform;

        return root;
    }
}
