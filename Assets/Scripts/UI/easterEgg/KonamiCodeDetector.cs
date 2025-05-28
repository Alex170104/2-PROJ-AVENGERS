using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class KonamiInputSystem : MonoBehaviour
{
    private List<string> code = new List<string> { "UpArrow", "UpArrow", "DownArrow", "DownArrow", "LeftArrow", "RightArrow", "LeftArrow", "RightArrow", "b", "a" };
    private List<string> buffer = new List<string>();
    public PanelCredits panelCredits;

    void Update()
    {
        var kb = Keyboard.current;

        if (kb.upArrowKey.wasPressedThisFrame) AddKey("UpArrow");
        if (kb.downArrowKey.wasPressedThisFrame) AddKey("DownArrow");
        if (kb.leftArrowKey.wasPressedThisFrame) AddKey("LeftArrow");
        if (kb.rightArrowKey.wasPressedThisFrame) AddKey("RightArrow");
        if (kb.bKey.wasPressedThisFrame) AddKey("b");
        if (kb.aKey.wasPressedThisFrame) AddKey("a");
        if (kb.qKey.wasPressedThisFrame) AddKey("a"); //pour le qwerty
    }

    void AddKey(string key)
    {
        buffer.Add(key);
        if (buffer.Count > code.Count)
            buffer.RemoveAt(0);

        if (buffer.SequenceEqual(code))
        {
            Debug.Log("Code Konami détecté !");
            panelCredits.OpenCredits();
            buffer.Clear();
        }
    }
}