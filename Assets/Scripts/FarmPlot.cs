using UnityEngine;

namespace MoonlitHomestead
{
    public enum PlotState
    {
        Untilled,
        Tilled,
        Planted,
        Mutated,   // Residu anomali dari loop sebelumnya
        Resonated  // Disiram air tengah malam, siap dipanen kristalnya
    }

    [RequireComponent(typeof(Collider2D))]
    public class FarmPlot : MonoBehaviour
    {
        [Header("Plot State")]
        [SerializeField] public PlotState currentState = PlotState.Untilled;
        [SerializeField] private SpriteRenderer spriteRenderer;

        [Header("Visuals - Sprites (Prioritas)")]
        [SerializeField] private Sprite untilledSprite;
        [SerializeField] private Sprite tilledSprite;
        [SerializeField] private Sprite plantedSprite;
        [SerializeField] private Sprite mutatedSprite;
        [SerializeField] private Sprite resonatedSprite;

        [Header("Visuals - Prototype Color Fallback")]
        [SerializeField] private Color untilledColor = new Color(0.5f, 0.4f, 0.3f);
        [SerializeField] private Color tilledColor = new Color(0.35f, 0.25f, 0.15f);
        [SerializeField] private Color plantedColor = new Color(0.2f, 0.6f, 0.3f);
        [SerializeField] private Color mutatedColor = new Color(0.5f, 0.1f, 0.6f); // Ungu eerie
        [SerializeField] private Color resonatedColor = new Color(0.2f, 0.8f, 0.9f); // Cyan terang kosmik

        private string plotKey;

        public PlotState CurrentState
        {
            get => currentState;
            set
            {
                currentState = value;
                if (plotKey != null && LoopBreakerManager.Instance != null)
                {
                    LoopBreakerManager.Instance.SavePlotState(plotKey, value);
                }
                UpdateVisuals();
            }
        }

        public Sprite UntilledSprite { get => untilledSprite; set { untilledSprite = value; UpdateVisuals(); } }
        public Sprite TilledSprite { get => tilledSprite; set { tilledSprite = value; UpdateVisuals(); } }
        public Sprite PlantedSprite { get => plantedSprite; set { plantedSprite = value; UpdateVisuals(); } }
        public Sprite MutatedSprite { get => mutatedSprite; set { mutatedSprite = value; UpdateVisuals(); } }
        public Sprite ResonatedSprite { get => resonatedSprite; set { resonatedSprite = value; UpdateVisuals(); } }

        public void SetSprites(Sprite untilled, Sprite tilled, Sprite planted, Sprite mutated, Sprite resonated)
        {
            untilledSprite = untilled;
            tilledSprite = tilled;
            plantedSprite = planted;
            mutatedSprite = mutated;
            resonatedSprite = resonated;
            UpdateVisuals();
        }

        private void Awake()
        {
            plotKey = gameObject.scene.path + "/" + gameObject.name;
            if (spriteRenderer == null)
            {
                Transform cropChild = transform.Find("Crop_Plant");
                if (cropChild != null)
                {
                    spriteRenderer = cropChild.GetComponent<SpriteRenderer>();
                }
                else
                {
                    spriteRenderer = GetComponent<SpriteRenderer>();
                }
            }
            UpdateVisuals();
        }

        private void OnEnable()
        {
            RestorePlotState();
            if (TimeLoopManager.Instance != null)
            {
                TimeLoopManager.Instance.OnLoopReset -= HandleLoopReset;
                TimeLoopManager.Instance.OnLoopReset += HandleLoopReset;
            }
        }

        private void Start()
        {
            RestorePlotState();
            if (TimeLoopManager.Instance != null)
            {
                TimeLoopManager.Instance.OnLoopReset -= HandleLoopReset;
                TimeLoopManager.Instance.OnLoopReset += HandleLoopReset;
            }
        }

        private void OnDisable()
        {
            if (TimeLoopManager.Instance != null)
            {
                TimeLoopManager.Instance.OnLoopReset -= HandleLoopReset;
            }
        }

