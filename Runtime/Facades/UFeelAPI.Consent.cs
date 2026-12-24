#nullable enable

namespace UFeel
{
    public sealed partial class UFeelAPI
    {
        /// <summary>UFeel opens no camera or microphone before the player consents.</summary>
        public static class Consent
        {
            private const string PreferenceKey = "Consent";

            public static bool IsGiven => UFeelPreferences.GetString(PreferenceKey) == "1";

            /// <summary>Saves the consent and starts UFeel.</summary>
            public static void Give()
            {
                UFeelPreferences.SetString(PreferenceKey, "1");
                StartUFeel();
            }

            /// <summary>Forgets the consent and the remembered players, and stops UFeel. False when the file of the players could not be removed.</summary>
            public static bool Withdraw()
            {
                UFeelPreferences.Remove(PreferenceKey);
                Shutdown();
                return FaceRecognition.Erase();
            }
        }
    }
}
