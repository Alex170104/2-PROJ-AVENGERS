using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class QuestBranchDrawer : MonoBehaviour
{
    public RectTransform branchParent;
    public GameObject branchPrefab; // Un GameObject avec une Image (ligne)

    private List<GameObject> currentBranches = new();

    public void ClearBranches()
    {
        foreach (var b in currentBranches)
            Destroy(b);
        currentBranches.Clear();
    }

    public void DrawBranchBetween(RectTransform from, RectTransform to)
    {
        GameObject branch = Instantiate(branchPrefab, branchParent);
        RectTransform rt = branch.GetComponent<RectTransform>();

        Vector2 start = from.anchoredPosition;
        Vector2 end = to.anchoredPosition;
        Vector2 direction = end - start;
        float distance = direction.magnitude;

        rt.sizeDelta = new Vector2(distance, 5f); // 5 = épaisseur de la ligne
        rt.pivot = new Vector2(0, 0.5f);
        rt.anchoredPosition = start;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rt.localRotation = Quaternion.Euler(0, 0, angle);

        currentBranches.Add(branch);
    }
    public void DrawBranchToPoint(RectTransform from, Vector2 toPoint)
    {
        GameObject branch = Instantiate(branchPrefab, branchParent);
        RectTransform rt = branch.GetComponent<RectTransform>();

        Vector2 start = from.anchoredPosition;
        Vector2 direction = toPoint - start;
        float distance = direction.magnitude;

        rt.sizeDelta = new Vector2(distance, 5f); // 5 = épaisseur de la ligne
        rt.pivot = new Vector2(0, 0.5f);
        rt.anchoredPosition = start;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rt.localRotation = Quaternion.Euler(0, 0, angle);

        currentBranches.Add(branch);
    }
}