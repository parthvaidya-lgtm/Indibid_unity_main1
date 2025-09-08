using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace com.indibid.quizup
{
    [Serializable]
    public class QuestionData
    {
        public int question_id { get; set; }
        public string category { get; set; }
        public string difficulty_level { get; set; }
        public string question_text { get; set; }
        public Dictionary<string, string> options { get; set; }
        public string correct_answer { get; set; }
        public string hint { get; set; }
    }

    [Serializable]
    public class QuestionBankData
    {
        public List<QuestionData> questions { get; set; }

        public Dictionary<string, List<QuestionData>> GetCategorizedByDifficulty()
        {
            var questionMap = new Dictionary<string, List<QuestionData>>
            {
                [QuestionDiff.EASY] = new List<QuestionData>(),
                [QuestionDiff.MEDIUM] = new List<QuestionData>(),
                [QuestionDiff.HARD] = new List<QuestionData>()
            };
            
            foreach (var question in questions)
            {
                questionMap[question.difficulty_level].Add(question);
            }

            return questionMap;
        }
    }

    public static class QuestionDiff
    {
        public const string EASY = "Easy";
        public const string MEDIUM = "Medium";
        public const string HARD = "Hard";
    }
}
