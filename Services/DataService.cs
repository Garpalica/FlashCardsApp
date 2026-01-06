using FlashCardsApp.Models;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace FlashCardsApp.Services
{
    public class DataService
    {
        private const string FilePath = "flashcards_data.json";

        public void SaveDecks(ObservableCollection<Deck> decks)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(decks, options);
            File.WriteAllText(FilePath, jsonString);
        }

        public ObservableCollection<Deck> LoadDecks()
        {
            if (!File.Exists(FilePath))
                return new ObservableCollection<Deck>();

            string jsonString = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<ObservableCollection<Deck>>(jsonString)
                   ?? new ObservableCollection<Deck>();
        }
    }
}