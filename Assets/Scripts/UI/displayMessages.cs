// UserMessageManager.cs

using System;
using TMPro;
using UnityEngine;
using System.Collections;

public class displayMessages : MonoBehaviour
{
    public TextMeshProUGUI userMessageText;
    private Coroutine messageCoroutine;

    public void Start()
    {
        userMessageText.gameObject.SetActive(false);
    }

    public void ShowMessage(string message, float duration = 2f)
    {
        Debug.Log("Displaying message: " + message);
        if (userMessageText == null) return;
        userMessageText.text = message;
        userMessageText.gameObject.SetActive(true);

        if (messageCoroutine != null)
            StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(HideAfterDelay(duration));
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        userMessageText.gameObject.SetActive(false);
    }
}