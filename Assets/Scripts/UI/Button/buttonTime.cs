using UnityEngine;
using Scripts.GameTime;

public class buttonTime : MonoBehaviour
{
    private GameTimeManager gameTimeManager;
    
    void Start()
    {
        gameTimeManager = FindObjectOfType<GameTimeManager>();
        if (gameTimeManager == null)
            Debug.LogError("GameTimeManager non trouvé dans la scène !");
    }

    public void PauseTime()
    {

        gameTimeManager.SetTimeToPause();
    }

    public void NormalSpeed()
    {

        
        gameTimeManager.SetTimeToNormalSpeed();
    }

    public void DoubleSpeed()
    {

        gameTimeManager.SetTimeToDoubleSpeed();
    }

    public void TripleSpeed()
    {
    
        gameTimeManager.SetTimeToTripleSpeed();
    }
}