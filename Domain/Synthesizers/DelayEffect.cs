using NAudio.Wave;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Synthesizers
{
    public class DelayEffect : ISampleProvider
    {
        private readonly ISampleProvider sourceProvider;
        private readonly int delaySamples;
        private readonly float feedback;
        private readonly float wetDryMix;

        public DelayEffect(ISampleProvider sourceProvider, int delaySamples, float feedback, float wetDryMix)
        {
            this.sourceProvider = sourceProvider;
            this.delaySamples = delaySamples;
            this.feedback = feedback;
            this.wetDryMix = wetDryMix;
        }

        public WaveFormat WaveFormat => sourceProvider.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int bytesRead = sourceProvider.Read(buffer, offset, count);

            for (int i = 0; i < bytesRead; i++)
            {
                float delayedSample = buffer[(offset + i - delaySamples + buffer.Length) % buffer.Length];
                buffer[offset + i] = (buffer[offset + i] * (1 - wetDryMix)) + (delayedSample * wetDryMix);
            }

            return bytesRead;
        }
    }
}
