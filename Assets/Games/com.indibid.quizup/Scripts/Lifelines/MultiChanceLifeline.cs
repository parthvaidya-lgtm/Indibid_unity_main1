using System;
using UnityEngine;

namespace com.indibid.quizup
{
    [Serializable]
    public class MultiChanceLifeline : Lifeline
    {
        [Range(2, 5)]
        [SerializeField] private int m_NumChances = 2;
        
        protected override void UseLifelineInternal()
        {
            
        }
    }
}