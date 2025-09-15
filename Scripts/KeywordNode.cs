using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem; // <-- new Input System

public enum StatType { Damage, Knockback, MaxHealth, Cooldown}

public class KeywordNode : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public string keyword;
    public float statValue = 1f; // Correct=1, Wrong=0.5
    public StatType assignedStat;

    [HideInInspector]
    public UpgradeManager manager;

    public KeywordNode parentNode; // Enforced parent from JSON relations
    public bool isConnected = false;

    public RectTransform lineRect;
    private Vector2 startPos;

    private GameObject lineGO;
    public void OnBeginDrag(PointerEventData eventData)
    {
        startPos = transform.localPosition;

        lineGO = new GameObject("UILine", typeof(RectTransform), typeof(Image));
        lineGO.transform.SetParent(manager.canvasParent, false);
        lineRect = lineGO.GetComponent<RectTransform>();
        lineRect.sizeDelta = new Vector2(2f, 0f); // thin vertical line
        lineRect.pivot = new Vector2(0, 0.5f); // rotate from start point
        lineGO.GetComponent<Image>().color = Color.white;

        lineRect.localPosition = startPos;
    }


    public void OnDrag(PointerEventData eventData)
    {
        Vector2 mousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            manager.canvasParent as RectTransform, 
            Mouse.current.position.ReadValue(), 
            null, 
            out mousePos
        );

        Vector2 diff = mousePos - startPos;
        float length = diff.magnitude;

        lineRect.sizeDelta = new Vector2(length, 2f); // update width to match distance
        float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
        lineRect.localRotation = Quaternion.Euler(0, 0, angle);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (lineGO != null)
            Destroy(lineGO.gameObject);

        // New Input System compatible
        Vector3 pointerPos = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector3.zero;

        PointerEventData pointerData = new PointerEventData(EventSystem.current) { position = pointerPos };
        var results = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (var res in results)
        {
            KeywordNode target = res.gameObject.GetComponentInParent<KeywordNode>();

            // Make sure we don't hit ourselves
            Debug.Log($"Hit object: {res.gameObject.name}, keywordNode: {target?.keyword}, {target}");
            // ✅ Enforce parent-child rule
            if (target == parentNode)
            {
                manager.ConnectNodes(this, target); // child → parent
            }
            
            else if (target.parentNode == this)
            {
                manager.ConnectNodes(target, this); // parent → child
            }
            else
            {
                Debug.Log($"Cannot connect {keyword} to {target.keyword}. Must connect to parent {parentNode.keyword}");
            }
                break;
            
        }
    }
}
