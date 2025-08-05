// azure AI Text Analytics SDK - used for sentiment analysis of text
using Azure.AI.TextAnalytics;
// azure core library - provides common types like AzureKeyCredential for authentication
using Azure;
// microsoft configuration library - used to read app settings and secrets
using Microsoft.Extensions.Configuration;
// azure AI Computer Vision SDK - used for optical character recognition (OCR) from images
using Azure.AI.Vision.ImageAnalysis;
// azure AI Document Intelligence SDK - used for analyzing PDF and other document formats
using Azure.AI.FormRecognizer.DocumentAnalysis;
// system LINQ library - provides extension methods like ToArray() for collections
using System.Linq;
// system JSON library - used for serializing objects to JSON format
using System.Text.Json;
// system Text library - provides StringBuilder for efficient string building
using System.Text;
// azure Cognitive Services Speech SDK - used for speech-to-text conversion
using Microsoft.CognitiveServices.Speech;
// azure Cognitive Services Speech Audio - used for audio input configuration
using Microsoft.CognitiveServices.Speech.Audio;


namespace CustomerReviewAnalysis;

/// <summary>
/// reviewAnalyzer class handles sentiment analysis of customer reviews
/// it can analyze both text reviews and extract text from image reviews using Azure AI services
/// </summary>
public class ReviewAnalyzer
{
  // azure AI services endpoint URL - this is the URL where your Azure AI resource is hosted
  private string endpoint;
  
  // azure AI services authentication key - this is your secret key to access the Azure AI services
  private string key;

  /// <summary>
  /// constructor initializes the ReviewAnalyzer with Azure AI service credentials
  /// </summary>
  /// <param name="config">configuration object containing Azure AI service endpoint and key</param>
  public ReviewAnalyzer(IConfiguration config)
  {
    // retrieve the Azure AI services endpoint URL from configuration (appsettings.json or user secrets)
    endpoint = config["AzureAIServices:Endpoint"]!;
    
    // retrieve the Azure AI services authentication key from configuration
    // the ! operator tells the compiler we're confident this value is not null
    key = config["AzureAIServices:Key"]!;
  }

  /// <summary>
  /// analyzes the sentiment of a text review using Azure Text Analytics
  /// </summary>
  /// <param name="reviewText">the customer review text to analyze</param>
  /// <returns>DocumentSentiment object containing sentiment analysis results</returns>
  public async Task<DocumentSentiment> AnalyzeReviewTextAsync(string reviewText)
  {
    // create a Text Analytics client using the endpoint URL and authentication key
    // this client will communicate with Azure's Text Analytics service
    var client = new TextAnalyticsClient(new Uri(endpoint), new AzureKeyCredential(key));

    // call Azure Text Analytics to analyze sentiment of the review text
    // IncludeOpinionMining = true enables detailed analysis of opinions about specific targets
    // for example: "The camera quality is excellent but the battery life is poor"
    // it will identify "camera quality" and "battery life" as targets with their respective sentiments
    var response = await client.AnalyzeSentimentAsync(reviewText, options: new AnalyzeSentimentOptions() 
    { 
      IncludeOpinionMining = true 
    });
    
    // extract the sentiment analysis result from the response
    // DocumentSentiment contains overall sentiment, confidence scores, and sentence-level analysis
    DocumentSentiment documentSentiment = response.Value;

    return documentSentiment;
  }

