using System.Collections;
using System.Collections.Generic;
using com.indibid.runner;
using UnityEngine;
namespace com.indibid.runner.Core
{

    [CreateAssetMenu()]
    public class PSControlScheme : ScriptableObject
    {
        [SerializeField] private bool _swipe = true;
        [SerializeField] private bool _keyboard = true;

        public bool swipe => _swipe;
        public bool keyboard => _keyboard;

        public void InitControl(PSControl control)
        {
            if (control is SwipeControl)
            {
                if (_swipe)
                    EnableControl(control);
                else
                    DisableControl(control);
                return;
            }
            else if (control is KeyboardControl)
            {
                if (_keyboard)
                    EnableControl(control);
                else
                    DisableControl(control);
            }
        }

        private void EnableControl(PSControl control)
        {
            control.SetActive(true, false);
        }

        private void DisableControl(PSControl control)
        {
            control.DisableCompletely();
        }
    }
}

