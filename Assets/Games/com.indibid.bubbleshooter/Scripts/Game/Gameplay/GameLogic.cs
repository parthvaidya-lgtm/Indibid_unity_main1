// Copyright (C) 2018 gamevanilla. All rights reserved.
// This code can only be used under the standard Unity Asset Store End User License Agreement,
// a copy of which is available at http://unity3d.com/company/legal/as_terms.

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

namespace BubbleShooterKit
{
	/// <summary>
	/// This class handles the core gameplay logic of the game.
	/// </summary>
	public class GameLogic : MonoBehaviour
	{
		[SerializeField]
		private GameConfiguration gameConfig = null;
		
		[SerializeField]
		private GameScreen gameScreen = null;
		
		[SerializeField]
		private GameScroll gameScroll = null;

		[SerializeField]
		private PlayerBubbles playerBubbles = null;

		[SerializeField]
		private BubbleFactory bubbleFactory = null;
		
		[SerializeField]
		private GameUi gameUi = null;

		[SerializeField]
		private FxPool fxPool = null;
		[SerializeField]
		private ObjectPool scoreTextPool = null;

		//// Added by Parth logic for time limit 
        [SerializeField] private TextMeshProUGUI sessionTimerText = null; // drag your TMP text here
		[SerializeField] private bool isTimedSession = true;              // tick in Inspector
		[SerializeField] private float sessionDurationSeconds = 180f;      // set to 30 or 3 mins  

        [SerializeField] private TextMeshProUGUI timeUpText = null;
        private int _activeGroupSize = 1;
        private float sessionTimeLeft;
        private bool timeExpired;

        public GameState GameState { get; } = new GameState();

		public bool GameStarted { get; private set; }
		public bool GameWon { get; private set; }
		public bool GameLost { get; private set; }
		
		private readonly List<Bubble> newBubbles = new List<Bubble>();

		public bool IsChainingBoosters { get; private set; }
		public bool IsChainingVoids { get; private set; }
		
		private bool shouldChainVoids;
		private int voidCounter;
		
		private readonly List<Bubble> currentExplodingBubbles = new List<Bubble>();

		private Level level;
		private LevelInfo levelInfo;
		private float tileWidth;
		private float tileHeight;
		private float totalWidth;
		private float totalHeight;
		private List<List<Vector2>> tilePositions;
		private List<GameObject> leaves;

		private Bubble lastShotBubble;
		private Bubble lastTouchedBubble;

		private bool didBubbleCollideWithTop;

		public void SetGameInfo(Level lvl, LevelInfo lvlInfo, float tileW, float tileH, float totalW, float totalH, List<List<Vector2>> positions, List<GameObject> levelLeaves)
		{
			level = lvl;
			levelInfo = lvlInfo;
			tileWidth = tileW;
			tileHeight = tileH;
			totalWidth = totalW;
			totalHeight = totalH;
			tilePositions = positions;
			leaves = levelLeaves;
		}

		////logic for time limit upt 3 mins
		private void Update()
		{
			if (!GameStarted || !isTimedSession || timeExpired)
				return;

			sessionTimeLeft -= Time.deltaTime;
			if (sessionTimeLeft < 0f) sessionTimeLeft = 0f;

			UpdateTimerUi();

			if (sessionTimeLeft <= 0f)
				OnTimeUp();
		}

		public void Reset()
		{
			GameState.Reset();
			GameStarted = false;
			GameWon = false;
			GameLost = false;

			////logic for 3 mins 
			timeExpired = false;
			sessionTimeLeft = sessionDurationSeconds;
			UpdateTimerUi();

            if (timeUpText) timeUpText.gameObject.SetActive(false);
        }

		////logic for 3 mins
		private void UpdateTimerUi()
		{
			if (sessionTimerText == null) return;

			int s = Mathf.CeilToInt(sessionTimeLeft);
			int mPart = s / 60;
			int sPart = s % 60;
			sessionTimerText.text = $"{mPart:00}:{sPart:00}";

		}

		//logic for 3 mins
		private void OnTimeUp()
		{
			if (timeExpired) return;
			timeExpired = true;

            if (timeUpText)
            {
                timeUpText.text = "Time Up Retry Game !!";
                timeUpText.gameObject.SetActive(true);
                
            }

            // Mark the game as ended immediately
            GameWon = false;
			GameLost = true;       // or keep both false if you don't want a "loss" state
			EndGame();
			Debug.Log("[SessionTimer] Time's up — ending session.");

		}

