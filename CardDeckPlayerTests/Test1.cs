using Microsoft.VisualStudio.TestTools.UnitTesting;
using CardDeckPlayer;
using System;
using System.IO;

namespace CardDeckPlayerTests
{
    [TestClass]
    [DoNotParallelize]
    public class PlayerTests
    {
        [TestMethod]
        public void AddCard_ShouldIncreaseCount_AndHasCardsTrue()
        {
            var player = new Player();

            player.AddCard(new Card(Rank.Ace, Suit.Spades));

            Assert.AreEqual(1, player.getCardCount());
            Assert.IsTrue(player.hasCards());
        }

        [TestMethod]
        public void RemoveCard_WithInvalidIndex_ShouldNotChangeCount()
        {
            var player = new Player();
            player.AddCard(new Card(Rank.Two, Suit.Hearts));

            player.RemoveCard(-1);
            player.RemoveCard(999);

            Assert.AreEqual(1, player.getCardCount());
        }

        [TestMethod]
        public void DisplayCards_ShouldPrintEachCardLine()
        {
            var player = new Player();
            player.AddCard(new Card(Rank.Three, Suit.Diamonds));
            player.AddCard(new Card(Rank.Four, Suit.Clubs));

            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            player.displayCards();
            var output = stringWriter.ToString();

            StringAssert.Contains(output, "Three of Diamonds");
            StringAssert.Contains(output, "Four of Clubs");
        }

        [TestMethod]
        public void SortCards_ShouldOrderByRankThenSuit_BasedOnPrintedOrder()
        {
            var player = new Player();
            player.AddCard(new Card(Rank.King, Suit.Spades));
            player.AddCard(new Card(Rank.Five, Suit.Hearts));
            player.AddCard(new Card(Rank.Five, Suit.Clubs));
            player.AddCard(new Card(Rank.Ace, Suit.Diamonds));

            player.sortCards();

            var stringWriter = new StringWriter();
            Console.SetOut(stringWriter);

            player.displayCards();
            var text = stringWriter.ToString();

            // Expected printed order after sort:
            // Ace of Diamonds, Five of Clubs, Five of Hearts, King of Spades
            int aceDiamonds = text.IndexOf("Ace of Diamonds", StringComparison.Ordinal);
            int fiveClubs = text.IndexOf("Five of Clubs", StringComparison.Ordinal);
            int fiveHearts = text.IndexOf("Five of Hearts", StringComparison.Ordinal);
            int kingSpades = text.IndexOf("King of Spades", StringComparison.Ordinal);

            Assert.IsTrue(aceDiamonds >= 0 && fiveClubs > aceDiamonds && fiveHearts > fiveClubs && kingSpades > fiveHearts);
        }
    }

    [TestClass]
    public class DeckTests
    {
        [TestMethod]
        public void Constructor_ShouldCreate52UniqueCards()
        {
            var deck = new Deck();

            Assert.AreEqual(52, deck.Cards.Count);

            int duplicates = 0;

            for (int i = 0; i < deck.Cards.Count; i++)
            {
                for (int j = i + 1; j < deck.Cards.Count; j++)
                {
                    if (deck.Cards[i].Rank == deck.Cards[j].Rank &&
                        deck.Cards[i].Suit == deck.Cards[j].Suit)
                    {
                        duplicates++;
                    }
                }
            }

            Assert.AreEqual(0, duplicates);
        }

        [TestMethod]
        public void TakeTopCard_ShouldReturnFirstCard_AndReduceCount()
        {
            var deck = new Deck();
            var first = deck.Cards[0];

            var top = deck.TakeTopCard();

            Assert.IsNotNull(top);
            Assert.AreEqual(51, deck.Cards.Count);
            Assert.AreEqual((first.Rank, first.Suit), (top!.Rank, top.Suit));
        }

        [TestMethod]
        public void TakeTopCard_OnEmptyDeck_ShouldReturnNull()
        {
            var deck = new Deck();

            for (int i = 0; i < 52; i++)
                deck.TakeTopCard();

            var none = deck.TakeTopCard();

            Assert.IsNull(none);
        }

        [TestMethod]
        public void Shuffle_ShouldKeepAllCards_UsuallyChangeOrder()
        {
            var deck = new Deck();

            // cards before shuffle
            Card[] beforeShuffle = new Card[deck.Cards.Count];
            for (int i = 0; i < deck.Cards.Count; i++)
            {
                beforeShuffle[i] = deck.Cards[i];
            }

            // Shuffle
            deck.Shuffle();

            // cards after shuffle
            Card[] afterShuffle = new Card[deck.Cards.Count];
            for (int i = 0; i < deck.Cards.Count; i++)
            {
                afterShuffle[i] = deck.Cards[i];
            }

            // Check if order changed
            bool sameOrder = true;

            for (int i = 0; i < beforeShuffle.Length; i++)
            {
                if (beforeShuffle[i].Rank != afterShuffle[i].Rank ||
                    beforeShuffle[i].Suit != afterShuffle[i].Suit)
                {
                    sameOrder = false;
                    break;
                }
            }
            Assert.IsFalse(sameOrder);
        }

        [TestMethod]
        public void Cut_WithInvalidIndex_ShouldDoNothing()
        {
            var deck = new Deck();

            Card[] deckCopy = new Card[deck.Cards.Count];
            for (int i = 0; i < deck.Cards.Count; i++)
            {
                deckCopy[i] = deck.Cards[i];
            }

            deck.Cut(0);
            deck.Cut(52);

            for (int i = 0; i < deckCopy.Length; i++)
            {
                Assert.AreEqual(deckCopy[i].Rank, deck.Cards[i].Rank);
                Assert.AreEqual(deckCopy[i].Suit, deck.Cards[i].Suit);
            }
        }

        [TestMethod]
        public void Cut_WithValidIndex_ShouldMoveTopNToBottom()
        {
            var deck = new Deck();

            Card[] top3 = new Card[3];
            for (int i = 0; i < 3; i++)
            {
                top3[i] = deck.Cards[i];
            }

            deck.Cut(3);

            Card[] last3 = new Card[3];
            for (int i = 0; i < 3; i++)
            {
                last3[i] = deck.Cards[deck.Cards.Count - 3 + i];
            }

            for (int i = 0; i < 3; i++)
            {
                Assert.AreEqual(top3[i].Rank, last3[i].Rank);
                Assert.AreEqual(top3[i].Suit, last3[i].Suit);
            }
        }
    }
    [TestClass]
    public class CardTests
    {
        [TestMethod]
        public void Constructor_ShouldSetRankSuit_AndDefaultFaceUpTrue()
        {
            var card = new Card(Rank.Ten, Suit.Hearts);

            Assert.AreEqual(Rank.Ten, card.Rank);
            Assert.AreEqual(Suit.Hearts, card.Suit);
            Assert.IsTrue(card.FaceUp);
        }

        [TestMethod]
        public void FlipOver_ShouldToggleFaceUpFlag()
        {
            var card = new Card(Rank.Ace, Suit.Spades);

            Assert.IsTrue(card.FaceUp);
            card.FlipOver();
            Assert.IsFalse(card.FaceUp);
            card.FlipOver();
            Assert.IsTrue(card.FaceUp);
        }

        [TestMethod]
        public void ToString_ShouldRespectFaceUpState()
        {
            var card = new Card(Rank.Queen, Suit.Diamonds);

            StringAssert.Contains(card.ToString(), "Queen");
            StringAssert.Contains(card.ToString(), "Diamonds");

            card.FlipOver();
            Assert.AreEqual("Card is faced down", card.ToString());
        }
    }
}