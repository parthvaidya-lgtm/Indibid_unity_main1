using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEvents
{
    public const string k_OnDistanceTravelled = "OnDistanceTravelled";
    public const string k_OnPlayerStartedRunning = "OnPlayerStartedRunning";
    public const string k_OnCoinCollected = "OnCoinCollected";
    public const string k_OnPowerUpCollected = "OnPowerUpCollected";
    public const string k_OnPowerUpRanout = "OnPowerUpRanout";
    public const string k_OnTimerUpdated = "OnTimerUpdated";
    public const string k_OnPowerUpUIUpdate = "OnPowerUpUIUpdate";
    public const string k_OnPlayerDied = "OnPlayerDied";
    public const string k_OnPlayerHit = "OnPlayerHit";
    public const string k_OnPlayerExitIdle = "OnPlayerExitIdle";
    public const string k_OnPlayerOnRamp = "OnPlayerOnRamp";
    public const string k_OnPlayerOffRamp = "OnPlayerOffRamp";
    public const string k_OnGameModeChanged = "OnGameModeChanged";
    public const string k_OnPlayerStumbled = "OnPlayerStumbled";

    //Game States 
    public const string k_OnGameStart = "OnGameStart";
    public const string k_OnGamePause = "OnGamePause";
    public const string k_OnGameEnd = "OnGameEnd";
    public const string k_OnGameRestart = "OnGameRestart";
    public const string k_OnGamePausedByUser = "OnGamePausedByUser";
    public const string k_OnGameUnpausedByUser = "OnGameUnpausedByUser";

    //Game Data Loading
    public const string k_OnCharacterSelected = "OnCharacterSelected";
    public const string k_OnCharacterReady = "OnCharacterReady";

    public const string k_OnCharacterUIUpdate = "OnCharacterUIUpdate";

    // View Type
    public const string k_OnCharacterSelectionView = "OnCharacterSelectionView";
    public const string k_OnGameStartView = "OnGameStartView";
    public const string k_OnGameOverView = "OnGameOverView";

    public const string k_OnCountDownFinished = "OnCountDownFinished";
    public const string k_OnGameTimerFinished = "OnGameTimerFinished";
    public const string k_OnGameTimerStop = "OnGameTimerStop";

    //UI
    public const string k_OnLoadingFadeOut = "OnLoadingFadeOut";
    public const string k_OnShowCountDown = "OnShowCountDown";
}