		public void HandleMatches(Bubble shotColorBubble, Bubble touchedBubble)
		{
			lastShotBubble = shotColorBubble;
			lastTouchedBubble = touchedBubble;
			HandleMatches(shotColorBubble, touchedBubble.Row, touchedBubble.Column);
		}
		
		public void HandleMatches(Bubble shotColorBubble, int touchedRow, int touchedColumn)
		{
			var layoutInfo = new ScreenLayoutInfo
			{
				TileWidth = tileWidth,
				TileHeight = tileHeight,
				TotalWidth = totalWidth,
				TotalHeight = totalHeight
			};
			var emptyNeighboursInfo = LevelUtils.GetEmptyNeighbours(level, touchedRow, touchedColumn, layoutInfo);

			var minDistance = float.MaxValue;
			var minIndex = -1;
			for (var i = 0; i < emptyNeighboursInfo.Count; i++)
			{
				var pos = emptyNeighboursInfo[i].Position;
				var distance = Vector2.Distance(shotColorBubble.transform.position, pos);
				if (distance < minDistance && emptyNeighboursInfo[i].Row >= 0)
				{
					minDistance = distance;
					minIndex = i;
				}
			}

			if (minIndex == -1)
				return;

			var tileInfo = emptyNeighboursInfo[minIndex];
			var seq = DOTween.Sequence();
			seq.Append(shotColorBubble.transform.DOMove(tileInfo.Position, 0.05f));
			seq.AppendCallback(() => RunPostShootingLogic(shotColorBubble));
			if (tileInfo.Row >= level.Rows)
			{
				level.AddBottomRow();
			}
			
			level.Tiles[tileInfo.Row][tileInfo.Column] = shotColorBubble;
			shotColorBubble.Row = tileInfo.Row;
			shotColorBubble.Column = tileInfo.Column;

			const float strength = GameplayConstants.BubbleHitStrength;
			gameScreen.MoveNeighbours(shotColorBubble, shotColorBubble.Row - 2, strength * 0.5f);
			gameScreen.MoveNeighbours(shotColorBubble, shotColorBubble.Row - 1, strength);
			gameScreen.MoveNeighbours(shotColorBubble, shotColorBubble.Row + 1, strength);
			gameScreen.MoveNeighbours(shotColorBubble, shotColorBubble.Row + 2, strength * 0.5f);
			gameScreen.ShakeBubble(shotColorBubble, playerBubbles.LastShotDir, strength).AppendCallback(() =>
			{
				gameScroll.PerformScroll();
			});
		}
		
		private void RunPostShootingLogic(Bubble shotColorBubble)
		{
			SoundPlayer.PlaySoundFx("Bubble");
			
			if (!ResolveTouchedBoosterBubbles(shotColorBubble))
			{
				ResolveTouchedClouds(shotColorBubble);
				
				if (shotColorBubble.GetComponent<ColorBubble>() != null)
				{
					var matches = LevelUtils.GetMatches(level, shotColorBubble.GetComponent<ColorBubble>());
					if (matches.Count >= GameplayConstants.NumBubblesNeededForMatch)
					{
						DestroyTiles(matches.OfType<Bubble>().ToList());
					}
					else
					{
						CheckGoals();
					}
				}
			}

			if (shotColorBubble.GetComponent<SpecialBubble>() != null)
			{
				var bubblesToExplode = LevelUtils.GetNeighboursInRadius(level, shotColorBubble, 2);
				DestroyTiles(bubblesToExplode, false, false);
				
				var fx = fxPool.EnergyBubblePool.GetObject();
				if (didBubbleCollideWithTop)
					fx.transform.position = shotColorBubble.transform.position;
				else
					fx.transform.position = lastTouchedBubble.transform.position;
				playerBubbles.OnSpecialBubbleShot();
			}
			else if (shotColorBubble.GetComponent<PurchasableBoosterBubble>() != null)
			{
				var purchasableBooster = shotColorBubble.GetComponent<PurchasableBoosterBubble>();
				
				if (didBubbleCollideWithTop)
				{
					foreach (var tile in level.Tiles[0])
						if (tile != null)
							lastTouchedBubble = tile;
				}
				
				var bubblesToExplode = purchasableBooster.Resolve(level, shotColorBubble, lastTouchedBubble);
				DestroyTiles(bubblesToExplode, false, false);
				DestroyBubble(shotColorBubble);

				GameObject fx;
				if (shotColorBubble.GetComponent<HorizontalBombBoosterBubble>() != null)
					fx = fxPool.GetBoosterBubbleParticlePool(BoosterBubbleType.HorizontalBomb).GetObject();
				else
					fx = fxPool.EnergyBubblePool.GetObject();
				
				if (didBubbleCollideWithTop)
					fx.transform.position = shotColorBubble.transform.position;
				else
					fx.transform.position = lastTouchedBubble.transform.position;
				
				playerBubbles.OnSpecialBubbleShot();

				didBubbleCollideWithTop = false;
			}
		}
		
