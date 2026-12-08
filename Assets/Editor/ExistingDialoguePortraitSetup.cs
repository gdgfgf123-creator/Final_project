using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

internal static class ExistingDialoguePortraitSetup
{
    private const string PortraitFolder = "Assets/Prefabs/Character";

    private static readonly Dictionary<string, string> AssetNames = new Dictionary<string, string>
    {
        { "Zom", "Zom_v3" },
        { "Victoria", "Victoria_v1" },
        { "Datura", "c455c05b-f2c0-4f30-a4b3-432909f0119f" },
        { "Belle", "219d2e72-fb84-43f7-928c-d789e0acceed" },
        { "Ester", "9c2b8d23-cda3-4b5d-a513-7551535e941d" }
    };

    [MenuItem("CONTEXT/VisualNovelDialogue/Assign Existing Character Portraits")]
    [MenuItem("CONTEXT/OpeningDialogue/Assign Existing Character Portraits")]
    [MenuItem("CONTEXT/BossChoiceDialogue/Assign Existing Character Portraits")]
    private static void Assign(MenuCommand command)
    {
        var dialogue = new SerializedObject(command.context);
        var player = dialogue.FindProperty("playerPortrait");
        if (player == null)
        {
            Debug.LogError("This component has no playerPortrait field.", command.context);
            return;
        }

        var sprites = new Dictionary<string, Sprite>();
        if (!AssetDatabase.IsValidFolder(PortraitFolder))
        {
            Debug.LogError("Character folder not found: " + PortraitFolder, command.context);
            return;
        }

        string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { PortraitFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .ToArray();

        foreach (var asset in AssetNames)
        {
            var matchingPaths = paths.Where(path =>
                string.Equals(Path.GetFileNameWithoutExtension(path), asset.Value,
                    System.StringComparison.OrdinalIgnoreCase)).ToArray();
            var matchingSprites = matchingPaths.SelectMany(AssetDatabase.LoadAllAssetsAtPath)
                .OfType<Sprite>()
                .Distinct()
                .ToArray();
            Sprite sprite = matchingSprites.Length == 1 ? matchingSprites[0] : null;
            if (sprite == null && asset.Key == "Zom")
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PortraitFolder + "/Zom_v3_0.prefab");
                var renderer = prefab != null ? prefab.GetComponentInChildren<SpriteRenderer>(true) : null;
                if (renderer != null && matchingSprites.Contains(renderer.sprite))
                    sprite = renderer.sprite;
            }
            if (sprite == null && matchingPaths.Length == 1)
            {
                var firstFrame = matchingSprites.Where(candidate => candidate.name == asset.Value + "_0").ToArray();
                if (firstFrame.Length == 1)
                    sprite = firstFrame[0];
            }
            if (sprite == null)
            {
                var frameNames = string.Join(", ", matchingSprites.Select(candidate => candidate.name));
                Debug.LogError($"Could not pick a portrait for {asset.Key} ({asset.Value}) in {PortraitFolder}. Sprites found: {matchingSprites.Length}. {frameNames}", command.context);
                return;
            }
            sprites.Add(asset.Key, sprite);
        }

        player.objectReferenceValue = sprites["Zom"];
        var bosses = dialogue.FindProperty("bossChoices") ?? dialogue.FindProperty("bossDialogues");
        if (bosses != null)
        {
            for (int i = 0; i < bosses.arraySize; i++)
            {
                var entry = bosses.GetArrayElementAtIndex(i);
                string name = entry.FindPropertyRelative("bossClassName").stringValue;
                if (name.EndsWith("Boss", System.StringComparison.Ordinal))
                    name = name.Substring(0, name.Length - "Boss".Length);
                if (sprites.TryGetValue(name, out var sprite))
                    entry.FindPropertyRelative("bossPortrait").objectReferenceValue = sprite;
            }
        }

        var property = dialogue.GetIterator();
        while (property.Next(true))
        {
            if (property.name != "characterName" || property.propertyType != SerializedPropertyType.String)
                continue;
            string name = property.stringValue;
            if (name == "Zom" || !sprites.TryGetValue(name, out var sprite))
                continue;
            int separator = property.propertyPath.LastIndexOf('.');
            if (separator < 0)
                continue;
            string prefix = property.propertyPath.Substring(0, separator + 1);
            var portrait = dialogue.FindProperty(prefix + "characterPortrait");
            var visible = dialogue.FindProperty(prefix + "showCharacter");
            if (portrait == null || visible == null)
                continue;
            portrait.objectReferenceValue = sprite;
            visible.boolValue = true;
        }

        dialogue.ApplyModifiedProperties();
        Debug.Log("GI262 portraits assigned.", command.context);
    }
}
