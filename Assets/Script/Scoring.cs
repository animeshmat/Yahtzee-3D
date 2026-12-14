using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Scoring : MonoBehaviour
{
    private int total, Upper_Score, Lower_Score, GrandTotal, Upper_Total, Lower_Bonus, count, i, j, YBc = 0;
    int[] d = new int[5];
    private bool UBonus = true, check;
    private string Strike;

    private DiceCheckZoneScript zone;
    private Transform[] dice;
    private DiceScript[] diceScripts;

    private Text playerName;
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

        Strike = PlayerPrefs.GetString("username1");
        playerName.text = Strike;

        //Lable = GameObject.Find("PlayerName").GetComponent<Text>();
        //Strike = PlayerPrefs.GetString("username2");
        //Lable.text = Strike;
    }

    private void CacheUi()
    {
        zone = GameObject.Find("DiceCheck").GetComponent<DiceCheckZoneScript>();

        dice = new Transform[5];
        diceScripts = new DiceScript[5];
        for (int n = 0; n < 5; n++)
        {
            GameObject die = GameObject.Find("Dice_0" + (n + 1));
            dice[n] = die.transform;
            diceScripts[n] = die.GetComponent<DiceScript>();
        }

        playerName = FindText("PlayerName");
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

    public void End()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Ne()
    {
        if (SceneManager.GetSceneByName("Rules").isLoaded)
            return;

        SceneManager.LoadScene("Rules", LoadSceneMode.Additive);
    }

    private void Grand()
    {
        GrandTotal = Upper_Total + Lower_Score;
        grandTotalText.text = GrandTotal.ToString();
        lowerScoreText.text = Lower_Score.ToString();
        upperSectionTotalText.text = Upper_Total.ToString();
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
            diceScripts[n].enabled = true;
        }

        zone.Throw = 0;
        zone.CS1 = true;
        zone.CS2 = true;
        zone.CS3 = true;
        zone.CS4 = true;
        zone.D1N = 0;
        zone.D2N = 0;
        zone.D3N = 0;
        zone.D4N = 0;
        zone.D5N = 0;
    }

    private void Re()
    {
        PlaceDice();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void AcesB()
    {
        ScoreUpper(1, acesText, aceButton);
    }

    public void TwoB()
    {
        ScoreUpper(2, twosText, twosButton);
    }

    public void ThreeB()
    {
        ScoreUpper(3, threesText, threeButton);
    }

    public void FourB()
    {
        ScoreUpper(4, foursText, fourButton);
    }

    public void FiveB()
    {
        ScoreUpper(5, fivesText, fiveButton);
    }

    public void SixB()
    {
        ScoreUpper(6, sixesText, sixesButton);
    }

    private void ScoreUpper(int n, Text label, Button button)
    {
        GetDice();
        total = 0;
        label.text = UpperSec(n);
        button.interactable = false;
        Re();
    }

    private void GetDice()
    {
        d[0] = zone.D1N;
        d[1] = zone.D2N;
        d[2] = zone.D3N;
        d[3] = zone.D4N;
        d[4] = zone.D5N;

        zone.Throw = 0;
        YatzyBonus();
    }

    private string UpperSec(int n)
    {
        for (int i = 0; i < 5; i++)
        {
            if (d[i] == n)
                total = total + n;
        }

        UpdateScore();
        return total.ToString();
    }

    private void UpdateScore()
    {
        Upper_Score = Upper_Score + total;
        upperTotalText.text = Upper_Score.ToString();

        if (Upper_Score > 62 && UBonus)
        {
            UBonus = false;
            bonusUpText.text = "35";
            Upper_Total = Upper_Total + 35;
        }

        Upper_Total = Upper_Total + total;
        finalUpperTotalText.text = Upper_Total.ToString();
        Grand();
    }

    public void ThKind()
    {
        GetDice();
        total = 0;
        count = 0;

        for (i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (d[i] == d[j] && i != j)
                    count++;
            }
        }

        if (count > 3)
        {
            for (i = 0; i < 5; i++)
                total = d[i] + total;
        }

        Lower_Score = Lower_Score + total;
        threeKindText.text = total.ToString();
        Grand();
        threeKindButton.interactable = false;
        Re();
    }

    public void FrKind()
    {
        GetDice();
        total = 0;
        count = 0;

        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < 5; j++)
            {
                if (d[i] == d[j] && i != j)
                    count++;
            }
        }

        if (count > 6)
        {
            for (i = 0; i < 5; i++)
                total = d[i] + total;
        }

        Lower_Score = Lower_Score + total;
        fourKindText.text = total.ToString();
        Grand();
        fourKindButton.interactable = false;
        Re();
    }

    public void FH()
    {
        GetDice();
        count = 0;

        for (i = 1; i < 5; i++)
        {
            if (d[0] == d[i])
                count++;
        }

        if (count == 1)
        {
            count = 0;

            if (d[0] == d[1])
            {
                for (i = 3; i < 5; i++)
                {
                    if (d[2] == d[i])
                        count++;
                }
            }
            else
            {
                for (i = 2; i < 5; i++)
                {
                    if (d[1] == d[i])
                        count++;
                }
            }

            if (count == 2)
            {
                fullHouseText.text = "25";
                Lower_Score = Lower_Score + 25;
                Grand();
                fullHouseButton.interactable = false;
            }
            else
            {
                fullHouseText.text = "0";
                fullHouseButton.interactable = false;
            }
        }
        else if (count == 2)
        {
            count = 0;
            i = 10;

            for (count = 1; count < 5; count++)
            {
                if (d[0] != d[count])
                {
                    if (i > 5)
                        i = count;
                    else
                        j = count;
                }
            }

            if (i > 5)
                return;

            if (d[i] == d[j])
            {
                fullHouseText.text = "25";
                Lower_Score = Lower_Score + 25;
                Grand();
                fullHouseButton.interactable = false;
            }
            else
            {
                fullHouseText.text = "0";
                fullHouseButton.interactable = false;
            }
        }
        else
        {
            fullHouseText.text = "0";
            fullHouseButton.interactable = false;
        }

        Re();
    }

    public void SmallStr()
    {
        GetDice();
        check = false;

        for (i = 0; i < 5; i++)
        {
            if (d[i] == 3)
            {
                for (j = 0; j < 5; j++)
                {
                    if (d[j] == 4)
                    {
                        check = true;
                        break;
                    }
                }
            }

            for (j = 0; j < 5; j++)
            {
                if (d[i] == d[j] && i != j)
                    count++;
            }

            if (count >= 2)
            {
                smallStraightText.text = "0";
                smallStraightButton.interactable = false;
                return;
            }

            count = 0;
        }

        if (check)
        {
            check = false;

            for (i = 0; i < 5; i++)
            {
                if (d[i] == 2)
                {
                    for (j = 0; j < 5; j++)
                    {
                        if (d[j] == 1 || d[j] == 5)
                        {
                            check = true;
                            i = 4;
                            break;
                        }
                    }
                }

                if (d[i] == 5)
                {
                    for (j = 0; j < 5; j++)
                    {
                        if (d[j] == 2 || d[j] == 6)
                        {
                            check = true;
                            i = 6;
                            break;
                        }
                    }
                }
            }

            if (check)
            {
                smallStraightText.text = "30";
                Lower_Score = Lower_Score + 30;
                Grand();
                smallStraightButton.interactable = false;
            }
            else
            {
                smallStraightText.text = "0";
                smallStraightButton.interactable = false;
            }
        }
        else
        {
            smallStraightText.text = "0";
            smallStraightButton.interactable = false;
            return;
        }

        Re();
    }

    public void LargeStr()
    {
        GetDice();

        for (i = 0; i < 5; i++)
        {
            for (j = 0; j < 5; j++)
            {
                if (d[i] == d[j] && i != j)
                {
                    largeStraightText.text = "0";
                    largeStraightButton.interactable = false;
                    return;
                }

                if (d[i] == 1 && d[j] == 6)
                {
                    largeStraightText.text = "0";
                    largeStraightButton.interactable = false;
                    return;
                }
            }
        }

        largeStraightText.text = "40";
        Lower_Score = Lower_Score + 40;
        Grand();
        largeStraightButton.interactable = false;
        Re();
    }

    public void Chan()
    {
        GetDice();
        total = 0;

        for (i = 0; i < 5; i++)
            total = total + d[i];

        chanceText.text = total.ToString();
        Lower_Score = Lower_Score + total;
        Grand();
        chanceButton.interactable = false;
        Re();
    }

    public void Yahtzee()
    {
        GetDice();

        if (Yatzy())
        {
            yahtzeeText.text = "50";
            Lower_Score = Lower_Score + 50;
            YBc = 1;
            Grand();
        }
        else
            yahtzeeText.text = "0";

        yahtzeeButton.interactable = false;
        Re();
    }

    private bool Yatzy()
    {
        count = 0;

        for (i = 1; i < 5; i++)
        {
            if (d[0] == d[i])
                count++;
        }

        if (count == 4)
            return true;
        else
            return false;
    }

    private void YatzyBonus()
    {
        if (Yatzy() && YBc > 0 && YBc < 5)
        {
            Strike = Strike + "x ";
            yahBonusText.text = Strike;
            YBc++;
            Lower_Score = Lower_Score + 100;
            Lower_Bonus = Lower_Bonus + 100;
            yatBonusText.text = Lower_Bonus.ToString();
        }
    }
}