  /// <summary>
  /// extracts text from an image containing a review and analyzes its sentiment
  /// this method combines OCR (Optical Character Recognition) with sentiment analysis
  /// </summary>
  /// <param name="imagePath">path to the image file containing the review text</param>
  /// <param name="printOcrResults">whether to print the raw OCR results for debugging</param>
  /// <param name="printOcrAsJson">whether to print the OCR results in JSON format</param>
  /// <returns>DocumentSentiment object containing sentiment analysis of the extracted text</returns>
  public async Task<DocumentSentiment> AnalyzeReviewFromImage(string imagePath, bool printOcrResults = false, bool printOcrAsJson = false)
  {
    // create an Image Analysis client using the same endpoint and key as Text Analytics
    // Azure AI services often share the same endpoint for multiple capabilities
    var client = new ImageAnalysisClient(new Uri(endpoint), new AzureKeyCredential(key));

    // open the image file as a stream for reading
    // using statement ensures the file stream is properly closed after use
    using var stream = File.OpenRead(imagePath);

    // convert the image stream to BinaryData format required by the Azure AI Vision API
    BinaryData fileBinary = await BinaryData.FromStreamAsync(stream);

    // call Azure Computer Vision to perform OCR (Optical Character Recognition) on the image
    // VisualFeatures.Read tells the service to extract text from the image
    // this can handle both printed and handwritten text
    ImageAnalysisResult imageAnalysisResult = await client.AnalyzeAsync(fileBinary, VisualFeatures.Read);

    // optionally print the raw OCR results for debugging and learning
    if (printOcrResults)
    {
     // PrintImageAnalysisClientResponse(imageAnalysisResult);
    }
    
    // optionally print the OCR results in JSON format
    if (printOcrAsJson)
    {
     // PrintImageAnalysisClientResponseAsJson(imageAnalysisResult);
    }

    // create a list to collect all extracted text lines
    var extractedText = new List<string>();

    // iterate through all text blocks found in the image
    // images are organized as: Document -> Blocks -> Lines -> Words
    foreach (var block in imageAnalysisResult.Read.Blocks)
    {
      // iterate through all lines within each block
      foreach (var line in block.Lines)
      {
        // add each line of text to our collection
        extractedText.Add(line.Text);
      }
    }
    
    // combine all extracted text lines into a single review string
    // join with newlines to preserve the original text structure
    var reviewText = string.Join("\n", extractedText);

    // now analyze the extracted text using our text sentiment analysis method
    return await AnalyzeReviewTextAsync(reviewText);
  }

  /// <summary>
  /// extracts text from a PDF document containing a review and analyzes its sentiment
  /// this method uses Azure Document Intelligence to process PDF files and extract text
  /// </summary>
  /// <param name="filePath">path to the PDF file containing the review text</param>
  /// <returns>DocumentSentiment object containing sentiment analysis of the extracted text</returns>
  public async Task<DocumentSentiment> AnalyzeReviewFromPdf(string filePath)
  {
    // create a Document Analysis client using Azure Document Intelligence (formerly Form Recognizer)
    // this service can process various document formats including PDF, Word, PowerPoint, etc.
    var client = new DocumentAnalysisClient(new Uri(endpoint), new AzureKeyCredential(key));

    // open the PDF file as a stream for reading
    // using statement ensures the file stream is properly closed after use
    using var stream = File.OpenRead(filePath);

    // call Azure Document Intelligence to analyze the PDF document
    // "prebuilt-read" is a pre-trained model that extracts text from documents
    // WaitUntil.Completed means we wait for the analysis to finish before proceeding
    var result = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-read", stream);

    // create a StringBuilder to efficiently combine text from multiple pages
    var extractedText = new StringBuilder();
    
    // iterate through all pages in the PDF document
    foreach (var page in result.Value.Pages)
    {
      // iterate through all lines of text found on each page
      foreach (var line in page.Lines)
      {
        // add each line of text to our combined text with a line break
        // this preserves the document structure while creating a single text block
        extractedText.AppendLine(line.Content);
      }
    }
    
    // now analyze the extracted text using our text sentiment analysis method
    // convert StringBuilder to string for sentiment analysis
    return await AnalyzeReviewTextAsync(extractedText.ToString());
  }

