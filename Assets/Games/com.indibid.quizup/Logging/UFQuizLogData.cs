using System;
using System.Collections.Generic;

namespace com.indibid.quizup
{
    //made by parth
    [Serializable]
    public class UFQuizLogEntry
    {
        public string type { get; set; }          // "answer" OR "lifeline"
        public string question_id { get; set; }   // always link to the question
        public string difficulty_level { get; set; }
        public string selected_option { get; set; }   // only for answers
        public bool? is_correct { get; set; }         // only for answers
        public string lifeline_id { get; set; }       // only for lifelines
        public long timestamp { get; set; }

        public int? streak { get; set; }   // <-- streak data

        public long question_start_time;  // new
        public long question_end_time;    // new
        public long time_spent_ms;        // new
    }

    [Serializable]
    public class UFQuizLogData
    {
        public List<UFQuizLogEntry> entries { get; set; } = new List<UFQuizLogEntry>();
    }
}