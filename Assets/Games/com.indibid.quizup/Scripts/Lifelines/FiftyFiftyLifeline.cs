using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace com.indibid.quizup
{
    [Serializable]
    public class FiftyFiftyLifeline : Lifeline
    {
        [SerializeField] private float m_Duration;
        
        protected override void UseLifelineInternal()
        {
            var options = Delegate.CurrentQuestion.Options.Keys.ToList();
            options.Remove(Delegate.CurrentQuestion.CorrectOption);

            string[] optionsToDeactivate = new string[2];
            for (int i = 0; i < 2; i++)
            {
                var index = Random.Range(0, options.Count);
                optionsToDeactivate[i] = options[index];
                options.Remove(optionsToDeactivate[i]);
            }
            
            Delegate.DeactivateOptions(optionsToDeactivate);
        }
    }
}