using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class TypeWriter : MonoBehaviour
{
    private static TypeWriter instance;
    private List<TypeWriterSingle> typeWriterSingleList;

    private void Awake()
    {
        instance = this;
        typeWriterSingleList = new List<TypeWriterSingle>();
    }

    public static TypeWriterSingle AddWriterStatic(TMP_Text uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters, bool removeBeforeAdd)
    {
        if (removeBeforeAdd)
        {
            instance.RemoveWriter(uiText);
        }
        return instance.AddWriter(uiText, textToWrite, timePerCharacter, invisibleCharacters);
    }

    public static void RemoveWriterStatic(TMP_Text uiText)
    {
        instance.RemoveWriter(uiText);
    }

    private void RemoveWriter(TMP_Text uitext) 
    {
        for (int i = 0; i < typeWriterSingleList.Count; i++)
        {
            if (typeWriterSingleList[i].GetUIText() == uitext)
            {
                typeWriterSingleList.RemoveAt(i);
                i--;
            }
        }
    }
    private TypeWriterSingle AddWriter(TMP_Text uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters)
    {
        TypeWriterSingle typeWriterSingle = new(uiText, textToWrite, timePerCharacter, invisibleCharacters);
        typeWriterSingleList.Add(typeWriterSingle);
        return typeWriterSingle;
    }

    private void Update()
    {
        for (int i = 0; i < typeWriterSingleList.Count; i++) {
            bool destroyInstance = typeWriterSingleList[i].Update();
            if (destroyInstance) { 
                typeWriterSingleList.RemoveAt(i);
                i--;
            }
        }

    }

    public class TypeWriterSingle {

        private TMP_Text uiText;
        private string textToWrite;
        private int characterIndex;
        private float timePerCharacter;
        private float timer;
        private bool invisibleCharacters;

        public TypeWriterSingle(TMP_Text uiText, string textToWrite, float timePerCharacter, bool invisibleCharacters)
        {
            this.uiText = uiText;
            this.textToWrite = textToWrite;
            this.timePerCharacter = timePerCharacter;
            this.invisibleCharacters = invisibleCharacters;
            characterIndex = 0;
        }
        public bool Update()
        {
            if (uiText == null) return false;

            timer -= Time.deltaTime;
            while (timer < 0f)
            {
                timer += timePerCharacter;
                characterIndex++;
                string text = textToWrite.Substring(0, characterIndex);
                if (invisibleCharacters)
                {
                    text += "<color=#00000000>" + textToWrite[characterIndex..] + "</color>";
                }
                uiText.text = text;

                if (characterIndex >= textToWrite.Length)
                {
                    uiText = null;
                    return true;
                }
            }

            return false;
        }

        public TMP_Text GetUIText()
        {
            return uiText;
        }

        public bool isActive() { 
            return characterIndex < textToWrite.Length;
        }

        public void WriteAllAndDestroy()
        {
            uiText.text = textToWrite;
            characterIndex = textToWrite.Length;
            TypeWriter.RemoveWriterStatic(uiText);
        }

    }

}
