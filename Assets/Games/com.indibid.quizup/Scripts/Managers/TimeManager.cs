using System;
using System.Collections;
using System.Collections.Generic;
using IndibidSdk.Runtime.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace com.indibid.quizup
{
    public class QuizTimer
    {
        public string Id { get; set; }
        public float Duration { get; set; }
        public float ElapsedTime { get; set; }
        public float LastTickTime { get; set; }
        public float Tick { get; set; }
        public int Ticks { get; set; }
        public float TimerLowThreshold { get; set; }
        public bool TimeLowWarningSent { get; set; }
        public bool RunTimer { get; set; }

        public float TimeRemaining => Duration - ElapsedTime;

        public UnityAction<QuizTimer> OnTimerTick;
        public UnityAction<QuizTimer> OnTimerEveryUpdate;
        public UnityAction<QuizTimer> OnTimerOutOfTime;
        public UnityAction<QuizTimer> OnTimerLowWarning;

        public void Reset()
        {
            ElapsedTime = 0;
            Ticks = 0;
            LastTickTime = 0;
            TimeLowWarningSent = false;
        }

        public void Run()
        {
            Reset();
            Resume();
        }

        public void Stop()
        {
            Pause();
            Reset();
        }

        public void Pause()
        {
            RunTimer = false;
        }

        public void Resume()
        {
            RunTimer = true;
        }
    }
    
    public interface ITimeManager : IQuizModule
    {
        public QuizTimer AddTimer(string id, float duration, float tick = 0f, bool runImmediate = false);
        public void RunTimer(string id);
        public void ResumeTimer(string id);
        public void PauseTimer(string id);
        public void StopTimer(string id);
        public void PauseAllTimers();
        public void ResumeAllTimers();
        public void UpdateAllTimers(float deltaTime);
    }
    
    public class TimeManager : MonoBehaviour, ITimeManager
    {
        private readonly Dictionary<string, QuizTimer> m_Timers = new Dictionary<string, QuizTimer>();
        
        private void Awake()
        {
            QuizManager.RegisterManager<ITimeManager>(this);
        }

        private void Update()
        {
            UpdateTimers();
        }

        private void UpdateTimers()
        {
            foreach (var kvp in m_Timers)
            {
                var timer = kvp.Value;
                if (!timer.RunTimer)
                    continue;

                timer.OnTimerEveryUpdate?.Invoke(timer);

                timer.ElapsedTime = Mathf.Min(timer.ElapsedTime + Time.deltaTime, timer.Duration);
                var elapsedTime = timer.ElapsedTime;
                var lastTickTime = timer.LastTickTime;
                
                if (Mathf.Approximately(elapsedTime, timer.Duration))
                {
                    timer.OnTimerOutOfTime?.Invoke(timer);
                    timer.Stop();
                    return;
                }

                // Calculate the number of missed ticks
                int ticks = timer.Tick > 0f ? Mathf.FloorToInt((elapsedTime - lastTickTime) / timer.Tick) : -1;

                // Check if low time alert should be triggered
                if (timer.TimeRemaining <= timer.TimerLowThreshold && !timer.TimeLowWarningSent)
                {
                    timer.TimeLowWarningSent = true;
                    timer.OnTimerLowWarning?.Invoke(timer);  // Trigger low time alert
                }
                
                if (ticks > 0)
                {
                    // Increment ticks and trigger OnTimerTick for each missed tick
                    timer.Ticks += ticks;
                    timer.LastTickTime = timer.Tick * (float)timer.Ticks;
            
                    // Only invoke the tick event once per missed tick
                    for (int i = 0; i < ticks; i++)
                    {
                        timer.OnTimerTick?.Invoke(timer);
                    }
                }
                else if (ticks < 0)
                {
                    timer.OnTimerTick?.Invoke(timer);
                }
            }
        }

        #region TIME MANAGER INTERFACE

        public QuizTimer AddTimer(string id, float duration, float tick = 0f, bool runImmediate = false)
        {
            if (m_Timers.ContainsKey(id))
            {
                Debug.LogError($"Timer with ID {id} already exists. Cannot add");
                return null;
            }
            
            IBDebug.LogCtx($"Adding timer with ID {id} to Timers", this);

            var timer = new QuizTimer()
            {
                Id = id,
                Duration = duration,
                Tick = tick,
                Ticks = 0,
                ElapsedTime = 0f,
                RunTimer = runImmediate,
                TimerLowThreshold = 5f
            };

            if (m_Timers == null)
                IBDebug.LogErrorCtx("Timers map is null", this);
            
            m_Timers.Add(id, timer);
            return timer;
        }

        public void RunTimer(string id)
        {
            if (m_Timers.TryGetValue(id, out var timer))
            {
                timer.Run();
            }
        }

        public void ResumeTimer(string id)
        {
            if (m_Timers.TryGetValue(id, out var timer))
            {
                timer.Resume();
            }
        }

        public void PauseTimer(string id)
        {
            if (m_Timers.TryGetValue(id, out var timer))
            {
                timer.Pause();
            }
        }

        public void StopTimer(string id)
        {
            if (m_Timers.TryGetValue(id, out var timer))
            {
                timer.Stop();
            }
        }

        public void PauseAllTimers()
        {
            foreach (var kvp in m_Timers)
            {
                kvp.Value.Pause();
            }
        }
        
        public void ResumeAllTimers()
        {
            foreach (var kvp in m_Timers)
            {
                kvp.Value.Resume();
            }
        }

        public void UpdateAllTimers(float deltaTime)
        {
            foreach (var kvp in m_Timers)
            {
                kvp.Value.ElapsedTime += deltaTime;
            }
        }

        private void OnDestroy()
        {
            m_Timers.Clear();
            IBDebug.LogCtx("TimeManager destroyed", this);
        }

        #endregion
    }
}
