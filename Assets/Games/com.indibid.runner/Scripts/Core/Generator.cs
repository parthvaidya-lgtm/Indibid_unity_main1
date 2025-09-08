using System.Collections.Generic;

namespace com.indibid.runner.Core
{
    public class Generator
    {
        private int TileSequenceLength = 400;
        string Seed;
        public string SeedValue { get => Seed; set => Seed = value; }
        private int difficultyLevel;
        private int day, month, year;
        private int cycleLength;
        // Constructor to initialize with seed
        List<Difficulty> m_ListOfDificulty;


        public object GenerateSequence()
        {
            m_ListOfDificulty = new List<Difficulty>();
            for (int i = 0; i < TileSequenceLength; i++) // Generate 20 tiles as an example
            {
                Difficulty tile = GetNextTile(i);
                m_ListOfDificulty.Add(tile);
            }
            return m_ListOfDificulty;
        }
        private Difficulty lastTile; // Track the last tile to avoid too many consecutive repetitions
        private int consecutiveCount = 0; // Track how many times the same tile appears consecutively


        // Constructor to initialize with seed
        public Generator(string seed)
        {
            difficultyLevel = int.Parse(seed[0].ToString()); // 1 for Easy, 2 for Medium, 3 for Hard
            day = int.Parse(seed.Substring(1, 2)); // DD
            month = int.Parse(seed.Substring(3, 2)); // MM
            year = int.Parse(seed.Substring(5, 2)); // YY
            cycleLength = day; // The day controls the cycle length
        }
        // Method to dynamically generate the next tile based on tile index (deterministic)
        public Difficulty GetNextTile(int tileIndex)
        {
            int phaseIndex = tileIndex % cycleLength;
            int difficultyAdjustment = ComputeDifficultyAdjustment(phaseIndex, tileIndex);
            // Ensure we don't have too many consecutive tiles of the same type
            Difficulty nextTile = SelectTileType(difficultyAdjustment);
            if (lastTile == nextTile)
            {
                consecutiveCount++;
            }
            else
            {
                consecutiveCount = 0;
            }
            if (consecutiveCount >= 3) // After 3 consecutive tiles, force a variation
            {
                nextTile = ForceVariation(nextTile);
            }
            lastTile = nextTile;
            return nextTile;
        }
        // Compute difficulty adjustment based on seed values and tile index
        private int ComputeDifficultyAdjustment(int phaseIndex, int tileIndex)
        {
            // Use seed components to introduce variety
            int modifier = (phaseIndex + (month * year + tileIndex) + day * 3) % 7;
            int difficultyMod = (tileIndex + month * day + year * 2) % 15;
            if (difficultyLevel == 1)
            {
                return difficultyMod < 8 ? 0 : 1; // Mostly Easy, some Medium
            }
            else if (difficultyLevel == 2)
            {
                return difficultyMod < 5 ? 0 : difficultyMod < 12 ? 1 : 2; // Balanced
            }
            else
            {
                return difficultyMod > 6 ? 2 : 1; // Mostly Hard, some Medium
            }
        }
        // Deterministically select tile type based on computed adjustment value
        private Difficulty SelectTileType(int difficultyAdjustment)
        {
            if (difficultyAdjustment == 0)
            {
                return Difficulty.Easy;
            }
            else if (difficultyAdjustment == 1)
            {
                return Difficulty.Medium;
            }
            else
            {
                return Difficulty.Hard;
            }
        }
        // Force a variation in the tile type to avoid long consecutive runs
        private Difficulty ForceVariation(Difficulty currentTile)
        {
            if (currentTile == Difficulty.Easy)
            {
                return difficultyLevel == 1 ? Difficulty.Medium : Difficulty.Hard;
            }
            else if (currentTile == Difficulty.Medium)
            {
                return difficultyLevel == 1 ? Difficulty.Easy : Difficulty.Hard;
            }
            else
            {
                return difficultyLevel == 3 ? Difficulty.Medium : Difficulty.Easy;
            }
        }


    }

}