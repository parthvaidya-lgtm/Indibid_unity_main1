using System;
using System.Collections;
using System.Collections.Generic;
using com.indibid.runner;
using MoreMountains.Feedbacks;
using Unity.VisualScripting;
using UnityEngine;

public class GateUnlock : PlayerIntractionDistanceBase
{
    public MMF_Player m_Player;

    [SerializeField] private Transform GateLeft;
    [SerializeField] private Transform GateRight;
    protected override void Intract()
    {
        if (m_Progress == PlayState.Completed) return;
        m_Player.PlayFeedbacks();
        m_Progress = PlayState.Completed;
    }

    void OnDisable()
    {
        Reset();
    }

    private void Reset()
    {

        GateLeft.rotation = Quaternion.identity;
        GateRight.rotation = Quaternion.identity;
        //Play reset feedback
        if (m_Progress == PlayState.Completed)
        {
            m_Progress = PlayState.Incomplete;
        }
    }
}