        public void Interact(ItemType selectedItem)
        {
            switch (currentState)
            {
                case PlotState.Untilled:
                    if (selectedItem == ItemType.Hoe)
                    {
                        CurrentState = PlotState.Tilled;
                        TriggerElianAnimation("TriggerHoe");
                        Debug.Log("[FarmPlot] Tanah berhasil dicangkul!");
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Tanah berhasil dicangkul. Siap ditanami bibit anomali.");
                    }
                    else
                    {
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Gunakan Cangkul (Hoe) terlebih dahulu.");
                    }
                    break;

                case PlotState.Tilled:
                    if (selectedItem == ItemType.Seed)
                    {
                        CurrentState = PlotState.Planted;
                        TriggerElianAnimation("TriggerPlant");
                        Debug.Log("[FarmPlot] Anomaly Seed berhasil ditanam!");
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Bibit ditanam. Setiap tengah malam, jam kembali ke senja. Tapi akar bibit ini terus tumbuh.");
                    }
                    else
                    {
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Gunakan Bibit Anomali (Seed) untuk menanam.");
                    }
                    break;

                case PlotState.Planted:
                    if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Bibit sedang berakar. Periksa lagi setelah tengah malam.");
                    break;

                case PlotState.Mutated:
                    if (selectedItem == ItemType.WateringCan)
                    {
                        InventoryHotbar inventory = InventoryHotbar.Instance;
                        if (inventory == null || !inventory.HasMoonwater)
                        {
                            if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Teko kosong. Isi dulu dengan air rembulan di sumur.");
                            break;
                        }

                        CurrentState = PlotState.Resonated;
                        inventory.SetMoonwater(false);
                        TriggerElianAnimation("TriggerWater");
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Bunga membuka kelopaknya. Gunakan cangkul untuk memanen kristal.");
                    }
                    else
                    {
                        // Jika didekati tanpa disiram, menguras kewarasan
                        if (RealityStabilitySystem.Instance != null)
                        {
                            RealityStabilitySystem.Instance.ModifyStability(-10f);
                        }
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Urat daunnya ungu dan tanahnya kering. Coba periksa dengan teko.");
                    }
                    break;

                case PlotState.Resonated:
                    if (selectedItem == ItemType.Hoe || selectedItem == ItemType.None)
                    {
                        // Panen kristal
                        CurrentState = PlotState.Untilled;
                        TriggerElianAnimation("TriggerHarvest");
                        if (LoopBreakerManager.Instance != null)
                        {
                            LoopBreakerManager.Instance.ObtainCrystal();
                        }
                    }
                    else
                    {
                        if (GameHUD.Instance != null) GameHUD.Instance.ShowMessage("Gunakan Cangkul (Hoe) atau tangan kosong untuk memanen kristal resonansi ini!");
                    }
                    break;
            }
        }

        public void Interact(string selectedItem)
        {
            if (System.Enum.TryParse<ItemType>(selectedItem, true, out var parsed))
            {
                Interact(parsed);
            }
            else
            {
                Interact(ItemType.None);
            }
        }

        private void TriggerElianAnimation(string triggerName)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) player = GameObject.Find("Player");
            if (player == null) return;

            PlayerInteraction interaction = player.GetComponent<PlayerInteraction>();
            if (interaction != null)
            {
                switch (triggerName)
                {
                    case "TriggerHoe":
                        interaction.TriggerHoeAction();
                        break;
                    case "TriggerPlant":
                        interaction.TriggerPlantAction();
                        break;
                    case "TriggerWater":
                        interaction.TriggerWaterAction();
                        break;
                    case "TriggerHarvest":
                        interaction.TriggerHarvestAction();
                        break;
                }
            }
            else
            {
                Animator anim = player.GetComponentInChildren<Animator>();
                if (anim != null)
                {
                    anim.SetTrigger(triggerName);
                }
            }
        }

        private void HandleLoopReset(int loopIndex)
        {
            if (LoopBreakerManager.Instance != null)
            {
                RestorePlotState();
            }
            else if (currentState == PlotState.Planted)
            {
                CurrentState = PlotState.Mutated;
            }
        }

        internal void RestorePlotState()
        {
            if (LoopBreakerManager.Instance == null) return;

            currentState = LoopBreakerManager.Instance.ReadPlotState(plotKey, currentState);
            UpdateVisuals();
        }

        public void UpdateVisuals()
        {
            if (spriteRenderer == null)
            {
                Transform cropChild = transform.Find("Crop_Plant");
                if (cropChild != null)
                {
                    spriteRenderer = cropChild.GetComponent<SpriteRenderer>();
                }
                else
                {
                    spriteRenderer = GetComponent<SpriteRenderer>();
                }
                if (spriteRenderer == null) return;
            }

            Sprite targetSprite = null;
            switch (currentState)
            {
                case PlotState.Untilled: targetSprite = untilledSprite; break;
                case PlotState.Tilled: targetSprite = tilledSprite; break;
                case PlotState.Planted: targetSprite = plantedSprite; break;
                case PlotState.Mutated: targetSprite = mutatedSprite; break;
                case PlotState.Resonated: targetSprite = resonatedSprite; break;
            }

            if (targetSprite != null)
            {
                spriteRenderer.sprite = targetSprite;
                spriteRenderer.color = Color.white; // Jangan tint sprite asli
            }
            else
            {
                spriteRenderer.sprite = null;
                if (currentState == PlotState.Untilled || currentState == PlotState.Tilled)
                {
                    // Menampilkan rumput alami atau tanah tilemap di bawahnya (transparan)
                    spriteRenderer.color = new Color(1f, 1f, 1f, 0f);
                }
                else
                {
                    switch (currentState)
                    {
                        case PlotState.Planted: spriteRenderer.color = plantedColor; break;
                        case PlotState.Mutated: spriteRenderer.color = mutatedColor; break;
                        case PlotState.Resonated: spriteRenderer.color = resonatedColor; break;
                    }
                }
            }
        }
    }
}
