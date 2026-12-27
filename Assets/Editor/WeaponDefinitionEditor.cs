using UnityEditor;

/// <summary>Shows the stats of a weapon together with the weapon, although they are a separate asset.</summary>
[CustomEditor(typeof(WeaponDefinition))]
public class WeaponDefinitionEditor : Editor
{
    Editor statsEditor;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var stats = ((WeaponDefinition)target).stats;
        EditorGUILayout.Space();
        if (stats == null)
        {
            EditorGUILayout.HelpBox("Needs a stats asset. Create one with Create > Santa > Stats.", MessageType.Error);
            return;
        }
        EditorGUILayout.LabelField($"Stats: {stats.name}", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("All weapons that use this stats asset change together.", MessageType.None);
        CreateCachedEditor(stats, null, ref statsEditor);
        statsEditor.OnInspectorGUI();
    }

    void OnDisable()
    {
        if (statsEditor != null) DestroyImmediate(statsEditor);
    }
}
