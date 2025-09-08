using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.quizup
{
    public abstract class UIPopupViewController : UIViewController
    {
        public override bool IsPopup => true;
    }
}