		private bool ResolveTouchedBoosterBubbles(Bubble shotBubble)
		{
			var resolvedBooster = false;
			var neighbours = LevelUtils.GetNeighbours(level, shotBubble);
			foreach (var bubble in neighbours)
			{
				var boosterBubble = bubble.GetComponent<BoosterBubble>();
				if (boosterBubble != null)
				{
					var bubblesToExplode = boosterBubble.Resolve(level, shotBubble);
					DestroyTiles(bubblesToExplode, false, false);
					resolvedBooster = true;
				}
			}
		
			if (resolvedBooster)
				DestroyBubble(shotBubble);
			
			return resolvedBooster;
		}

		private void ResolveTouchedClouds(Bubble shotBubble)
		{
			var neighbours = LevelUtils.GetNeighbours(level, shotBubble);
			foreach (var bubble in neighbours.OfType<ColorBubble>())
			{
				if (bubble.CoverType == CoverType.Cloud)
				{
					RemoveCover(bubble.gameObject);
				}
			}
		}

        //old tiles logic
        //private void DestroyTiles(List<Bubble> tiles, bool fall = false, bool transformVoids = true)
        //{
        //          int groupSize = tiles.Count;
        //          playerBubbles.FillEnergyOrb();

        //	currentExplodingBubbles.Clear();
        //	currentExplodingBubbles.AddRange(tiles);	

        //	var bubblesToExplode = new List<Bubble>();
        //	foreach (var bubble in tiles)
        //	{
        //		if (fall)
        //		{
        //                  DestroyBubbleFalling(bubble);
        //              }

        //		else
        //		{
        //			//DestroyBubbleWithScore(bubble, groupSize, transformVoids);
        //			bubblesToExplode.Add(bubble);

        //		}

        //	}

        //	var simulatedBubblesToExplode = SimulatedRingExplodeBubbles(bubblesToExplode);
        //	RingExplodeBubbles(simulatedBubblesToExplode, transformVoids);

        //	UpdateAvailableColors();

        //	if (fall)
        //	{
        //		CheckGoals();
        //		gameScroll.PerformScroll();
        //	}
        //}

        //private void DestroyBubbleWithScore(Bubble bubble, int groupSize, bool transformVoids = true)
        //{
        //    DestroyBubble(bubble, transformVoids);
        //    OnBubbleExploded(bubble, groupSize); // pass group size
        //}

        private void DestroyTiles(List<Bubble> tiles, bool fall = false, bool transformVoids = true)
        {
            int groupSize = tiles.Count;
            playerBubbles.FillEnergyOrb();

            currentExplodingBubbles.Clear();
            currentExplodingBubbles.AddRange(tiles);

            if (fall)
            {
                foreach (var bubble in tiles)
                    DestroyBubbleFalling(bubble);

                CheckGoals();
                gameScroll.PerformScroll();
                return;
            }

            // 👇 set the group size context ONCE for the whole ring
            _activeGroupSize = groupSize;

            var simulatedBubblesToExplode = SimulatedRingExplodeBubbles(tiles);

            // keep your existing method unchanged:
            RingExplodeBubbles(simulatedBubblesToExplode, transformVoids);

            UpdateAvailableColors();
        }

        private void UpdateAvailableColors()
		{
			bubbleFactory.PostLevelInitialize(level);
		}

