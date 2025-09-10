// Copyright (C) 2018 gamevanilla. All rights reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement,
// a copy of which is available at http://unity3d.com/company/legal/as_terms.

using System;
using System.Collections.Generic;
using UnityEngine;

namespace BubbleShooterKit
{
    [Serializable]
    [CreateAssetMenu(fileName = "LevelInfo", menuName = "Bubble Shooter Kit/Level", order = 1)]
    public class LevelInfo : ScriptableObject
    {
        public int Number;
        public int Rows;
        public int Columns;
        public int NumBubbles;
        public int Star1Score;
        public int Star2Score;
        public int Star3Score;
        public Sprite BackgroundSprite;
        public List<LevelRow> Tiles;
        public List<ColorBubbleType> AvailableColors;
        public List<LevelGoal> Goals = new List<LevelGoal>();
        public bool IsSuperAimAvailable;
        public bool IsRainbowBombAvailable;
        public bool IsHorizontalBombAvailable;
        public bool IsCircleBombAvailable;

        public void Initialize()
        {
            AvailableColors = new List<ColorBubbleType>();
            foreach (var value in Enum.GetValues(typeof(ColorBubbleType)))
            {
                AvailableColors.Add((ColorBubbleType)value);
            }

            IsSuperAimAvailable = true;
            IsRainbowBombAvailable = true;
            IsHorizontalBombAvailable = true;
            IsCircleBombAvailable = true;

            //EnsureGridSize();
        }


        //old logic fixed
        //public void EnsureGridSize()
        //{
        //    // Ensure enough rows
        //    while (Tiles.Count < Rows)
        //        Tiles.Add(new LevelRow());

        //    // Trim extra rows if needed
        //    if (Tiles.Count > Rows)
        //        Tiles.RemoveRange(Rows, Tiles.Count - Rows);

        //    // Ensure each row has enough columns
        //    for (int j = 0; j < Tiles.Count; j++)
        //    {
        //        while (Tiles[j].Tiles.Count < Columns)
        //            Tiles[j].Tiles.Add(null); // empty bubble

        //        if (Tiles[j].Tiles.Count > Columns)
        //            Tiles[j].Tiles.RemoveRange(Columns, Tiles[j].Tiles.Count - Columns);
        //    }
        //}

        //public void AdjustDifficultyByTime(float elapsedMinutes)
        //{
        //    // Always fixed columns
        //    Columns = 10;

        //    // Always give enough bubbles so game lasts 3+ mins
        //    NumBubbles = 100;

        //    // Base setup (first minute = easy)
        //    Rows = 20;


        //    AvailableColors = new List<ColorBubbleType>
        //    {
        //        ColorBubbleType.Red,
        //        ColorBubbleType.Green,
        //        ColorBubbleType.Blue,
        //        ColorBubbleType.Yellow
        //    };

        //    Debug.Log($"[Difficulty] Time={elapsedMinutes:F1}m | Rows={Rows}, Columns={Columns}, Bubbles={NumBubbles}, Colors={AvailableColors.Count}");

        //    // Difficulty ramp by time
        //    if (elapsedMinutes >= 1)
        //    {
        //        Rows = 22; // +2 rows after 1 min
        //        if (!AvailableColors.Contains(ColorBubbleType.Purple))
        //            AvailableColors.Add(ColorBubbleType.Purple);

        //        Debug.Log($"[Difficulty] >1 min | Rows={Rows}, Colors={AvailableColors.Count}");

        //    }

        //    if (elapsedMinutes >= 2)
        //    {
        //        Rows = 24; // +2 more rows after 2 mins
        //        if (!AvailableColors.Contains(ColorBubbleType.Black))
        //            AvailableColors.Add(ColorBubbleType.Black);

        //        Debug.Log($"[Difficulty] >2 min | Rows={Rows}, Colors={AvailableColors.Count}");
        //    }

        //    if (elapsedMinutes >= 3)
        //    {
        //        Rows = 26; // +2 more rows after 3 mins
        //        if (!AvailableColors.Contains(ColorBubbleType.Orange))
        //            AvailableColors.Add(ColorBubbleType.Orange);

        //        Debug.Log($"[Difficulty] >3 min | Rows={Rows}, Colors={AvailableColors.Count}");
        //    }

        //    // Star score balance
        //    Star1Score = Rows * 50;
        //    Star2Score = Rows * 100;
        //    Star3Score = Rows * 150;
        //} 


        //new logic
        public void AdjustDifficultyByTime(float elapsedMinutes)
        {
            // Always fixed columns
            Columns = 10;

            // Always give enough bubbles so game lasts 3+ mins
            NumBubbles = 100;

            // --- Base pool of 8 colors ---
                        var basePool = new List<ColorBubbleType>
                {
                    ColorBubbleType.Red,
                    ColorBubbleType.Green,
                    ColorBubbleType.Blue,
                    ColorBubbleType.Yellow,
                    ColorBubbleType.Purple,
                    ColorBubbleType.Orange,
                    ColorBubbleType.Black,
                    ColorBubbleType.Pink
                };

            // Shuffle and pick first 4 as active colors
            basePool.Shuffle(); // <-- if you don’t have a Shuffle(), I’ll show one below
            AvailableColors = basePool.GetRange(0, 4);

            // Base setup (first minute = easy, but already random colors)
            Rows = 20;

            Debug.Log($"[Difficulty] Time={elapsedMinutes:F1}m | Rows={Rows}, Columns={Columns}, Bubbles={NumBubbles}, Colors={AvailableColors.Count}");

            // Difficulty ramp by time
            if (elapsedMinutes >= 1)
            {
                Rows = 22; // +2 rows after 1 min
                           // Add one more random color from remaining pool
                if (AvailableColors.Count < basePool.Count)
                    AvailableColors.Add(basePool[AvailableColors.Count]);

                Debug.Log($"[Difficulty] >1 min | Rows={Rows}, Colors={AvailableColors.Count}");
            }

            if (elapsedMinutes >= 2)
            {
                Rows = 24;
                if (AvailableColors.Count < basePool.Count)
                    AvailableColors.Add(basePool[AvailableColors.Count]);

                Debug.Log($"[Difficulty] >2 min | Rows={Rows}, Colors={AvailableColors.Count}");
            }

            if (elapsedMinutes >= 3)
            {
                Rows = 26;
                if (AvailableColors.Count < basePool.Count)
                    AvailableColors.Add(basePool[AvailableColors.Count]);

                Debug.Log($"[Difficulty] >3 min | Rows={Rows}, Colors={AvailableColors.Count}");
            }

            // Star score balance
            Star1Score = Rows * 50;
            Star2Score = Rows * 100;
            Star3Score = Rows * 150;
        }
    }
}
