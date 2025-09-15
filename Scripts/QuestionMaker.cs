using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase.Firestore;
using System.Linq;
using TMPro;
using System.Collections;
using Newtonsoft.Json;
using UnityEditor;

public class QuizManagerTMP : MonoBehaviour
{
    [Header("UI Elements")]
    public HashSet<string> testedKeywords = new HashSet<string>(); // store tested keyword terms
    public TextMeshProUGUI questionText; // Question displayed to user
    public Button[] answerButtons; // 4 buttons
    public GameObject[] quizScreen; // ui for quiz
    public TextMeshProUGUI[] answerButtonTexts; // The TextMeshPro Text components of the buttons

    [Header("Feedback UI")]
    public GameObject feedbackPanel; // Panel that contains feedback + Continue button
    public TextMeshProUGUI feedbackText; // "Correct!" or "Wrong!"
    public TextMeshProUGUI correctAnswerText; // "Correct Answer: ____"
    public Button continueButton; // Continue button

    [Header("User Settings")]
    public string userId = "demo_user";
    public GameObject bossPrefab;
    public GameObject newroom;
    public GameObject boss;
    public GameObject winscreen;
    private FirebaseFirestore db;
    private List<MCQuestion> questions = new List<MCQuestion>();
    private System.Random rng = new System.Random();
    private MCQuestion currentQuestion;

    private int totalQuestions = 0;
    private int currentIndex = 0;

    private int round = 0;
    [SerializeField] private DemoSetup demoSetup; // Drag DemoSetup here in inspector
    void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
        ListenForStudyBanks(userId);

