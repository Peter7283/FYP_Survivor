using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private Image _SpeechBubbleBorder;
    [SerializeField] private Image _SpeechBubbleBG;
    [SerializeField] private TMP_Text _SpeechBubbleText;

    public Animator DialogueAnimator;
    private bool StartDialogue = true;
    int dialogueCount;
    
    Queue<string> dialogueQueue = new();

    public void PlayDialogue(string text, bool playAnimation = false)
    {
        if (text == "") return;

        dialogueCount++;
        if (dialogueCount > 1)
        {
            dialogueQueue.Enqueue(text);
            return;
        }

        if (StartDialogue) {
            DialogueAnimator.SetTrigger("Enter");
            StartDialogue = false;
        }

        _SpeechBubbleText.SetText(text);
        _SpeechBubbleText.ForceMeshUpdate();

        // Auto adjust size of speech bubble if neccesary
        /*
        Vector2 textSize = _SpeechBubbleText.GetRenderedValues(false);

        _SpeechBubbleBorder.rectTransform.sizeDelta = textSize + new Vector2(78, 38);
        _SpeechBubbleBorder.rectTransform.localPosition = new Vector2(_SpeechBubbleBorder.rectTransform.sizeDelta.x / 2, 0f);
        _SpeechBubbleBG.rectTransform.sizeDelta = textSize + new Vector2(70, 30);
        _SpeechBubbleBG.rectTransform.localPosition = new Vector2(_SpeechBubbleBG.rectTransform.sizeDelta.x / 2 + 4, 0f);
        */

        TypeWriter.AddWriterStatic(_SpeechBubbleText, text, 0.05f, true, false);

        StartCoroutine(DialogueIdleCoroutine());
    }

    IEnumerator DialogueIdleCoroutine()
    {
        yield return new WaitForSeconds(6f);
        ExitDialogue();
    }

    void ExitDialogue()
    {
        dialogueCount--;

        DialogueAnimator.SetTrigger("Exit");
        _SpeechBubbleText.SetText("");
        StartDialogue = true;

        if (dialogueCount > 0)
        {
            string newDialogue = dialogueQueue.Dequeue();
            PlayDialogue(newDialogue, false);
        }
    }

    private void Awake()
    {
        dialogueCount = 0;
        //PlayDialogue("We are going to make it through!");
    }
}
