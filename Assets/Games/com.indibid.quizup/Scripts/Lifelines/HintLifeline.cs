namespace com.indibid.quizup
{
    public class HintLifeline : Lifeline
    {
        protected override void UseLifelineInternal()
        {
            Delegate.ToggleHint(true);
        }

        public override void OnNewQuestion()
        {
            Delegate.ToggleHint(false);
            base.OnNewQuestion();
        }
    }
}