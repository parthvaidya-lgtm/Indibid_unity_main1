using System;
using System.Collections.Generic;
using com.indibid.runner;
using UnityEngine;

public class RandomSequenceGenerator : MonoBehaviour, ISequenceGenerator
{
    public string m_SeedValue;

    public string SeedValue { get => m_SeedValue; set => m_SeedValue = value; }
    private List<Difficulty> m_ListOfDificulty;
    void Awake()
    {
        GenerateSequence();
    }
    public object GenerateSequence()
    {
        TileGenerator generator = new TileGenerator();
        string seed = m_SeedValue; // Example seed
        int totalTiles = 20; // Number of tiles to generate
        List<TileGenerator.Tile> tiles = generator.GenerateTiles(seed, totalTiles);
        foreach (var tile in tiles)
        {
            Debug.Log(tile.Difficulty); // Print the generated tile sequence
            m_ListOfDificulty.Add(tile.Difficulty);
        }
        return m_ListOfDificulty;
    }
}
public class TileGenerator
{
    public class Tile
    {
        public Difficulty Difficulty;
        public Tile(Difficulty difficulty)
        {
            Difficulty = difficulty;
        }
    }




    public List<Tile> GenerateTiles(string seed, int totalTiles)
    {
        // Seed is a 7-digit string (e.g., "3040924")
        int difficultyLevel = int.Parse(seed[0].ToString()); // 1 for Easy, 2 for Medium, 3 for Hard
        int day = int.Parse(seed.Substring(1, 2)); // DD
        int month = int.Parse(seed.Substring(3, 2)); // MM
        int year = int.Parse(seed.Substring(5, 2)); // YY
        // List to store the generated tiles
        List<Tile> tiles = new List<Tile>();
        // Determine tile distribution based on difficulty level
        float easyProbability, mediumProbability, hardProbability;
        switch (difficultyLevel)
        {
            case 1: // Easy difficulty
                easyProbability = 0.5f;
                mediumProbability = 0.4f;
                hardProbability = 0.1f;
                break;
            case 2: // Medium difficulty
                easyProbability = 0.3f;
                mediumProbability = 0.5f;
                hardProbability = 0.2f;
                break;
            case 3: // Hard difficulty
                easyProbability = 0.1f;
                mediumProbability = 0.3f;
                hardProbability = 0.6f;
                break;
            default:
                throw new Exception("Invalid difficulty level");
        }
        //float baseCycleFactor = 0.2f;

        // Generate a pattern of tiles based on day, month, year, and i (tile index)
        for (int i = 0; i < totalTiles; i++)
        {
            // Use i to introduce cyclic variations over time
            float cycleFactor = (i % 5 + 1) / 5.0f; // Cycles every 5 tiles, producing values from 0.2 to 1.0
                                                    //float cycleFactor = (float)Math.Sin(i / 10.0);
                                                    // Use the day, month, year, and cycleFactor to determine tile difficulties
            float dayInfluence = (float)day / 31.0f;
            float monthInfluence = (float)month / 12.0f;
            float yearInfluence = (float)year / 99.0f;
            // Combine the influences and the cycle factor for periodic variation
            float randomValue = (dayInfluence + monthInfluence + yearInfluence + cycleFactor) / 4.0f;
            // Adjust tile difficulty based on probabilities and cycle factor
            Difficulty selectedTile = SelectTileType(randomValue, easyProbability, mediumProbability, hardProbability);
            tiles.Add(new Tile(selectedTile));
        }
        return tiles;
    }

    private Difficulty SelectTileType(float randomValue, float easyProb, float mediumProb, float hardProb)
    {
        // This method determines the tile difficulty based on weighted probabilities
        if (randomValue < easyProb)
        {
            return Difficulty.Easy;
        }
        else if (randomValue < mediumProb + easyProb)
        {
            return Difficulty.Medium;
        }
        else
        {
            return Difficulty.Hard;
        }
    }
}
