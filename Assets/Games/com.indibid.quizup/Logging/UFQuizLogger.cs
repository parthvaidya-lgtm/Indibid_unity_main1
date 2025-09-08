using System;
using UnityEngine;

namespace com.indibid.quizup
{
    public static class UFQuizLogger
    {
        public static UFQuizLogData LogData { get; private set; } = new UFQuizLogData();

        public static void Reset()
        {
            LogData = new UFQuizLogData();
        }

        //  Convert current time to IST (Unix timestamp in ms)
        private static long GetISTUnixTime()
        {
            DateTimeOffset utcNow = DateTimeOffset.UtcNow;
            TimeSpan istOffset = TimeSpan.FromHours(5.5); // UTC+5:30
            DateTimeOffset istNow = utcNow.ToOffset(istOffset);
            return istNow.ToUnixTimeMilliseconds();
        }

        //  Call this when a new question is shown
        public static long MarkQuestionStart()
        {
            return GetISTUnixTime();
        }

        //public static void AddAnswer(string questionId, string difficulty, string selectedOption, bool isCorrect, long questionStart)
        //{
        //    long endTime = GetISTUnixTime();

        //    LogData.entries.Add(new UFQuizLogEntry
        //    {
        //        type = "answer",
        //        question_id = questionId,
        //        difficulty_level = difficulty,
        //        selected_option = selectedOption,
        //        is_correct = isCorrect,

        //        question_start_time = questionStart,
        //        question_end_time = endTime,
        //        time_spent_ms = endTime - questionStart,

        //        timestamp = endTime //  Event timestamp in IST
        //    });
        //}



        //public static void AddLifeline(string questionId, string difficulty, string lifelineId, long questionStart)
        //{
        //    long endTime = GetISTUnixTime();
        //    Debug.Log($"[QUIZ LOG] Lifeline added to LogData, total entries = {LogData.entries.Count}");
        //    LogData.entries.Add(new UFQuizLogEntry
        //    {
        //        type = "lifeline",
        //        question_id = questionId,
        //        difficulty_level = difficulty,
        //        lifeline_id = lifelineId,

        //        question_start_time = questionStart,
        //        question_end_time = endTime,
        //        time_spent_ms = endTime - questionStart,

        //        timestamp = endTime //  Event timestamp in IST
        //    });
        //}

        // Instead of making a new log entry, attach lifeline to the latest "answer"

        public static void AddAnswer(string questionId, string difficulty, string selectedOption, bool isCorrect, long questionStart, int streak)
        {
            long endTime = GetISTUnixTime();

            LogData.entries.Add(new UFQuizLogEntry
            {
                type = "answer",
                question_id = questionId,
                difficulty_level = difficulty,
                selected_option = selectedOption,
                is_correct = isCorrect,

                question_start_time = questionStart,
                question_end_time = endTime,
                time_spent_ms = endTime - questionStart,

                streak = streak, //streak value
                timestamp = endTime // Event timestamp in IST
            });
        }

        // Attach lifeline_id to the latest answer entry
        public static void AddLifeline(string lifelineId)
        {
            if (LogData.entries.Count == 0)
            {
                Debug.LogWarning("[QUIZ LOG] No entries found to attach lifeline!");
                return;
            }

            var lastEntry = LogData.entries[LogData.entries.Count - 1];
            if (lastEntry.type == "answer")
            {
                lastEntry.lifeline_id = lifelineId;
                Debug.Log($"[QUIZ LOG] Lifeline {lifelineId} attached to last answer (QID={lastEntry.question_id})");
            }
            else
            {
                Debug.LogWarning("[QUIZ LOG] Last entry is not an answer, lifeline not attached!");
            }
        }



    }
}