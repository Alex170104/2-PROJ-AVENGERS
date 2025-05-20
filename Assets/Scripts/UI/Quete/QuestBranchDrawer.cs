using UnityEngine;

public class QuestBranchDrawer : MonoBehaviour
{
    public RectTransform branchContainer; // Le container dédié aux branches
    public GameObject branchPrefab;

    public void ClearBranches()
    {
        foreach (Transform child in branchContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void DrawBranchBetween(RectTransform from, RectTransform to)
    {
        Vector2 start = from.anchoredPosition + from.sizeDelta * from.pivot;
        Vector2 end = to.anchoredPosition + to.sizeDelta * to.pivot;
        CreateBranch(start, end);
    }

    public void DrawBranchToPoint(RectTransform from, Vector2 toPoint)
    {
        Vector2 start = from.anchoredPosition + from.sizeDelta * from.pivot;
        CreateBranch(start, toPoint);
    }

    private void CreateBranch(Vector2 start, Vector2 end)
    {
        GameObject branch = Instantiate(branchPrefab, branchContainer);
        RectTransform rt = branch.GetComponent<RectTransform>();

        Vector2 direction = end - start;
        float distance = direction.magnitude;

        rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
        rt.pivot = new Vector2(0, 0.5f);
        rt.anchoredPosition = start;
        rt.sizeDelta = new Vector2(distance, 3f);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
    }
}