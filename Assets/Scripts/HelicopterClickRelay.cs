using UnityEngine;

public class HelicopterClickRelay : MonoBehaviour
{
    public HelicopterTrivia triviaScript; // Assign in Inspector

    void OnMouseDown()
    {
        if (triviaScript != null)
        {
            triviaScript.ToggleTrivia();
        }
    }
}
