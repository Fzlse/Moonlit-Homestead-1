using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MoonlitHomestead
{
    public sealed class MainMenuManager : MonoBehaviour
    {
        private const string VolumeKey = "MoonlitHomestead.Volume";
        private const string FullscreenKey = "MoonlitHomestead.Fullscreen";

        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Button startButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeLabel;
        [SerializeField] private TMP_Text displayModeLabel;

        private bool fullscreen;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ApplySavedSettings()
        {
            AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            if (PlayerPrefs.HasKey(FullscreenKey))
            {
                Screen.fullScreen = PlayerPrefs.GetInt(FullscreenKey) == 1;
            }
        }

        private void Start()
        {
            fullscreen = PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1;
            UpdateDisplayModeLabel();
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);
            UpdateVolumeLabel(volumeSlider.value);
            ShowMainPanel();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && settingsPanel.activeSelf)
            {
                ReturnToMainPanel();
            }
        }

        public void StartNewGame()
        {
            GameSession.StartNewGame();
        }

        public void ContinueGame()
        {
            if (!GameSession.ContinueGame()) ShowMainPanel();
        }

        public void ShowSettings()
        {
            if (!settingsButton.IsInteractable()) return;

            SetMainButtonsVisible(false);
            settingsPanel.SetActive(true);
            Select(volumeSlider);
        }

        public void SetVolume(float volume)
        {
            AudioListener.volume = volume;
            PlayerPrefs.SetFloat(VolumeKey, volume);
            UpdateVolumeLabel(volume);
        }

        public void ToggleDisplayMode()
        {
            fullscreen = !fullscreen;
            Screen.fullScreen = fullscreen;
            PlayerPrefs.SetInt(FullscreenKey, fullscreen ? 1 : 0);
            UpdateDisplayModeLabel();
        }

        public void ReturnToMainPanel()
        {
            PlayerPrefs.Save();
            ShowMainPanel();
        }

        private void ShowMainPanel()
        {
            settingsPanel.SetActive(false);
            SetMainButtonsVisible(true);
            continueButton.interactable = GameSession.HasSave;
            Select(continueButton.interactable ? continueButton : startButton);
        }

        private void SetMainButtonsVisible(bool visible)
        {
            startButton.gameObject.SetActive(visible);
            continueButton.gameObject.SetActive(visible);
            settingsButton.gameObject.SetActive(visible);
            exitButton.gameObject.SetActive(visible);
        }

        private void UpdateVolumeLabel(float volume)
        {
            volumeLabel.text = $"Volume utama   {volume:P0}";
        }

        private void UpdateDisplayModeLabel()
        {
            displayModeLabel.text = fullscreen ? "Layar Penuh" : "Mode Jendela";
        }

        private static void Select(Selectable selectable)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(selectable.gameObject);
            }
        }

        public void ExitGame()
        {
            PlayerPrefs.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
