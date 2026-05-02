using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(BoxCollider2D))]
public class TowerSlot : MonoBehaviour
{
    public bool Occupied { get; private set; }
    SpriteRenderer hoverRenderer;
    BoxCollider2D box;
    Camera cam;
    bool lastHover;

    void Awake()
    {
        hoverRenderer = GetComponent<SpriteRenderer>();
        box = GetComponent<BoxCollider2D>();
        SetHover(false);
    }

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Occupied) return;
        if (cam == null) cam = Camera.main;
        if (cam == null) return;
        var mouse = Mouse.current;
        if (mouse == null) return;

        var screenPos = mouse.position.ReadValue();
        Vector2 world = cam.ScreenToWorldPoint(screenPos);
        bool over = box.OverlapPoint(world);
        bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();

        bool hover = over && !overUi;
        if (hover != lastHover)
        {
            SetHover(hover);
            lastHover = hover;
        }

        if (hover && mouse.leftButton.wasPressedThisFrame)
            TryPlace();
    }

    void TryPlace()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.GameOver || gm.Won) return;
        int idx = gm.SelectedTowerIndex;
        if (idx < 0) return;
        var def = TowerCatalog.Get(idx);
        if (def == null) return;
        if (!gm.CanAfford(def.Cost)) return;
        if (!gm.Spend(def.Cost)) return;

        TowerCatalog.Build(def, transform.position, transform.parent);
        Occupied = true;
        SetHover(false);
        if (hoverRenderer != null) hoverRenderer.enabled = false;
    }

    void SetHover(bool on)
    {
        if (hoverRenderer == null) return;
        var c = hoverRenderer.color;
        c.a = on ? 0.35f : 0f;
        hoverRenderer.color = c;
    }
}
