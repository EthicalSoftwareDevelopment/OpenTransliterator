using System.Speech.Synthesis;

namespace ArchaicLinguistics.TheTransliterator.Audio.Synthesizers
{
    internal class AkkadianPersianSynthesizer
    {
        public static void Synthesize(string text)
        {
            // Try to use a foreign-sounding voice (e.g., Russian, Arabic, or any non-English voice installed)
            // If not available, fallback to the default voice
            string[] preferredCultures = { "ru-RU", "ar-SA", "de-DE", "tr-TR", "fa-IR" }; // Add more as needed
            VoiceGender gender = VoiceGender.Male;
            VoiceAge age = VoiceAge.Adult;

            Task.Run(() =>
            {
                var synthesizer = new SpeechSynthesizer();
                bool voiceSet = false;
                foreach (var culture in preferredCultures)
                {
                    try
                    {
                        synthesizer.SelectVoiceByHints(gender, age, 0, new System.Globalization.CultureInfo(culture));
                        voiceSet = true;
                        break;
                    }
                    catch { /* Ignore and try next */ }
                }
                if (!voiceSet)
                {
                    // Fallback to any installed voice
                    synthesizer.SelectVoiceByHints(gender, age);
                }

                // Build a scary-sounding prompt
                var promptBuilder = new PromptBuilder();
                promptBuilder.StartStyle(new PromptStyle
                {
                    Volume = PromptVolume.Loud,
                    Rate = PromptRate.Slow - 8, // Very slow
                    Emphasis = PromptEmphasis.Strong
                });
                promptBuilder.AppendText(text.ToUpper()); // Uppercase for more intensity
                promptBuilder.EndStyle();

                // Optionally, repeat the phrase with a pause for extra eeriness
                promptBuilder.AppendBreak(new TimeSpan(0, 0, 1));
                promptBuilder.AppendText(text.ToLower());

                synthesizer.Speak(promptBuilder);
            });
        }

        #region Legacy/Experimental Code
        // The following methods are placeholders for future advanced audio effects (e.g., echo, reverb).
        // To implement, add NAudio or a similar library and complete the effect processing logic.
        //public static void SynthesizeWithAppliedEffects(string text) { /* ... */ }
        #endregion
    }
}
