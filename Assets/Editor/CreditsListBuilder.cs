using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Builds the scrollable credits list inside CreditsMenu (MainMenu scene).
// Run it again after editing CreditsText: the previous list is replaced.
public static class CreditsListBuilder
{
    private const string ListName = "CreditsScrollView";
    private const string FontPath = "Assets/Font/MedievalSharp-Regular SDF.asset";

    // Old fixed texts, now part of the list.
    private static readonly string[] OldTexts = { "DevelopText", "MyNameText", "SpecialThanks", "ST2", "ST3", "Name2", "Name3", "CreditsFile" };

    private const string CreditsText =
@"<size=72>Developed by</size>
sombra60454

<size=72>Special Thanks</size>
Scripting & Unity advice: Alberto Alegre
Game Design support: Alex Perez

<size=72>Font</size>
MedievalSharp by Wojciech Kalinowski (wmk69)
SIL Open Font License 1.1

<size=72>3D Models</size>
Polyart Zombies with Animations Free Pack by Denys Almaral
Mini Arena by Kenney (www.kenney.nl), with Tony Schaer

<size=72>Visual Effects</size>
Magic Effects FREE by Hovl Studio
Low-Poly Particle Pack by Polygonal

<size=72>Sky and Interface</size>
AllSky Free by Richard Whitelock
Fantasy Wooden GUI Free by Black Hammer
Too Many Crosshairs by Clean Shirt Labs

<size=72>Music and Sound Effects</size>
CC0 sounds from Freesound (www.freesound.org), including qubodup";

    [MenuItem("Tools/Zombies and Magic/Build Credits List")]
    public static void Build()
    {
        Transform menu = FindInScene("CreditsMenu");
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        if (menu == null || font == null)
        {
            Debug.LogError("Credits list: open the MainMenu scene first (CreditsMenu or font not found).");
            return;
        }

        Transform previous = menu.Find(ListName);
        if (previous != null) Undo.DestroyObjectImmediate(previous.gameObject);

        var resources = new DefaultControls.Resources
        {
            standard = BuiltinSprite("UISprite.psd"),
            background = BuiltinSprite("Background.psd"),
            mask = BuiltinSprite("UIMask.psd")
        };

        GameObject list = DefaultControls.CreateScrollView(resources);
        list.name = ListName;
        Undo.RegisterCreatedObjectUndo(list, "Build Credits List");
        list.transform.SetParent(menu, false);
        SetLayerRecursively(list, menu.gameObject.layer);

        // Leaves room for the title above and the Back button below.
        var listRect = (RectTransform)list.transform;
        listRect.anchorMin = Vector2.zero;
        listRect.anchorMax = Vector2.one;
        listRect.offsetMin = new Vector2(260f, 260f);
        listRect.offsetMax = new Vector2(-260f, -285f);
        list.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);

        var scroll = list.GetComponent<ScrollRect>();
        scroll.horizontal = false;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 40f;
        Object.DestroyImmediate(scroll.horizontalScrollbar.gameObject);
        scroll.horizontalScrollbar = null;

        // Always visible vertical slider.
        Scrollbar bar = scroll.verticalScrollbar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
        var barRect = (RectTransform)bar.transform;
        barRect.sizeDelta = new Vector2(40f, 0f);
        bar.GetComponent<Image>().color = new Color(0.25f, 0.15f, 0.08f, 1f);
        bar.targetGraphic.color = new Color(0.85f, 0.65f, 0.35f, 1f);
        bar.value = 1f;

        RectTransform viewport = scroll.viewport;
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.pivot = new Vector2(0f, 1f);
        viewport.offsetMin = Vector2.zero;
        viewport.offsetMax = new Vector2(-40f, 0f);

        RectTransform content = scroll.content;
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = Vector2.one;
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;

        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(40, 40, 30, 30);
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandHeight = false;
        content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var textObject = new GameObject("CreditsListText", typeof(RectTransform));
        textObject.layer = menu.gameObject.layer;
        textObject.transform.SetParent(content, false);
        var text = textObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = 46f;
        text.color = Color.white;
        text.alignment = TextAlignmentOptions.Top;
        text.raycastTarget = false;
        text.text = CreditsText;

        foreach (string oldName in OldTexts)
        {
            Transform old = menu.Find(oldName);
            if (old == null) continue;
            Undo.RecordObject(old.gameObject, "Build Credits List");
            old.gameObject.SetActive(false);
        }

        EditorSceneManager.MarkSceneDirty(menu.gameObject.scene);
        Selection.activeGameObject = list;
        Debug.Log("Credits list built. Save the scene to keep it.");
    }

    private static Sprite BuiltinSprite(string file)
    {
        return AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/" + file);
    }

    private static Transform FindInScene(string name)
    {
        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name == name) return child;
            }
        }
        return null;
    }

    private static void SetLayerRecursively(GameObject target, int layer)
    {
        foreach (Transform child in target.GetComponentsInChildren<Transform>(true))
        {
            child.gameObject.layer = layer;
        }
    }
}