		private void RingExplodeBubbles(List<Bubble> bubbles, bool transformVoids = true)
		{
			var i = 0;
			foreach (var bubble in bubbles)
			{
				var seq = DOTween.Sequence();

				seq.AppendInterval(0.1f * i);
				if (bubble.CanBeDestroyed())
				{
					var colorBubble = bubble.GetComponent<ColorBubble>();
					if (colorBubble != null && colorBubble.CoverType != CoverType.Ice)
					{
						seq.AppendCallback(() =>
						{
							bubble.Explode();
							var animator = bubble.transform.GetChild(0).GetComponent<Animator>();
							if (animator != null && animator.gameObject.activeInHierarchy)
								animator.SetTrigger("Explode");
						});
					}

					seq.AppendInterval(0.03f);
					seq.AppendCallback(() => { DestroyBubble(bubble, transformVoids); });
				}

				if (i == bubbles.Count - 1)
				{
					seq.AppendCallback(RemoveFloatingBubbles);
					seq.AppendCallback(() => gameScroll.PerformScroll());
					seq.AppendCallback(() => IsChainingBoosters = false);
					seq.AppendCallback(() =>
					{
						if (shouldChainVoids)
						{
							shouldChainVoids = false;
							IsChainingVoids = true;
							gameScreen.LockInput();
							++voidCounter;
							StartCoroutine(ChainVoids());
						}
					});

                    seq.AppendCallback(() => _activeGroupSize = 1);
                }

				++i;
			}
		}
		
		private List<Bubble> SimulatedRingExplodeBubbles(List<Bubble> bubbles)
		{
			var explodedBubbles = new List<Bubble>();
			var i = 0;
			while (bubbles.Count > 0)
			{
				var ring = LevelUtils.GetRing(level, playerBubbles.LastShotBubble, i);
				foreach (var bubble in ring)
				{
					if (bubbles.Contains(bubble))
					{
						bubbles.Remove(bubble);
						explodedBubbles.Add(bubble);
					}
				}
				++i;
				
				if (i >= 20)
				{
					Debug.Log("This should never happen. Aborting loop.");
					Debug.Log(bubbles.Count);
					foreach (var bubble in bubbles)
						Debug.Log(bubble);
					break;
				}
			}

			return explodedBubbles;
		}

		private IEnumerator ChainVoids()
		{
			yield return new WaitForSeconds(GameplayConstants.VoidChainSpeed);
			
			var processedBubbles = new List<ColorBubble>();
			foreach (var bubble in newBubbles)
			{
				var matches = LevelUtils.GetMatches(level, bubble.GetComponent<ColorBubble>());
				var newMatches = new List<ColorBubble>(matches.Count);
				foreach (var match in matches)
					if (!processedBubbles.Contains(match))
						newMatches.Add(match);

				processedBubbles.AddRange(matches);

				if (newMatches.Count >= GameplayConstants.NumBubblesNeededForMatch)
					DestroyTiles(newMatches.OfType<Bubble>().ToList());
			}
			
			newBubbles.Clear();
			
			yield return new WaitForSeconds(GameplayConstants.VoidChainFinishDelay);
			--voidCounter;
			if (voidCounter == 0)
			{
				IsChainingVoids = false;
				gameScreen.UnlockInput();
			}
		}