  /// <summary>
  /// prints the raw AI client response for debugging and learning purposes
  /// this helps understand the complete structure of Azure AI service responses
  /// </summary>
  /// <param name="result">the DocumentSentiment result from Azure Text Analytics</param>
  public void PrintClientResponse(DocumentSentiment result)
  {
    Console.WriteLine("=== RAW AZURE AI CLIENT RESPONSE ===");
    Console.WriteLine();
    
    // print the complete response object structure
    // note: DocumentSentiment doesn't have an Id property in this version
    Console.WriteLine($"Response Type: {result.GetType().Name}");
    Console.WriteLine($"Overall Sentiment: {result.Sentiment}");
    Console.WriteLine($"Positive Confidence: {result.ConfidenceScores.Positive:F3}");
    Console.WriteLine($"Neutral Confidence: {result.ConfidenceScores.Neutral:F3}");
    Console.WriteLine($"Negative Confidence: {result.ConfidenceScores.Negative:F3}");
    Console.WriteLine();
    
    Console.WriteLine($"Total Sentences Analyzed: {result.Sentences.Count}");
    Console.WriteLine();
    
    // print detailed information for each sentence
    // convert to array since IReadOnlyCollection doesn't support indexing
    var sentences = result.Sentences.ToArray();
    for (int i = 0; i < sentences.Length; i++)
    {
      var sentence = sentences[i];
      Console.WriteLine($"--- Sentence {i + 1} ---");
      Console.WriteLine($"Text: {sentence.Text}");
      Console.WriteLine($"Sentiment: {sentence.Sentiment}");
      Console.WriteLine($"Confidence - Positive: {sentence.ConfidenceScores.Positive:F3}, Neutral: {sentence.ConfidenceScores.Neutral:F3}, Negative: {sentence.ConfidenceScores.Negative:F3}");
      Console.WriteLine($"Offset: {sentence.Offset}, Length: {sentence.Length}");
      
      // print opinion mining results if available
      if (sentence.Opinions.Count > 0)
      {
        Console.WriteLine($"Opinions Found: {sentence.Opinions.Count}");
        foreach (var opinion in sentence.Opinions)
        {
          Console.WriteLine($"  Target: '{opinion.Target.Text}' (Sentiment: {opinion.Target.Sentiment})");
          foreach (var assessment in opinion.Assessments)
          {
            Console.WriteLine($"    Assessment: '{assessment.Text}' (Sentiment: {assessment.Sentiment}, Confidence: {assessment.ConfidenceScores.Positive:F3})");
          }
        }
      }
      Console.WriteLine();
    }
    
    Console.WriteLine("=== END OF RAW RESPONSE ===");
    Console.WriteLine();
    Console.WriteLine();
  }

