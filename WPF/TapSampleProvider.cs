using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;
using System;

namespace WPF
{


    public class TapSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider source;
        public Action<float, float> OnSample { get; set; }

        public TapSampleProvider(ISampleProvider source)
        {
            this.source = source;
        }

        public WaveFormat WaveFormat => source.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int read = source.Read(buffer, offset, count);

            for (int i = 0; i < read; i += 2)
            {
                float l = buffer[offset + i];
                float r = (i + 1 < read) ? buffer[offset + i + 1] : l;
                OnSample?.Invoke(l, r);
            }
            return read;
        }
    }

}