		public void DestroyBubble(Bubble bubble, bool transformVoids = true)
		{
			if (bubble != null)
			{
				if (bubble.IsBeingDestroyed)
					return;

				bubble.IsBeingDestroyed = true;
			
				var colorBubble = bubble.GetComponent<ColorBubble>();
				
				if (bubble.Row == 0 &&
				    leaves.Count > 0 &&
				    leaves[bubble.Column] != null)
				{
					if (colorBubble == null ||
					    colorBubble.CoverType == CoverType.None ||
					    colorBubble.CoverType == CoverType.Cloud)
					{
						DestroyLeaf(bubble.Column);
						EventManager.RaiseEvent(new LeavesCollectedEvent(1));
					}
				}
				
				if (colorBubble != null)
				{
					if (colorBubble.CoverType == CoverType.Ice)
					{
						RemoveCover(bubble.gameObject);
						bubble.IsBeingDestroyed = false;
						return;
					}
					
					CheckForBlockers(bubble);

					if (colorBubble.CoverType == CoverType.Cloud)
						RemoveCover(colorBubble.gameObject);

					if (transformVoids)
					{
						var transformedBubbles = TransformVoidBubbles(bubble);
						foreach (var tbubble in transformedBubbles)
							if (!newBubbles.Contains(tbubble))
								newBubbles.Add(tbubble);

						foreach (var tbubble in transformedBubbles)
						{
							var matches = LevelUtils.GetMatches(level, tbubble.GetComponent<ColorBubble>());
							if (matches.Count >= GameplayConstants.NumBubblesNeededForMatch)
							{
								shouldChainVoids = true;
								break;
							}
						}
					}

					EventManager.RaiseEvent(new BubblesCollectedEvent(colorBubble.Type, 1));
					
					SoundPlayer.PlaySoundFx("Explode");
				}
				
				if (bubble.CanBeDestroyed())
					bubble.ShowExplosionFx(fxPool);

				if (bubble.GetComponent<BoosterBubble>() != null)
				{
					var bubblesToExplode = bubble.GetComponent<BoosterBubble>().Resolve(level, lastShotBubble);
					bubblesToExplode.RemoveAll(x => currentExplodingBubbles.Contains(x));
					DestroyTiles(bubblesToExplode);
				}
				
				if (bubble.GetComponent<BombBubble>() != null)
					SoundPlayer.PlaySoundFx("Bomb");
				else if (bubble.GetComponent<HorizontalBombBubble>() != null)
					SoundPlayer.PlaySoundFx("BombHorizontal");
				else if (bubble.GetComponent<ColorBombBubble>() != null)
					SoundPlayer.PlaySoundFx("ColorBomb");
		
				bubble.GetComponent<PooledObject>().Pool.ReturnObject(bubble.gameObject);
				level.Tiles[bubble.Row][bubble.Column] = null;
			
				OnBubbleExploded(bubble);
			}
		}

		private void DestroyBubbleFalling(Bubble bubble)
		{
			if (bubble.GetComponent<BlockerBubble>() != null &&
			    bubble.GetComponent<BlockerBubble>().Type == BlockerBubbleType.StickyBubble)
			{
				DestroyBubble(bubble);
				SoundPlayer.PlaySoundFx("Sticky");
			}
			else
			{
				level.Tiles[bubble.Row][bubble.Column] = null;
				var falling = bubble.GetComponent<Falling>();
				if (falling != null)
					falling.Fall();
		
				OnBubbleExploded(bubble);
				var colorBubble = bubble.GetComponent<ColorBubble>();
				if (colorBubble != null)
					EventManager.RaiseEvent(new BubblesCollectedEvent(colorBubble.Type, 1));
			}
		}

        //updated scoring mechanism custom points for colour bubble types
        private readonly Dictionary<ColorBubbleType, int> bubbleScores = new Dictionary<ColorBubbleType, int>
		{
		{ ColorBubbleType.Black, 11 },
		{ ColorBubbleType.Blue, 13 },
		{ ColorBubbleType.Brown, 14 },
		{ ColorBubbleType.Green, 17 },
		{ ColorBubbleType.Orange, 19 },
		{ ColorBubbleType.Pink, 21 },
		{ ColorBubbleType.Purple, 23 },
		{ ColorBubbleType.Red, 27 },
		{ ColorBubbleType.White, 29 },
		{ ColorBubbleType.Yellow, 31 }
        };

        // Bonus multipliers for "match size" 
		private readonly Dictionary<int, float> matchSizeMultipliers = new Dictionary<int, float>
		{
			{ 3, 1.0f },   // 3-bubble match = normal
			{ 4, 1.2f },   // 4-bubble match = +20%
			{ 5, 1.5f },   // 5-bubble match = +50%
			{ 6, 2.0f },   // 6-bubble match = double points
			{ 7, 2.5f },   // 7-bubble match
			{ 8, 3.0f },   // 8-bubble match
			{ 9, 3.5f },   // 9-bubble match
			{ 10, 4.0f }   // 10+ = huge reward
		};


        //old and new logic
        //      private void OnBubbleExploded(Bubble bubble)
        //{
        //	var collectableBubble = bubble.GetComponent<CollectableBubble>();
        //	if (collectableBubble != null)
        //		EventManager.RaiseEvent(new CollectablesCollectedEvent(collectableBubble.Type, 1));

