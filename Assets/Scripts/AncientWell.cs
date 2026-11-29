using UnityEngine;

namespace MoonlitHomestead
{
    [RequireComponent(typeof(Collider2D))]
    public class AncientWell : MonoBehaviour
    {
        [Header("Prompt Settings")]
        [SerializeField] private string actionName = "Isi Teko";
        [SerializeField] private string hotkeyText = "E";
        [SerializeField] private Vector3 promptOffset = new Vector3(0f, 1.2f, 0f);

        [Header("Dialogue Messages")]
        [TextArea(2, 4)]
        [SerializeField] private string fillSuccessMessage = "Teko terisi air rembulan anomali yang berpendar dingin.";
        [TextArea(2, 4)]
        [SerializeField] private string needCanMessage = "Sumur batu tua. Air di dasarnya memancarkan radiasi kosmik toska... Butuh Teko Penyiram untuk mengambilnya.";

        public string ActionName => actionName;
        public string HotkeyText => hotkeyText;
        public Vector3 PromptOffset => promptOffset;

        public bool Interact(ItemType heldItem)
        {
            InventoryHotbar inventory = InventoryHotbar.Instance;
            if (heldItem != ItemType.WateringCan || inventory == null)
            {
                if (GameHUD.Instance != null)
                {
                    GameHUD.Instance.ShowMessage(needCanMessage + " Kilau airnya menyerupai urat daun tunas ungu.");
                }
                return false;
            }

            if (inventory.HasMoonwater)
            {
                if (GameHUD.Instance != null)
                {
                    GameHUD.Instance.ShowMessage("Teko masih terisi air rembulan.");
                }
                return false;
            }

            inventory.SetMoonwater(true);
            if (GameHUD.Instance != null)
            {
                GameHUD.Instance.ShowMessage(fillSuccessMessage);
            }
            return true;
        }
    }
}
