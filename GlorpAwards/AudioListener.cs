using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlorpAwards
{
    public class AudioListener
    {

        private readonly string audioPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlorpAwards", "InputFiles");
        private int deviceNumber = 0;

        public AudioListener()
        {

            deviceNumber = Initialize();

        }

        public int Initialize()
        {
            Directory.CreateDirectory(audioPath);
            for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            {
                var caps = WaveInEvent.GetCapabilities(i);
                Console.WriteLine($"{i}: {caps.ProductName}");
            }

            Console.WriteLine("Pick a recording device...");

            int deviceNumber = Console.ReadLine() is string input && int.TryParse(input, out int result) ? result : 0;

            if(deviceNumber < 0 || deviceNumber >= WaveInEvent.DeviceCount)
            {
                return Initialize();
            }

            return deviceNumber;

        }


        public string RecordSound(string title)
        {
            Console.WriteLine("Recording... Press ENTER to stop.");

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string audioFile = Path.Combine(audioPath, $"recording_{timestamp}.wav");


            WaveInEvent waveIn = null;
            WaveFileWriter writer = null;
            var stoppedEvent = new ManualResetEventSlim(false);

            try
            {
                waveIn = new WaveInEvent();
                waveIn.WaveFormat = new WaveFormat(44100, 1); // optional

                writer = new WaveFileWriter(audioFile, waveIn.WaveFormat);

                waveIn.DataAvailable += (s, e) =>
                {
                    // Only write if writer is still valid
                    if (writer != null)
                    {
                        writer.Write(e.Buffer, 0, e.BytesRecorded);
                        writer.Flush();
                    }
                };

                waveIn.RecordingStopped += (s, e) =>
                {
                    // Dispose things *here*, once recording is really stopped
                    writer?.Dispose();
                    writer = null;

                    waveIn.Dispose();
                    stoppedEvent.Set();
                };

                waveIn.StartRecording();

                // Wait for user to stop
                Console.ReadLine();

                // This triggers async stop; RecordingStopped will fire later
                waveIn.StopRecording();

                // Wait until RecordingStopped finished cleanup
                stoppedEvent.Wait();
            }
            finally
            {
                // Safety net in case something went wrong
                writer?.Dispose();
                waveIn?.Dispose();
            }


            Console.WriteLine($"Done recording. Saved at path: {audioFile}");


            if(!File.Exists(audioFile))
            {
                throw new Exception("Audio file was not created.");
            }

            return audioFile;
        }
    }
}