        //	//old logic

        //	GameState.Score += gameConfig.DefaultBubbleScore;
        //	gameUi.UpdateScore(GameState.Score);

        //	var scoreText = scoreTextPool.GetObject();
        //	scoreText.transform.position = bubble.transform.position;
        //	scoreText.GetComponent<ScoreText>().Initialize(gameConfig.DefaultBubbleScore);


        //	//new logic
        //	//var colorBubble = bubble.GetComponent<ColorBubble>();
        //	//int bubbleScore = gameConfig.DefaultBubbleScore;

        //	//if (colorBubble != null && bubbleScores.ContainsKey(colorBubble.Type))
        //	//    bubbleScore = bubbleScores[colorBubble.Type];

        //	//GameState.Score += bubbleScore;
        //	//gameUi.UpdateScore(GameState.Score);

        //	//var scoreText = scoreTextPool.GetObject();
        //	//scoreText.transform.position = bubble.transform.position;
        //	//scoreText.GetComponent<ScoreText>().Initialize(bubbleScore);


        //} 


        //     //new scoring logic with time based
  //      private float lastExplosionTime = 0f;   // for time bonus tracking
		//private int chainCount = 0;
        //private void OnBubbleExploded(Bubble bubble)
        //{
        //	var collectableBubble = bubble.GetComponent<CollectableBubble>();
        //	if (collectableBubble != null)
        //		EventManager.RaiseEvent(new CollectablesCollectedEvent(collectableBubble.Type, 1));

        //	// --- determine base score ---
        //	int bubbleScore = gameConfig.DefaultBubbleScore;

        //	var colorBubble = bubble.GetComponent<ColorBubble>();
        //	if (colorBubble != null && bubbleScores.ContainsKey(colorBubble.Type))
        //		bubbleScore = bubbleScores[colorBubble.Type];

        //	// --- chain/time bonus ---
        //	float now = Time.time;
        //	float timeDiff = now - lastExplosionTime;
        //	lastExplosionTime = now;




        //	// dictinory with seconds and multiplier for disparity
        //	float timeBonus = 1f;
        //	if (timeDiff < 1f) timeBonus = 1.5f;       // very fast
        //	else if (timeDiff < 2f) timeBonus = 1.2f;  // decent
        //											   // else stays 1.0

        //	chainCount++;
        //	float chainBonus = 1f + (chainCount * 0.05f); // +5% per chain

        //	int finalScore = Mathf.RoundToInt(bubbleScore * timeBonus * chainBonus);

        //	// --- apply to game state ---
        //	GameState.Score += finalScore;
        //	gameUi.UpdateScore(GameState.Score);

        //	// --- floating score text ---
        //	var scoreText = scoreTextPool.GetObject();
        //	scoreText.transform.position = bubble.transform.position;
        //	scoreText.GetComponent<ScoreText>().Initialize(finalScore);

        //	// reset chain if player pauses too long
        //	if (timeDiff > 3f) chainCount = 0;
        //}

		//new scoring with streak based logic
        private void OnBubbleExploded(Bubble bubble)
        {
            var collectableBubble = bubble.GetComponent<CollectableBubble>();
            if (collectableBubble != null)
                EventManager.RaiseEvent(new CollectablesCollectedEvent(collectableBubble.Type, 1));

            // base by color (fallback to default)
            int bubbleScore = gameConfig.DefaultBubbleScore;
            var colorBubble = bubble.GetComponent<ColorBubble>();
            if (colorBubble != null && bubbleScores.TryGetValue(colorBubble.Type, out var mapped))
                bubbleScore = mapped;

            // match size multiplier (use context set by DestroyTiles)
            int groupSize = Mathf.Max(1, _activeGroupSize);
            float mult;
            if (groupSize >= 10) mult = matchSizeMultipliers[10];
            else if (!matchSizeMultipliers.TryGetValue(groupSize, out mult)) mult = 1f;

            // total = per-bubble * count * multiplier
            int finalScore = Mathf.RoundToInt(bubbleScore * groupSize * mult);

            GameState.Score += finalScore;
            gameUi.UpdateScore(GameState.Score);

            var scoreText = scoreTextPool.GetObject();
            scoreText.transform.position = bubble.transform.position;
            scoreText.GetComponent<ScoreText>().Initialize(finalScore);
        }