  /// <summary>
  /// prints the raw OCR client response from Azure Computer Vision
  /// this shows what text was extracted from the image before sentiment analysis
  /// </summary>
  /// <param name="result">the ImageAnalysisResult from Azure Computer Vision</param>
  public void PrintImageAnalysisClientResponse(ImageAnalysisResult result)
  {
    Console.WriteLine("=== RAW AZURE COMPUTER VISION CLIENT RESPONSE ===");
    Console.WriteLine();
    
    // print metadata about the image analysis
    Console.WriteLine($"Model Version: {result.ModelVersion}");
    Console.WriteLine($"Metadata - Width: {result.Metadata.Width}, Height: {result.Metadata.Height}");
    Console.WriteLine();
    
    // check if OCR results are available
    if (result.Read != null)
    {
      Console.WriteLine("=== OCR (TEXT EXTRACTION) RESULTS ===");
      Console.WriteLine($"Total Text Blocks Found: {result.Read.Blocks.Count}");
      Console.WriteLine();
      
      // iterate through all text blocks found in the image
      for (int blockIndex = 0; blockIndex < result.Read.Blocks.Count; blockIndex++)
      {
        var block = result.Read.Blocks[blockIndex];
        Console.WriteLine($"--- Block {blockIndex + 1} ---");
        Console.WriteLine($"Lines in this block: {block.Lines.Count}");
        
        // iterate through all lines in this block
        for (int lineIndex = 0; lineIndex < block.Lines.Count; lineIndex++)
        {
          var line = block.Lines[lineIndex];
         // Console.WriteLine($"  Line {lineIndex + 1}: \"{line.Text}\"");
          
          // show bounding polygon coordinates for the line
          //Console.WriteLine($"    Bounding Box: [{string.Join(", ", line.BoundingPolygon.Select(p => $"({p.X},{p.Y})"))}]");
          
          // show individual words if available
        //  Console.WriteLine($"    Words in line: {line.Words.Count}");
          foreach (var word in line.Words)
          {
           // Console.WriteLine($"      Word: \"{word.Text}\" (Confidence: {word.Confidence:F3})");
          }
        }
        Console.WriteLine();
      }
      
      // show all extracted text combined
      var allExtractedText = new List<string>();
      foreach (var block in result.Read.Blocks)
      {
        foreach (var line in block.Lines)
        {
          allExtractedText.Add(line.Text);
        }
      }
      
      Console.WriteLine("=== COMBINED EXTRACTED TEXT ===");
      Console.WriteLine($"\"{string.Join("\\n", allExtractedText)}\"");
      Console.WriteLine();
    }
    else
    {
      Console.WriteLine("No OCR results found in the response.");
      Console.WriteLine();
    }
    
    Console.WriteLine("=== END OF COMPUTER VISION RESPONSE ===");
    Console.WriteLine();
    Console.WriteLine();
  }

