using FlashCardsApp.Infrastructure;
using FlashCardsApp.Models;
using FlashCardsApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace FlashCardsApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataService _dataService;

        public ObservableCollection<Deck> Decks { get; set; }

        private Deck _selectedDeck;
        public Deck SelectedDeck
        {
            get => _selectedDeck;
            set { _selectedDeck = value; OnPropertyChanged(); OnPropertyChanged(nameof(CurrentDeckCardsDisplay)); }
        }

        private Card _currentCard;
        public Card CurrentCard
        {
            get => _currentCard;
            set
            {
                _currentCard = value;
                OnPropertyChanged();
                IsAnswerVisible = false;
            }
        }

        private bool _isAnswerVisible;
        public bool IsAnswerVisible
        {
            get => _isAnswerVisible;
            set { _isAnswerVisible = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
            }
        }

        public IEnumerable<Card> CurrentDeckCardsDisplay
        {
            get
            {
                if (SelectedDeck == null) return null;
                if (string.IsNullOrWhiteSpace(SearchText)) return SelectedDeck.Cards;
                return SelectedDeck.Cards.Where(c => c.Question.Contains(SearchText) || c.Answer.Contains(SearchText));
            }
        }

        public RelayCommand AddDeckCommand { get; }
        public RelayCommand RemoveDeckCommand { get; }
        public RelayCommand AddCardCommand { get; }
        public RelayCommand RemoveCardCommand { get; }
        public RelayCommand NextCardCommand { get; }
        public RelayCommand FlipCardCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand LoadCommand { get; }

        public RelayCommand ShowStatsCommand { get; }

        public MainViewModel()
        {
            _dataService = new DataService();
            Decks = new ObservableCollection<Deck>();

            var loadedDecks = _dataService.LoadDecks();
            foreach (var d in loadedDecks) Decks.Add(d);

            AddDeckCommand = new RelayCommand(o =>
            {
                Decks.Add(new Deck { Name = "New Deck " + (Decks.Count + 1) });
            });

            RemoveDeckCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null) Decks.Remove(SelectedDeck);
            }, o => SelectedDeck != null);

            AddCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null)
                {
                    var newCard = new Card { Question = "New Question", Answer = "New Answer" };
                    SelectedDeck.Cards.Add(newCard);
                    CurrentCard = newCard;
                    OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                }
            }, o => SelectedDeck != null);

            RemoveCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null && o is Card card)
                {
                    SelectedDeck.Cards.Remove(card);
                    OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                }
            });

            NextCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null && SelectedDeck.Cards.Count > 0)
                {
                    var rand = new System.Random();
                    int index = rand.Next(SelectedDeck.Cards.Count);
                    CurrentCard = SelectedDeck.Cards[index];
                }
            }, o => SelectedDeck != null && SelectedDeck.Cards.Count > 0);

            FlipCardCommand = new RelayCommand(o => IsAnswerVisible = !IsAnswerVisible, o => CurrentCard != null);

            SaveCommand = new RelayCommand(o => _dataService.SaveDecks(Decks));

            ShowStatsCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null)
                {
                    MessageBox.Show($"Total Cards: {SelectedDeck.Cards.Count}\nDeck: {SelectedDeck.Name}", "Session Statistics");
                }
            });

        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}