        private void CheckForBlockers(Bubble bubble)
		{
			DestroyStones(bubble);
		}

		private void DestroyStones(Bubble bubble)
		{
			var neighbours = new List<Bubble>();
			var stonesToDestroy = new List<BlockerBubble>();
			var tileNeighbours = LevelUtils.GetNeighbours(level, bubble);
			foreach (var n in tileNeighbours)
			{
				if (!currentExplodingBubbles.Contains(n) && !neighbours.Contains(n))
					neighbours.Add(n);
			}

			foreach (var n in neighbours)
			{
				var blocker = n.GetComponent<BlockerBubble>();
				if (blocker != null && blocker.Type == BlockerBubbleType.Stone)
					stonesToDestroy.Add(blocker);
			}

			foreach (var stone in stonesToDestroy)
			{
				DestroyBubble(stone);
				SoundPlayer.PlaySoundFx("Stone");
			}
		}

		private List<Bubble> TransformVoidBubbles(Bubble bubble)
		{
			var retBubbles = new List<Bubble>();

			var adjacentVoidBubbles = new List<BlockerBubble>();
			var tileNeighbours = LevelUtils.GetNeighbours(level, bubble).OfType<BlockerBubble>();
			foreach (var n in tileNeighbours)
			{
				if (!adjacentVoidBubbles.Contains(n) &&
				    n.GetComponent<BlockerBubble>().Type == BlockerBubbleType.VoidBubble &&
				    !currentExplodingBubbles.Contains(n))
					adjacentVoidBubbles.Add(n);
			}

			foreach (var voidBubble in adjacentVoidBubbles)
			{
				var newBubble = bubbleFactory.CreateColorBubble(bubble.GetComponent<ColorBubble>().Type);
				newBubble.GetComponent<Bubble>().Row = voidBubble.Row;
				newBubble.GetComponent<Bubble>().Column = voidBubble.Column;
				newBubble.GetComponent<Bubble>().GameLogic = this;
				newBubble.transform.position = voidBubble.transform.position;
				retBubbles.Add(newBubble.GetComponent<Bubble>());
				level.Tiles[voidBubble.Row][voidBubble.Column] = newBubble.GetComponent<Bubble>();
			}

			foreach (var voidBubble in adjacentVoidBubbles)
			{
				voidBubble.GetComponent<PooledObject>().Pool.ReturnObject(voidBubble.gameObject);
				voidBubble.ShowExplosionFx(fxPool);
				SoundPlayer.PlaySoundFx("Void");
			}

			return retBubbles;
		}

		private void DestroyLeaf(int column)
		{
			if (leaves[column] != null)
			{
				leaves[column].GetComponent<Animator>().SetTrigger("Release");
				leaves[column].GetComponent<Leaf>().Destroy();
				leaves[column] = null;
				SoundPlayer.PlaySoundFx("Leaf");
			}
		}
		
		private void RemoveFloatingBubbles()
		{
			StartCoroutine(RemoveFloatingBubblesCoroutine());
		}
		
		private IEnumerator RemoveFloatingBubblesCoroutine()
		{
			var floatingIslands = LevelUtils.FindFloatingIslands(level);
			var tilesToRemove = new List<Bubble>();
			foreach (var island in floatingIslands)
			{
				var isSticky = island.Count >= 2 && island.Find(x =>
					               x.GetComponent<BlockerBubble>() != null &&
					               x.GetComponent<BlockerBubble>().Type == BlockerBubbleType.StickyBubble);
				if (!isSticky)
				{
					foreach (var tile in island)
					{
						tilesToRemove.Add(tile);
					}
				}
			}

			foreach (var bubble in tilesToRemove)
			{
				var blocker = bubble.GetComponent<BlockerBubble>();
				if (blocker != null && blocker.Type != BlockerBubbleType.IronBubble)
				{
					blocker.ShowExplosionFx(fxPool);
				}
				else
				{
					if (bubble.GetComponent<ColorBubble>() != null)
					{
						var animator = bubble.GetComponentInChildren<Animator>();
						if (animator != null && animator.gameObject.activeInHierarchy)
							animator.SetTrigger("Falling");
					}
				}
			}

			if (tilesToRemove.Count > 0)
			{
				yield return new WaitForSeconds(GameplayConstants.FloatingIslandsRemovalDelay);
				DestroyTiles(tilesToRemove, true);
			}
			else
			{
				yield return null;
				CheckGoals();
			}
		}
		
