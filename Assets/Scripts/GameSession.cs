using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MoonlitHomestead
{
    [Serializable]
    internal struct PlotProgress
    {
        public string key;
        public PlotState state;
        public int loop;
    }

    public sealed class GameSession : MonoBehaviour
    {
        internal const string MenuScene = "MainMenu";
        private const string GardenScene = "Kebun";
        private const string AltarScene = "AltarJam";
        private const string SaveKey = "MoonlitHomestead.Save.v1";
        private const float SaveInterval = 5f;

        [Serializable]
        private sealed class Progress
        {
            public string scene;
            public Vector3 position;
            public int loop;
            public float timeRatio;
            public float stability;
            public int selectedSlot;
            public bool moonwater;
            public bool crystal;
            public List<PlotProgress> plots;
        }

        private static Progress pendingProgress;
        private static bool sessionRequested;
        private LoopBreakerManager quest;
        private bool ready;
        private float nextSave;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void RegisterSceneCallback()
        {
            pendingProgress = null;
            sessionRequested = false;
            SceneManager.sceneLoaded -= AttachToGame;
            SceneManager.sceneLoaded += AttachToGame;
        }

        private static void AttachToGame(Scene scene, LoadSceneMode mode)
        {
            if (!sessionRequested || scene.name != GardenScene || TimeLoopManager.Instance == null) return;

            GameObject manager = TimeLoopManager.Instance.gameObject;
            if (manager.GetComponent<GameSession>() == null)
            {
                manager.AddComponent<GameSession>();
            }
        }

        internal static bool HasSave => ReadSave() != null;

        internal static void StartNewGame()
        {
            pendingProgress = null;
            sessionRequested = true;
            ClearSave();
            SceneManager.LoadScene(GardenScene);
        }

        internal static bool ContinueGame()
        {
            pendingProgress = ReadSave();
            if (pendingProgress == null) return false;

            sessionRequested = true;
            SceneManager.LoadScene(GardenScene);
            return true;
        }

        private static Progress ReadSave()
        {
            string json = PlayerPrefs.GetString(SaveKey, string.Empty);
            if (string.IsNullOrEmpty(json)) return null;

            try
            {
                Progress progress = JsonUtility.FromJson<Progress>(json);
                if (progress == null || progress.plots == null || progress.loop < 0
                    || progress.timeRatio < 0f || progress.timeRatio >= 1f
                    || (progress.scene != GardenScene && progress.scene != AltarScene))
                {
                    return null;
                }

                foreach (PlotProgress plot in progress.plots)
                {
                    if (string.IsNullOrEmpty(plot.key) || !Enum.IsDefined(typeof(PlotState), plot.state))
                    {
                        return null;
                    }
                }

                return progress;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private IEnumerator Start()
        {
            quest = LoopBreakerManager.Instance;
            if (quest == null) yield break;
            quest.OnLoopBroken += ClearSave;

            Progress progress = pendingProgress;
            pendingProgress = null;
            if (progress != null)
            {
                Time.timeScale = 0f;
                yield return null;

                TimeLoopManager.Instance.RestoreProgress(progress.loop, progress.timeRatio);
                RealityStabilitySystem.Instance.RestoreStability(progress.stability);
                quest.RestoreProgress(progress.crystal, progress.plots);
                InventoryHotbar.Instance.SetMoonwater(progress.moonwater);
                InventoryHotbar.Instance.SelectItem(progress.selectedSlot);
                GameHUD.Instance.UpdateLoopDisplay(progress.loop);

                if (progress.scene == AltarScene)
                {
                    yield return SceneManager.LoadSceneAsync(AltarScene);
                    yield return null;
                }
                else
                {
                    foreach (FarmPlot plot in FindObjectsByType<FarmPlot>(FindObjectsSortMode.None))
                    {
                        plot.RestorePlotState();
                    }
                }

                ScenePortal.ApplyPlayerAndCameraPosition(progress.position);
                Physics2D.SyncTransforms();
                Time.timeScale = 1f;
            }

            ready = true;
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime >= nextSave && Save())
            {
                nextSave = Time.unscaledTime + SaveInterval;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void OnDestroy()
        {
            if (quest != null) quest.OnLoopBroken -= ClearSave;
        }

        private bool Save()
        {
            if (!ready || quest.IsLoopBroken || ScenePortal.IsTransitioning) return false;
            string scene = SceneManager.GetActiveScene().name;
            TimeLoopManager clock = TimeLoopManager.Instance;
            if (clock.IsRewinding || (scene != GardenScene && scene != AltarScene)) return false;

            InventoryHotbar inventory = InventoryHotbar.Instance;
            var progress = new Progress
            {
                scene = scene,
                position = PlayerController2D.Instance.transform.position,
                loop = clock.CurrentLoopIndex,
                timeRatio = clock.CurrentTimeRatio,
                stability = RealityStabilitySystem.Instance.CurrentStability,
                selectedSlot = inventory.SelectedIndex,
                moonwater = inventory.HasMoonwater,
                crystal = quest.HasCrystal,
                plots = quest.CapturePlots()
            };

            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(progress));
            PlayerPrefs.Save();
            return true;
        }

        private static void ClearSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }

        internal static void ReturnToMenu()
        {
            sessionRequested = false;
            var roots = new HashSet<GameObject>();
            foreach (Component component in new Component[]
            {
                TimeLoopManager.Instance, RealityStabilitySystem.Instance, LoopBreakerManager.Instance,
                InventoryHotbar.Instance, PlayerController2D.Instance, GameHUD.Instance, InteractionPromptUI.Instance
            })
            {
                if (component != null) roots.Add(component.transform.root.gameObject);
            }

            foreach (GameObject root in roots)
            {
                Destroy(root);
            }

            SceneManager.LoadScene(MenuScene);
        }
    }
}
