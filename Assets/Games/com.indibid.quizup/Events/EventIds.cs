namespace com.indibid.quizup.Shared.Events
{
    public static class EventIds
    {
        public struct UI
        {
            public const string k_OnViewWillShow = "OnViewWillShow";
            public const string k_OnViewDidShow = "OnViewDidShow";
            public const string k_OnViewWillHide = "OnViewWillHide";
            public const string k_OnViewDidHide = "OnViewDidHide";
        }

        public struct Quiz
        {
            public const string k_OnQuestionBankLoaded = "OnQuestionBankLoaded";
            public const string k_OnQuestionResult = "OnOptionSelected";
            public const string k_OnScoreUpdate = "OnScoreUpdate";
            public const string k_OnPauseTimer = "OnPauseTimer";
            public const string k_OnRunTimer = "OnRunTimer";
            public const string k_OnQuizOutOfTime = "OnQuizOutOfTime";
            public const string k_OnStreakUpdate = "OnStreakUpdate";
            public const string k_OnRetryQuiz = "OnRetryQuiz";
        }
    }
}