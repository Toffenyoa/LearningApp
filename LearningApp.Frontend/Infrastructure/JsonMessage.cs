using System;
using System.Collections.Generic;
using System.Text;

namespace LearningApp.Frontend.Infrastructure
{
    internal class JsonMessage
    {
        public String Sender { get; set; } = ""; // Redundant, kept for learning purposes
        public String Content { get; set; } = "";

        // Object to be bound by ASP.ET
        public JsonMessage(String sender = "Android", String content = "")
        {
            Sender = sender;
            Content = content;
        }
    }
}
