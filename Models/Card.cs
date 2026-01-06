using System;

namespace FlashCardsApp.Models
{
    public class Card
    {
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public bool IsKnown { get; set; } = false;
        public string ImagePath { get; set; }
    }
}