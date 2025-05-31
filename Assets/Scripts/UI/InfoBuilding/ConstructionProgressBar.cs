using UnityEngine;
using UnityEngine.UI;

public class ConstructionProgressBar : MonoBehaviour
{
    public SpriteRenderer progressRenderer; // à assigner dans l'inspecteur
    public Sprite[] progressSprites; // 7 sprites assignés dans l'ordre

    private float constructionTime;
    private float elapsedTime;

    public void Init(float duration)
    {
        constructionTime = duration;
        elapsedTime = 0f;
        UpdateProgress(0f);
    }

    public void UpdateProgress(float deltaTime)
    {
        elapsedTime += deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / constructionTime);
        int spriteIndex = Mathf.FloorToInt(progress * (progressSprites.Length - 1));
        progressRenderer.sprite = progressSprites[spriteIndex];
    }

    public void Remove()
    {
        Destroy(gameObject);
    }
}