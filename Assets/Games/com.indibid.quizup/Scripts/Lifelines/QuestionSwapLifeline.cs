using System;

namespace com.indibid.quizup
{
    [Serializable]
    public class QuestionSwapLifeline : Lifeline
    {
        protected override void UseLifelineInternal()
        {
            Delegate.ChangeQuestion();
        }
    }
}