// azure AI Text Analytics SDK - provides DocumentSentiment and SentenceSentiment types
using Azure.AI.TextAnalytics;
// NOTE: this should be Azure.AI.Vision.ImageAnalysis for the correct namespace
// but since we're not using Vision types directly in Program.cs, we can remove it
using CustomerReviewAnalysis;
// microsoft configuration library - used to read user secrets and app settings
using Microsoft.Extensions.Configuration;

// build configuration to read Azure AI service credentials from user secrets
// user secrets keep sensitive information like API keys out of source code
// run 'dotnet user-secrets set "AzureAIServices:Endpoint" "your-endpoint"' to set up
//
// NOTE: this program will create JSON files in the project directory:
// - sentiment_analysis_response_YYYYMMDD_HHMMSS.json (sentiment analysis results for text/image/PDF/speech)
// - ocr_analysis_response_YYYYMMDD_HHMMSS.json (OCR text extraction results from images)
// - fallback files if JSON serialization fails
// this program demonstrates Azure AI services: Text Analytics, Computer Vision, Document Intelligence, and Speech Services
// includes both file-based speech analysis (English) and live microphone analysis (English)
IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()  // reads from user secrets store
            .Build();

// create an instance of our ReviewAnalyzer with the Azure AI credentials
ReviewAnalyzer reviewAnalyzer = new ReviewAnalyzer(config);

// sample customer review text for testing sentiment analysis
// this is a positive review that should be detected as positive sentiment
string textReview = @"
 I recently purchased a refurbished MacBook from GadgetSphere and I'm beyond happy with my purchase! 
 The laptop arrived in pristine condition, almost like new. Not only was the price unbeatable, 
 but their customer service was also incredibly helpful throughout the process. 
 Highly recommend GadgetSphere for anyone looking for great deals on electronics!
 ";

// analyze sentiment of the text review using Azure Text Analytics
DocumentSentiment textReviewAnalysis = await reviewAnalyzer.AnalyzeReviewTextAsync(textReview);

// print the detailed AI response to understand what Azure returns
//Console.WriteLine("TEXT REVIEW ANALYSIS:");
//reviewAnalyzer.PrintClientResponse(textReviewAnalysis);

// print the same response in JSON format and save to file
//reviewAnalyzer.PrintClientResponseAsJson(textReviewAnalysis);

// uncomment this to see the formatted sentiment output
// PrintSentiment(textReviewAnalysis);

Console.WriteLine("\n" + new string('=', 80) + "\n");

// analyze sentiment from an image containing handwritten or printed review text
// this combines OCR (text extraction) + sentiment analysis
// parameters: printOcrResults = true shows detailed OCR breakdown, printOcrAsJson = true shows JSON format
DocumentSentiment imageReviewAnalysis = await reviewAnalyzer.AnalyzeReviewFromImage(
    @"C:\Users\AmnaAlwazrah\Downloads\Data\handwritten-review.jpeg", 
    printOcrResults: true, 
    printOcrAsJson: true);

//Console.WriteLine("IMAGE REVIEW ANALYSIS:");
//reviewAnalyzer.PrintClientResponse(imageReviewAnalysis);

// also print the sentiment analysis results in JSON format and save to file
//reviewAnalyzer.PrintClientResponseAsJson(imageReviewAnalysis);

// print the formatted sentiment output for the image review
//PrintSentiment(imageReviewAnalysis);

Console.WriteLine("\n" + new string('=', 80) + "\n");

// analyze sentiment from a PDF document containing review text
// this uses Azure Document Intelligence (formerly Form Recognizer) to extract text from PDF files
// supports multi-page documents and various PDF formats
//Console.WriteLine("PDF REVIEW ANALYSIS:");
//DocumentSentiment pdfReviewAnalysis = await reviewAnalyzer.AnalyzeReviewFromPdf(@"C:\Users\AmnaAlwazrah\Downloads\Data\review-mail.pdf");

// print detailed AI responses for PDF analysis
//reviewAnalyzer.PrintClientResponse(pdfReviewAnalysis);
//reviewAnalyzer.PrintClientResponseAsJson(pdfReviewAnalysis);

// print the formatted sentiment output for the PDF review
//PrintSentiment(pdfReviewAnalysis);

Console.WriteLine("\n" + new string('=', 80) + "\n");

// analyze sentiment from an audio file containing spoken review
// this uses Azure Speech Services to convert speech-to-text, then analyzes sentiment
// supports various audio formats: WAV, MP3, OGG, FLAC, etc.
// NOTE: Make sure the audio file exists at the specified path
// For best results, use WAV format with 16kHz sample rate, 16-bit, mono
Console.WriteLine("SPEECH REVIEW ANALYSIS:");
DocumentSentiment speechReviewAnalysis = await reviewAnalyzer.AnalyzeReviewFromSpeech(@"C:\Users\AmnaAlwazrah\Downloads\Data\spoken-review.wav");

// print detailed AI responses for speech analysis (uncomment to see full details)
//reviewAnalyzer.PrintClientResponse(speechReviewAnalysis);
//reviewAnalyzer.PrintClientResponseAsJson(speechReviewAnalysis);

// print the formatted sentiment output for the speech review
PrintSentiment(speechReviewAnalysis);

Console.WriteLine("\n" + new string('=', 80) + "\n");

// analyze sentiment from live microphone input in English
// this uses Azure Speech Services with real-time microphone capture
// configured for English language recognition (en-US)
// the user will need to speak into their microphone when prompted
Console.WriteLine("ENGLISH MICROPHONE SPEECH ANALYSIS:");
DocumentSentiment microphoneReviewAnalysis = await reviewAnalyzer.AnalyzeReviewFromSpeechFromMicrophone();

// print detailed AI responses for microphone speech analysis (uncomment to see full details)
//reviewAnalyzer.PrintClientResponse(microphoneReviewAnalysis);
//reviewAnalyzer.PrintClientResponseAsJson(microphoneReviewAnalysis);

// print the formatted sentiment output for the microphone speech review
PrintSentiment(microphoneReviewAnalysis);

/// <summary>
/// prints a formatted, human-readable summary of the sentiment analysis results
/// this shows the practical output you'd use in a real application
/// </summary>
/// <param name="result">DocumentSentiment from Azure Text Analytics</param>
static void PrintSentiment(DocumentSentiment result)
{
  Console.WriteLine("=== FORMATTED SENTIMENT SUMMARY ===");
  Console.WriteLine($"Overall sentiment: {result.Sentiment.ToString()}");
  Console.WriteLine($"Confidence: {result.ConfidenceScores.Positive:P1} positive, {result.ConfidenceScores.Negative:P1} negative");
  Console.WriteLine();

  // iterate through each sentence in the review
  foreach (SentenceSentiment sentence in result.Sentences)
  {
    Console.WriteLine($"\tSENTENCE: {sentence.Text}");
    Console.WriteLine($"\tSENTIMENT: {sentence.Sentiment.ToString()}");

    // show opinion mining results (targets and assessments)
    // this identifies what specific things are being talked about and how
    foreach (SentenceOpinion sentenceOpinion in sentence.Opinions)
    {
      Console.WriteLine($"\t\tTARGET: {sentenceOpinion.Target.Text}");
      foreach (var assessment in sentenceOpinion.Assessments)
      {
        Console.WriteLine($"\t\t\tOPINION: {assessment.Text}");
        Console.WriteLine($"\t\t\tSENTIMENT: {assessment.Sentiment.ToString()}");
      }
    }
    Console.WriteLine();
  }
  
  Console.WriteLine("=== END OF SUMMARY ===");
  Console.WriteLine();
}