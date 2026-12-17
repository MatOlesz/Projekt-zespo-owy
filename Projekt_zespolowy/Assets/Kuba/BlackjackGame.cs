using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Suit { Hearts, Diamonds, Clubs, Spades }
public enum Rank { Two = 2, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King, Ace }

public class Card
{
    public Suit suit;
    public Rank rank;

    public Card(Suit s, Rank r) { suit = s; rank = r; }

    public int Value
    {
        get
        {
            if (rank == Rank.Ace) return 11;
            if (rank >= Rank.Ten) return 10;
            return (int)rank;
        }
    }

    public string ShortRank
    {
        get
        {
            switch (rank)
            {
                case Rank.Jack: return "J";
                case Rank.Queen: return "Q";
                case Rank.King: return "K";
                case Rank.Ace: return "A";
                default: return ((int)rank).ToString();
            }
        }
    }

    public string SuitSymbol
    {
        get
        {
            switch (suit)
            {
                case Suit.Hearts: return "♥";
                case Suit.Diamonds: return "♦";
                case Suit.Clubs: return "♣";
                case Suit.Spades: return "♠";
                default: return "";
            }
        }
    }

    public bool IsRed { get { return suit == Suit.Hearts || suit == Suit.Diamonds; } }
}

public class Deck
{
    private List<Card> cards = new List<Card>();
    public int Count { get { return cards.Count; } }

    public Deck() { Reset(); }

    public void Reset()
    {
        cards.Clear();
        foreach (Suit s in System.Enum.GetValues(typeof(Suit)))
            foreach (Rank r in System.Enum.GetValues(typeof(Rank)))
                cards.Add(new Card(s, r));
        Shuffle();
    }

    private void Shuffle()
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Card tmp = cards[i];
            cards[i] = cards[j];
            cards[j] = tmp;
        }
    }

    public Card Draw()
    {
        if (cards.Count == 0) Reset();
        Card c = cards[cards.Count - 1];
        cards.RemoveAt(cards.Count - 1);
        return c;
    }
}

public class Hand
{
    public List<Card> cards = new List<Card>();

    public void Add(Card c) { cards.Add(c); }
    public void Clear() { cards.Clear(); }

    public int Total
    {
        get
        {
            int total = 0, aces = 0;
            foreach (Card c in cards)
            {
                total += c.Value;
                if (c.rank == Rank.Ace) aces++;
            }
            while (total > 21 && aces > 0) { total -= 10; aces--; }
            return total;
        }
    }

    public bool IsBlackjack { get { return cards.Count == 2 && Total == 21; } }
    public bool IsBust { get { return Total > 21; } }
}

public class BlackjackGame : MonoBehaviour
{
    private enum State { Betting, PlayerTurn, RoundOver }

    public int startingMoney = 1000;
    public int minBet = 10;

    private Deck deck;
    private Hand player = new Hand();
    private Hand dealer = new Hand();
    private State state = State.Betting;

    private int money;
    private int bet = 50;
    private int currentBet;
    private bool dealerHidden;
    private string message = "";

    private GUIStyle cardStyle;
    private GUIStyle headerStyle;
    private GUIStyle balanceStyle;
    private GUIStyle msgStyle;
    private GUIStyle btnStyle;
    private Texture2D cardTex;
    private Texture2D hiddenCardTex;

