using UnityEngine;

namespace MoonlitHomestead
{
    [RequireComponent(typeof(Collider2D))]
    public class ChronosAltar : MonoBehaviour
    {
        [Header("Prompt Settings")]
        [SerializeField] private Vector3 promptOffset = new Vector3(0f, 2.5f, 0f);
        [SerializeField] private Sprite inspectIcon;
        [SerializeField] private Sprite breakLoopIcon;

        private bool isPlayerNearby = false;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                isPlayerNearby = true;
                UpdatePrompt();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (IsPlayer(other))
            {
                isPlayerNearby = false;
                HidePrompt();
            }
        }

        private void Update()
        {
            if (!isPlayerNearby) return;

            UpdatePrompt();

            if (Input.GetKeyDown(KeyCode.E) && !ScenePortal.IsTransitioning)
            {
                Interact();
            }
        }

        private void UpdatePrompt()
        {
            if (InteractionPromptUI.Instance == null) return;

            LoopBreakerManager loopBreaker = LoopBreakerManager.Instance;
            bool isBroken = loopBreaker != null && loopBreaker.IsLoopBroken;
            if (isBroken)
            {
                Vector3 promptPos = transform.position + promptOffset;
                InteractionPromptUI.Instance.Show(promptPos, null, "Altar Terpecahkan", "", this);
                return;
            }

            bool canInstallCrystal = loopBreaker != null && loopBreaker.HasCrystal && loopBreaker.IsRitualTime;
            string actionLabel = canInstallCrystal ? "Pasang Kristal" : "Periksa Altar";
            Sprite actionIcon = canInstallCrystal ? breakLoopIcon : inspectIcon;

            Vector3 worldPos = transform.position + promptOffset;
            InteractionPromptUI.Instance.Show(worldPos, actionIcon, actionLabel, "E", this);
        }

        private void HidePrompt()
        {
            if (InteractionPromptUI.Instance != null)
            {
                InteractionPromptUI.Instance.Hide(this);
            }
        }

        public void Interact()
        {
            LoopBreakerManager loopBreaker = LoopBreakerManager.Instance;
            if (loopBreaker == null || (TimeLoopManager.Instance != null && TimeLoopManager.Instance.IsRewinding)) return;

            if (loopBreaker.IsLoopBroken)
            {
                if (GameHUD.Instance != null)
                {
                    GameHUD.Instance.ShowMessage("Altar Chronos telah terbebas dari jeratan waktu. Fajar abadi kini bersinar.");
                }
                return;
            }

            if (loopBreaker.TryBreakLoop() || GameHUD.Instance == null) return;

            string message = loopBreaker.HasCrystal
                ? $"Kristal pas di rongganya. Jarum altar mulai bergerak pukul {LoopBreakerManager.RitualStartTime}."
                : "Altar Chronos bergetar dingin. Ada rongga kosong berbentuk kristal.";
            GameHUD.Instance.ShowMessage(message);
        }

        private bool IsPlayer(Collider2D col)
        {
            if (col == null) return false;
            if (col.CompareTag("Player")) return true;
            return col.GetComponent<PlayerController2D>() != null || col.GetComponentInParent<PlayerController2D>() != null;
        }
    }
}
