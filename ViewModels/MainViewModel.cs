using FlashCardsApp.Infrastructure;
using FlashCardsApp.Models;
using FlashCardsApp.Services;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;

namespace FlashCardsApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataService _dataService;

        public ObservableCollection<Deck> Decks { get; set; }

        public List<string> AvailableColors { get; } = new List<string> { "#FFFFFF", "#FFEBEE", "#E8F5E9", "#E3F2FD", "#FFF3E0", "#F3E5F5" };
        public List<string> AvailableTextColors { get; } = new List<string> { "Black", "Blue", "Red", "Green", "Purple", "DarkGray" };
        public List<string> AvailableFontWeights { get; } = new List<string> { "Normal", "Bold" };
        public List<int> AvailableFontSizes { get; } = new List<int> { 12, 16, 20, 24, 28, 32 };

        private Deck _selectedDeck;
        public Deck SelectedDeck
        {
            get => _selectedDeck;
            set
            {
                _selectedDeck = value;
                FilterTag = "";
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                OnPropertyChanged(nameof(UniqueTags));
                OnPropertyChanged(nameof(StatusMessage));
            }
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
                OnPropertyChanged(nameof(StatusMessage));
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

        private string _filterTag;
        public string FilterTag
        {
            get => _filterTag;
            set
            {
                _filterTag = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
            }
        }

        public IEnumerable<string> UniqueTags
        {
            get
            {
                if (SelectedDeck == null) return null;
                var tags = SelectedDeck.Cards.Select(c => c.Tag).Distinct().ToList();
                tags.Insert(0, "");
                return tags;
            }
        }

        private int _sessionKnown = 0;
        private int _sessionUnknown = 0;

        public string StatusMessage
        {
            get
            {
                if (SelectedDeck == null) return "Please select a deck.";
                int cardIndex = SelectedDeck.Cards.IndexOf(CurrentCard) + 1;
                return $"Deck: {SelectedDeck.Name} | Cards: {SelectedDeck.Cards.Count} | Current: {cardIndex} | Score: +{_sessionKnown} / -{_sessionUnknown}";
            }
        }

        public IEnumerable<Card> CurrentDeckCardsDisplay
        {
            get
            {
                if (SelectedDeck == null) return null;

                var query = SelectedDeck.Cards.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    string lowerSearch = SearchText.ToLower();
                    query = query.Where(c => (c.Question != null && c.Question.ToLower().Contains(lowerSearch)) ||
                                             (c.Answer != null && c.Answer.ToLower().Contains(lowerSearch)));
                }

                if (!string.IsNullOrWhiteSpace(FilterTag))
                {
                    query = query.Where(c => (c.Tag ?? "") == FilterTag);
                }

                return query.ToList();
            }
        }

        public RelayCommand AddDeckCommand { get; }
        public RelayCommand RemoveDeckCommand { get; }
        public RelayCommand AddCardCommand { get; }
        public RelayCommand RemoveCardCommand { get; }
        public RelayCommand NextCardCommand { get; }
        public RelayCommand FlipCardCommand { get; }
        public RelayCommand SaveCommand { get; }
        public RelayCommand ExitCommand { get; }
        public RelayCommand ImportCommand { get; }
        public RelayCommand RateCardCommand { get; }

        public MainViewModel()
        {
            _dataService = new DataService();
            Decks = new ObservableCollection<Deck>();

            var loadedDecks = _dataService.LoadDecks();
            foreach (var d in loadedDecks) Decks.Add(d);

            AddDeckCommand = new RelayCommand(o => { Decks.Add(new Deck { Name = "New Deck " + (Decks.Count + 1) }); });

            RemoveDeckCommand = new RelayCommand(o => { if (SelectedDeck != null) Decks.Remove(SelectedDeck); }, o => SelectedDeck != null);

            AddCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null)
                {
                    var newCard = new Card { Question = "New Question", Answer = "New Answer", Tag = "General", CardColor = "#FFFFFF" };
                    SelectedDeck.Cards.Add(newCard);
                    CurrentCard = newCard;
                    OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                    OnPropertyChanged(nameof(UniqueTags));
                    OnPropertyChanged(nameof(StatusMessage));
                }
            }, o => SelectedDeck != null);

            RemoveCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null && o is Card card)
                {
                    SelectedDeck.Cards.Remove(card);
                    OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                    OnPropertyChanged(nameof(UniqueTags));
                    OnPropertyChanged(nameof(StatusMessage));
                }
            });

            NextCardCommand = new RelayCommand(o =>
            {
                if (SelectedDeck != null && SelectedDeck.Cards.Count > 0)
                {
                    var filteredList = CurrentDeckCardsDisplay.ToList();
                    if (filteredList.Count > 0)
                    {
                        var rand = new System.Random();
                        CurrentCard = filteredList[rand.Next(filteredList.Count)];
                    }
                }
            }, o => SelectedDeck != null && SelectedDeck.Cards.Count > 0);

            FlipCardCommand = new RelayCommand(o => IsAnswerVisible = !IsAnswerVisible, o => CurrentCard != null);

            SaveCommand = new RelayCommand(o =>
            {
                _dataService.SaveDecks(Decks);
                MessageBox.Show("Saved successfully!");
            });

            ExitCommand = new RelayCommand(o => Application.Current.Shutdown());

            ImportCommand = new RelayCommand(o =>
            {
                if (SelectedDeck == null) return;
                OpenFileDialog openFileDialog = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt" };
                if (openFileDialog.ShowDialog() == true)
                {
                    string[] lines = File.ReadAllLines(openFileDialog.FileName);
                    foreach (string line in lines)
                    {
                        var parts = line.Split(';');
                        if (parts.Length >= 2)
                        {
                            SelectedDeck.Cards.Add(new Card { Question = parts[0].Trim(), Answer = parts[1].Trim() });
                        }
                    }
                    OnPropertyChanged(nameof(CurrentDeckCardsDisplay));
                    OnPropertyChanged(nameof(UniqueTags));
                    MessageBox.Show($"Imported {lines.Length} cards.");
                }
            }, o => SelectedDeck != null);

            RateCardCommand = new RelayCommand(o =>
            {
                if (o is string rating)
                {
                    if (rating == "good") _sessionKnown++;
                    else _sessionUnknown++;

                    OnPropertyChanged(nameof(StatusMessage));
                    NextCardCommand.Execute(null);
                }
            }, o => CurrentCard != null);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}