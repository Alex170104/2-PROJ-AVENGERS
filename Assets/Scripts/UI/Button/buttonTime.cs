using UnityEngine;
using UnityEngine.UI; // pour Button et Image
using Scripts.GameTime;

public class buttonTime : MonoBehaviour
{
    private GameTimeManager gameTimeManager;

    [Header("Boutons de contrôle du temps")]
    public Button pauseButton;
    public Button normalButton;
    public Button doubleButton;
    public Button tripleButton;

    [Header("Couleurs")]
    public Color selectedColor = Color.yellow;
    public Color defaultColor = Color.white;

    void Start()
    {
        gameTimeManager = FindObjectOfType<GameTimeManager>();
        if (gameTimeManager == null)
            Debug.LogError("GameTimeManager non trouvé dans la scène !");
        
        // Met par défaut la couleur normale au démarrage
        ResetButtonColors();
        HighlightButton(normalButton); // supposé actif au début
    }

    public void PauseTime()
    {
        gameTimeManager.SetTimeToPause();
        ResetButtonColors();
        HighlightButton(pauseButton);
    }

    public void NormalSpeed()
    {
        gameTimeManager.SetTimeToNormalSpeed();
        ResetButtonColors();
        HighlightButton(normalButton);
    }

    public void DoubleSpeed()
    {
        gameTimeManager.SetTimeToDoubleSpeed();
        ResetButtonColors();
        HighlightButton(doubleButton);
    }

    public void TripleSpeed()
    {
        gameTimeManager.SetTimeToTripleSpeed();
        ResetButtonColors();
        HighlightButton(tripleButton);
    }

    private void ResetButtonColors()
    {
        pauseButton.image.color = defaultColor;
        normalButton.image.color = defaultColor;
        doubleButton.image.color = defaultColor;
        tripleButton.image.color = defaultColor;
    }

    private void HighlightButton(Button button)
    {
        if (button != null)
            button.image.color = selectedColor;
    }
}