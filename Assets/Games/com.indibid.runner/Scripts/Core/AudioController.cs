using com.indibid.runner.Events;
using Dreamteck.Forever;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static MoreMountains.Tools.MMSoundManager;
namespace com.indibid.runner.Core
{
    [System.Serializable]
    public class AudioState
    {
        public Sprite StateSprite;
        public MMF_Player StateFeedback;
    }
    public class AudioController : MonoBehaviour
    {
        public AudioState m_SfxOnState = new AudioState();
        public AudioState m_SfxOffState = new AudioState();
        public AudioState m_BgmOnState = new AudioState();
        public AudioState m_BgmOffState = new AudioState();
        public Image m_SfxImage;
        public Image m_BgmImage;
        public GameObject SettingsBar;
        public GameObject PauseOverlay;
        public static bool m_BGMAudio = true;
        public static bool m_SFXAudio = true;

        public AudioMixer audioMixer;
        MMSoundManager mMSoundManager;
        GameManager gameManager;
        LaneRunner laneRunner;

        void Awake()
        {
            mMSoundManager = FindAnyObjectByType<MMSoundManager>();
            gameManager = FindAnyObjectByType<GameManager>();
            laneRunner = FindAnyObjectByType<LaneRunner>();
        }

        public void ToggleAudioBar()
        {
            if (!SettingsBar.activeSelf)
            {
                ActivateToggleForSettings();
            }
            else
            {
                DeactivateToggleForSettings();
            }
        }
        public void ActivateToggleForSettings()
        {
            SettingsBar.SetActive(true);
            PauseOverlay.SetActive(true);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGamePausedByUser);
        }
        public void DeactivateToggleForSettings()
        {
            SettingsBar.SetActive(false);
            PauseOverlay.SetActive(false);
            GSEventHandler.ExecuteEvent(GameEvents.k_OnGameUnpausedByUser);
        }
        public void ToggleSfx()
        {
            m_SFXAudio = !m_SFXAudio;
            if (m_SFXAudio)
                UnmuteSfx();
            else
                MuteSfx();
        }
        public void ToggleBgm()
        {
            m_BGMAudio = !m_BGMAudio;
            if (m_BGMAudio)
                UnmuteBgm();
            else
                MuteBgm();
        }

        public void MuteSfx()
        {
            m_SfxImage.sprite = m_SfxOffState.StateSprite;
            m_SfxOffState.StateFeedback.PlayFeedbacks();
            mMSoundManager.gameObject.SetActive(false);
            laneRunner.GetComponent<AudioSource>().mute = true;
        }
        public void UnmuteSfx()
        {
            m_SfxImage.sprite = m_SfxOnState.StateSprite;
            m_SfxOnState.StateFeedback.PlayFeedbacks();
            mMSoundManager.gameObject.SetActive(true);
            laneRunner.GetComponent<AudioSource>().mute = false;

        }
        public void UnmuteBgm()
        {
            m_BgmImage.sprite = m_BgmOnState.StateSprite;
            m_BgmOnState.StateFeedback.PlayFeedbacks();
            gameManager.GetComponent<AudioSource>().mute = false;
        }
        public void MuteBgm()
        {
            m_BgmImage.sprite = m_BgmOffState.StateSprite;
            // MMSoundManagerTrackEvent.Trigger(MMSoundManagerTrackEventTypes.MuteTrack, MMSoundManagerTracks.Music);
            m_BgmOffState.StateFeedback.PlayFeedbacks();
            gameManager.GetComponent<AudioSource>().mute = true;
        }

    }
}
