# Customer Review Analysis with Azure AI Services

[![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/download)
[![Azure AI](https://img.shields.io/badge/Azure-AI%20Services-blue.svg)](https://azure.microsoft.com/en-us/products/ai-services)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A comprehensive .NET application that analyzes customer review sentiment using multiple Azure AI services. Supports text, image, PDF, and speech input modalities with real-time processing capabilities.

## 🚀 Features

### Multi-Modal Input Support
- **📝 Direct Text Analysis** - Analyze sentiment from text strings
- **🖼️ Image Text Extraction** - OCR from images (handwritten/printed)
- **📄 PDF Document Processing** - Extract text from PDF documents
- **🎵 Audio File Analysis** - Speech-to-text from audio files
- **🎤 Live Microphone Input** - Real-time speech recognition

### Advanced Analytics
- **Sentiment Analysis** with confidence scores
- **Opinion Mining** - Identify targets and assessments
- **Detailed Response Logging** - JSON output for all AI responses
- **Multi-language Support** - English speech recognition
- **Error Handling** - Robust validation and graceful degradation

### Output Formats
- **Console Display** - Formatted, human-readable results
- **JSON Files** - Complete AI responses saved automatically
- **Detailed Breakdown** - Sentence-level sentiment analysis
- **Debug Information** - Full API response structures

## 🛠️ Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Subscription](https://azure.microsoft.com/free/)
- **Azure AI Services** (Multi-service resource)
- **Microphone** (for live speech analysis)

## 📋 Azure Services Used

| Service | Purpose | SDK Package |
|---------|---------|-------------|
| **Text Analytics** | Sentiment analysis & opinion mining | `Azure.AI.TextAnalytics` |
| **Computer Vision** | OCR from images | `Azure.AI.Vision.ImageAnalysis` |
| **Document Intelligence** | PDF text extraction | `Azure.AI.FormRecognizer` |
| **Speech Services** | Speech-to-text conversion | `Microsoft.CognitiveServices.Speech` |

## ⚙️ Installation

### 1. Clone the Repository
```bash
git clone https://github.com/your-username/customer-review-analysis.git
cd customer-review-analysis
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Configure Azure AI Services

#### Create Azure AI Multi-Service Resource
1. Go to [Azure Portal](https://portal.azure.com)
2. Create a new **Azure AI services** resource
3. Copy the **Endpoint** and **Key**

#### Set User Secrets
```bash
dotnet user-secrets set "AzureAIServices:Endpoint" "https://your-resource.cognitiveservices.azure.com/"
dotnet user-secrets set "AzureAIServices:Key" "your-secret-key"
```

## 🏃‍♂️ Usage

### Quick Start
```bash
dotnet run
```

### Sample Data Setup
Create a `Data` folder with sample files:
```
C:\Users\[Username]\Downloads\Data\
├── handwritten-review.jpeg    # Image with review text
├── review-mail.pdf            # PDF with review content
└── spoken-review.wav          # Audio file with spoken review
```

### Expected Output
The application will process each input type and generate:

```
TEXT REVIEW ANALYSIS:
Overall sentiment: Positive
Confidence: 89.5% positive, 2.1% negative

IMAGE REVIEW ANALYSIS:
=== RAW AZURE COMPUTER VISION CLIENT RESPONSE ===
OCR Results: [extracted text]

PDF REVIEW ANALYSIS:
Document text extracted successfully...

SPEECH REVIEW ANALYSIS:
RECOGNIZED: Text=This product is amazing!

ENGLISH MICROPHONE SPEECH ANALYSIS:
Please speak your review in English into the microphone...
```

## 📁 Project Structure

```
CustomerReviewAnalysis/
├── Program.cs                          # Main application entry point
├── ReviewAnalyzer.cs                   # Core Azure AI integration
├── CustomerReviewAnalysis.csproj       # Project configuration
├── README.md                           # This file
├── appsettings.json                    # Configuration (if needed)
└── Generated Files/
    ├── sentiment_analysis_response_*.json    # AI response data
    └── ocr_analysis_response_*.json          # OCR results
```

## 🔧 Configuration

### Language Settings
Change speech recognition language in `ReviewAnalyzer.cs`:
```csharp
// English variants
speechConfig.SpeechRecognitionLanguage = "en-US";  // US English
speechConfig.SpeechRecognitionLanguage = "en-GB";  // British English
speechConfig.SpeechRecognitionLanguage = "en-AU";  // Australian English

// Other languages
speechConfig.SpeechRecognitionLanguage = "ar-SA";  // Arabic
speechConfig.SpeechRecognitionLanguage = "es-ES";  // Spanish
speechConfig.SpeechRecognitionLanguage = "fr-FR";  // French
```

### Audio File Requirements
**Optimal format for speech recognition:**
- **Format**: WAV (preferred), MP3, OGG, FLAC
- **Sample Rate**: 16kHz or 8kHz
- **Bit Depth**: 16-bit
- **Channels**: Mono (single channel)
- **Duration**: 5-60 seconds

## 🎯 API Reference

### Core Methods

#### `AnalyzeReviewTextAsync(string reviewText)`
Analyzes sentiment of direct text input.
- **Input**: Raw text string
- **Output**: `DocumentSentiment` with confidence scores

#### `AnalyzeReviewFromImage(string imagePath, bool printOcrResults, bool printOcrAsJson)`
Extracts text from images using OCR and analyzes sentiment.
- **Supported formats**: JPG, PNG, BMP, TIFF
- **Capabilities**: Handwritten and printed text

#### `AnalyzeReviewFromPdf(string filePath)`
Processes PDF documents for text extraction and sentiment analysis.
- **Supported formats**: PDF, Word, PowerPoint
- **Multi-page support**: Yes

#### `AnalyzeReviewFromSpeech(string filePath)`
Converts audio files to text and analyzes sentiment.
- **Supported formats**: WAV, MP3, OGG, FLAC, AAC
- **Language**: English (en-US)

#### `AnalyzeReviewFromSpeechFromMicrophone()`
Real-time speech recognition from microphone input.
- **Input**: Live microphone
- **Language**: English (en-US)
- **Auto-detection**: Speech start/stop

### Response Format
```json
{
  "sentiment": "Positive",
  "confidenceScores": {
    "positive": 0.95,
    "neutral": 0.03,
    "negative": 0.02
  },
  "sentences": [
    {
      "text": "This product is amazing!",
      "sentiment": "Positive",
      "opinions": []
    }
  ]
}
```

## 🚨 Troubleshooting

### Common Issues

#### **Authentication Errors**
```
CANCELED: Did you set the speech resource key and endpoint values?
```
**Solution**: Verify your user secrets are set correctly:
```bash
dotnet user-secrets list
```

#### **File Not Found**
```
❌ ERROR: File not found: sample.wav
```
**Solution**: Check file paths and ensure files exist in the specified location.

#### **Microphone Access**
```
Error: No microphone connected or access denied
```
**Solution**: 
- Check microphone is connected and working
- Grant microphone permissions to the application
- Ensure no other application is using the microphone

#### **OCR Quality Issues**
**Solution**:
- Use high-resolution images (300 DPI minimum)
- Ensure good lighting and contrast
- Avoid blurry or skewed images

### Performance Tips
- **Large files**: PDF/Audio files >10MB may take longer to process
- **Internet connection**: All Azure AI calls require internet connectivity
- **Rate limits**: Free tier has monthly transaction limits

## 📊 Example Outputs

### Text Analysis
```
Overall sentiment: Positive
Confidence: 95.2% positive, 1.8% negative

SENTENCE: I love this product!
SENTIMENT: Positive
    TARGET: product
        OPINION: love
        SENTIMENT: Positive
```

### Speech Recognition
```
RECOGNIZED: Text=The delivery was fast and the quality exceeded my expectations
English speech successfully recognized!
Proceeding with sentiment analysis...
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🔗 Resources

- [Azure AI Services Documentation](https://docs.microsoft.com/en-us/azure/cognitive-services/)
- [Azure Text Analytics](https://docs.microsoft.com/en-us/azure/cognitive-services/text-analytics/)
- [Azure Computer Vision](https://docs.microsoft.com/en-us/azure/cognitive-services/computer-vision/)
- [Azure Speech Services](https://docs.microsoft.com/en-us/azure/cognitive-services/speech-service/)
- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)

## 💡 Future Enhancements

- [ ] Web API interface
- [ ] Batch processing capabilities
- [ ] Multi-language sentiment analysis
- [ ] Real-time dashboard
- [ ] Database integration
- [ ] Docker containerization
- [ ] Automated testing suite

## 📞 Support

For support and questions:
- 📧 Create an issue in this repository
- 📚 Check the [Azure AI documentation](https://docs.microsoft.com/en-us/azure/cognitive-services/)
- 💬 Join the [Azure Community](https://techcommunity.microsoft.com/t5/azure/ct-p/Azure)

---

**Built with ❤️ using Azure AI Services and .NET 8**