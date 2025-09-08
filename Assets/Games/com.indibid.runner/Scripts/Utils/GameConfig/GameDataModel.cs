using System;

[Serializable]
public class GameDataModel
{
    public GameMode gameMode;     // Enum to define the current game mode (Practice or Real)
    public Character currentCharacter;   // Enum to define the selected character

    // Constructor to initialize the game data
    public GameDataModel(GameMode mode, Character character)
    {
        this.gameMode = mode;
        this.currentCharacter = character;
    }
}
[Serializable]

// Enum for different game modes
public enum GameMode
{
    Practice,
    Entry
}
[Serializable]

// Enum for different characters (1, 2, 3, 4, etc.)
public enum Character
{
    Character1,
    Character2,
    Character3,
    Character4
}