		public void HandleTopRowMatches(Bubble bubble)
		{
			bubble.ForceStop();
			didBubbleCollideWithTop = true;
			
			var column = 0;
			var minDist = Mathf.Infinity;
			for (var i = 0; i < level.Tiles[0].Count; i++)
			{
				var tilePos = tilePositions[0][i];
				var newPos = tilePos;
				var newDist = Vector2.Distance(bubble.transform.position, newPos);
				if (newDist <= minDist)
				{
					minDist = newDist;
					column = i;
				}
			}

			HandleMatches(bubble, 0, column);
		}

		private void RemoveCover(GameObject bubble)
		{
			var colorBubble = bubble.GetComponent<ColorBubble>();
			var coverType = colorBubble.CoverType;
			var pos = colorBubble.transform.position;
			colorBubble.CoverType = CoverType.None;

			if (coverType == CoverType.Ice)
				SoundPlayer.PlaySoundFx("Ice");
			else if (coverType == CoverType.Cloud)
				SoundPlayer.PlaySoundFx("Cloud");
			
			var cover = bubble.transform.GetChild(1).gameObject;
			var seq = DOTween.Sequence();
			seq.AppendCallback(() =>
			{
				var animator = cover.GetComponent<Animator>();
				if (animator != null && cover.activeInHierarchy)
					cover.GetComponent<Animator>().SetTrigger("Explode");
			});
			seq.AppendInterval(0.1f);
			seq.AppendCallback(() =>
			{
				var fx = fxPool.GetCoverParticlePool(coverType).GetObject();
				fx.transform.position = pos;
				cover.GetComponent<PooledObject>().Pool.ReturnObject(cover);
			});
		}
		
		private void CheckGoals()
		{
			if (GameWon || GameLost)
				return;
			
			var allGoalsCompleted = true;
			foreach (var goal in levelInfo.Goals)
			{
				if (!goal.IsComplete(GameState))
				{
					allGoalsCompleted = false;
					break;
				}
			}

			if (allGoalsCompleted && !GameWon)
			{
				GameWon = true;
				EndGame();
				
                var nextLevel = PlayerPrefs.GetInt("next_level");
                if (nextLevel == 0)
                    nextLevel = 1;
                if (levelInfo.Number == nextLevel)
                {
                    PlayerPrefs.SetInt("next_level", levelInfo.Number + 1);
                    PlayerPrefs.SetInt("unlocked_next_level", 1);
                }
                else
                {
                    PlayerPrefs.SetInt("unlocked_next_level", 0);
                }

				if (playerBubbles.NumBubblesLeft > 1)
				{
					gameScreen.OpenLevelCompletedAnimation();
					playerBubbles.PlayEndOfGameSequence();
				}
				else
				{
					gameScreen.StartCoroutine(gameScreen.OpenWinPopupAsync());
				}
			}

			if (!allGoalsCompleted && playerBubbles.NumBubblesLeft <= 1 && !playerBubbles.HasBubblesLeftToShoot)
			{
				GameLost = true;
				EndGame();
				
				gameScreen.StartCoroutine(gameScreen.OpenOutOfBubblesPopupAsync());
			}
		}
		
		public void StartGame()
		{
			GameStarted = true;
			DOTween.SetTweensCapacity(500, 200);

            ////logic for 3 mins
            if (isTimedSession)
			{
				timeExpired = false;
				sessionTimeLeft = sessionDurationSeconds;
				UpdateTimerUi();
			}

            if (timeUpText) timeUpText.gameObject.SetActive(false);
        }




		public void EndGame()
		{
			GameStarted = false;
			playerBubbles.OnGameEnded();
		}
		
		public void RestartGame()
		{
			gameScreen.OnGameRestarted();
			gameScreen.InitializeLevel();
			StartGame();
		}

		public void ContinueGame()
		{
			GameStarted = true;
			GameWon = false;
			GameLost = false;
			gameScreen.OnGameContinued();
			playerBubbles.OnGameContinued();
		}
	}
}
