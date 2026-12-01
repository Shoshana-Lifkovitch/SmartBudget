

using System.Text.Json;
using System.Text;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

public class ScannedInvoiceResult
{
    // השמות האלו חייבים להיות זהים למפתח ב-JSON שה-AI מחזיר בלוג
    public decimal Amount { get; set; }
    public string Date { get; set; }
    public string VendorName { get; set; }
    public string VatId { get; set; }
    public string CategoryName { get; set; }

    public string MatchedCategory { get; set; }


}

public class GoogleAIClient
{

    private readonly string _apiKey;
    private readonly IHttpClientFactory _httpClientFactory;



    public GoogleAIClient(string apiKey, IHttpClientFactory httpClientFactory)
    {
        _apiKey = apiKey;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ScannedInvoiceResult> AnalyzeInvoiceAsync(Stream fileStream, string contentType, string categoryNames)
    {

        if (string.IsNullOrEmpty(_apiKey)) throw new Exception("API Key is missing!");

        var client = _httpClientFactory.CreateClient();
        // עדכון למודל יציב ומהיר
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.1-flash-lite-preview:generateContent?key={_apiKey}";
        using var ms = new MemoryStream();
        await fileStream.CopyToAsync(ms);
        var base64Data = Convert.ToBase64String(ms.ToArray());

        // הפרומפט המאוחד שכולל גם את הקטגוריות
        var prompt = "You are a professional invoice parser. Extract data and return ONLY a JSON object with these EXACT keys:\n" +
                     "1. 'Amount': (decimal) Total amount. IF NOT FOUND, RETURN 0.00\n" +
                      "2. 'Date': (string) In YYYY-MM-DD format.\n" +
                      "3. 'VendorName': (string) Full name of the provider.\n" +
                      "4. 'VatId': (string) The 9-digit business ID (ח.פ). IF NOT FOUND OR IF THE IMAGE IS NOT AN INVOICE, RETURN NULL.\n" + // שינוי
                      "5. 'MatchedCategory': (string) Your best guess for the category (e.g., 'חשמל', 'מזון', 'דלק') BASED ON THE VENDOR. MUST BE IN HEBREW.\n" +
                       $"6. 'CategoryName': (string) Find the closest match from this list: [{categoryNames}]. If absolutely no match is found, return null.\n" +
                       "Important: If the image is NOT an invoice (e.g., a person, an animal, or a random object), return ALL fields as null except for a clear indication. But specifically, VatId MUST be null if it's not a legal invoice.\n" + // תוספת ביטחון
                       "Return ONLY the JSON object, no markdown, no extra text.";

        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("[AI COMBINED PROMPT SENT TO GEMINI]:");
        Console.WriteLine(prompt);
        Console.WriteLine("--------------------------------------------------");

        var requestBody = new
        {
            contents = new[] {
                new { parts = new object[] {
                    new { text = prompt },
                    new { inline_data = new { mime_type = contentType, data = base64Data } }
                }}
            },
            generationConfig = new { response_mime_type = "application/json" }
        };
        Console.WriteLine("Sending request to Gemini AI...");
        var response = await client.PostAsync(url, new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"));
        Console.WriteLine("Response received from Gemini!");

        var responseString = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode) throw new Exception($"Gemini Error: {responseString}");

        var doc = JsonDocument.Parse(responseString);
        var jsonText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

        Console.WriteLine("[AI RESPONSE]: " + jsonText);

        return JsonSerializer.Deserialize<ScannedInvoiceResult>(jsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}








