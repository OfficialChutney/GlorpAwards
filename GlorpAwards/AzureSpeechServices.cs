using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GlorpAwards
{
    public class AzureSpeechServices
    {
        private readonly SpeechConfig _speechConfig;
        private readonly string transcriptionPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlorpAwards", "Transcripts");


        public AzureSpeechServices(IConfigurationRoot config)
        {
            var _speechKey = config["AzureSpeech:Key"];
            var _speechRegion = config["AzureSpeech:Region"];

            if (string.IsNullOrWhiteSpace(_speechKey))
            {
                throw new Exception("Speechkey is empty!");
            }

            if (string.IsNullOrWhiteSpace(_speechRegion))
            {
                throw new Exception("SpeechRegion is empty!");
            }

            _speechConfig = SpeechConfig.FromSubscription(_speechKey, _speechRegion);
            _speechConfig.SpeechRecognitionLanguage = "da-DK";
            _speechConfig.SpeechSynthesisVoiceName = "da-DK-ChristelNeural";

            Directory.CreateDirectory(transcriptionPath);


        }

        public async Task<string> TranscribeAudio(string audioFilePath, string title)
        {

            Console.WriteLine("Transcribing Audio...");

            using var audioConfig = AudioConfig.FromWavFileInput(audioFilePath);
            using var recognizer = new SpeechRecognizer(_speechConfig, audioConfig);

            var result = await recognizer.RecognizeOnceAsync();

            switch (result.Reason)
            {
                case ResultReason.RecognizedSpeech:


                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

                    string filePath = Path.Combine(transcriptionPath, $"response_{timestamp}.txt");
                    File.WriteAllText(contents: result.Text, path: filePath);
                    return result.Text;

                case ResultReason.NoMatch:
                    Console.WriteLine("No speech could be recognized.");
                    return null;

                case ResultReason.Canceled:
                    var cancellation = CancellationDetails.FromResult(result);
                    throw new Exception($"Canceled: {cancellation.Reason} - {cancellation.ErrorDetails}");

                default:
                    throw new Exception("Reached default... Some weird reason idk.");
            }
        }



    }
}
