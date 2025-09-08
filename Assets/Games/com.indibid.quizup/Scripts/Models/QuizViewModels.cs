using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace com.indibid.quizup
{
    public class QuestionResult
    {
        public bool IsCorrect { get; set; } = false;
        public int LifelinesUsed { get; set; } = 0;
        public float TimeTaken { get; set; } = GameConstants.QUESTION_DURATION;
    }
    
    public class Question
    {
        public int Id { get; private set; }
        public string QuestionText { get; private set; }
        public string Category { get; private set; }
        public string Difficulty { get; private set; }
        public string Hint { get; private set; }

        private Dictionary<string, string> m_Options;
        public IReadOnlyDictionary<string, string> Options => m_Options;
        
        public string CorrectOption { get; private set; }
        
        public QuestionResult Result { get; set; }
        
        public Question(QuestionData data)
        {
            Set(data);
        }

        public void Set(QuestionData data)
        {
            Id = data.question_id;
            QuestionText = data.question_text;
            Category = data.category;
            Difficulty = data.difficulty_level;
            Hint = data.hint;
            m_Options = data.options;
            CorrectOption = data.correct_answer;
            Result = new QuestionResult();
        }

        public bool IsCorrectAnswer(string option)
        {
            return CorrectOption == option;
        }

        public void ShuffleOptions()
        {
            // Step 1: Extract the options and shuffle
            var optionList = m_Options.ToList();
            System.Random rng = new System.Random(System.Guid.NewGuid().GetHashCode()); // Better RNG seed
            int n = optionList.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (optionList[k], optionList[n]) = (optionList[n], optionList[k]);
            }

            // Step 2: Generate new option keys ('A', 'B', 'C', 'D') randomly
            var shuffledKeys = new List<string> { "A", "B", "C", "D" };
            for (int i = shuffledKeys.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (shuffledKeys[i], shuffledKeys[j]) = (shuffledKeys[j], shuffledKeys[i]);
            }

            // Step 3: Rebuild the shuffled options dictionary
            var shuffledOptions = new Dictionary<string, string>();
            for (int i = 0; i < optionList.Count; i++)
            {
                shuffledOptions.Add(shuffledKeys[i], optionList[i].Value);
            }

            // Step 4: Update the correct option key
            CorrectOption = shuffledOptions.FirstOrDefault(o => o.Value == m_Options[CorrectOption]).Key;

            // Step 5: Assign the shuffled dictionary back to m_Options
            m_Options = shuffledOptions;
        }
    }
}