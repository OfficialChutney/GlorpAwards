using GlorpAwards;
using Microsoft.Extensions.Configuration;
using Microsoft.Win32;
using NAudio.Wave;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using WPF;


namespace WPF
{

    public partial class MainWindow : Window
    {
        private WaveOutEvent _output;
        private TapSampleProvider _tap;
        private float _currentLevel;
        private DispatcherTimer _uiTimer;

        public static IConfigurationRoot Config { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Config = ConfigBuilder.Build();
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {

            MouthZero.Visibility = Visibility.Collapsed;
            MouthOne.Visibility = Visibility.Collapsed;
            MouthTwo.Visibility = Visibility.Collapsed;
            MouthThree.Visibility = Visibility.Collapsed;
            PromptBox.Visibility = Visibility.Collapsed;


            /*Task.Run(async () =>
            {
                string awardJsonPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlorpAwards", "resources", "awards.json");



                Console.WriteLine("Setting up AudioListener...");

                AudioListener audioListener = new AudioListener();
                Console.WriteLine("Setting up Azure Speech Services...");

                AzureSpeechServices azureSpeechServices = new AzureSpeechServices(Config);
                Console.WriteLine("Setting up OpenAI API...");

                ChatGPTAPI chatGPTAPI = new ChatGPTAPI(Config);

                Console.WriteLine("Setting up Elevenlabs API...");
                ElevenLabsAPI elevenLabs = new ElevenLabsAPI(Config);

                Console.WriteLine("Glorp Bot is online!");

                string awardJson = File.ReadAllText(awardJsonPath);

                JsonDocument awards = JsonDocument.Parse(awardJson);

                int count = 0;
                foreach (JsonElement jsonElement in awards.RootElement.EnumerateArray())
                {
                    string title = jsonElement.GetProperty("award_name").GetString() ?? string.Empty;
                    string awardDescription = jsonElement.GetProperty("award_description").GetString() ?? string.Empty;
                    string personName = jsonElement.GetProperty("person_name").GetString() ?? string.Empty;
                    string personDescription = jsonElement.GetProperty("person_description").GetString() ?? string.Empty;

                    if(string.IsNullOrWhiteSpace(title))
                    {
                        Console.WriteLine($"Skipping award with no title. Registered Title: {title}");
                    }
                    if (string.IsNullOrWhiteSpace(awardDescription))
                    {
                        Console.WriteLine($"Skipping award with no award description. Registered award description: {awardDescription}");
                    }
                    if (string.IsNullOrWhiteSpace(personName))
                    {
                        Console.WriteLine($"Skipping award with no Person Name. Registered Person Name: {personName}");
                    }
                    if (string.IsNullOrWhiteSpace(personDescription))
                    {
                        Console.WriteLine($"Skipping award with no Person description. Registered Person description: {personDescription}");
                    }

                    Console.WriteLine("Press Enter to begin recording and bot load for next award");

                    string command = Console.ReadLine();

                    string audioFilePath = audioListener.RecordSound(title);

                    string transcription = await azureSpeechServices.TranscribeAudio(audioFilePath, title);

                    string chatResponse = await chatGPTAPI.GetChatCompletion(title,
                        awardDescription,
                        personName,
                        personDescription,
                        transcription);

                    Console.WriteLine($"ChatGPT Response: {chatResponse}");

                    string responseAudioPath = await elevenLabs.GenerateSpeechToFileAsync(title, chatResponse);

                    Console.WriteLine("Succeeded! Please press Enter to play the sound");

                    command = Console.ReadLine();

                    Dispatcher.Invoke(() => Start(responseAudioPath, chatResponse));

                }
            });*/

            Start("C:\\Users\\noah8\\Downloads\\recording_20251207_234841.mp3", "TestText");



        }

        public void Start(string path, string text)
        {
            InitUiTimer();
            TryStartAudio(path, text);
        }

        private void LoadAudioAndStart(string path)
        {
            var file = new AudioFileReader(path);

            _tap = new TapSampleProvider(file);
            _tap.OnSample = OnSample;

            _output = new WaveOutEvent();
            _output.Init(_tap);

            _output.PlaybackStopped += (s, e) =>
            {
                // Clean up audio objects
                _uiTimer?.Stop();
                _output.Dispose();
                file.Dispose();

                // Switch to UI thread to mess with controls
                Dispatcher.Invoke(() =>
                {
                    MouthZero.Visibility = Visibility.Collapsed;
                    MouthOne.Visibility = Visibility.Collapsed;
                    MouthTwo.Visibility = Visibility.Collapsed;
                    MouthThree.Visibility = Visibility.Collapsed;
                    PromptBox.Visibility = Visibility.Collapsed;
                });
            };

            _output.Play();
        }


        public void TryStartAudio(string audioPath, string text)
        {

            try
            {
                PromptBox.Visibility = Visibility.Visible;
                PromptBox.Text = text;
                LoadAudioAndStart(audioPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not start audio playback.\n{ex.Message}", "Audio error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnSample(float left, float right)
        {
            float abs = Math.Abs(left);
            _currentLevel = 0.8f * _currentLevel + 0.2f * abs;
        }

        private void InitUiTimer()
        {
            _uiTimer = new DispatcherTimer();
            _uiTimer.Interval = TimeSpan.FromMilliseconds(40);
            _uiTimer.Tick += (s, e) => UpdateMouth(_currentLevel);
            _uiTimer.Start();
        }

        private void UpdateMouth(float level)
        {
            MouthZero.Visibility = Visibility.Collapsed;
            MouthOne.Visibility = Visibility.Collapsed;
            MouthTwo.Visibility = Visibility.Collapsed;
            MouthThree.Visibility = Visibility.Collapsed;

            if (level < 0.02)
                MouthZero.Visibility = Visibility.Visible;
            else if (level < 0.04)
                MouthOne.Visibility = Visibility.Visible;
            else if (level < 0.08)
                MouthTwo.Visibility = Visibility.Visible;
            else
                MouthThree.Visibility = Visibility.Visible;
        }
    }

}


