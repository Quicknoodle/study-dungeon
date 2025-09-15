using UnityEngine;
using Firebase.Firestore;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Windows.Forms;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;
using Mono.Cecil.Cil;

public class DemoSetup : MonoBehaviour
{
    public UpgradeManager upgradeManager;
    public QuizManagerTMP quizManager;
    // Remove TextAsset
    // public TextAsset jsonFile;

    public string userId = "demo_user"; // Firestore user
    public string jsonText;
    public GameObject panel;
    public Button continueButton;

    public void Start()
    {
        continueButton.onClick.AddListener(HidePanel);
    }
    public void SetJsonTextAndParse(string jsonText)
    {
        this.jsonText = jsonText;
    }

    public void EscalateKeywords()
    {
        panel.SetActive(true);
        foreach (Transform child in panel.transform)
        {
            if (child.GetComponent<KeywordNode>() == null)
            { 
                child.gameObject.SetActive(true);
            }
            
        }
        List<string> tested = quizManager.GetTestedKeywords();
        upgradeManager.ActivateKeywords(tested);

    }
    
    public void NodeSetup()
    {
        JObject j = JObject.Parse(jsonText);

        // Parse keywords
        JArray jKeywords = (JArray)j["keywords"];
        var keywords = JsonParser.ParseKeywords(jKeywords);

        // Parse relations
        JObject jRelations = (JObject)j["relations"];
        var relationMap = JsonParser.ParseRelations(jRelations);

        // Assign random stats (or map them manually)
        Dictionary<string, string> keywordStats = new Dictionary<string, string>();
        foreach (var k in keywords)
        {
            StatType stat = (StatType)Random.Range(0, 4);
            keywordStats[k.term] = stat.ToString();
        }

        // Spawn nodes
        upgradeManager.SpawnNodes(keywords, keywordStats, relationMap);
    }

    public void HidePanel()
    {
        panel.SetActive(false);
        foreach (Transform child in panel.transform)
        {
            child.gameObject.SetActive(false); // disables the child
        }
        quizManager.ShowQuizScreen();
        quizManager.GenerateQuestion(5);
    }
}
