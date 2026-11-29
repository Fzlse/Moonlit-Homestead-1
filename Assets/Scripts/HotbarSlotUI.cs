using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

namespace MoonlitHomestead
{
    public class HotbarSlotUI : MonoBehaviour, IPointerClickHandler
    {
        [Header("UI References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image selectedHighlight;
        [SerializeField] private Image itemIconImage;
        [SerializeField] private TMP_Text keybindText;

        private TMP_Text moonwaterLabel;

        public int SlotIndex { get; private set; } = -1;

        /// <summary>
        /// Inisialisasi slot dengan index, item awal, dan status seleksi.
        /// </summary>
        public void Setup(int slotIndex, InventoryItem item, bool isSelected)
        {
            SlotIndex = slotIndex;

            if (keybindText != null)
            {
                keybindText.text = (slotIndex + 1).ToString();
            }

            UpdateItem(item);
            SetSelected(isSelected);
        }

        /// <summary>
        /// Mengubah status visual seleksi slot (aktifkan highlight).
        /// </summary>
        public void SetSelected(bool isSelected)
        {
            if (selectedHighlight != null)
            {
                selectedHighlight.gameObject.SetActive(isSelected);
            }
        }

        /// <summary>
        /// Memperbarui ikon item di dalam slot. Jika item/ikon kosong, sembunyikan ikon.
        /// </summary>
        public void UpdateItem(InventoryItem item)
        {
            if (moonwaterLabel != null && item?.Type != ItemType.WateringCan)
            {
                moonwaterLabel.gameObject.SetActive(false);
            }

            if (itemIconImage == null) return;

            if (item != null && item.icon != null)
            {
                itemIconImage.sprite = item.icon;
                itemIconImage.gameObject.SetActive(true);
            }
            else
            {
                itemIconImage.sprite = null;
                itemIconImage.gameObject.SetActive(false);
            }
        }

        public void SetMoonwater(bool hasMoonwater)
        {
            if (moonwaterLabel == null)
            {
                GameObject label = new GameObject("Status Air", typeof(TextMeshProUGUI));
                label.layer = gameObject.layer;
                label.transform.SetParent(transform, false);
                moonwaterLabel = label.GetComponent<TextMeshProUGUI>();
                if (keybindText != null) moonwaterLabel.font = keybindText.font;
                moonwaterLabel.alignment = TextAlignmentOptions.Center;
                moonwaterLabel.fontSize = 16f;
                moonwaterLabel.enableWordWrapping = false;
                moonwaterLabel.raycastTarget = false;

                RectTransform labelRect = moonwaterLabel.rectTransform;
                labelRect.anchorMin = new Vector2(0f, 0f);
                labelRect.anchorMax = new Vector2(1f, 0f);
                labelRect.pivot = new Vector2(0.5f, 1f);
                labelRect.anchoredPosition = new Vector2(0f, -2f);
                labelRect.sizeDelta = new Vector2(0f, 22f);
            }

            moonwaterLabel.gameObject.SetActive(true);
            moonwaterLabel.text = hasMoonwater ? "Terisi" : "Kosong";
            moonwaterLabel.color = hasMoonwater ? new Color(0.62f, 1f, 0.94f) : Color.white;
        }

        /// <summary>
        /// Handler klik mouse untuk memilih slot item ini.
        /// </summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (InventoryHotbar.Instance != null && SlotIndex >= 0)
            {
                InventoryHotbar.Instance.SelectItem(SlotIndex);
            }
        }
    }
}
