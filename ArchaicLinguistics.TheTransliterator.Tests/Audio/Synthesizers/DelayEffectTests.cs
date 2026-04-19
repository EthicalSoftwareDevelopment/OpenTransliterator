using System;
using ArchaicLinguistics.TheTransliterator.Audio.Synthesizers;
using NAudio.Wave;
using Xunit;

namespace ArchaicLinguistics.TheTransliterator.Tests.Audio.Synthesizers
{
    public class DelayEffectTests
    {
        private class TestProvider : ISampleProvider
        {
            private readonly float[] _data;
            private int _pos = 0;
            public TestProvider(float[] data, int channels)
            {
                _data = data;
                WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(44100, channels);
            }
            public WaveFormat WaveFormat { get; }
            public int Read(float[] buffer, int offset, int count)
            {
                int toCopy = Math.Min(count, _data.Length - _pos);
                Array.Copy(_data, _pos, buffer, offset, toCopy);
                _pos += toCopy;
                return toCopy;
            }
        }

        [Fact]
        public void DelayEffect_AppliesDelayAndMix_Mono()
        {
            // Arrange: mono, 10 samples, delay of 3, no feedback, 50% wet/dry
            float[] input = { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            var provider = new TestProvider(input, 1);
            var delay = new DelayEffect(provider, delaySamples: 3, feedback: 0f, wetDryMix: 0.5f);
            float[] output = new float[10];

            // Act
            int read = delay.Read(output, 0, 10);

            // Assert: first 3 samples are only dry, then mix of dry and delayed
            Assert.Equal(0.5f, output[0], 5); // dry only
            Assert.Equal(0, output[1], 5);
            Assert.Equal(0, output[2], 5);
            Assert.Equal(0.5f, output[3], 5); // delayed echo appears
            Assert.Equal(0, output[4], 5);
            Assert.Equal(0, output[5], 5);
        }

        [Fact]
        public void DelayEffect_AppliesDelayAndMix_Stereo()
        {
            // Arrange: stereo, 6 samples (3 frames), delay of 2, no feedback, 50% wet/dry
            float[] input = { 1, 0.5f, 0, 0, 0, 0 };
            var provider = new TestProvider(input, 2);
            var delay = new DelayEffect(provider, delaySamples: 2, feedback: 0f, wetDryMix: 0.5f);
            float[] output = new float[6];

            // Act
            int read = delay.Read(output, 0, 6);

            // Assert: first 2 frames are only dry, then mix of dry and delayed
            Assert.Equal(0.5f, output[0], 5); // L dry only
            Assert.Equal(0.25f, output[1], 5); // R dry only
            Assert.Equal(0, output[2], 5); // L
            Assert.Equal(0, output[3], 5); // R
            Assert.Equal(0.5f, output[4], 5); // L delayed echo
            Assert.Equal(0.25f, output[5], 5); // R delayed echo
        }
    }
}
