using System;
using System.Collections.Generic;
using UnityEngine;

namespace MoonlitHomestead
{
    public class LoopBreakerManager : MonoBehaviour
    {
        public static LoopBreakerManager Instance { get; private set; }

        [Header("Quest State")]
        [SerializeField] private bool hasCrystal = false;
        [SerializeField] private bool isLoopBroken = false;

        public const int RitualStartHour = 23;
        public static string RitualStartTime => $"{RitualStartHour:00}:00";

        private readonly Dictionary<string, PlotProgress> plots = new Dictionary<string, PlotProgress>();

        private static int CurrentLoop => TimeLoopManager.Instance != null ? TimeLoopManager.Instance.CurrentLoopIndex : 0;

        public bool HasCrystal => hasCrystal;
        public bool IsLoopBroken => isLoopBroken;
        public bool IsRitualTime
        {
            get
            {
                TimeLoopManager clock = TimeLoopManager.Instance;
                return clock != null && !clock.IsRewinding && !clock.IsLoopFrozen
                    && clock.CurrentHour >= RitualStartHour && clock.CurrentHour < 24f;
            }
        }

        public event Action OnCrystalHarvested;
        public event Action OnLoopBroken;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject);
        }

        public void ResetState()
        {
            hasCrystal = false;
            isLoopBroken = false;
            plots.Clear();
        }

        public void SavePlotState(string plotKey, PlotState state)
        {
            plots[plotKey] = new PlotProgress { key = plotKey, state = state, loop = CurrentLoop };
        }

        internal List<PlotProgress> CapturePlots() => new List<PlotProgress>(plots.Values);

        internal void RestoreProgress(bool crystal, List<PlotProgress> savedPlots)
        {
            ResetState();
            hasCrystal = crystal;
            foreach (PlotProgress plot in savedPlots)
            {
                plots[plot.key] = plot;
            }
        }

        public PlotState ReadPlotState(string plotKey, PlotState initialState)
        {
            if (!plots.TryGetValue(plotKey, out var plot))
            {
                SavePlotState(plotKey, initialState);
                return initialState;
            }

            return StateAtCurrentLoop(plot);
        }

        private static PlotState StateAtCurrentLoop(PlotProgress plot)
        {
            return plot.state == PlotState.Planted && CurrentLoop > plot.loop ? PlotState.Mutated : plot.state;
        }

        public string GetJournalHint()
        {
            if (isLoopBroken) return "Jarum akhirnya melewati tengah malam. Fajar pertama telah tiba.";
            if (hasCrystal) return "Kristal berdenyut seirama dengan jam tua di reruntuhan. Coba periksa altar.";

            PlotState latestState = PlotState.Untilled;
            bool missedMutatedCrop = false;
            foreach (var plot in plots.Values)
            {
                PlotState state = StateAtCurrentLoop(plot);
                if (state > latestState) latestState = state;
                if (plot.state == PlotState.Planted && CurrentLoop > plot.loop + 1)
                {
                    missedMutatedCrop = true;
                }
            }

            switch (latestState)
            {
                case PlotState.Resonated:
                    return "Kristal sudah muncul di bunga. Pilih cangkul untuk memanennya.";
                case PlotState.Mutated:
                    if (InventoryHotbar.Instance != null && InventoryHotbar.Instance.HasMoonwater)
                    {
                        return "Air di teko berpendar seperti urat daun tunas ungu. Coba siram tunas itu.";
                    }
                    return missedMutatedCrop
                        ? "Isi teko di sumur, lalu siram tunas ungu dengan air rembulan."
                        : "Tunasnya berubah ungu. Aku pernah melihat kilau serupa di dasar sumur.";
                case PlotState.Planted:
                    return "Setiap tengah malam, jam kembali ke senja. Tapi akar bibit ini terus tumbuh.";
                case PlotState.Tilled:
                    return "Tanah gembur siap ditanami. Pilih bibit, lalu tekan E di dekat petak.";
                default:
                    return "Coba gemburkan satu petak. Pilih cangkul, lalu tekan E di dekatnya.";
            }
        }

        public void ObtainCrystal()
        {
            if (hasCrystal) return;
            hasCrystal = true;
            Debug.Log("[LoopBreakerManager] Menemukan Lunar Resonance Crystal dari tanaman anomali!");
            OnCrystalHarvested?.Invoke();

            if (GameHUD.Instance != null)
            {
                GameHUD.Instance.ShowMessage("Kristal ini berdenyut seirama dengan jam tua di reruntuhan.");
            }
        }

        public bool TryBreakLoop()
        {
            if (isLoopBroken || !hasCrystal || !IsRitualTime) return false;
            isLoopBroken = true;
            Debug.Log("[LoopBreakerManager] LOOP TERPECAHKAN! Jarum jam bergerak melewati 00:00!");
            OnLoopBroken?.Invoke();

            if (GameHUD.Instance != null)
            {
                GameHUD.Instance.ShowMessage("Klik! Jarum altar bergerak melewati tengah malam. Fajar pertama tiba.");
            }
            return true;
        }
    }
}
