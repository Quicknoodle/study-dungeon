using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Windows.Forms; // required for LayoutRebuilder

public class UpgradeManager : MonoBehaviour
{
    public GameObject keywordPrefab; // A Button/TMP prefab
    public Transform canvasParent;
    public Transform panel;
    public TextMeshProUGUI statText; // assign your TextMesh in the Inspector
    public Player_Combat playerCombat;
    public PlayerHealth playerHealth;
    private float damageIncrease;
    private float maxHealthIncrease;
    private float knockbackIncrease;
    private float cooldownIncrease;
    private List<KeywordNode> nodes = new List<KeywordNode>();

    public void ActivateKeywords(List<string> keywordsToActivate)
    {
        foreach (var node in nodes)
        {
            if (keywordsToActivate.Contains(node.keyword))
            {
                node.gameObject.SetActive(true);
            }
        }
    }
    // Spawn nodes from JSON keywords
    public void SpawnNodes(List<KeywordData> keywords, Dictionary<string, string> keywordStats, Dictionary<string, List<string>> nestedRelations)
    {
        // --- Destroy previous nodes ---
        foreach (var n in nodes)
        {
            if (n != null && n.gameObject != null) Destroy(n.gameObject);
        }
        nodes.Clear();

        RectTransform panelRect = canvasParent as RectTransform;
        if (panelRect == null)
        {
            Debug.LogError("canvasParent must be a UI RectTransform (panel).");
            return;
        }

        // --- Random placement without overlap ---
        float padding = 8f;
        int maxAttempts = 200;
        List<Vector2> placedPositions = new List<Vector2>();
        List<float> placedRadii = new List<float>();

        foreach (var k in keywords)
        {
            GameObject go = Instantiate(keywordPrefab, panel);
            go.name = k.term;
            var tmp = go.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = k.term;

            Canvas.ForceUpdateCanvases();
            RectTransform rt = go.GetComponent<RectTransform>();
            if (rt == null) rt = go.AddComponent<RectTransform>();
            LayoutRebuilder.ForceRebuildLayoutImmediate(rt);

            KeywordNode node = go.AddComponent<KeywordNode>();
            node.keyword = k.term;
            node.manager = this;

            if (keywordStats.ContainsKey(k.term))
                node.assignedStat = (StatType)System.Enum.Parse(typeof(StatType), keywordStats[k.term]);
            else
                node.assignedStat = (StatType)Random.Range(0, 4);

            float nodeWidth = Mathf.Abs(rt.rect.width);
            float nodeHeight = Mathf.Abs(rt.rect.height);
            float radius = Mathf.Max(nodeWidth, nodeHeight) * 0.5f + padding;

            float halfW = panelRect.rect.width * 0.5f;
            float halfH = panelRect.rect.height * 0.5f;
            float minX = (-halfW + nodeWidth * 0.5f + padding) * 0.6f;
            float maxX = (halfW - nodeWidth * 0.5f - padding) * 0.6f;
            float minY = (-halfH + nodeHeight * 0.5f + padding) * 0.6f;
            float maxY = (halfH - nodeHeight * 0.5f - padding) * 0.6f;

            Vector2 chosenPos = Vector2.zero;
            bool placed = false;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                float x = Random.Range(minX, maxX);
                float y = Random.Range(minY, maxY);
                Vector2 candidate = new Vector2(x, y);

                bool overlap = false;
                for (int p = 0; p < placedPositions.Count; p++)
                {
                    float dist = Vector2.Distance(candidate, placedPositions[p]);
                    if (dist < (radius + placedRadii[p]))
                    {
                        overlap = true;
                        break;
                    }
                }

                if (!overlap)
                {
                    chosenPos = candidate;
                    placed = true;
                    break;
                }
            }

            if (!placed)
            {
                float x = Random.Range(minX, maxX);
                float y = Random.Range(minY, maxY);
                chosenPos = new Vector2(x, y);
            }

            rt.anchoredPosition = chosenPos;
            placedPositions.Add(chosenPos);
            placedRadii.Add(radius);

            nodes.Add(node);
        }

