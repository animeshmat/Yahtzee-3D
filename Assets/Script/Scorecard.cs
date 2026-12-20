using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scorecard : MonoBehaviour
{
    private int lastScore;
    private int upperScore;
    private int lowerScore;
    private int grandTotal;
    private int upperTotal;
    private int yahtzeeBonusPoints;
    private int yahtzeeBonusCount;
    private bool upperBonusStillAvailable = true;

    private int[] faces = new int[5];
    private string currentPlayerName;
    private string yahtzeeBonusMarks;

    private DiceFaceReader faceReader;
    private Transform[] dice;
    private DiceRoller[] rollers;

    private Text playerNameText;
    private Text grandTotalText, lowerScoreText, upperSectionTotalText;
    private Text acesText, twosText, threesText, foursText, fivesText, sixesText;
    private Text upperTotalText, bonusUpText, finalUpperTotalText;
    private Text threeKindText, fourKindText, fullHouseText, smallStraightText, largeStraightText, chanceText, yahtzeeText;
    private Text yahBonusText, yatBonusText;
    private Button aceButton, twosButton, threeButton, fourButton, fiveButton, sixesButton;
    private Button threeKindButton, fourKindButton, fullHouseButton, smallStraightButton, largeStraightButton, chanceButton, yahtzeeButton;

    private static readonly Vector3[] ResetPositions =
    {
        new Vector3(-1.524f, 0.255f, -2.285f),
        new Vector3(-0.758f, 0.255f, -2.285f),
        new Vector3(0.0f, 0.255f, -2.285f),
        new Vector3(0.758f, 0.255f, -2.285f),
        new Vector3(1.524f, 0.255f, -2.285f)
    };

    void Start()
    {
        CacheUi();

        playerNameText = FindText("PlayerName");
        currentPlayerName = PlayerPrefs.GetString("username1");
        yahtzeeBonusMarks = currentPlayerName;
        playerNameText.text = currentPlayerName;
    }

    private void CacheUi()
    {
        faceReader = GameObject.Find("DiceCheck").GetComponent<DiceFaceReader>();

        dice = new Transform[5];
        rollers = new DiceRoller[5];
        for (int n = 0; n < 5; n++)
        {
            GameObject die = GameObject.Find("Dice_0" + (n + 1));
            dice[n] = die.transform;
            rollers[n] = die.GetComponent<DiceRoller>();
        }

        grandTotalText = FindText("GranTotal");
        lowerScoreText = FindText("LSTotal");
        upperSectionTotalText = FindText("USTotal");
        acesText = FindText("Aces");
        twosText = FindText("Twos");
        threesText = FindText("Threes");
        foursText = FindText("Fours");
        fivesText = FindText("Fives");
        sixesText = FindText("Sixes");
        upperTotalText = FindText("UpperTotal");
        bonusUpText = FindText("BonusUp");
        finalUpperTotalText = FindText("Final_UpperTotal");
        threeKindText = FindText("3oK");
        fourKindText = FindText("4oK");
        fullHouseText = FindText("FullH");
        smallStraightText = FindText("SmS");
        largeStraightText = FindText("LgS");
        chanceText = FindText("Chance");
        yahtzeeText = FindText("Yahtzee");
        yahBonusText = FindText("YahBonus");
        yatBonusText = FindText("YatBonus");

        aceButton = FindButton("AceButton");
        twosButton = FindButton("TwosButton");
        threeButton = FindButton("ThreeButton");
        fourButton = FindButton("FourButton");
        fiveButton = FindButton("FiveButton");
        sixesButton = FindButton("SixesButton");
        threeKindButton = FindButton("ThKindB");
        fourKindButton = FindButton("FrKindB");
        fullHouseButton = FindButton("FHB");
        smallStraightButton = FindButton("SmSB");
        largeStraightButton = FindButton("LgSB");
        chanceButton = FindButton("ChanB");
        yahtzeeButton = FindButton("YahtB");
    }

    private static Text FindText(string objectName)
    {
        return GameObject.Find(objectName).GetComponent<Text>();
    }

    private static Button FindButton(string objectName)
    {
        return GameObject.Find(objectName).GetComponent<Button>();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void OpenRules()
    {
        if (SceneManager.GetSceneByName("Rules").isLoaded)
            return;

        SceneManager.LoadScene("Rules", LoadSceneMode.Additive);
    }

    private void RefreshTotals()
    {
        grandTotal = upperTotal + lowerScore;
        grandTotalText.text = grandTotal.ToString();
        lowerScoreText.text = lowerScore.ToString();
        upperSectionTotalText.text = upperTotal.ToString();
    }

    private void PlaceDice()
    {
        for (int n = 0; n < 5; n++)
        {
            Rigidbody body = dice[n].GetComponent<Rigidbody>();
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = ResetPositions[n];
            body.rotation = Quaternion.identity;
            rollers[n].enabled = true;
        }

        faceReader.throwCount = 0;
        faceReader.holdSlotAvailable1 = true;
        faceReader.holdSlotAvailable2 = true;
        faceReader.holdSlotAvailable3 = true;
        faceReader.holdSlotAvailable4 = true;
        faceReader.die1Face = 0;
        faceReader.die2Face = 0;
        faceReader.die3Face = 0;
        faceReader.die4Face = 0;
        faceReader.die5Face = 0;
    }

    private void ResetDiceForNextTurn()
    {
        PlaceDice();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // --- Upper section buttons ---

    public void ScoreAces() { ScoreUpper(1, acesText, aceButton); }
    public void ScoreTwos() { ScoreUpper(2, twosText, twosButton); }
    public void ScoreThrees() { ScoreUpper(3, threesText, threeButton); }
    public void ScoreFours() { ScoreUpper(4, foursText, fourButton); }
    public void ScoreFives() { ScoreUpper(5, fivesText, fiveButton); }
    public void ScoreSixes() { ScoreUpper(6, sixesText, sixesButton); }

    private void ScoreUpper(int faceValue, Text label, Button button)
    {
        GetCurrentFaces();
        lastScore = SumOfFace(faceValue);
        label.text = lastScore.ToString();
        AddToUpperSection(lastScore);
        button.interactable = false;
        ResetDiceForNextTurn();
    }

    private void GetCurrentFaces()
    {
        faces[0] = faceReader.die1Face;
        faces[1] = faceReader.die2Face;
        faces[2] = faceReader.die3Face;
        faces[3] = faceReader.die4Face;
        faces[4] = faceReader.die5Face;

        faceReader.throwCount = 0;
        ApplyYahtzeeBonusIfEarned();
    }

    private int SumOfFace(int faceValue)
    {
        int sum = 0;
        for (int i = 0; i < 5; i++)
        {
            if (faces[i] == faceValue)
                sum += faceValue;
        }
        return sum;
    }

    private int SumAllFaces()
    {
        int sum = 0;
        for (int i = 0; i < 5; i++)
            sum += faces[i];
        return sum;
    }

    private void AddToUpperSection(int points)
    {
        upperScore += points;
        upperTotalText.text = upperScore.ToString();

        // Bonus kicks in once upper reaches 63+.
        if (upperScore > 62 && upperBonusStillAvailable)
        {
            upperBonusStillAvailable = false;
            bonusUpText.text = "35";
            upperTotal += 35;
        }

        upperTotal += points;
        finalUpperTotalText.text = upperTotal.ToString();
        RefreshTotals();
    }

    // --- Lower section ---

    public void ScoreThreeOfAKind()
    {
        GetCurrentFaces();
        lastScore = HasNOfAKind(3) ? SumAllFaces() : 0;
        lowerScore += lastScore;
        threeKindText.text = lastScore.ToString();
        RefreshTotals();
        threeKindButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreFourOfAKind()
    {
        GetCurrentFaces();
        lastScore = HasNOfAKind(4) ? SumAllFaces() : 0;
        lowerScore += lastScore;
        fourKindText.text = lastScore.ToString();
        RefreshTotals();
        fourKindButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreFullHouse()
    {
        GetCurrentFaces();
        if (IsFullHouse())
        {
            fullHouseText.text = "25";
            lowerScore += 25;
            RefreshTotals();
        }
        else
        {
            fullHouseText.text = "0";
        }

        fullHouseButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreSmallStraight()
    {
        GetCurrentFaces();
        if (IsSmallStraight())
        {
            smallStraightText.text = "30";
            lowerScore += 30;
            RefreshTotals();
        }
        else
        {
            smallStraightText.text = "0";
        }

        smallStraightButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreLargeStraight()
    {
        GetCurrentFaces();
        if (IsLargeStraight())
        {
            largeStraightText.text = "40";
            lowerScore += 40;
            RefreshTotals();
        }
        else
        {
            largeStraightText.text = "0";
        }

        largeStraightButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreChance()
    {
        GetCurrentFaces();
        lastScore = SumAllFaces();
        chanceText.text = lastScore.ToString();
        lowerScore += lastScore;
        RefreshTotals();
        chanceButton.interactable = false;
        ResetDiceForNextTurn();
    }

    public void ScoreYahtzee()
    {
        GetCurrentFaces();

        if (IsYahtzee())
        {
            yahtzeeText.text = "50";
            lowerScore += 50;
            yahtzeeBonusCount = 1;
            RefreshTotals();
        }
        else
        {
            yahtzeeText.text = "0";
        }

        yahtzeeButton.interactable = false;
        ResetDiceForNextTurn();
    }

    // --- Dice pattern helpers ---

    private int[] FaceCounts()
    {
        int[] counts = new int[7];
        for (int i = 0; i < 5; i++)
        {
            int face = faces[i];
            if (face >= 1 && face <= 6)
                counts[face]++;
        }
        return counts;
    }

    private bool HasNOfAKind(int n)
    {
        int[] counts = FaceCounts();
        for (int face = 1; face <= 6; face++)
        {
            if (counts[face] >= n)
                return true;
        }
        return false;
    }

    private bool IsYahtzee()
    {
        return HasNOfAKind(5);
    }

    private bool IsFullHouse()
    {
        int[] counts = FaceCounts();
        bool hasThree = false;
        bool hasTwo = false;
        for (int face = 1; face <= 6; face++)
        {
            if (counts[face] == 3) hasThree = true;
            if (counts[face] == 2) hasTwo = true;
        }
        return hasThree && hasTwo;
    }

    // Four in a row somewhere in the unique faces (e.g. 1-2-3-4, 2-3-4-5, 3-4-5-6).
    private bool IsSmallStraight()
    {
        return LongestStraight() >= 4;
    }

    // Exactly 1-2-3-4-5 or 2-3-4-5-6.
    private bool IsLargeStraight()
    {
        return LongestStraight() >= 5;
    }

    private int LongestStraight()
    {
        bool[] present = new bool[7];
        for (int i = 0; i < 5; i++)
        {
            int face = faces[i];
            if (face >= 1 && face <= 6)
                present[face] = true;
        }

        int best = 0;
        int run = 0;
        for (int face = 1; face <= 6; face++)
        {
            if (present[face])
            {
                run++;
                if (run > best)
                    best = run;
            }
            else
            {
                run = 0;
            }
        }
        return best;
    }

    // Extra Yahtzees after the box is filled: +100 each, up to a few times.
    private void ApplyYahtzeeBonusIfEarned()
    {
        if (IsYahtzee() && yahtzeeBonusCount > 0 && yahtzeeBonusCount < 5)
        {
            yahtzeeBonusMarks += "x ";
            yahBonusText.text = yahtzeeBonusMarks;
            yahtzeeBonusCount++;
            lowerScore += 100;
            yahtzeeBonusPoints += 100;
            yatBonusText.text = yahtzeeBonusPoints.ToString();
        }
    }
}
