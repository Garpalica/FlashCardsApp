using System;

namespace FlashCardsApp.Models
{
    public class Card
    {
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public bool IsKnown { get; set; } = false;
        public string ImagePath { get; set; }
        public string Tag { get; set; } = "General";
        public string CardColor { get; set; } = "#FFFFFF"; 
        public int FontSize { get; set; } = 20;
        public string FontWeight { get; set; } = "Normal";
        public string TextColor { get; set; } = "Black";
    }
}