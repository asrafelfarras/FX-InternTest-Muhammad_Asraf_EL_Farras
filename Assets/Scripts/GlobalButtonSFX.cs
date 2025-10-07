using CS.AudioToolkit;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GlobalButtonSFX : MonoBehaviour
{
    [Header("Audio Toolkit Sound Name")]
    public string soundName = "Click";

    void Start()
    {
        // Find all active Buttons in the scene
        Button[] allButtons = FindObjectsOfType<Button>();

        HashSet<Button> processedButtons = new HashSet<Button>();

        foreach (Button btn in allButtons)
        {
            // Avoid double-adding listeners if button already has this script logic
            if (processedButtons.Contains(btn)) continue;
            processedButtons.Add(btn);

            btn.onClick.AddListener(() =>
            {
                AudioController.Play(soundName);
            });
        }

        Debug.Log($"[GlobalButtonSFX] Added sound '{soundName}' to {allButtons.Length} buttons.");
    }
}
