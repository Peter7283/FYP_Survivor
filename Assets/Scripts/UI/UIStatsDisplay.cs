using System.Text;
using System.Reflection;
using UnityEngine;
using TMPro;

public class UIStatsDisplay : MonoBehaviour
{
    public PlayerStats player;
    public bool updateInEditor = false;
    TextMeshProUGUI statNames, statValues;

    private void OnEnable()
    {
        UpdateStatsField();
    }

    void OnDrawGizmosSelected()
    {
        if (updateInEditor) UpdateStatsField();
    }

    public void UpdateStatsField()
    {
        if (!player) return;

        if (!statNames) statNames = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        if (!statValues) statValues = transform.GetChild(1).GetComponent<TextMeshProUGUI>();

        StringBuilder names = new();
        StringBuilder values = new();

        FieldInfo[] fields = typeof(CharacterData.Stats).GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (FieldInfo field in fields)
        {
            // Get stats names
            names.AppendLine(field.Name);

            // Get stat values
            object val = field.GetValue(player.Stats);
            float fval = val is int v ? v : (float)val; //change val into fval if it is float

            // Display in percentage if it has a field (e.g. Min, max, range, etc.) and it is a float
            PropertyAttribute attribute = (PropertyAttribute)PropertyAttribute.GetCustomAttribute(field, typeof(PropertyAttribute));
            if (attribute != null && field.FieldType == typeof(float)) {

                // Round off to the nearest 2 digits, %ed value is configured as a decimal
                float percentage = Mathf.Round(fval * 100);

                if (Mathf.Approximately(percentage, 0))
                {
                    // Display as blank '-'
                    values.Append('-').Append('\n');
                }
                else
                {
                    // Add an '+' or '-' depends on the sign, and then the '%' and a new line
                    values.Append(percentage > 0 ? '+' : '-');
                    values.Append(percentage).Append('%').Append('\n');
                }
            }
            else
            {
                values.Append(fval).Append('\n');
            }
            
            // Update and display text
            statNames.text = MakeNamesLookBetter(names);
            statValues.text = values.ToString();
        }
    }

    // Convert variables "maxHealth" to "Max Health" and display it
    public static string MakeNamesLookBetter(StringBuilder input)
    {
        if (input.Length == 0) return string.Empty;

        StringBuilder result = new();
        char last = '\0';
        for (int i = 0; i < input.Length; i++) {
            char c = input[i];

            // Upper case if it is blank
            if (last == '\0' || char.IsWhiteSpace(last))
            {
                c = char.ToUpper(c);
            }
            else if (char.IsUpper(c)) {
                // Add space before capital letter
                result.Append(' ');
            }
            result.Append(c);

            last = c;
        }

        return result.ToString();
    }

    // Always find the player object if the script is removed
    private void Reset()
    {
        player = FindAnyObjectByType<PlayerStats>();
    }
}