        // --- Flatten nested relations for parent assignment ---
        var flatRelations = FlattenRelations(nestedRelations);

        // --- Assign parentNode for each node ---
        foreach (var node in nodes)
        {
            foreach (var kvp in flatRelations)
            {
                if (kvp.Value.Contains(node.keyword))
                {
                    node.parentNode = nodes.Find(n => n.keyword == kvp.Key);
                    break;
                }
            }
        }
    }

        // Connect two nodes
       public void ConnectNodes(KeywordNode child, KeywordNode parent)
        {
            if (child.isConnected) return;

            // Create UI line
            GameObject lineGO = new GameObject("UIConnection", typeof(RectTransform), typeof(Image));
            lineGO.transform.SetParent(panel, false);

            RectTransform lineRect = lineGO.GetComponent<RectTransform>();
            lineRect.pivot = new Vector2(0, 0.5f); // rotate from start
            Image img = lineGO.GetComponent<Image>();
            img.color = Color.white; // or whatever

            // Position & rotate line
            Vector2 startPos = child.GetComponent<RectTransform>().anchoredPosition;
            if (parent == null)
            {
                Destroy(lineGO);
                return;
            }
            Vector2 endPos = parent.GetComponent<RectTransform>().anchoredPosition;
            Vector2 diff = endPos - startPos;

            lineRect.anchoredPosition = startPos;
            lineRect.sizeDelta = new Vector2(diff.magnitude, 2f); // width = distance, height = thickness
            float angle = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
            lineRect.localRotation = Quaternion.Euler(0, 0, angle);

            ApplyStat(child);
            ApplyStat(parent);

            child.isConnected = true;
            Debug.Log($"{child.keyword} connected to {parent.keyword}");
        }


        private void ApplyStat(KeywordNode node)
        {
            switch (node.assignedStat)
            {
                case StatType.Damage:
                    playerCombat.AddDamage(node.statValue);
                    damageIncrease += node.statValue;
                    break;
                case StatType.Knockback:
                    playerCombat.AddKnockback(node.statValue);
                    knockbackIncrease += node.statValue;
                    break;
                case StatType.MaxHealth:
                    playerHealth.AddMaxHealth(node.statValue);
                    maxHealthIncrease += node.statValue;
                    break;
                case StatType.Cooldown:
                    playerCombat.LowerCooldown(node.statValue);
                    cooldownIncrease += node.statValue;
                    break;
            }
            UpdateStatText();
        }

        private void UpdateStatText()
        {
            statText.text = $"Max Health: +{maxHealthIncrease}\n" +
                            $"Damage: +{damageIncrease}\n" +
                            $"Knockback: +{knockbackIncrease}\n" +
                            $"Cooldown: -{cooldownIncrease * 0.1f}";
        }
        // --- Recursive method to flatten nested JSON relations ---
        private static Dictionary<string, List<string>> FlattenRelations(Dictionary<string, List<string>> nested)
        {
            var result = new Dictionary<string, List<string>>();

            void Recurse(string parent, List<string> children)
            {
                if (!result.ContainsKey(parent))
                    result[parent] = new List<string>();

                foreach (var child in children)
                {
                    if (!result[parent].Contains(child))
                        result[parent].Add(child);

                    // If this child itself has children in the nested dictionary, recurse
                    if (nested.ContainsKey(child) && nested[child].Count > 0)
                    {
                        Recurse(child, nested[child]);
                    }
                }
            }

            foreach (var kvp in nested)
            {
                Recurse(kvp.Key, kvp.Value);
            }

            return result;
        }
    }


// Simple container for JSON keywords
[System.Serializable]
public class KeywordData
{
    public string term;
    public string definition;
    public string example;
}
