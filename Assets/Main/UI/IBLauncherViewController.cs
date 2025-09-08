using System;
using System.Collections;
using System.Collections.Generic;
using Indibid.Main.Constants;
using Indibid.Main.Events;
using MoreMountains.Tools;
using TMPro;
using UnityEngine;

namespace Indibid.Main.UI
{
    public class IBLauncherViewController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI m_LoadingLabel;
        [SerializeField] private MMProgressBar m_LoadProgressBar;

        private void OnEnable()
        {
            IBEventHandler.RegisterEvent<float>(IBMainEvents.k_OnBundleLoadProgress, OnBundleLoadProgress);
            IBEventHandler.RegisterEvent(IBMainEvents.k_OnBundleLoadComplete, OnBundleLoadComplete);
        }

        private void OnDisable()
        {
            IBEventHandler.UnregisterEvent<float>(IBMainEvents.k_OnBundleLoadProgress, OnBundleLoadProgress);
            IBEventHandler.UnregisterEvent(IBMainEvents.k_OnBundleLoadComplete, OnBundleLoadComplete);
        }

        private void Start()
        {
            m_LoadingLabel.text = "Loading game";
        }

        private void OnBundleLoadProgress(float progress)
        {
            m_LoadProgressBar.UpdateBar01(progress);
        }

        private void OnBundleLoadComplete()
        {
            m_LoadProgressBar.UpdateBar01(1f);
            m_LoadingLabel.text = "Launching game";
        }

        private void OnBundleLoadError(string error)
        {
            
        }
    }
}
