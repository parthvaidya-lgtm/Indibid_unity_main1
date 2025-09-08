using com.indibid.runner.Core;
using UnityEngine;

namespace com.indibid.runner.UI
{
    public class PauseViewController : ViewController
    {
        protected override void OnInitialized()
        {
            // Custom initialization logic for PauseViewController
        }

        public override void ReceiveData(object data)
        {
            // Handle incoming data specific to PauseViewController
        }

        public void ResumeGame()
        {
            uiManager.CloseViewController(GetType().Name);
            Time.timeScale = 1f;
        }
    }
}
