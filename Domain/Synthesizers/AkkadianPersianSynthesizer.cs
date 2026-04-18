using NAudio.Wave;
using System.Media;
using System.Speech.Synthesis;
using NAudio.CoreAudioApi;

namespace SumeroAkkadian.CuneiformGenerator.Domain.Synthesizers
{
    internal class AkkadianPersianSynthesizer
    {

        public AkkadianPersianSynthesizer()
        {
        }


        public static void Synthesize(string text)
        {

            Task task2 = Task.Run(() =>
            {

                var synthesizer = new SpeechSynthesizer();

                // Set the culture to Persian (Iran)
                synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Child, 0, new System.Globalization.CultureInfo("fa-IR"));

                // Create a PromptBuilder object
                var promptBuilder = new PromptBuilder();

  
                promptBuilder.StartStyle(new PromptStyle { Volume = PromptVolume.ExtraSoft, Rate = PromptRate.Slow - 7, Emphasis = PromptEmphasis.Strong});
                promptBuilder.AppendText(text);
                promptBuilder.EndStyle();

                synthesizer.Speak(promptBuilder);
            });

            Task task = Task.Run(() =>
            {

                var synthesizer = new SpeechSynthesizer();

                // Set the culture to Persian (Iran)
                synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Child, 0, new System.Globalization.CultureInfo("fa-IR"));

                // Create a PromptBuilder object
                var promptBuilder = new PromptBuilder();


                promptBuilder.StartStyle(new PromptStyle { Volume = PromptVolume.ExtraSoft, Rate = PromptRate.Slow - 8, Emphasis = PromptEmphasis.Strong });
                promptBuilder.AppendText(text);
                promptBuilder.EndStyle();

                synthesizer.Speak(promptBuilder);
            });


            Task task3 = Task.Run(() =>
            {

                var synthesizer = new SpeechSynthesizer();

                // Set the culture to Persian (Iran)
                synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Child, 0, new System.Globalization.CultureInfo("fa-IR"));

                // Create a PromptBuilder object
                var promptBuilder = new PromptBuilder();


                promptBuilder.StartStyle(new PromptStyle {Volume = PromptVolume.ExtraSoft,  Rate = PromptRate.Slow - 9, Emphasis = PromptEmphasis.Reduced });
                promptBuilder.AppendText(text);
                promptBuilder.EndStyle();

                synthesizer.Speak(promptBuilder);
            });
        }

        // public static void SynthesizeWithAppliedEffects(string text)
        // {
        //     var synthesizer = new SpeechSynthesizer();
        // 
        //     synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Child, 0, new System.Globalization.CultureInfo("fa-IR"));
        //     var memoryStream = new MemoryStream();
        // 
        //     var waveStream = new RawSourceWaveStream(memoryStream, WaveFormat.CreateIeeeFloatWaveFormat(44100, 1));
        //     synthesizer.SetOutputToWaveStream(waveStream);
        // 
        //     synthesizer.Speak(text);
        // 
        //     memoryStream.Position = 0;
        // 
        //     var waveFileWriter = new WaveFileWriter(memoryStream, waveStream.WaveFormat);
        //     waveFileWriter.WriteData(memoryStream);
        // 
        //     memoryStream.Position = 0;
        // 
        //     SoundPlayer soundPlayer = new SoundPlayer(memoryStream);
        //     soundPlayer.PlaySync();
        // }


        //public static void SynthesizeWithAppliedEffects(string text)
        //{
        //    var synthesizer = new SpeechSynthesizer();
        //
        //    synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Child, 0, new System.Globalization.CultureInfo("fa-IR"));
        //    var memoryStream = new MemoryStream();
        //
        //    var waveStream = new RawSourceWaveStream(memoryStream, WaveFormat.CreateIeeeFloatWaveFormat(44100, 1));
        //    synthesizer.SetOutputToWaveStream(waveStream);
        //
        //    synthesizer.Speak(text);
        //
        //    var delayReverb = new DelayEffect(waveStream.ToSampleProvider(), 1000, 0.5f, 0.5f);
        //
        //
        //    var graph = new WaveFilterGraph();
        //    var echoEffect = new EchoEffect(200, 0.5);
        //    graph.AddFilter(echoEffect);
        //
        //    memoryStream.Position = 0;
        //
        //    var waveFileWriter = new WaveFileWriter(memoryStream, waveStream.WaveFormat);
        //    waveFileWriter.WriteData(memoryStream);
        //
        //    memoryStream.Position = 0;
        //
        //    SoundPlayer soundPlayer = new SoundPlayer(memoryStream);
        //    soundPlayer.PlaySync();
        //}

    }
}
