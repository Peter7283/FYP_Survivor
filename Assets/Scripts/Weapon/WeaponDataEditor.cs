using System;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR // => Ignore from here to next endif if not in editor
using UnityEditor;

[CustomEditor(typeof(WeaponData))]
public class WeaponDataEditor : Editor
{
    WeaponData weaponData;
    string[] weaponSubTypes;
    int selectedWeaponSubTypes;

    private void OnEnable()
    {
        weaponData = (WeaponData)target;

        System.Type baseType = typeof(Weapon);
        List<System.Type> subTypes = System.AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s =>  s.GetTypes())
            .Where(p => baseType.IsAssignableFrom(p) && p != baseType)
            .ToList();

        List<string> subTypesString = subTypes.Select(t => t.Name).ToList();
        subTypesString.Insert(0, "None");
        weaponSubTypes = subTypesString.ToArray();

        selectedWeaponSubTypes = Math.Max(0, Array.IndexOf(weaponSubTypes, weaponData.behavior));
    }

    public override void OnInspectorGUI()
    {
        selectedWeaponSubTypes = EditorGUILayout.Popup("Behavior", Math.Max(0, selectedWeaponSubTypes), weaponSubTypes);

        if (selectedWeaponSubTypes > 0)
        {
            weaponData.behavior = weaponSubTypes[selectedWeaponSubTypes].ToString();
            EditorUtility.SetDirty(weaponData);
            DrawDefaultInspector();
        }
    }
}
#endif