using System.Collections.ObjectModel;

namespace FlashCardsApp.Models
{
    public class Deck
    {
        public string Name { get; set; } = "New Deck";
        public ObservableCollection<Card> Cards { get; set; } = new ObservableCollection<Card>();
    }
}