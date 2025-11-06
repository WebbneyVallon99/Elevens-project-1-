namespace ElevensCardGame
{
    public enum Suit { Hearts, Diamonds, Clubs, Spades }
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }

    public class Card
    {
        public Suit Suit { get; }
        public Rank Rank { get; }
        public bool IsFaceUp { get; set; }

        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
            IsFaceUp = true;
        }

        public int NumericValue => (int)Rank;

        public override string ToString()
        {
            string rankStr = Rank switch
            {
                Rank.Ace => "A",
                Rank.Jack => "J",
                Rank.Queen => "Q",
                Rank.King => "K",
                _ => ((int)Rank).ToString()
            };

            char suitChar = Suit switch
            {
                Suit.Hearts => '♥',
                Suit.Diamonds => '♦',
                Suit.Clubs => '♣',
                Suit.Spades => '♠',
                _ => '?'
            };

            return $"{rankStr}{suitChar}";
        }
    }

    public class Deck
    {
        private List<Card> cards;
        private Random random;

        public Deck()
        {
            random = new Random();
            cards = new List<Card>();
            InitializeDeck();
        }

        private void InitializeDeck()
        {
            cards.Clear();
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    cards.Add(new Card(suit, rank));
                }
            }
            Shuffle();
        }

        public void Shuffle()
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                Card temp = cards[i];
                cards[i] = cards[j];
                cards[j] = temp;
            }
        }

        public Card DrawCard()
        {
            if (cards.Count == 0)
                return null;

            Card card = cards[0];
            cards.RemoveAt(0);
            return card;
        }

        public int CardsRemaining => cards.Count;
    }

    public class ElevensGame
    {
        private Deck deck;
        private List<Card> table;
        private int score;

        public ElevensGame()
        {
            deck = new Deck();
            table = new List<Card>();
            score = 0;
            DealInitialCards();
        }

        public void DealInitialCards()
        {
            table.Clear();
            for (int i = 0; i < 9; i++)
            {
                table.Add(deck.DrawCard());
            }
        }

        public void DisplayGame()
        {
            Console.Clear();
            Console.WriteLine("=== ELEVENS CARD GAME ===");
            Console.WriteLine($"Score: {score} | Cards remaining: {deck.CardsRemaining}");
            Console.WriteLine();

            // Display cards in a 3x3 grid
            for (int i = 0; i < 9; i++)
            {
                if (i < table.Count)
                {
                    Console.Write($"[{i + 1:00}] {table[i]}   ");
                }
                else
                {
                    Console.Write($"[{i + 1:00}] ---   ");
                }

                if ((i + 1) % 3 == 0)
                    Console.WriteLine();
            }

            Console.WriteLine("\nCommands:");
            Console.WriteLine("1-9: Select card by position");
            Console.WriteLine("d: Draw new cards (if no moves available)");
            Console.WriteLine("q: Quit game");
            Console.WriteLine();
        }

        public bool IsValidPair(int index1, int index2)
        {
            if (index1 < 0 || index1 >= table.Count || index2 < 0 || index2 >= table.Count || index1 == index2)
                return false;

            Card card1 = table[index1];
            Card card2 = table[index2];

            // Check if pair sums to 11 (face cards have value 0 for pairing)
            int value1 = card1.NumericValue <= 10 ? card1.NumericValue : 0;
            int value2 = card2.NumericValue <= 10 ? card2.NumericValue : 0;

            return value1 + value2 == 11;
        }

        public bool IsValidJQK(int jackIndex, int queenIndex, int kingIndex)
        {
            if (jackIndex < 0 || jackIndex >= table.Count ||
                queenIndex < 0 || queenIndex >= table.Count ||
                kingIndex < 0 || kingIndex >= table.Count)
                return false;

            if (jackIndex == queenIndex || jackIndex == kingIndex || queenIndex == kingIndex)
                return false;

            Card card1 = table[jackIndex];
            Card card2 = table[queenIndex];
            Card card3 = table[kingIndex];

            return (card1.Rank == Rank.Jack && card2.Rank == Rank.Queen && card3.Rank == Rank.King) ||
                   (card1.Rank == Rank.Jack && card2.Rank == Rank.King && card3.Rank == Rank.Queen) ||
                   (card1.Rank == Rank.Queen && card2.Rank == Rank.Jack && card3.Rank == Rank.King) ||
                   (card1.Rank == Rank.Queen && card2.Rank == Rank.King && card3.Rank == Rank.Jack) ||
                   (card1.Rank == Rank.King && card2.Rank == Rank.Jack && card3.Rank == Rank.Queen) ||
                   (card1.Rank == Rank.King && card2.Rank == Rank.Queen && card3.Rank == Rank.Jack);
        }

        public bool RemoveCards(List<int> indices)
        {
            if (indices.Count == 2 && IsValidPair(indices[0], indices[1]))
            {
                RemoveCardsFromTable(indices);
                score += 10;
                return true;
            }
            else if (indices.Count == 3 && IsValidJQK(indices[0], indices[1], indices[2]))
            {
                RemoveCardsFromTable(indices);
                score += 15;
                return true;
            }
            return false;
        }

        private void RemoveCardsFromTable(List<int> indices)
        {
            // Remove cards from highest index to lowest to maintain correct indices
            var sortedIndices = indices.OrderByDescending(i => i).ToList();
            foreach (int index in sortedIndices)
            {
                table.RemoveAt(index);
            }

            // Fill empty spots from deck
            while (table.Count < 9 && deck.CardsRemaining > 0)
            {
                table.Add(deck.DrawCard());
            }
        }

        public bool CanMakeMove()
        {
            // Check for pairs that sum to 11
            for (int i = 0; i < table.Count; i++)
            {
                for (int j = i + 1; j < table.Count; j++)
                {
                    if (IsValidPair(i, j))
                        return true;
                }
            }

            // Check for J-Q-K combination
            var faceCards = table.Where(c => c.Rank == Rank.Jack || c.Rank == Rank.Queen || c.Rank == Rank.King).ToList();
            if (faceCards.Count(c => c.Rank == Rank.Jack) >= 1 &&
                faceCards.Count(c => c.Rank == Rank.Queen) >= 1 &&
                faceCards.Count(c => c.Rank == Rank.King) >= 1)
                return true;

            return false;
        }

        public bool IsGameWon()
        {
            return table.Count == 0 && deck.CardsRemaining == 0;
        }

        public bool IsGameOver()
        {
            return !CanMakeMove() && deck.CardsRemaining == 0;
        }

        public void Play()
        {
            while (true)
            {
                DisplayGame();

                if (IsGameWon())
                {
                    Console.WriteLine("You won the game!");
                    Console.WriteLine($"Final Score: {score}");
                    break;
                }

                if (IsGameOver())
                {
                    Console.WriteLine("No more moves you lost .");
                    Console.WriteLine($"Final Score: {score}");
                    break;
                }

                Console.Write("Enter your move: ");
                string input = Console.ReadLine()?.ToLower();

                if (input == "q")
                {
                    Console.WriteLine("Thanks for playing!");
                    break;
                }
                else if (input == "d")
                {
                    if (!CanMakeMove())
                    {
                        // Replace all table cards
                        while (table.Count > 0 && deck.CardsRemaining > 0)
                        {
                            table.RemoveAt(0);
                            table.Add(deck.DrawCard());
                        }
                        score -= 5; // Penalty for redrawing
                    }
                    else
                    {
                        Console.WriteLine("You can still move");
                        Console.ReadKey();
                    }
                }
                else if (int.TryParse(input, out int cardNum) && cardNum >= 1 && cardNum <= 9)
                {
                    int index = cardNum - 1;
                    if (index < table.Count)
                    {
                        Console.Write("Select second card (1-9): ");
                        if (int.TryParse(Console.ReadLine(), out int cardNum2) && cardNum2 >= 1 && cardNum2 <= 9)
                        {
                            int index2 = cardNum2 - 1;
                            if (RemoveCards(new List<int> { index, index2 }))
                            {
                                Console.WriteLine("Valid pair removed!");
                            }
                            else
                            {
                                Console.Write("Not a valid pair. Try third card for J-Q-K? (y/n): ");
                                if (Console.ReadLine()?.ToLower() == "y")
                                {
                                    Console.Write("Select third card (1-9): ");
                                    if (int.TryParse(Console.ReadLine(), out int cardNum3) && cardNum3 >= 1 && cardNum3 <= 9)
                                    {
                                        int index3 = cardNum3 - 1;
                                        if (RemoveCards(new List<int> { index, index2, index3 }))
                                        {
                                            Console.WriteLine("Valid J-Q-K combination removed!");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid combination! Press any key to continue...");
                                            Console.ReadKey();
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Invalid move! Press any key to continue...");
                                    Console.ReadKey();
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input! Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Elevens Card Game!");
            Console.WriteLine("Rules:");
            Console.WriteLine("- Remove pairs of cards that sum to 11 (A=1, J/Q/K=0 for pairing)");
            Console.WriteLine("- Remove Jack, Queen, and King together");
            Console.WriteLine("- Use 'd' to draw new cards when no moves available");
            Console.WriteLine("\nPress any key to start...");
            Console.ReadKey();

            ElevensGame game = new ElevensGame();
            game.Play();
        }
    }
}