        // Make sure feedback UI starts hidden
        feedbackPanel.SetActive(false);
    }

    void ListenForStudyBanks(string userId)
    {
        db.Collection("users").Document(userId).Collection("studyBanks")
          .Listen(snapshot =>
          {
              foreach (var doc in snapshot.Documents)
              {
                  Debug.Log("Updated study bank: " + doc.Id);

                  if (doc.TryGetValue("questions", out object qObj))
                  {
                      questions = ParseQuestions(qObj);
                      Debug.Log($"Loaded {questions.Count} questions.");
                  }
                  
                  if (doc.TryGetValue("keywords", out object kObj) && doc.TryGetValue("relations", out object rObj))
                    {
                        var keywords = kObj as List<object>;
                        var relations = rObj as Dictionary<string, object>;

                        if (keywords != null && relations != null)
                        {
                            // Build combined JSON structure
                            var combined = new Dictionary<string, object>
                            {
                                { "keywords", keywords },
                                { "relations", relations }
                            };

                            // Serialize into JSON string
                            string json = JsonConvert.SerializeObject(combined, Formatting.Indented);
                            Debug.Log(json);

                            // Send full JSON to DemoSetup
                            demoSetup.SetJsonTextAndParse(json);
                        }
                    }
              }
          });
    }

    private List<MCQuestion> ParseQuestions(object qObj)
    {
        var list = new List<MCQuestion>();
        var rawList = qObj as IEnumerable<object>;
        if (rawList == null) return list;

        foreach (var item in rawList)
        {
            var dict = item as Dictionary<string, object>;
            if (dict == null) continue;

            string keyword = dict.ContainsKey("keywordassociated") ? dict["keywordassociated"].ToString() : "";
            string q = dict.ContainsKey("question") ? dict["question"].ToString() : "";
            string a = dict.ContainsKey("answer") ? dict["answer"].ToString() : "";
            string w1 = dict.ContainsKey("wronganswer1") ? dict["wronganswer1"].ToString() : "";
            string w2 = dict.ContainsKey("wronganswer2") ? dict["wronganswer2"].ToString() : "";
            string w3 = dict.ContainsKey("wronganswer3") ? dict["wronganswer3"].ToString() : "";

            list.Add(new MCQuestion(keyword, q, a, w1, w2, w3));
        }

        return list;
    }

    // Master pool for the whole demo run
    private List<MCQuestion> demoPool = new List<MCQuestion>();

    // 🔹 Call this ONCE at start of demo
    public void InitDemoRun(int totalDemoQuestions)
    {
        if (questions.Count == 0)
        {
            Debug.LogWarning("No questions loaded yet.");
            return;
        }

        // Shuffle once and keep fixed order for the whole demo
        demoPool = questions.OrderBy(x => rng.Next()).Take(totalDemoQuestions).ToList();

        Debug.Log($"Demo initialized with {demoPool.Count} questions.");
    }

    public void GenerateQuestion(int n)
    {
        if (demoPool.Count == 0)
        {
            if(round > 0)
            {
                foreach (var btn in answerButtons) btn.gameObject.SetActive(false);
                foreach (var uiobj in quizScreen) uiobj.gameObject.SetActive(false);
                boss = Instantiate(bossPrefab, bossPrefab.transform.position, Quaternion.identity, transform);
                boss.SetActive(true);
                return;
            }
            Debug.LogWarning("Demo not initialized! Call InitDemoRun() first.");
            return;
        }

        // Clamp n to available questions
        totalQuestions = Mathf.Min(n, demoPool.Count);
        currentIndex = 0;

        ShowNextQuestion();
    }

    public void triggerWinScreen()
    {
        winscreen.SetActive(true);
        foreach (Transform child in winscreen.transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    private void ShowNextQuestion()
    {
        if (currentIndex >= totalQuestions || demoPool.Count == 0)
        {
            Debug.Log("Round Finished!");
            questionText.text = "Round Completed!";
            foreach (var btn in answerButtons) btn.gameObject.SetActive(false);
            StartCoroutine(Counter(3));
            foreach (var uiobj in quizScreen) uiobj.gameObject.SetActive(false);
            round += 1;

            if (round > 1)
            {
                foreach (Transform enemy in newroom.transform)
                {
                    if (enemy.CompareTag("Enemy"))
                    {
                        enemy.GetComponent<Enemy_Movement>().UnFreezeEnemies();
                    }
                }
            }
            return;
        }

        // Always pick the first available question (or you can rng pick here)
        currentQuestion = demoPool[0];

        // Shuffle answers
        List<string> options = new List<string>
        {
            currentQuestion.answer,
            currentQuestion.wronganswer1,
            currentQuestion.wronganswer2,
            currentQuestion.wronganswer3
        }.OrderBy(x => rng.Next()).ToList();

        questionText.text = currentQuestion.question;

        for (int i = 0; i < 4; i++)
        {
            answerButtonTexts[i].text = options[i];
            int index = i;
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(options[index]));
        }
    }

    public void ShowQuizScreen()
    {
         foreach (var btn in answerButtons) btn.gameObject.SetActive(true);
         foreach (var uiobj in quizScreen) uiobj.gameObject.SetActive(true);
    }

    public List<string> GetTestedKeywords()
    {
        return testedKeywords.ToList();
    }
    void CheckAnswer(string selectedAnswer)
    {
        bool correct = selectedAnswer == currentQuestion.answer;
        Debug.Log($"Keyword associated: {currentQuestion.keywordassociated}");

        if (correct)
        {
            if (!string.IsNullOrEmpty(currentQuestion.keywordassociated))
            {
                testedKeywords.Add(currentQuestion.keywordassociated);
            }

            // Remove permanently from pool
            demoPool.Remove(currentQuestion);

            feedbackText.text = "Correct!";
            correctAnswerText.text = "";
        }
        else
        {
            // Wrong answer: move this question to the back
            demoPool.Remove(currentQuestion);
            demoPool.Add(currentQuestion);

            feedbackText.text = "Wrong!";
            correctAnswerText.text = "Correct Answer: " + currentQuestion.answer;
        }

        feedbackPanel.SetActive(true);

        // Lock until continue
        foreach (var btn in answerButtons) btn.onClick.RemoveAllListeners();

        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() =>
        {
            feedbackPanel.SetActive(false);
            currentIndex++; // round progress
            ShowNextQuestion();
        });
    }

    IEnumerator Counter(float time)
    {
        yield return new WaitForSeconds(time);
    }

    public class MCQuestion
    {
        public string keywordassociated;
        public string question;
        public string answer;
        public string wronganswer1;
        public string wronganswer2;
        public string wronganswer3;

        public MCQuestion(string keyword, string q, string a, string w1, string w2, string w3)
        {
            keywordassociated = keyword;
            question = q;
            answer = a;
            wronganswer1 = w1;
            wronganswer2 = w2;
            wronganswer3 = w3;
        }
    }
    

}

