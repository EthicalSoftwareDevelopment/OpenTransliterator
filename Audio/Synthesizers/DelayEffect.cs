using NAudio.Wave;
using System;

namespace ArchaicLinguistics.TheTransliterator.Audio.Synthesizers
{
    public class DelayEffect : ISampleProvider
    {
        private readonly ISampleProvider _sourceProvider;
        private readonly int _delaySamples;
        private readonly float _feedback;
        private readonly float _wetDryMix;
        private readonly float[] _delayBuffer;
        private readonly int _channels;
        private int[] _delayBufferPositions;

        public DelayEffect(ISampleProvider sourceProvider, int delaySamples, float feedback, float wetDryMix)
        {
            _sourceProvider = sourceProvider;
            _channels = sourceProvider.WaveFormat.Channels;
            _delaySamples = Math.Max(1, delaySamples);
            _feedback = Math.Clamp(feedback, 0f, 1f);
            _wetDryMix = Math.Clamp(wetDryMix, 0f, 1f);
            _delayBuffer = new float[_delaySamples * _channels];
            _delayBufferPositions = new int[_channels];
        }

        public WaveFormat WaveFormat => _sourceProvider.WaveFormat;

        public int Read(float[] buffer, int offset, int count)
        {
            int samplesRead = _sourceProvider.Read(buffer, offset, count);
            for (int n = 0; n < samplesRead; n += _channels)
            {
                for (int ch = 0; ch < _channels; ch++)
                {
                    int bufIdx = offset + n + ch;
                    int delayIdx = ch * _delaySamples + _delayBufferPositions[ch];
                    float dry = buffer[bufIdx];
                    float delayed = _delayBuffer[delayIdx];
                    float wet = delayed;
                    // Mix dry and wet
                    buffer[bufIdx] = dry * (1 - _wetDryMix) + wet * _wetDryMix;
                    // Write new value into delay buffer with feedback
                    _delayBuffer[delayIdx] = dry + delayed * _feedback;
                    // Advance delay buffer position for this channel
                    _delayBufferPositions[ch]++;
                    if (_delayBufferPositions[ch] >= _delaySamples)
                        _delayBufferPositions[ch] = 0;
                }
            }
            return samplesRead;
        }
    }
}
