using System;
using MoreMountains.Tools;
using UnityEngine;

public class CustomCountdown : MMCountdown
{
    // Override the UpdateTime method
    protected override void UpdateTime()
    {
        // Replace Time.deltaTime with Time.unscaledDeltaTime
        if (Direction == MMCountdownDirections.Descending)
        {
            CurrentTime -= Time.unscaledDeltaTime * CountdownSpeed;
        }
        else
        {
            CurrentTime += Time.unscaledDeltaTime * CountdownSpeed;
        }

        // You can still keep the rest of the functionality by calling base.UpdateTime() if needed
        // base.UpdateTime(); // If you want to include the original functionality
    }


    public override void ResetCountdown()
    {
        CurrentTime = CountdownFrom;
    }
    /// <summary>
    /// Refreshes the text component at the specified refresh frequency, using unscaled time.
    /// Ensures the countdown stops at 0.
    /// </summary>
    protected override void UpdateText()
    {
        // Continue updating the timer if the game is paused, but stop when CurrentTime reaches 0
        if (CurrentTime <= 0)
        {
            CurrentTime = 0;  // Ensure it doesn't go negative
            if (_text != null)
            {
                _text.text = "00:00";  // Display 00:00 or similar format for zero time
            }
            return;  // Stop further updates when the timer has reached zero
        }

        // Regular timer updates using unscaled time
        if (Time.unscaledTime - _lastRefreshAt > RefreshFrequency)
        {
            if (_text != null)
            {
                string newText = "";

                if (FormatMethod == FormatMethods.Explicit)
                {
                    if (FloorValues)
                    {
                        newText = Mathf.Floor(CurrentTime).ToString(Format);
                    }
                    else
                    {
                        TimeSpan timeSpan = TimeSpan.FromSeconds(CurrentTime);
                        newText = timeSpan.ToString(@"mm\:ss\.ff");  // Output: "00:03:00.12";
                    }
                }
                else
                {
                    newText = MMTime.FloatToTimeString(CurrentTime, Hours, Minutes, Seconds, Milliseconds);
                }

                _text.text = newText;
            }
            if (CountdownRefreshEvent != null)
            {
                CountdownRefreshEvent.Invoke();
            }
            _lastRefreshAt = Time.unscaledTime;
        }
    }

}
