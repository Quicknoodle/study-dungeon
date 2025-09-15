using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

public class UploadToBackend : MonoBehaviour
{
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
                Debug.Log("Backend response: " + result);
            }
            else
            {
                Debug.LogError("Upload failed: " + response.StatusCode);
            }
        }
    }
}