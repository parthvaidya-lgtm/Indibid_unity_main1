using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.quizup
{
    public class LifelinesManager : MonoBehaviour
    {
        [SerializeReference]
        public List<Lifeline> Lifelines;
    }
}