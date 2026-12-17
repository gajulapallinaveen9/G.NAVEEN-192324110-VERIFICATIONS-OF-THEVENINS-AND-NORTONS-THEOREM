using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

using UnityEngine.XR.Interaction.Toolkit.UI;

[DefaultExecutionOrder(-5000)]
public class VRUIRuntimeFixer : MonoBehaviour
{
    private const int VisibleSortingOrder = 100;
    private const string StableLabelRootName = "VR Terminal Labels";
    private const string InteractablesRootName = "Interactables";
    private const string TheoremValuesWhenOn = "THEVENIN'S THEOREM\nVth = 10V\nRth = 500 Ohm\nIL = 6.7 mA\n\nNORTON'S THEOREM\nIN = 20 mA\nRN = 500 Ohm";
    private static readonly Vector3 LabelScale = Vector3.one * 0.01f;
    private static readonly Color VisibleTextColor = Color.white;

    private static VRUIRuntimeFixer instance;
    private PowerSwitch trackedPowerSwitch;
    private TMP_Text theoremBoardText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            instance.FixScene();
            return;
        }

        GameObject root = new GameObject("VR UI Runtime Fixer");
        instance = root.AddComponent<VRUIRuntimeFixer>();
        DontDestroyOnLoad(root);
        instance.FixScene();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FixScene();
    }

    public void FixScene()
    {
        EnsureXRUIEventSystem();
        SetupLabPresentation();
    }

    private void EnsureXRUIEventSystem()
    {
        EventSystem[] eventSystems = FindObjectsByType<EventSystem>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < eventSystems.Length; i++)
        {
            EventSystem eventSystem = eventSystems[i];
            XRUIInputModule xrModule = eventSystem.GetComponent<XRUIInputModule>();
            if (xrModule == null)
            {
                xrModule = eventSystem.gameObject.AddComponent<XRUIInputModule>();
                xrModule.enableXRInput = true;
                xrModule.enableMouseInput = true;
                xrModule.enableTouchInput = true;
                xrModule.enableBuiltinActionsAsFallback = true;
            }

            BaseInputModule[] modules = eventSystem.GetComponents<BaseInputModule>();
            for (int j = 0; j < modules.Length; j++)
            {
                if (modules[j] != xrModule)
                {
                    modules[j].enabled = false;
                }
            }
        }
    }

    private void SetupLabPresentation()
    {
        Camera mainCamera = Camera.main;
        PowerSwitch powerSwitch = FindFirstObjectByType<PowerSwitch>();

        if (mainCamera == null || powerSwitch == null)
        {
            return;
        }

        EnsureCameraVisibility(mainCamera);

        Vector3 viewerDirection = Vector3.ProjectOnPlane(mainCamera.transform.position - powerSwitch.transform.position, Vector3.up).normalized;
        if (viewerDirection.sqrMagnitude < 0.001f)
        {
            viewerDirection = Vector3.forward;
        }

        Vector3 setupCenter = powerSwitch.transform.position + Vector3.up * 0.12f;
        DisableReadingCanvas();
        ConfigurePowerButton(powerSwitch, null, mainCamera);
        EnsureStaticSceneLabels(powerSwitch);

        CreateTheoryBoard(
            setupCenter - viewerDirection * 0.42f + Vector3.up * 0.18f,
            Quaternion.LookRotation(viewerDirection, Vector3.up),
            mainCamera,
            powerSwitch);
    }

    private static void EnsureCameraVisibility(Camera mainCamera)
    {
        int cullingMask = mainCamera.cullingMask | (1 << 0);
        int uiLayer = LayerMask.NameToLayer("UI");
        if (uiLayer >= 0)
        {
            cullingMask |= 1 << uiLayer;
        }

        mainCamera.cullingMask = cullingMask;
        mainCamera.nearClipPlane = Mathf.Min(mainCamera.nearClipPlane, 0.01f);
        mainCamera.farClipPlane = Mathf.Max(mainCamera.farClipPlane, 1000f);
    }

    private static void DisableReadingCanvas()
    {
        Canvas readingCanvas = FindCanvasByName("Reading Canvas");
        if (readingCanvas != null)
        {
            readingCanvas.gameObject.SetActive(false);
        }
    }

    private static Canvas FindCanvasByName(string nameToFind)
    {
        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i].name == nameToFind)
            {
                return canvases[i];
            }
        }

        return null;
    }

    private static Canvas GetOrCreateReadingCanvas(Vector3 position, Quaternion rotation, Camera mainCamera)
    {
        Canvas canvas = FindCanvasByName("Reading Canvas");
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Reading Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
        }

        DestroyFollower(canvas.gameObject);

        RectTransform rectTransform = canvas.GetComponent<RectTransform>();
        rectTransform.position = position;
        rectTransform.rotation = rotation;
        rectTransform.localScale = new Vector3(0.005f, 0.005f, 0.005f);
        rectTransform.sizeDelta = new Vector2(400f, 200f);

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = mainCamera;
        canvas.planeDistance = 1f;
        canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, 2);

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.dynamicPixelsPerUnit = 10f;

        GraphicRaycaster graphicRaycaster = canvas.GetComponent<GraphicRaycaster>();
        if (graphicRaycaster == null)
        {
            graphicRaycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        if (canvas.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        }

        EnsurePanelVisual(canvas.transform);
        HideLegacyReadingChildren(canvas.transform);
        return canvas;
    }


    private static void HideLegacyReadingChildren(Transform canvasTransform)
    {
        for (int i = 0; i < canvasTransform.childCount; i++)
        {
            Transform child = canvasTransform.GetChild(i);
            string childName = child.name.ToLowerInvariant();
            if (childName == "panel" || childName == "voltagetext" || childName == "currenttext" || childName == "powerstatustext")
            {
                continue;
            }

            if (childName.Contains("voltage text") || childName.Contains("current text") || childName.Contains("reading"))
            {
                child.gameObject.SetActive(false);
            }
        }
    }
    private static ReadingDisplay ConfigureReadingDisplay(Canvas canvas)
    {
        TextMeshProUGUI voltageText = GetOrCreateText(canvas.transform, "VoltageText", new Vector2(0f, 56f), Color.white);
        TextMeshProUGUI currentText = GetOrCreateText(canvas.transform, "CurrentText", new Vector2(0f, 0f), Color.white);
        TextMeshProUGUI powerStatusText = GetOrCreateText(canvas.transform, "PowerStatusText", new Vector2(0f, -56f), new Color(0.4f, 1f, 0.6f, 1f));

        ReadingDisplay readingDisplay = canvas.GetComponent<ReadingDisplay>();
        if (readingDisplay == null)
        {
            readingDisplay = canvas.gameObject.AddComponent<ReadingDisplay>();
        }

        readingDisplay.voltageText = voltageText;
        readingDisplay.currentText = currentText;
        readingDisplay.powerStatusText = powerStatusText;
        readingDisplay.voltage = 12f;
        readingDisplay.current = 2f;
        readingDisplay.SetPowerState(false);

        return readingDisplay;
    }

    private static void ConfigurePowerButton(PowerSwitch powerSwitch, ReadingDisplay readingDisplay, Camera mainCamera)
    {
        Button powerButton = powerSwitch.GetComponent<Button>();
        if (powerButton == null)
        {
            return;
        }

        MakeButtonStatic(powerSwitch.gameObject, mainCamera);

        UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable interactable = powerSwitch.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        if (interactable == null)
        {
            interactable = powerSwitch.gameObject.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRSimpleInteractable>();
        }

        RectTransform rectTransform = powerSwitch.transform as RectTransform;
        if (rectTransform != null)
        {
            rectTransform.sizeDelta = new Vector2(220f, 70f);
        }

        TMP_Text buttonLabel = powerSwitch.GetComponentInChildren<TMP_Text>(true);
        if (buttonLabel != null)
        {
            Canvas parentCanvas = powerSwitch.GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                ConfigureWorldCanvas(parentCanvas, mainCamera, Vector3.one * 0.01f, null);
            }

            buttonLabel.text = "POWER";
            PrepareText(buttonLabel, 48f, VisibleTextColor);
        }

        if (powerButton.targetGraphic != null)
        {
            powerButton.targetGraphic.color = new Color(0.12f, 0.16f, 0.22f, 0.98f);
        }

        powerButton.onClick.RemoveListener(powerSwitch.TogglePower);

        if (readingDisplay != null)
        {
            powerButton.onClick.RemoveListener(readingDisplay.TogglePower);
            powerButton.onClick.AddListener(readingDisplay.TogglePower);

            powerSwitch.PowerStateChanged -= readingDisplay.SetPowerState;
            powerSwitch.PowerStateChanged += readingDisplay.SetPowerState;
            readingDisplay.linkedPowerSwitch = powerSwitch;
            readingDisplay.SetPowerState(powerSwitch.powerON);
        }
        else
        {
            powerButton.onClick.AddListener(powerSwitch.TogglePower);
        }
    }

    private static void MakeButtonStatic(GameObject buttonObject, Camera mainCamera)
    {
        if (buttonObject == null)
        {
            return;
        }

        Vector3 worldPosition = buttonObject.transform.position;
        Quaternion worldRotation = buttonObject.transform.rotation;

        buttonObject.transform.SetParent(GetSceneParentRoot(), true);
        buttonObject.transform.position = worldPosition;
        buttonObject.transform.rotation = worldRotation;
        buttonObject.layer = 0;

        DestroyFollower(buttonObject);
        RemoveMovementBehaviours(buttonObject);
        RemovePhysics(buttonObject);

        Canvas canvas = buttonObject.GetComponent<Canvas>();
        if (canvas == null)
        {
            canvas = buttonObject.AddComponent<Canvas>();
        }

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = mainCamera;
        canvas.planeDistance = 1f;
        canvas.overrideSorting = true;
        canvas.sortingOrder = VisibleSortingOrder;

        CanvasScaler scaler = buttonObject.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = buttonObject.AddComponent<CanvasScaler>();
        }

        scaler.dynamicPixelsPerUnit = 10f;
        scaler.referencePixelsPerUnit = 100f;

        GraphicRaycaster graphicRaycaster = buttonObject.GetComponent<GraphicRaycaster>();
        if (graphicRaycaster == null)
        {
            graphicRaycaster = buttonObject.AddComponent<GraphicRaycaster>();
        }

        if (buttonObject.GetComponent<TrackedDeviceGraphicRaycaster>() == null)
        {
            buttonObject.AddComponent<TrackedDeviceGraphicRaycaster>();
        }

        RectTransform rectTransform = buttonObject.transform as RectTransform;
        if (rectTransform != null)
        {
            rectTransform.localScale = Vector3.one * 0.01f;
            rectTransform.sizeDelta = new Vector2(220f, 70f);
        }
    }

    private static void CreateTheoryBoard(Vector3 position, Quaternion rotation, Camera mainCamera, PowerSwitch powerSwitch)
    {
        const string boardName = "Theory Board";
        GameObject board = GameObject.Find(boardName);
        if (board == null)
        {
            board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = boardName;
        }

        board.transform.position = position;
        board.transform.rotation = rotation;
        board.transform.localScale = new Vector3(0.72f, 0.42f, 0.02f);
        board.transform.SetParent(null, true);
        board.layer = 0;
        RemovePhysics(board);
        DestroyFollower(board);

        Renderer renderer = board.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(0.08f, 0.12f, 0.18f, 0.98f);
        }

        Transform textRoot = board.transform.Find("Board Canvas");
        Canvas boardCanvas;
        if (textRoot == null)
        {
            GameObject canvasObject = new GameObject("Board Canvas", typeof(RectTransform), typeof(Canvas));
            canvasObject.transform.SetParent(board.transform, false);
            boardCanvas = canvasObject.GetComponent<Canvas>();
        }
        else
        {
            boardCanvas = textRoot.GetComponent<Canvas>();
            if (boardCanvas == null)
            {
                boardCanvas = textRoot.gameObject.AddComponent<Canvas>();
            }
        }

        RectTransform canvasRect = boardCanvas.GetComponent<RectTransform>();
        canvasRect.localPosition = new Vector3(0f, 0f, 0.0115f);
        canvasRect.localRotation = Quaternion.identity;
        ConfigureWorldCanvas(boardCanvas, mainCamera, Vector3.one * 0.001f, new Vector2(720f, 420f));

        TextMeshProUGUI values = GetOrCreateBoardText(boardCanvas.transform, "Values", Vector2.zero, 56f);
        values.alignment = TextAlignmentOptions.Center;
        values.rectTransform.sizeDelta = new Vector2(660f, 340f);

        if (instance != null)
        {
            instance.BindTheoryBoard(powerSwitch, values);
        }
    }

    private static void EnsureStaticSceneLabels(PowerSwitch powerSwitch)
    {
        Transform root = GetOrCreateStableLabelRoot();

        ReplaceMovingLabel("R1", "R1_Label", FindMidpoint("R1_T1", "R1_T2") + Vector3.up * 0.06f, root);
        ReplaceMovingLabel("R2", "R2_Label", FindMidpoint("R2_T1", "R2_T2") + Vector3.up * 0.06f, root);
        ReplaceMovingLabel("RL", "RL_Label", FindMidpoint("RL_T1", "RL_T2") + Vector3.up * 0.06f, root);
    }

    private static Transform GetOrCreateStableLabelRoot()
    {
        GameObject root = GameObject.Find(StableLabelRootName);
        if (root == null)
        {
            root = new GameObject(StableLabelRootName);
        }

        root.transform.SetParent(null, true);
        root.layer = 0;
        RemovePhysics(root);
        DestroyFollower(root);
        return root.transform;
    }

    private static void ReplaceMovingLabel(string labelText, string sourceObjectName, Vector3 fallbackPosition, Transform parent)
    {
        GameObject source = FindLooseObject(sourceObjectName);
        Vector3 position = source != null ? source.transform.position : fallbackPosition;
        Quaternion rotation = source != null ? source.transform.rotation : Quaternion.identity;

        CreateFloatingLabel(labelText, position, rotation, VisibleTextColor, parent);

        if (source != null)
        {
            source.SetActive(false);
        }
    }

    private static GameObject FindLooseObject(string namePrefix)
    {
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        for (int i = 0; i < allObjects.Length; i++)
        {
            if (allObjects[i].name.StartsWith(namePrefix))
            {
                return allObjects[i];
            }
        }

        return null;
    }


    private static void CreateFloatingLabel(string labelText, Vector3 position, Quaternion rotation, Color color, Transform parent)
    {
        string objectName = labelText + "_FloatingLabel";
        GameObject labelObject = GameObject.Find(objectName);
        Canvas canvas;
        TextMeshProUGUI label;

        if (labelObject == null)
        {
            labelObject = new GameObject(objectName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            canvas = labelObject.GetComponent<Canvas>();

            GameObject textObject = new GameObject("Text", typeof(RectTransform));
            textObject.transform.SetParent(labelObject.transform, false);
            label = textObject.AddComponent<TextMeshProUGUI>();
        }
        else
        {
            canvas = labelObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = labelObject.AddComponent<Canvas>();
            }

            label = labelObject.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label == null)
            {
                GameObject textObject = new GameObject("Text", typeof(RectTransform));
                textObject.transform.SetParent(labelObject.transform, false);
                label = textObject.AddComponent<TextMeshProUGUI>();
            }
        }

        labelObject.transform.SetParent(parent, false);
        labelObject.transform.position = position;
        labelObject.transform.rotation = rotation;
        labelObject.transform.localScale = LabelScale;
        labelObject.layer = 0;
        RemovePhysics(labelObject);
        DestroyFollower(labelObject);

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = null;
        canvas.planeDistance = 1f;
        canvas.overrideSorting = true;
        canvas.sortingOrder = VisibleSortingOrder;

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(240f, 64f);

        CanvasScaler scaler = labelObject.GetComponent<CanvasScaler>();
        scaler.dynamicPixelsPerUnit = 10f;

        RectTransform textRect = label.rectTransform;
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);
        textRect.anchoredPosition = Vector2.zero;
        textRect.sizeDelta = canvasRect.sizeDelta;

        label.text = labelText;
        PrepareText(label, 36f, color);
    }

    private void BindTheoryBoard(PowerSwitch powerSwitch, TMP_Text valuesText)
    {
        if (trackedPowerSwitch != null)
        {
            trackedPowerSwitch.PowerStateChanged -= HandleTheoryBoardPowerChanged;
        }

        trackedPowerSwitch = powerSwitch;
        theoremBoardText = valuesText;

        if (trackedPowerSwitch != null)
        {
            trackedPowerSwitch.PowerStateChanged -= HandleTheoryBoardPowerChanged;
            trackedPowerSwitch.PowerStateChanged += HandleTheoryBoardPowerChanged;
            HandleTheoryBoardPowerChanged(trackedPowerSwitch.powerON);
        }
        else
        {
            HandleTheoryBoardPowerChanged(false);
        }
    }

    private void HandleTheoryBoardPowerChanged(bool isOn)
    {
        if (theoremBoardText == null)
        {
            return;
        }

        theoremBoardText.text = isOn ? TheoremValuesWhenOn : string.Empty;
    }


    private static void EnsurePanelVisual(Transform canvasTransform)
    {
        Transform panelTransform = canvasTransform.Find("Panel");
        Image panelImage;

        if (panelTransform == null)
        {
            GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasTransform, false);
            panelTransform = panel.transform;
        }

        RectTransform rect = panelTransform as RectTransform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(400f, 200f);
        rect.SetAsFirstSibling();

        panelImage = panelTransform.GetComponent<Image>();
        panelImage.color = new Color(0.04f, 0.09f, 0.14f, 0.92f);
        panelImage.raycastTarget = true;
    }

    private static TextMeshProUGUI GetOrCreateText(Transform parent, string objectName, Vector2 anchoredPosition, Color color)
    {
        Transform existing = parent.Find(objectName);
        TextMeshProUGUI text;

        if (existing == null)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform));
            textObject.transform.SetParent(parent, false);
            text = textObject.AddComponent<TextMeshProUGUI>();
        }
        else
        {
            text = existing.GetComponent<TextMeshProUGUI>();
            if (text == null)
            {
                text = existing.gameObject.AddComponent<TextMeshProUGUI>();
            }
        }

        RectTransform rect = text.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = new Vector2(360f, 48f);

        PrepareText(text, 50f, color);
        text.raycastTarget = false;

        return text;
    }

    private static TextMeshProUGUI GetOrCreateBoardText(Transform parent, string objectName, Vector2 anchoredPosition, float fontSize)
    {
        TextMeshProUGUI text = GetOrCreateText(parent, objectName, anchoredPosition, VisibleTextColor);
        text.fontSize = fontSize;
        text.color = VisibleTextColor;
        return text;
    }

    private static void ConfigureWorldCanvas(Canvas canvas, Camera mainCamera, Vector3 scale, Vector2? minSize)
    {
        if (canvas == null)
        {
            return;
        }

        RectTransform rectTransform = canvas.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.localScale = scale;
            if (minSize.HasValue)
            {
                rectTransform.sizeDelta = new Vector2(
                    Mathf.Max(rectTransform.sizeDelta.x, minSize.Value.x),
                    Mathf.Max(rectTransform.sizeDelta.y, minSize.Value.y));
            }
        }

        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = mainCamera;
        canvas.planeDistance = 1f;
        canvas.overrideSorting = true;
        canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, VisibleSortingOrder);

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.dynamicPixelsPerUnit = Mathf.Max(scaler.dynamicPixelsPerUnit, 10f);
        }
    }

    private static void PrepareText(TMP_Text text, float minFontSize, Color color)
    {
        if (text == null)
        {
            return;
        }

        text.gameObject.SetActive(true);
        text.enabled = true;
        text.fontSize = Mathf.Max(text.fontSize, minFontSize);
        text.enableAutoSizing = false;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;

        if (text.font != null && text.font.material != null)
        {
            text.fontSharedMaterial = text.font.material;
        }

        if (text is TextMeshProUGUI uiText)
        {
            uiText.raycastTarget = false;
        }

        SetLayerRecursively(text.gameObject, 0);
        text.ForceMeshUpdate();
    }

    private static void SetLayerRecursively(GameObject root, int layer)
    {
        root.layer = layer;
        Transform transform = root.transform;
        for (int i = 0; i < transform.childCount; i++)
        {
            SetLayerRecursively(transform.GetChild(i).gameObject, layer);
        }
    }

    private static Vector3 FindMidpoint(string firstName, string secondName)
    {
        GameObject first = GameObject.Find(firstName);
        GameObject second = GameObject.Find(secondName);

        if (first != null && second != null)
        {
            return (first.transform.position + second.transform.position) * 0.5f;
        }

        GameObject fallback = first != null ? first : second;
        return fallback != null ? fallback.transform.position : Vector3.zero;
    }

    private static GameObject FindExistingObject(string preferredName, string fallbackName)
    {
        GameObject preferred = GameObject.Find(preferredName);
        if (preferred != null)
        {
            return preferred;
        }

        GameObject fallback = GameObject.Find(fallbackName);
        if (fallback != null)
        {
            return fallback;
        }

        return new GameObject(fallbackName + "_Anchor");
    }

    private static void DestroyFollower(GameObject target)
    {
        VRCanvasFollower follower = target.GetComponent<VRCanvasFollower>();
        if (follower != null)
        {
            Destroy(follower);
        }
    }

    private static void RemoveMovementBehaviours(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        MonoBehaviour[] behaviours = target.GetComponentsInChildren<MonoBehaviour>(true);
        for (int i = 0; i < behaviours.Length; i++)
        {
            MonoBehaviour behaviour = behaviours[i];
            if (behaviour == null)
            {
                continue;
            }

            string typeName = behaviour.GetType().Name;
            if (typeName.Contains("Billboard")
                || typeName.Contains("LookAt")
                || typeName.Contains("Follow")
                || typeName.Contains("FaceCamera")
                || typeName.Contains("VRCanvasFollower"))
            {
                Destroy(behaviour);
            }
        }
    }

    private static void RemovePhysics(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        Rigidbody[] rigidbodies = target.GetComponentsInChildren<Rigidbody>(true);
        for (int i = 0; i < rigidbodies.Length; i++)
        {
            Destroy(rigidbodies[i]);
        }
    }

    private static Transform GetSceneParentRoot()
    {
        GameObject interactablesRoot = GameObject.Find(InteractablesRootName);
        return interactablesRoot != null ? interactablesRoot.transform : null;
    }
}