  /// <summary>
  /// prints the DocumentSentiment response as JSON formatted text and saves it to a file
  /// this shows the complete raw response structure in JSON format
  /// </summary>
  /// <param name="result">the DocumentSentiment result from Azure Text Analytics</param>
  /// <param name="saveToFile">whether to save the JSON response to a file (default: true)</param>
  public void PrintClientResponseAsJson(DocumentSentiment result, bool saveToFile = true)
  {
    Console.WriteLine("=== AZURE TEXT ANALYTICS CLIENT RESPONSE (JSON FORMAT) ===");
    Console.WriteLine();
    
    try
    {
      // create JSON serializer options for pretty-printing
      var options = new JsonSerializerOptions
      {
        WriteIndented = true,  // makes JSON readable with proper indentation
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase  // uses camelCase for properties
      };
      
      // serialize the DocumentSentiment object to JSON string
      string jsonString = JsonSerializer.Serialize(result, options);
      
      // print the JSON formatted response to console
      Console.WriteLine(jsonString);
      
      // save the JSON response to a file if requested
      if (saveToFile)
      {
        string fileName = $"sentiment_analysis_response_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        File.WriteAllText(fileName, jsonString);
        Console.WriteLine($"JSON response saved to file: {fileName}");
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error serializing to JSON: {ex.Message}");
      // fallback to ToString() if JSON serialization fails
      Console.WriteLine($"Fallback - Object toString(): {result.ToString()}");
      
      // try to save fallback data to file if requested
      if (saveToFile)
      {
        try
        {
          string fallbackFileName = $"sentiment_analysis_fallback_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
          File.WriteAllText(fallbackFileName, $"Error: {ex.Message}\nFallback Data: {result.ToString()}");
          Console.WriteLine($"Fallback data saved to file: {fallbackFileName}");
        }
        catch (Exception fileEx)
        {
          Console.WriteLine($"Error saving fallback data to file: {fileEx.Message}");
        }
      }
    }
    
    Console.WriteLine();
    Console.WriteLine("=== END OF JSON RESPONSE ===");
    Console.WriteLine();
    Console.WriteLine();
  }

  /// <summary>
  /// prints the ImageAnalysisResult response as JSON formatted text and saves it to a file
  /// this shows the complete raw OCR response structure in JSON format
  /// </summary>
  /// <param name="result">the ImageAnalysisResult from Azure Computer Vision</param>
  /// <param name="saveToFile">whether to save the JSON response to a file (default: true)</param>
  public void PrintImageAnalysisClientResponseAsJson(ImageAnalysisResult result, bool saveToFile = true)
  {
    Console.WriteLine("=== AZURE COMPUTER VISION CLIENT RESPONSE (JSON FORMAT) ===");
    Console.WriteLine();
    
    try
    {
      // create JSON serializer options for pretty-printing
      var options = new JsonSerializerOptions
      {
        WriteIndented = true,  // makes JSON readable with proper indentation
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase  // uses camelCase for properties
      };
      
      // serialize the ImageAnalysisResult object to JSON string
      string jsonString = JsonSerializer.Serialize(result, options);
      
      // print the JSON formatted response to console
      Console.WriteLine(jsonString);
      
      // save the JSON response to a file if requested
      if (saveToFile)
      {
        string fileName = $"ocr_analysis_response_{DateTime.Now:yyyyMMdd_HHmmss}.json";
        File.WriteAllText(fileName, jsonString);
        Console.WriteLine($"JSON response saved to file: {fileName}");
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error serializing to JSON: {ex.Message}");
      // fallback to ToString() if JSON serialization fails
      Console.WriteLine($"Fallback - Object toString(): {result.ToString()}");
      
      // try to save fallback data to file if requested
      if (saveToFile)
      {
        try
        {
          string fallbackFileName = $"ocr_analysis_fallback_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
          File.WriteAllText(fallbackFileName, $"Error: {ex.Message}\nFallback Data: {result.ToString()}");
          Console.WriteLine($"Fallback data saved to file: {fallbackFileName}");
        }
        catch (Exception fileEx)
        {
          Console.WriteLine($"Error saving fallback data to file: {fileEx.Message}");
        }
      }
    }
    
    Console.WriteLine();
    Console.WriteLine("=== END OF JSON RESPONSE ===");
    Console.WriteLine();
    Console.WriteLine();
  }

  /// <summary>
  /// converts speech from an audio file to text and analyzes its sentiment
  /// this method uses Azure Speech Services to perform speech-to-text conversion
  /// follows the standard Azure Speech SDK implementation pattern
  /// </summary>
  /// <param name="filePath">path to the audio file containing the spoken review (.wav format)</param>
  /// <returns>DocumentSentiment object containing sentiment analysis of the transcribed speech</returns>
  public async Task<DocumentSentiment> AnalyzeReviewFromSpeech(string filePath)
  {
    // validate the audio file before proceeding
    if (!ValidateAudioFile(filePath))
    {
      Console.WriteLine("Audio file validation failed. Analyzing empty text for sentiment.");
      return await AnalyzeReviewTextAsync("");
    }

    try
    {
      // create speech configuration using Azure Speech service key and endpoint
      // note: Azure Speech SDK requires FromEndpoint(Uri endpoint, string subscriptionKey)
      // this differs from some examples that show FromEndpoint(key, endpoint) due to SDK version differences
      // alternative approach: SpeechConfig.FromSubscription(key, region) if using region instead of custom endpoint
      var speechConfig = SpeechConfig.FromEndpoint(new Uri(endpoint), key);
      
      // set the language for speech recognition
      // you can change this to other languages like "ar-SA" for Arabic, "es-ES" for Spanish, etc.
      speechConfig.SpeechRecognitionLanguage = "en-US";

      Console.WriteLine($"Analyzing speech from file: {Path.GetFileName(filePath)}");
      Console.WriteLine($"File size: {new FileInfo(filePath).Length / 1024.0:F1} KB");
      Console.WriteLine("Starting speech recognition...");

      // configure audio input to read from the specified audio file
      // Azure Speech service supports various audio formats: WAV, MP3, OGG, etc.
      using var audioConfig = AudioConfig.FromWavFileInput(filePath);
      
      // create speech recognizer with the speech configuration and audio input
      using var speechRecognizer = new SpeechRecognizer(speechConfig, audioConfig);

      // perform speech-to-text conversion
      // RecognizeOnceAsync processes the entire audio file and returns the recognized text
      var speechRecognitionResult = await speechRecognizer.RecognizeOnceAsync();
      
      // output recognition results using the standard pattern
      OutputSpeechRecognitionResult(speechRecognitionResult);

      // analyze the recognized text for sentiment if speech was successfully recognized
      if (speechRecognitionResult.Reason == ResultReason.RecognizedSpeech)
      {
        Console.WriteLine("Proceeding with sentiment analysis...");
        return await AnalyzeReviewTextAsync(speechRecognitionResult.Text);
      }
      else
      {
        // handle cases where speech was not recognized or there was an error
        Console.WriteLine("Speech recognition did not succeed. Analyzing empty text for sentiment.");
        return await AnalyzeReviewTextAsync("");
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error during speech recognition: {ex.Message}");
      Console.WriteLine("This might be due to:");
      Console.WriteLine("- Unsupported audio format (try converting to WAV with 16kHz, 16-bit, mono)");
      Console.WriteLine("- File corruption or inaccessible file");
      Console.WriteLine("- Azure Speech service configuration issues");
      Console.WriteLine();
      Console.WriteLine("Analyzing empty text for sentiment instead.");
      return await AnalyzeReviewTextAsync("");
    }
  }

  /// <summary>
  /// validates the audio file before processing
  /// checks file existence, format, and accessibility
  /// </summary>
  /// <param name="filePath">path to the audio file to validate</param>
  /// <returns>true if the file is valid for processing, false otherwise</returns>
  private bool ValidateAudioFile(string filePath)
  {
    Console.WriteLine("=== AUDIO FILE VALIDATION ===");
    
    // check if file exists
    if (!File.Exists(filePath))
    {
      Console.WriteLine($"❌ ERROR: File not found: {filePath}");
      Console.WriteLine("Please check the file path and ensure the file exists.");
      return false;
    }
    
    Console.WriteLine($"✅ File exists: {Path.GetFileName(filePath)}");
    
    // check file size
    var fileInfo = new FileInfo(filePath);
    if (fileInfo.Length == 0)
    {
      Console.WriteLine("❌ ERROR: File is empty (0 bytes)");
      return false;
    }
    
    Console.WriteLine($"✅ File size: {fileInfo.Length:N0} bytes ({fileInfo.Length / 1024.0:F1} KB)");
    
    // check file extension
    var extension = Path.GetExtension(filePath).ToLowerInvariant();
    var supportedExtensions = new[] { ".wav", ".mp3", ".ogg", ".flac", ".aac", ".m4a" };
    
    if (!supportedExtensions.Contains(extension))
    {
      Console.WriteLine($"⚠️  WARNING: File extension '{extension}' might not be supported.");
      Console.WriteLine($"Supported formats: {string.Join(", ", supportedExtensions)}");
      Console.WriteLine("Proceeding anyway - Azure Speech SDK will determine compatibility.");
    }
    else
    {
      Console.WriteLine($"✅ File format: {extension.ToUpper()} (supported)");
    }
    
    // check file accessibility
    try
    {
      using var fileStream = File.OpenRead(filePath);
      var buffer = new byte[1024];
      fileStream.Read(buffer, 0, buffer.Length);
      Console.WriteLine("✅ File is accessible and readable");
    }
    catch (Exception ex)
    {
      Console.WriteLine($"❌ ERROR: Cannot read file: {ex.Message}");
      Console.WriteLine("The file might be in use by another application or have permission issues.");
      return false;
    }
    
    Console.WriteLine("=== VALIDATION COMPLETE ===");
    Console.WriteLine();
    return true;
  }

  /// <summary>
  /// converts speech from microphone input to text and analyzes its sentiment
  /// this method uses Azure Speech Services with live microphone input
  /// configured for English language recognition
  /// </summary>
  /// <returns>DocumentSentiment object containing sentiment analysis of the transcribed speech</returns>
  public async Task<DocumentSentiment> AnalyzeReviewFromSpeechFromMicrophone()
  {
    try
    {
      // create speech configuration using Azure Speech service key and endpoint
      var speechConfig = SpeechConfig.FromEndpoint(new Uri(endpoint), key);
      
      // set the language for English speech recognition
      // "en-US" for US English, you can also use "en-GB" for British, "en-AU" for Australian, etc.
      speechConfig.SpeechRecognitionLanguage = "en-US";

      Console.WriteLine("=== ENGLISH MICROPHONE SPEECH ANALYSIS ===");
      Console.WriteLine("Language: English (en-US)");
      Console.WriteLine("Please speak your review in English into the microphone...");
      Console.WriteLine("Speak clearly and wait for automatic detection when you finish.");
      Console.WriteLine();

      // configure audio input from the default microphone
      using var audioConfig = AudioConfig.FromDefaultMicrophoneInput();
      
      // create speech recognizer with the speech configuration and microphone input
      using var speechRecognizer = new SpeechRecognizer(speechConfig, audioConfig);

      // perform speech-to-text conversion from microphone
      // RecognizeOnceAsync will automatically detect when speech starts and stops
      var speechRecognitionResult = await speechRecognizer.RecognizeOnceAsync();
      
      // output recognition results using the standard pattern
      OutputSpeechRecognitionResult(speechRecognitionResult);

      // analyze the recognized text for sentiment if speech was successfully recognized
      if (speechRecognitionResult.Reason == ResultReason.RecognizedSpeech)
      {
        Console.WriteLine("English speech successfully recognized!");
        Console.WriteLine("Proceeding with sentiment analysis...");
        return await AnalyzeReviewTextAsync(speechRecognitionResult.Text);
      }
      else
      {
        // handle cases where speech was not recognized or there was an error
        Console.WriteLine("English speech recognition did not succeed. Analyzing empty text for sentiment.");
        return await AnalyzeReviewTextAsync("");
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine($"Error during English microphone speech recognition: {ex.Message}");
      Console.WriteLine("This might be due to:");
      Console.WriteLine("- No microphone connected or microphone access denied");
      Console.WriteLine("- Azure Speech service configuration issues");
      Console.WriteLine("- Network connectivity problems");
      Console.WriteLine("- Microphone is being used by another application");
      Console.WriteLine();
      Console.WriteLine("Analyzing empty text for sentiment instead.");
      return await AnalyzeReviewTextAsync("");
    }
  }

  /// <summary>
  /// outputs information about the speech recognition result
  /// follows the standard Azure Speech SDK implementation pattern
  /// </summary>
  /// <param name="speechRecognitionResult">the result from Azure Speech service</param>
  private void OutputSpeechRecognitionResult(SpeechRecognitionResult speechRecognitionResult)
  {
    switch (speechRecognitionResult.Reason)
    {
      case ResultReason.RecognizedSpeech:
        Console.WriteLine($"RECOGNIZED: Text={speechRecognitionResult.Text}");
        break;
        
      case ResultReason.NoMatch:
        Console.WriteLine($"NOMATCH: Speech could not be recognized.");
        break;
        
      case ResultReason.Canceled:
        var cancellation = CancellationDetails.FromResult(speechRecognitionResult);
        Console.WriteLine($"CANCELED: Reason={cancellation.Reason}");

        if (cancellation.Reason == CancellationReason.Error)
        {
          Console.WriteLine($"CANCELED: ErrorCode={cancellation.ErrorCode}");
          Console.WriteLine($"CANCELED: ErrorDetails={cancellation.ErrorDetails}");
          Console.WriteLine($"CANCELED: Did you set the speech resource key and endpoint values?");
        }
        break;
    }
  }

}