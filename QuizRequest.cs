using System;
using System.Collections.Generic;
using System.Text;

namespace MCQ_Generator
{
    public class QuizRequest
    {
        public string? Subject { get; set; }
        public string? Topic { get; set; }
        public string? Difficulty { get; set; }
        public int NumQuestions { get; set; }
    }
}
