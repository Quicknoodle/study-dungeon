using UnityEngine;
using UnityEngine.UI;
using Firebase.Storage;
using System.IO;
using System.Net.Http;
using System;
using System.Threading.Tasks;
using SFB; // StandaloneFileBrowser (third-party library)
using Firebase.Firestore;

public class UploadDocuments : MonoBehaviour
{
    [Header("UI To Hide After Upload")]
    public GameObject[] uiToHide; // Drag components (panels, buttons, etc.) from Canvas here in Inspector

    public Button uploadButton;
    public string userId;
    private FirebaseStorage storage;
    FirebaseFirestore db;
    public QuizManagerTMP questionManager; // drag & drop in Inspector

    public string fileName;
    private void HideUIAfterUpload()
    {
        foreach (var go in uiToHide)
        {
            if (go != null)
                go.SetActive(false);
        }
    }

    void Awake()
    {
        db = FirebaseFirestore.DefaultInstance;
    }
    
    void Start()
    {
        // Init Firebase Storage
        storage = FirebaseStorage.DefaultInstance;

        // Hook up button
        uploadButton.onClick.AddListener(OnUploadClick);
    }

    async void OnUploadClick()
    {
        // Open file picker (StandaloneFileBrowser)
        var paths = StandaloneFileBrowser.OpenFilePanel("Select a file", "", "", false);

        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
        {
            string filePath = paths[0];
            Debug.Log("Selected file: " + filePath);
            // Before calling UploadFile(filePath):
            fileName = Path.GetFileName(filePath);
            bool alreadyUploaded = await CheckIfFileAlreadyUploaded(userId, fileName);

            if (alreadyUploaded)
            {
                Debug.LogWarning("Skipping upload, file already exists in Firestore.");
                return;
            }

            await UploadFile(filePath);
            HideUIAfterUpload();
            questionManager.InitDemoRun(15);
            questionManager.ShowQuizScreen();
            questionManager.GenerateQuestion(5);
        }
    }

    // ✅ Check Firestore before upload
    public async Task<bool> CheckIfFileAlreadyUploaded(string userId, string fileName)
    {
        var docRef = db.Collection("users").Document(userId).Collection("studyBanks").Document(fileName);
        var snapshot = await docRef.GetSnapshotAsync();

        if (snapshot.Exists)
        {
            Debug.Log($"❌ File '{fileName}' already uploaded for user {userId}.");
            return true;
        }
        else
        {
            Debug.Log($"✅ File '{fileName}' not found, safe to upload.");
            return false;
        }
    }
    public string GetFileName()
    {
        return fileName;
    }
    public async Task UploadFile(string filePath)
    {
        using (var client = new HttpClient())
        {
            var form = new MultipartFormDataContent();
            var fileBytes = File.ReadAllBytes(filePath);
            form.Add(new ByteArrayContent(fileBytes), "file", Path.GetFileName(filePath));

            // your backend endpoint (Flask/FastAPI)
            var response = await client.PostAsync("http://127.0.0.1:8000/upload", form);

            if (response.IsSuccessStatusCode)
            {
                string result = await response.Content.ReadAsStringAsync();
                Debug.Log("Upload Success, Backend response: " + result);
            }
            else
            {
                Debug.LogError("Upload failed: " + response.StatusCode);
            }
        }
    }
}