    void Start()
    {
        money = startingMoney;
        deck = new Deck();

        cardTex = MakeTex(2, 2, new Color(0.96f, 0.96f, 0.94f));
        hiddenCardTex = MakeTex(2, 2, new Color(0.65f, 0.12f, 0.12f));
    }

    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++) pix[i] = col;
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
    }

    void StartRound()
    {
        if (bet < minBet || bet > money) return;
        if (deck.Count < 15) deck.Reset();

        money -= bet;
        currentBet = bet;
        player.Clear();
        dealer.Clear();

        player.Add(deck.Draw());
        dealer.Add(deck.Draw());
        player.Add(deck.Draw());
        dealer.Add(deck.Draw());

        dealerHidden = true;
        state = State.PlayerTurn;
        message = "Your turn: Hit or Stand";

        if (player.IsBlackjack || dealer.IsBlackjack) EndRound();
    }

    void Hit()
    {
        player.Add(deck.Draw());
        if (player.IsBust) EndRound();
        else if (player.Total == 21) Stand();
    }

    void Stand()
    {
        dealerHidden = false;
        while (dealer.Total < 17) dealer.Add(deck.Draw());
        EndRound();
    }

    void DoubleDown()
    {
        if (player.cards.Count != 2 || money < currentBet) return;
        money -= currentBet;
        currentBet *= 2;
        player.Add(deck.Draw());
        if (player.IsBust) EndRound();
        else Stand();
    }

    void EndRound()
    {
        dealerHidden = false;
        state = State.RoundOver;

        if (player.IsBust)
            message = "BUST! You lose -$" + currentBet;
        else if (player.IsBlackjack && dealer.IsBlackjack)
        {
            money += currentBet;
            message = "PUSH - Both have Blackjack!";
        }
        else if (player.IsBlackjack)
        {
            int win = Mathf.RoundToInt(currentBet * 2.5f);
            money += win;
            message = "BLACKJACK! You win +$" + (win - currentBet);
        }
        else if (dealer.IsBlackjack)
            message = "Dealer has Blackjack! You lose -$" + currentBet;
        else if (dealer.IsBust || player.Total > dealer.Total)
        {
            money += currentBet * 2;
            message = (dealer.IsBust ? "Dealer busts! " : "You win! ") + "+$" + currentBet;
        }
        else if (player.Total == dealer.Total)
        {
            money += currentBet;
            message = "PUSH - Bet returned";
        }
        else
            message = "Dealer wins! -$" + currentBet;

        if (money <= 0) message += " (Bankrupt!)";
    }

    void NextRound()
    {
        if (money <= 0)
        {
            money = startingMoney;
            deck.Reset();
        }
        bet = Mathf.Clamp(bet, Mathf.Min(minBet, money), money);
        state = State.Betting;
        message = "";
    }

    void InitStyles()
    {
        if (cardStyle != null) return;

        cardStyle = new GUIStyle(GUI.skin.box);
        cardStyle.fontSize = 32;
        cardStyle.fontStyle = FontStyle.Bold;
        cardStyle.alignment = TextAnchor.MiddleCenter;
        cardStyle.richText = true;

        headerStyle = new GUIStyle(GUI.skin.label);
        headerStyle.fontSize = 28;
        headerStyle.fontStyle = FontStyle.Bold;
        headerStyle.alignment = TextAnchor.MiddleCenter;
        headerStyle.normal.textColor = Color.black;

        balanceStyle = new GUIStyle(GUI.skin.label);
        balanceStyle.fontSize = 28;
        balanceStyle.fontStyle = FontStyle.Bold;
        balanceStyle.alignment = TextAnchor.MiddleRight;
        balanceStyle.normal.textColor = Color.black;

        msgStyle = new GUIStyle(GUI.skin.label);
        msgStyle.fontSize = 30;
        msgStyle.fontStyle = FontStyle.Bold;
        msgStyle.alignment = TextAnchor.MiddleCenter;
        msgStyle.normal.textColor = Color.black;

        btnStyle = new GUIStyle(GUI.skin.button);
        btnStyle.fontSize = 24;
        btnStyle.fontStyle = FontStyle.Bold;
    }

    void DrawCardsRow(Hand h, bool hideSecond)
    {
        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (h.cards.Count == 0)
        {
            cardStyle.normal.background = hiddenCardTex;
            GUILayout.Box("<color=#ffffff88>?</color>", cardStyle, GUILayout.Width(100), GUILayout.Height(140));
        }
        else
        {
            for (int i = 0; i < h.cards.Count; i++)
            {
                if (i == 1 && hideSecond)
                {
                    cardStyle.normal.background = hiddenCardTex;
                    GUILayout.Box("<color=white>★</color>", cardStyle, GUILayout.Width(100), GUILayout.Height(140));
                }
                else
                {
                    cardStyle.normal.background = cardTex;
                    Card c = h.cards[i];
                    string col = c.IsRed ? "#cc1111" : "#111111";
                    string label = "<color=" + col + ">" + c.ShortRank + "\n" + c.SuitSymbol + "</color>";
                    GUILayout.Box(label, cardStyle, GUILayout.Width(100), GUILayout.Height(140));
                }
                GUILayout.Space(12);
            }
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
    }

    void OnGUI()
    {
        InitStyles();

        GUILayout.BeginArea(new Rect(40, 20, Screen.width - 80, Screen.height - 40));

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("← BACK TO LOBBY", btnStyle, GUILayout.Width(240), GUILayout.Height(50)))
        {
            SceneManager.LoadScene("MainHub");
        }
        GUILayout.FlexibleSpace();
        GUILayout.Label("BALANCE: $" + money + "     |     BET: $" + (state == State.Betting ? bet : currentBet), balanceStyle, GUILayout.Height(50));
        GUILayout.EndHorizontal();

        GUILayout.Space(140);

        string dealerPoints = (dealer.cards.Count == 0 || dealerHidden) ? "?" : dealer.Total.ToString();
        GUILayout.Label("DEALER (Total: " + dealerPoints + ")", headerStyle);
        GUILayout.Space(5);
        DrawCardsRow(dealer, dealerHidden);

        GUILayout.Space(15);

        GUILayout.Label(message, msgStyle, GUILayout.Height(35));

        GUILayout.Space(15);

        string playerPoints = player.cards.Count == 0 ? "0" : player.Total.ToString();
        GUILayout.Label("PLAYER (Total: " + playerPoints + ")", headerStyle);
        GUILayout.Space(5);
        DrawCardsRow(player, false);

        GUILayout.FlexibleSpace();

        GUILayoutOption btnH = GUILayout.Height(60);
        GUILayoutOption btnW = GUILayout.Width(160);

        GUILayout.BeginHorizontal();
        GUILayout.FlexibleSpace();

        if (state == State.Betting)
        {
            if (GUILayout.Button("-$50", btnStyle, GUILayout.Width(110), btnH)) bet = Mathf.Max(minBet, bet - 50);
            if (GUILayout.Button("-$10", btnStyle, GUILayout.Width(110), btnH)) bet = Mathf.Max(minBet, bet - 10);
            if (GUILayout.Button("+$10", btnStyle, GUILayout.Width(110), btnH)) bet = Mathf.Min(money, bet + 10);
            if (GUILayout.Button("+$50", btnStyle, GUILayout.Width(110), btnH)) bet = Mathf.Min(money, bet + 50);
            GUILayout.Space(20);
            if (GUILayout.Button("DEAL", btnStyle, GUILayout.Width(240), btnH)) StartRound();
        }
        else if (state == State.PlayerTurn)
        {
            if (GUILayout.Button("HIT", btnStyle, btnW, btnH)) Hit();
            GUILayout.Space(15);
            if (GUILayout.Button("STAND", btnStyle, btnW, btnH)) Stand();
            if (player.cards.Count == 2 && money >= currentBet)
            {
                GUILayout.Space(15);
                if (GUILayout.Button("DOUBLE", btnStyle, btnW, btnH)) DoubleDown();
            }
        }
        else
        {
            if (GUILayout.Button(money <= 0 ? "NEW GAME" : "NEXT ROUND", btnStyle, GUILayout.Width(280), btnH)) NextRound();
        }

        GUILayout.FlexibleSpace();
        GUILayout.EndHorizontal();
        GUILayout.Space(20);

        GUILayout.EndArea();
    }
}