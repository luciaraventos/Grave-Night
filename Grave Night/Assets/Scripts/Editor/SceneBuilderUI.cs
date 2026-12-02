using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace GraveNight.EditorTools
{
    // Dentro del namespace para que tengan prioridad sobre scripts de la plantilla sin namespace
    // (la plantilla de Unity trae, por ejemplo, su propia clase "Pickup").
    using GraveNight.Items;
    using GraveNight.UI;

    /// <summary>
    /// Monta el Canvas con las 7 pantallas de la carpeta UI y las conecta al UIManager.
    /// Orden de dibujo (de abajo arriba): HUD, Pausa, Candado, Nota, Captura, Final, Menú.
    /// </summary>
    internal static class UIBuilder
    {
        private const int UILayer = 5;
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color TextColor = new Color(0.92f, 0.89f, 0.83f);
        private static readonly Color DimText = new Color(0.65f, 0.63f, 0.6f);
        private static readonly Color BloodRed = new Color(0.72f, 0.04f, 0.04f);

        private const string ControlsHelp =
            "WASD mover · Ratón mirar · Shift correr · Ctrl agacharse · E interactuar\n" +
            "Clic atacar · F linterna · Rueda / Tab / Q cambiar arma · Esc / P pausa";

        /// <summary>Créditos de los assets del tema visual (se añaden al menú).</summary>
        public static string ExtraCredits = "";

        private static Sprite uiSprite;
        private static Sprite knob;
        private static TMP_DefaultControls.Resources tmpResources;
        private static DefaultControls.Resources uiResources;

        public static void BuildUI(Inventory playerInventory)
        {
            LoadSprites();

            GameObject canvasObject = new GameObject("UI", typeof(RectTransform));
            canvasObject.layer = UILayer;
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            Transform root = canvasObject.transform;

            HUD hud = BuildHud(root, playerInventory);
            PauseScreen pause = BuildPause(root);
            CodeEntryPanel code = BuildCodeEntry(root);
            NotePanel note = BuildNote(root);
            CaughtScreen caught = BuildCaught(root);
            EndScreen end = BuildEnd(root);
            MenuScreen menu = BuildMenu(root);

            UIManager manager = canvasObject.AddComponent<UIManager>();
            new Props(manager)
                .Ref("menuScreen", menu)
                .Ref("hud", hud)
                .Ref("pauseScreen", pause)
                .Ref("caughtScreen", caught)
                .Ref("endScreen", end)
                .Ref("codeEntryPanel", code)
                .Ref("notePanel", note)
                .Apply();

            BuildEventSystem();
        }

        // ---------------------------------------------------------------- Pantallas

        private static HUD BuildHud(Transform root, Inventory playerInventory)
        {
            HUD hud = MakeScreen<HUD>(root, "HUD", null, false);
            Transform t = hud.transform;

            Image crosshair = MakeImage(t, "Mira", knob, new Color(1f, 1f, 1f, 0.55f));
            Place(crosshair.rectTransform, Center, Vector2.zero, new Vector2(8f, 8f));

            TextMeshProUGUI nights = Label(t, "TextoNoches", "Noches: 3/3", 34, TextColor, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(420f, 50f));

            Label(t, "EtiquetaLinterna", "Linterna", 26, DimText, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(40f, -88f), new Vector2(260f, 36f));
            Image batteryBack = MakeImage(t, "BateriaFondo", uiSprite, new Color(0.08f, 0.08f, 0.08f, 0.85f));
            batteryBack.type = Image.Type.Sliced;
            Place(batteryBack.rectTransform, new Vector2(0f, 1f), new Vector2(40f, -128f), new Vector2(260f, 26f));
            Image batteryFill = MakeImage(batteryBack.transform, "BateriaRelleno", uiSprite, new Color(0.95f, 0.82f, 0.3f));
            batteryFill.type = Image.Type.Filled;
            batteryFill.fillMethod = Image.FillMethod.Horizontal;
            batteryFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            batteryFill.fillAmount = 0.6f;
            Stretch(batteryFill.rectTransform, 3f);

            Image alert = MakeImage(t, "IndicadorAlerta", knob, new Color(1f, 1f, 1f, 0f));
            Place(alert.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(46f, 46f));

            TextMeshProUGUI message = Label(t, "TextoMensaje", "", 34, TextColor, TextAlignmentOptions.Center,
                new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(1200f, 60f));
            TextMeshProUGUI prompt = Label(t, "TextoInteraccion", "", 30, Color.white, TextAlignmentOptions.Center,
                Center, new Vector2(0f, -90f), new Vector2(1000f, 50f));
            TextMeshProUGUI weapon = Label(t, "TextoArma", "Sin arma", 32, TextColor, TextAlignmentOptions.Right,
                new Vector2(1f, 0f), new Vector2(-40f, 40f), new Vector2(600f, 50f));
            TextMeshProUGUI keys = Label(t, "TextoLlaves", "", 26, new Color(0.95f, 0.8f, 0.35f), TextAlignmentOptions.BottomRight,
                new Vector2(1f, 0f), new Vector2(-40f, 100f), new Vector2(600f, 160f));

            new Props(hud)
                .Ref("playerInventory", playerInventory)
                .Ref("batteryFill", batteryFill)
                .Ref("nightsText", nights)
                .Ref("weaponText", weapon)
                .Ref("keysText", keys)
                .Ref("promptText", prompt)
                .Ref("messageText", message)
                .Ref("alertIndicator", alert)
                .Apply();
            return hud;
        }

        private static PauseScreen BuildPause(Transform root)
        {
            PauseScreen pause = MakeScreen<PauseScreen>(root, "Pausa", new Color(0f, 0f, 0f, 0.75f), false);
            Transform t = pause.transform;
            Label(t, "Titulo", "PAUSA", 90, TextColor, TextAlignmentOptions.Center, Center, new Vector2(0f, 250f), new Vector2(800f, 120f), FontStyles.Bold);
            Button resume = MakeButton(t, "Reanudar", new Vector2(0f, 60f), new Vector2(420f, 80f));
            Button menu = MakeButton(t, "Menú principal", new Vector2(0f, -40f), new Vector2(420f, 80f));
            Label(t, "Controles", ControlsHelp, 26, DimText, TextAlignmentOptions.Center, Center, new Vector2(0f, -220f), new Vector2(1500f, 120f));

            new Props(pause).Ref("resumeButton", resume).Ref("menuButton", menu).Apply();
            return pause;
        }

        private static CodeEntryPanel BuildCodeEntry(Transform root)
        {
            CodeEntryPanel panel = MakeScreen<CodeEntryPanel>(root, "PanelCandado", new Color(0f, 0f, 0f, 0.55f), false);
            Image box = MakeImage(panel.transform, "Caja", uiSprite, new Color(0.08f, 0.08f, 0.09f, 0.97f));
            box.type = Image.Type.Sliced;
            Place(box.rectTransform, Center, Vector2.zero, new Vector2(640f, 400f));
            Transform t = box.transform;

            Label(t, "Titulo", "Candado del mausoleo", 40, TextColor, TextAlignmentOptions.Center, Center, new Vector2(0f, 140f), new Vector2(600f, 60f), FontStyles.Bold);
            Label(t, "Pista", "Introduce el código de 4 cifras", 26, DimText, TextAlignmentOptions.Center, Center, new Vector2(0f, 85f), new Vector2(600f, 40f));
            TMP_InputField input = MakeInputField(t, new Vector2(0f, 0f), new Vector2(360f, 90f));
            Button submit = MakeButton(t, "Probar", new Vector2(-110f, -120f), new Vector2(200f, 70f));
            Button close = MakeButton(t, "Cerrar", new Vector2(110f, -120f), new Vector2(200f, 70f));

            new Props(panel).Ref("codeInput", input).Ref("submitButton", submit).Ref("closeButton", close).Apply();
            return panel;
        }

        private static NotePanel BuildNote(Transform root)
        {
            NotePanel panel = MakeScreen<NotePanel>(root, "PanelNota", new Color(0f, 0f, 0f, 0.55f), false);
            Image paper = MakeImage(panel.transform, "PostIt", null, new Color(1f, 0.92f, 0.45f));
            Place(paper.rectTransform, Center, new Vector2(0f, 30f), new Vector2(520f, 440f));
            paper.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 2f);

            TextMeshProUGUI text = Label(paper.transform, "TextoNota", "", 40, new Color(0.15f, 0.12f, 0.08f), TextAlignmentOptions.Center,
                Center, Vector2.zero, new Vector2(440f, 360f));
            Button close = MakeButton(panel.transform, "Cerrar", new Vector2(0f, -260f), new Vector2(240f, 70f));

            new Props(panel).Ref("noteText", text).Ref("closeButton", close).Apply();
            return panel;
        }

        private static CaughtScreen BuildCaught(Transform root)
        {
            CaughtScreen caught = MakeScreen<CaughtScreen>(root, "Captura", Color.black, false);
            TextMeshProUGUI message = Label(caught.transform, "Mensaje", "Te ha atrapado...", 60, BloodRed, TextAlignmentOptions.Center,
                Center, Vector2.zero, new Vector2(1400f, 300f));
            new Props(caught).Ref("messageText", message).Apply();
            return caught;
        }

        private static EndScreen BuildEnd(Transform root)
        {
            EndScreen end = MakeScreen<EndScreen>(root, "Final", new Color(0f, 0f, 0f, 0.92f), false);
            Transform t = end.transform;
            TextMeshProUGUI title = Label(t, "Titulo", "Has escapado", 80, TextColor, TextAlignmentOptions.Center, Center, new Vector2(0f, 180f), new Vector2(1600f, 120f), FontStyles.Bold);
            TextMeshProUGUI detail = Label(t, "Detalle", "", 36, DimText, TextAlignmentOptions.Center, Center, new Vector2(0f, 60f), new Vector2(1400f, 60f));
            Button again = MakeButton(t, "Volver a jugar", new Vector2(0f, -80f), new Vector2(420f, 80f));
            Button menu = MakeButton(t, "Menú principal", new Vector2(0f, -180f), new Vector2(420f, 80f));

            new Props(end).Ref("titleText", title).Ref("detailText", detail).Ref("playAgainButton", again).Ref("menuButton", menu).Apply();
            return end;
        }

        private static MenuScreen BuildMenu(Transform root)
        {
            MenuScreen menu = MakeScreen<MenuScreen>(root, "Menu", new Color(0.01f, 0.01f, 0.015f, 0.88f), true);
            Transform t = menu.transform;
            Label(t, "Titulo", "GRAVE NIGHT", 140, BloodRed, TextAlignmentOptions.Center, Center, new Vector2(0f, 330f), new Vector2(1400f, 180f), FontStyles.Bold);
            Label(t, "Subtitulo", "Escapa del cementerio antes de que la abuela te atrape", 32, DimText, TextAlignmentOptions.Center,
                Center, new Vector2(0f, 225f), new Vector2(1400f, 50f));

            Button play = MakeButton(t, "Jugar", new Vector2(0f, 90f), new Vector2(420f, 80f));
            Button quit = MakeButton(t, "Salir", new Vector2(0f, -10f), new Vector2(420f, 80f));
            Slider volume = MakeSlider(t, "Volumen", new Vector2(0f, -130f), 0f, 1f, 0.8f);
            Slider sensitivity = MakeSlider(t, "Sensibilidad", new Vector2(0f, -185f), 0.1f, 3f, 1f);

            Label(t, "Controles", ControlsHelp, 24, DimText, TextAlignmentOptions.Center, Center, new Vector2(0f, -320f), new Vector2(1600f, 100f));
            string credits = "Lucía Raventós · Manuel O'Shanahan — Paradigmas y Técnicas de Programación (ICAI)";
            if (!string.IsNullOrEmpty(ExtraCredits)) credits += "\n" + ExtraCredits;
            Label(t, "Creditos", credits, 22, DimText, TextAlignmentOptions.Center,
                new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(1600f, 70f));

            new Props(menu).Ref("playButton", play).Ref("quitButton", quit).Ref("volumeSlider", volume).Ref("sensitivitySlider", sensitivity).Apply();
            return menu;
        }

        private static void BuildEventSystem()
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            // Módulo del nuevo Input System. ObjectFactory hace lo mismo que el botón Add Component,
            // así el módulo se crea con sus acciones por defecto (navegar, clic...).
            InputSystemUIInputModule module = ObjectFactory.AddComponent<InputSystemUIInputModule>(eventSystem);
            if (module.actionsAsset == null) module.AssignDefaultActions();
        }

        // ------------------------------------------------------------ Utilidades

        private static void LoadSprites()
        {
            uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            Sprite background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
            Sprite inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd");
            Sprite checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd");
            Sprite dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd");
            Sprite mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd");

            tmpResources = new TMP_DefaultControls.Resources();
            tmpResources.standard = uiSprite;
            tmpResources.background = background;
            tmpResources.inputField = inputField;
            tmpResources.knob = knob;
            tmpResources.checkmark = checkmark;
            tmpResources.dropdown = dropdown;
            tmpResources.mask = mask;

            uiResources = new DefaultControls.Resources();
            uiResources.standard = uiSprite;
            uiResources.background = background;
            uiResources.inputField = inputField;
            uiResources.knob = knob;
            uiResources.checkmark = checkmark;
            uiResources.dropdown = dropdown;
            uiResources.mask = mask;
        }

        /// <summary>Pantalla a pantalla completa con su CanvasGroup (lo exige UIScreen).</summary>
        private static T MakeScreen<T>(Transform parent, string name, Color? background, bool visible) where T : UIScreen
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = UILayer;
            go.transform.SetParent(parent, false);
            Stretch((RectTransform)go.transform, 0f);

            if (background.HasValue)
            {
                Image image = go.AddComponent<Image>();
                image.color = background.Value;
            }

            T screen = go.AddComponent<T>(); // añade también el CanvasGroup
            CanvasGroup group = go.GetComponent<CanvasGroup>();
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
            return screen;
        }

        private static TextMeshProUGUI Label(Transform parent, string name, string text, float size, Color color,
            TextAlignmentOptions alignment, Vector2 anchor, Vector2 position, Vector2 boxSize, FontStyles style = FontStyles.Normal)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = UILayer;
            go.transform.SetParent(parent, false);
            TextMeshProUGUI label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.color = color;
            label.alignment = alignment;
            label.fontStyle = style;
            label.raycastTarget = false;
            Place(label.rectTransform, anchor, position, boxSize);
            return label;
        }

        private static Image MakeImage(Transform parent, string name, Sprite sprite, Color color)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = UILayer;
            go.transform.SetParent(parent, false);
            Image image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Button MakeButton(Transform parent, string label, Vector2 position, Vector2 size)
        {
            GameObject go = TMP_DefaultControls.CreateButton(tmpResources);
            go.name = "Boton" + label.Replace(" ", "");
            SetLayer(go);
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, Center, position, size);

            go.GetComponent<Image>().color = Color.white;
            Button button = go.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.14f, 0.14f, 0.16f, 0.95f);
            colors.highlightedColor = new Color(0.45f, 0.07f, 0.07f, 1f);
            colors.selectedColor = new Color(0.30f, 0.06f, 0.06f, 1f);
            colors.pressedColor = new Color(0.25f, 0.03f, 0.03f, 1f);
            colors.disabledColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
            button.colors = colors;

            TextMeshProUGUI text = go.GetComponentInChildren<TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 34;
            text.color = TextColor;
            text.alignment = TextAlignmentOptions.Center;
            return button;
        }

        private static Slider MakeSlider(Transform parent, string label, Vector2 position, float min, float max, float value)
        {
            Label(parent, "Etiqueta" + label, label, 28, TextColor, TextAlignmentOptions.Right, Center,
                position + new Vector2(-250f, 0f), new Vector2(240f, 40f));

            GameObject go = DefaultControls.CreateSlider(uiResources);
            go.name = "Slider" + label;
            SetLayer(go);
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, Center, position + new Vector2(90f, 0f), new Vector2(400f, 24f));

            Slider slider = go.GetComponent<Slider>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;

            Transform fill = go.transform.Find("Fill Area/Fill");
            if (fill != null) fill.GetComponent<Image>().color = new Color(0.6f, 0.08f, 0.08f);
            return slider;
        }

        private static TMP_InputField MakeInputField(Transform parent, Vector2 position, Vector2 size)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(tmpResources);
            go.name = "CampoCodigo";
            SetLayer(go);
            go.transform.SetParent(parent, false);
            Place((RectTransform)go.transform, Center, position, size);

            TMP_InputField field = go.GetComponent<TMP_InputField>();
            field.pointSize = 48;
            field.characterLimit = 4;
            field.contentType = TMP_InputField.ContentType.IntegerNumber;
            field.textComponent.alignment = TextAlignmentOptions.Center;
            field.textComponent.color = new Color(0.1f, 0.1f, 0.1f);

            TMP_Text placeholder = field.placeholder as TMP_Text;
            if (placeholder != null)
            {
                placeholder.text = "_ _ _ _";
                placeholder.alignment = TextAlignmentOptions.Center;
            }
            go.GetComponent<Image>().color = new Color(0.9f, 0.88f, 0.82f);
            return field;
        }

        private static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }

        private static void Stretch(RectTransform rect, float margin)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = Center;
            rect.offsetMin = new Vector2(margin, margin);
            rect.offsetMax = new Vector2(-margin, -margin);
        }

        private static void SetLayer(GameObject go)
        {
            Transform[] all = go.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++) all[i].gameObject.layer = UILayer;
        }
    }
}
