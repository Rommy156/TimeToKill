using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{
    [System.Serializable]
    public class Slot
    {
        public string code;
        public ShopItem item;
        public bool soldOut;
    }

    #region Inspector

    [Header("Item Pool")]
    [SerializeField] private List<ShopItem> weaponPool = new();
    [SerializeField] private List<ShopItem> upgradePool = new();
    [SerializeField] private List<ShopItem> consumables = new();

    [Header("Vending Codes")]
    [SerializeField] private int codeLength = 2;
    [SerializeField] private string[] weaponCode = { "11", "67" };
    [SerializeField] private string[] upgradeCode = { "12", "69" };
    [SerializeField] private string[] consumableCodes = { "21", "22", "23", "24" };
    [SerializeField] private bool autoSubmit = false;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference interactAction;
    [SerializeField] private InputActionReference cancelAction;
    [SerializeField] private bool allowKeyboardCodeEntry = true;

    [Header("Interaction")]
    [SerializeField] private GameObject interactPrompt;

    [Header("Cameras")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera shopCamera;

    [Header("UI")]
    [SerializeField] private GameObject shopMenuUI;
    [SerializeField] private GameObject[] showWhenOpen;
    [SerializeField] private TMP_Text keypadDisplay;
    [SerializeField] private TMP_Text[] slotLabels;
    [SerializeField] private float messageDuration = 1.2f;

    [Header("Icon Panels")]
    [Tooltip("The panel each slot's icon shows in, same order as Slot Labels. Right-click this component > 'Create Icons In Panels' to add icons you can move and resize.")]
    [SerializeField] private Transform[] slotIconPanels;

    [SerializeField] private Color iconTint = Color.white;
    [SerializeField] private Color soldOutIconTint = new(1f, 1f, 1f, 0.3f);

    [Header("Input Bar")]
    [SerializeField] private TMP_Text inputBarText;
    [SerializeField] private Image inputBarBackground;
    [SerializeField] private string inputBarPlaceholder = "ENTER CODE";
    [SerializeField] private Color barNeutral = new(0.12f, 0.12f, 0.12f, 0.9f);
    [SerializeField] private Color barValid = new(0.10f, 0.35f, 0.15f, 0.9f);
    [SerializeField] private Color barInvalid = new(0.45f, 0.10f, 0.10f, 0.9f);

    [Header("Cursor")]
    [SerializeField] private Sprite fingerCursorSprite;
    [SerializeField] private Vector2 fingerHotspot = new(8, 0);

    [Header("Dispensing")]
    [SerializeField] private Transform dispensePoint;
    [SerializeField] private float dispenseForce = 2f;

    [Header("Events")]
    public UnityEvent onShopOpened;
    public UnityEvent onShopClosed;
    public UnityEvent<ShopItem> onItemPurchased;
    public UnityEvent<GameObject> onItemDispensed;
    public UnityEvent<string> onPurchaseFailed;

    #endregion

    #region State

    private readonly List<Slot> slots = new();
    private string enteredCode = "";
    private bool playerInRange;
    private bool isOpen;
    private Coroutine messageRoutine;

    public IReadOnlyList<Slot> Slots => slots;
    public bool IsOpen => isOpen;

    // Top-row digit keys aren't in 0-9 order in the Key enum, so map them explicitly.
    private static readonly Key[] DigitKeys =
        { Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
          Key.Digit5, Key.Digit6, Key.Digit7, Key.A, Key.B, Key.C, Key.D };
    private static readonly Key[] NumpadKeys =
        { Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
          Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.A, Key.B, Key.C, Key.D };

    #endregion

    #region Setup

    private void OnEnable()
    {
        interactAction?.action?.Enable();
        cancelAction?.action?.Enable();
    }

    private void Start()
    {
        StockShop();
        if (interactPrompt) interactPrompt.SetActive(false);
        if (shopMenuUI) shopMenuUI.SetActive(false);
        SetOpenUI(false);
        if (shopCamera) shopCamera.enabled = false;
    }

    private void SetOpenUI(bool visible)
    {
        if (showWhenOpen == null) return;
        foreach (var go in showWhenOpen)
            if (go) go.SetActive(visible);
    }

    public void StockShop()
    {
        slots.Clear();

        ShopItem weapon = RollWeighted(weaponPool);
        if (weapon != null && weaponCode.Length > 0)
        {
            slots.Add(new Slot
            {
                code = weaponCode[Random.Range(0, weaponCode.Length)],
                item = weapon
            });
        }

        ShopItem upgrade = RollWeighted(upgradePool);
        if (upgrade != null && upgradeCode.Length > 0)
        {
            slots.Add(new Slot
            {
                code = upgradeCode[Random.Range(0, upgradeCode.Length)],
                item = upgrade
            });
        }

        for (int i = 0; i < consumables.Count && i < consumableCodes.Length; i++)
        {
            if (consumables[i] == null) continue;

            slots.Add(new Slot
            {
                code = consumableCodes[i],
                item = consumables[i]
            });
        }

        // Every rolled item should have a sprite so its slot can show it.
        foreach (Slot s in slots)
        {
            if (s.item != null && s.item.icon == null)
                Debug.LogWarning($"Shop: '{s.item.itemName}' (code {s.code}) has no Icon sprite assigned in its ShopItem asset.", s.item);
        }

        RefreshMenu();
    }

    // Weighted random pick: each item's spawnChance value is its share of the roll.
    private static ShopItem RollWeighted(List<ShopItem> pool)
    {
        if (pool == null || pool.Count == 0)
            return null;

        float total = 0f;

        foreach (ShopItem item in pool)
        {
            if (item != null)
                total += Mathf.Max(0f, (float)item.spawnChance);
        }

        if (total <= 0f)
            return null;

        float roll = Random.Range(0f, total);

        foreach (ShopItem item in pool)
        {
            if (item == null) continue;

            roll -= Mathf.Max(0f, (float)item.spawnChance);

            if (roll < 0f)
                return item;
        }

        return null;
    }

    #endregion

    #region Interaction

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = true;
        if (!isOpen && interactPrompt) interactPrompt.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        if (interactPrompt) interactPrompt.SetActive(false);
        if (isOpen) CloseShop();
    }

    private void Update()
    {
        bool interactPressed = WasPressed(interactAction);

        if (!isOpen)
        {
            if (playerInRange && interactPressed) OpenShop();
            return;
        }

        if (interactPressed || WasPressed(cancelAction)) { CloseShop(); return; }

        if (allowKeyboardCodeEntry) HandleKeyboardCodeEntry();
    }

    // WasPressedThisFrame reads the button directly, so it still fires on a
    // plain press even if the action has a Hold interaction on it.
    private static bool WasPressed(InputActionReference reference)
    {
        return reference != null && reference.action != null
            && reference.action.WasPressedThisFrame();
    }

    private void HandleKeyboardCodeEntry()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // Numbers (top row and numpad)
        for (int d = 0; d <= 9; d++)
        {
            if (kb[DigitKeys[d]].wasPressedThisFrame ||
                kb[NumpadKeys[d]].wasPressedThisFrame)
            {
                PressDigit(d);

            }
        }

        if (kb.aKey.wasPressedThisFrame) PressLetter("A");
        if (kb.bKey.wasPressedThisFrame) PressLetter("B");
        if (kb.cKey.wasPressedThisFrame) PressLetter("C");
        if (kb.dKey.wasPressedThisFrame) PressLetter("D");
        // Controls
        if (kb.backspaceKey.wasPressedThisFrame) Backspace();
        if (kb.deleteKey.wasPressedThisFrame) ClearCode();

        if (kb.enterKey.wasPressedThisFrame ||
            kb.numpadEnterKey.wasPressedThisFrame)
        {
            Submit();
        }
    }

    #endregion

    #region Open / Close

    public void OpenShop()
    {
        isOpen = true;
        if (interactPrompt) interactPrompt.SetActive(false);

        if (playerCamera) playerCamera.enabled = false;
        if (shopCamera) shopCamera.enabled = true;
        if (shopMenuUI) shopMenuUI.SetActive(true);
        SetOpenUI(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (fingerCursorSprite) Cursor.SetCursor(fingerCursorSprite.texture, fingerHotspot, CursorMode.Auto);

        enteredCode = "";
        RefreshMenu();
        UpdateDisplay();
        onShopOpened?.Invoke();
    }

    public void CloseShop()
    {
        isOpen = false;

        if (shopCamera) shopCamera.enabled = false;
        if (playerCamera) playerCamera.enabled = true;
        if (shopMenuUI) shopMenuUI.SetActive(false);
        SetOpenUI(false);

        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //Duygu's changes - currency is only available for current level's shop
        if(ArtifactCounter.Instance != null)
        {
            ArtifactCounter.Instance.ResetForNextLevel();
        }
        //END

        if (playerInRange && interactPrompt) interactPrompt.SetActive(true);
        onShopClosed?.Invoke();
    }

    #endregion

    #region Keypad

    public void PressDigit(int digit)
    {
        if (!isOpen || enteredCode.Length >= codeLength) return;
        StopMessage();
        enteredCode += digit.ToString();
        UpdateDisplay();

        if (autoSubmit && enteredCode.Length == codeLength) Submit();
    }
    public void PressLetter(string letter)
    {
        if (!isOpen || enteredCode.Length >= codeLength)
            return;

        StopMessage();
        enteredCode += letter.ToUpper();
        UpdateDisplay();

        if (autoSubmit && enteredCode.Length == codeLength)
            Submit();
    }
    public void Backspace()
    {
        if (enteredCode.Length == 0) return;
        StopMessage();
        enteredCode = enteredCode.Substring(0, enteredCode.Length - 1);
        UpdateDisplay();
    }

    public void ClearCode()
    {
        StopMessage();
        enteredCode = "";
        UpdateDisplay();
    }

    #endregion

    #region Purchase

    public void Submit()
    {

        if (enteredCode.Length == 0) return;

        Slot slot = slots.Find(s => s.code == enteredCode);
        enteredCode = "";

        if (slot == null) { Fail("INVALID"); return; }
        if (slot.soldOut) { Fail("SOLD OUT"); return; }
        if (slot.item == null) { Fail("ITEM UNAVAILABLE"); return; }

        //duygu's changes

        // TimeWallet wallet = TimeWallet.Instance;
        //if (wallet == null) { Debug.LogError("Shop: no TimeWallet in scene."); return; }
        //if (!wallet.TrySpend(slot.item.cost)) { Fail("NOT ENOUGH TIME"); return; }
        ArtifactCounter counter = ArtifactCounter.Instance;
        if ((counter==null))
        {
            Debug.LogError("Shop: no artifact counter in scene", this);
            return;
        }
        int itemCost = Mathf.CeilToInt(slot.item.cost);
        if (!counter.TrySpend(itemCost))
        {
            Fail("NOT ENOUGH ARTIFACTS");
            return;
        }
        //END

        // Weapons and upgrades are one per shop; consumables stay in stock.
        if (slot.item.type != ShopItemType.Consumable) slot.soldOut = true;

        RefreshMenu();
        ShowMessage("VEND: " + slot.item.itemName.ToUpper());
        Dispense(slot.item);
        onItemPurchased?.Invoke(slot.item);
    }

    private void Dispense(ShopItem item)
    {
        if (item == null || item.gameObject == null)
        {
            Debug.LogWarning($"Shop: '{(item != null ? item.itemName : "Unknown item")}' has no Game Object assigned in its ShopItem asset.", this);
            return;
        }

        Transform point = dispensePoint ? dispensePoint : transform;
        GameObject spawned = Instantiate(item.gameObject, point.position, point.rotation);

        if (spawned.TryGetComponent(out Rigidbody rb) && !rb.isKinematic)
            rb.AddForce(point.forward * dispenseForce, ForceMode.VelocityChange);

        onItemDispensed?.Invoke(spawned);
    }

    private void Fail(string reason)
    {
        ShowMessage(reason);
        onPurchaseFailed?.Invoke(reason);
    }

    #endregion

    #region UI

    private void RefreshMenu()
    {
        if (slotLabels == null) return;

        for (int i = 0; i < slotLabels.Length; i++)
        {
            TMP_Text label = slotLabels[i];
            if (!label) continue;

            Slot s = i < slots.Count ? slots[i] : null;
            bool hasItem = s != null && s.item != null;

            // Label
            if (!hasItem)
                label.text = "";
            else
                label.text = s.soldOut
                    ? $"{s.code}  {s.item.itemName}  SOLD OUT"
                    
                  //Duygu's change
                  //  : $"{s.code}  {s.item.itemName}  {s.item.cost:0}s";
                  : $"{s.code}{s.item.itemName}{s.item.cost:0}c";
            //END

            Sprite itemSprite = hasItem ? s.item.icon : null;
            Color tint = hasItem && s.soldOut ? soldOutIconTint : iconTint;

            // Icon in this slot's panel. Only sprite, colour and visibility are set,
            // so the position and size you gave it in the editor are kept.
            if (TryGetPanelIcon(i, out Image panelImage, out SpriteRenderer panelSprite))
            {
                if (panelImage)
                {
                    panelImage.sprite = itemSprite;
                    panelImage.color = tint;
                    panelImage.preserveAspect = true;
                    panelImage.enabled = itemSprite != null;
                    if (itemSprite != null && !panelImage.gameObject.activeSelf) panelImage.gameObject.SetActive(true);
                }
                else
                {
                    panelSprite.sprite = itemSprite;
                    panelSprite.color = tint;
                    panelSprite.enabled = itemSprite != null;
                    if (itemSprite != null && !panelSprite.gameObject.activeSelf) panelSprite.gameObject.SetActive(true);
                }
            }
        }
    }

    // Finds the icon inside slot i's panel (skipping the panel's own background).
    // If the panel has none yet, one is created in its centre.
    private bool TryGetPanelIcon(int i, out Image image, out SpriteRenderer sprite)
    {
        image = null;
        sprite = null;
        if (slotIconPanels == null || i >= slotIconPanels.Length || !slotIconPanels[i]) return false;

        Transform panel = slotIconPanels[i];
        FindIconInPanel(panel, out image, out sprite);
        if (!image && !sprite) CreateIconInPanel(panel, null, out image, out sprite);
        return image || sprite;
    }

    private static void FindIconInPanel(Transform panel, out Image image, out SpriteRenderer sprite)
    {
        image = null;
        sprite = null;

        foreach (Image img in panel.GetComponentsInChildren<Image>(true))
            if (img.transform != panel) { image = img; return; }

        foreach (SpriteRenderer sr in panel.GetComponentsInChildren<SpriteRenderer>(true))
            if (sr.transform != panel) { sprite = sr; return; }
    }

    private static GameObject CreateIconInPanel(Transform panel, Sprite preview, out Image image, out SpriteRenderer sprite)
    {
        image = null;
        sprite = null;

        GameObject go;
        if (panel is RectTransform && panel.GetComponentInParent<Canvas>(true))
        {
            // UI panel: Image that fills the panel, keeping the sprite's shape.
            go = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            RectTransform rt = (RectTransform)go.transform;
            rt.SetParent(panel, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;

            image = go.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            image.sprite = preview;
        }
        else
        {
            // World-space panel: Sprite Renderer in its centre, drawn in front of it.
            go = new GameObject("Icon");
            go.transform.SetParent(panel, false);
            go.transform.localPosition = new Vector3(0f, 0f, -0.01f);

            sprite = go.AddComponent<SpriteRenderer>();
            sprite.sprite = preview;
            if (panel.TryGetComponent(out Renderer panelRenderer))
            {
                sprite.sortingLayerID = panelRenderer.sortingLayerID;
                sprite.sortingOrder = panelRenderer.sortingOrder + 1;
            }
        }
        return go;
    }

    // Right-click the Shop component > Create Icons In Panels. Adds an "Icon" to each
    // panel in edit mode (with a preview sprite) so you can move and resize it, then save the scene.
    [ContextMenu("Create Icons In Panels")]
    private void CreateIconsInPanels()
    {
        if (slotIconPanels == null || slotIconPanels.Length == 0)
        {
            Debug.LogWarning("Shop: assign your panels to Slot Icon Panels first.", this);
            return;
        }

        Sprite preview = FirstIconInPools();

        foreach (Transform panel in slotIconPanels)
        {
            if (!panel) continue;
            FindIconInPanel(panel, out Image img, out SpriteRenderer sr);
            if (img || sr) continue; // already has one, leave your edits alone

            GameObject go = CreateIconInPanel(panel, preview, out _, out _);
#if UNITY_EDITOR
            UnityEditor.Undo.RegisterCreatedObjectUndo(go, "Create Shop Icon");
#endif
        }
    }

    private Sprite FirstIconInPools()
    {
        foreach (var pool in new[] { weaponPool, upgradePool, consumables })
        {
            if (pool == null) continue;
            foreach (ShopItem item in pool)
                if (item != null && item.icon != null) return item.icon;
        }
        return null;
    }

    private void UpdateDisplay()
    {
        if (keypadDisplay) keypadDisplay.text = enteredCode.PadRight(codeLength, '_');
        UpdateInputBar();
    }

    private void UpdateInputBar()
    {
        if (!inputBarText) return;

        if (enteredCode.Length == 0)
        {
            SetBar(inputBarPlaceholder, barNeutral);
            return;
        }

        string typed = enteredCode.PadRight(codeLength, '_');

        if (enteredCode.Length < codeLength)
        {
            SetBar(typed, barNeutral);
            return;
        }

        Slot slot = slots.Find(s => s.code == enteredCode);
        if (slot == null)
        {
            SetBar($"{typed}  >  NO ITEM", barInvalid);
            return;
        }
        //DUYGU'S CHANGES
        // duygu's changes
        int itemCost = Mathf.CeilToInt(slot.item.cost);
        string line = $"{typed}  >  {slot.item.itemName}  ({itemCost} C)";

        if (slot.soldOut)
        {
            SetBar(line + "  SOLD OUT", barInvalid);
        }
        else if (ArtifactCounter.Instance == null ||
                 !ArtifactCounter.Instance.CanAfford(itemCost))
        {
            SetBar(line + "  NOT ENOUGH ARTIFACTS", barInvalid);
        }
        else
        {
            SetBar(autoSubmit ? line : line + "  [ENTER]", barValid);
        }
        // string line = $"{typed}  >  {slot.item.itemName}  ({slot.item.cost:0}s)";

        //if (slot.soldOut)
        //  SetBar(line + "  SOLD OUT", barInvalid);
        //else if (TimeWallet.Instance != null && !TimeWallet.Instance.CanAfford(slot.item.cost))
        //  SetBar(line + "  NOT ENOUGH TIME", barInvalid);
        //else
        //  SetBar(autoSubmit ? line : line + "  [ENTER]", barValid);
        //END
    }

    private void SetBar(string text, Color color)
    {
        inputBarText.text = text;
        if (inputBarBackground) inputBarBackground.color = color;
    }

    #endregion

    #region Messages

    private void ShowMessage(string msg)
    {
        StopMessage();
        messageRoutine = StartCoroutine(MessageRoutine(msg));
    }

    private void StopMessage()
    {
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = null;
    }

    // Shows a message on the displays, then goes back to the typed code.
    private IEnumerator MessageRoutine(string msg)
    {
        if (keypadDisplay) keypadDisplay.text = msg;
        if (inputBarText) SetBar(msg, msg.StartsWith("VEND") ? barValid : barInvalid);
        yield return new WaitForSecondsRealtime(messageDuration);
        UpdateDisplay();
        messageRoutine = null;
    }

    #endregion
}