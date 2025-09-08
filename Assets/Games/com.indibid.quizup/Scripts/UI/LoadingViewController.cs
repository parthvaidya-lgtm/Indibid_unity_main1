using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.quizup;
using com.indibid.quizup.Shared.Events;
using UnityEngine;

namespace com.indibid.quizup
{
    public class LoadingViewController : UIViewController
    {
        public override string ViewID => nameof(LoadingViewController);
        public override bool IsRoot => true;
    }
}
