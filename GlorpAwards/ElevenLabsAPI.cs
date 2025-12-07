using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GlorpAwards
{
    public class ElevenLabsAPI
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _voiceId; // e.g. "21m00Tcm4TlvDq8ikWAM" or your custom one
        private readonly string audioPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlorpAwards", "OutputFiles");

        public ElevenLabsAPI(IConfigurationRoot config)
        {
            _voiceId = "9yzdeviXkFddZ4Oz8Mok";
            _apiKey = config["ElevenLabs:ApiKey"];
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.elevenlabs.io/")
            };
            _httpClient.DefaultRequestHeaders.Add("xi-api-key", _apiKey);
        }


        public async Task<string> GenerateSpeechToFileAsync(string title, string text)
        {

            Console.WriteLine("Generating speech ...");

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string audioFile = Path.Combine(audioPath, $"recording_{timestamp}.mp3");

            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text cannot be empty.", nameof(text));

            var body = new
            {
                text = text,
                model_id = "eleven_multilingual_v2",
                voice_settings = new
                {
                    stability = 0.32,
                    similarity_boost = 0.75,
                    style = 0.0,
                    use_speaker_boost = true,
                    voice_speed = 1.0
                }
            };

            var json = JsonSerializer.Serialize(body);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"v1/text-to-speech/{_voiceId}?output_format=mp3_44100_128";

            using var response = await _httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();

            var bytes = await response.Content.ReadAsByteArrayAsync();

            var dir = Path.GetDirectoryName(audioFile);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            await File.WriteAllBytesAsync(audioFile, bytes);

            Console.WriteLine($"Speech generated. Added to path: {audioFile}");


            return audioFile;
        }

    }
}
