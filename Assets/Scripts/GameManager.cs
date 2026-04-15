using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

public class GameManager : MonoBehaviour
{
    public enum Choice { None, Scissors, Rock, Paper }

    [Header("UI Buttons")]
    public Button buttonScissors;
    public Button buttonRock;
    public Button buttonPaper;
    public Button buttonRestart;

    [Header("Display Images")]
    public Image imagePlayer;
    public Image imageComputer;

    [Header("Sprites")]
    public Sprite spriteScissors;
    public Sprite spriteRock;
    public Sprite spritePaper;

    [Header("Result Text")]
    public TextMeshProUGUI resultText;

    [Header("Score Board")]
    public TextMeshProUGUI textScorePlayer;
    public TextMeshProUGUI textScoreComputer;

    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI textGameOverResult;
    public Button buttonGameRestart;
    public Button buttonGameQuit;

    private int scorePlayer = 0;
    private int scoreComputer = 0;

    private Choice playerChoice = Choice.None;

    private bool isAnimating = true;
    private float animationInterval = 0.1f;
    private float animationTimer = 0f;
    private int currentSpriteIndex = 0;
    private Sprite[] sprites;

    void Start()
    {
        sprites = new Sprite[] { spriteScissors, spriteRock, spritePaper };

        buttonScissors.onClick.AddListener(() => OnPlayerChoice(Choice.Scissors));
        buttonRock.onClick.AddListener(() => OnPlayerChoice(Choice.Rock));
        buttonPaper.onClick.AddListener(() => OnPlayerChoice(Choice.Paper));
        buttonRestart.onClick.AddListener(() => OnRestart());

        gameOverPanel.SetActive(false);
        buttonGameRestart.onClick.AddListener(() => OnGameRestart());
        buttonGameQuit.onClick.AddListener(() => OnGameQuit());

        resultText.text = "Please choose Rock, Scissors, or Paper!";
    }

    void Update()
    {
        if (isAnimating)
        {
            animationTimer += Time.deltaTime;
            if (animationTimer >= animationInterval)
            {
                animationTimer = 0f;
                currentSpriteIndex = (currentSpriteIndex + 1) % 3;

                imagePlayer.sprite = sprites[currentSpriteIndex];
                imageComputer.sprite = sprites[(currentSpriteIndex + 1) % 3];
            }
        }
    }

    void OnRestart()
    {
        isAnimating = true;
        animationTimer = 0f;
        currentSpriteIndex = 0;
        imagePlayer.sprite = spriteRock;
        imageComputer.sprite = spriteRock;
        resultText.text = "Please choose Rock, Scissors, or Paper!";

        buttonScissors.interactable = true;
        buttonRock.interactable = true;
        buttonPaper.interactable = true;
    }

    void OnPlayerChoice(Choice choice)
    {
        isAnimating = false;

        buttonScissors.interactable = false;
        buttonRock.interactable = false;
        buttonPaper.interactable = false;

        playerChoice = choice;
        Debug.Log("Player Choice: " + choice.ToString());

        Choice computerChoice = GetComputerChoice();
        Debug.Log("Computer Choice: " + computerChoice.ToString());

        imagePlayer.sprite = GetSpriteFromChoice(playerChoice);
        imageComputer.sprite = GetSpriteFromChoice(computerChoice);

        string result = DetermineWinner(playerChoice, computerChoice);
        textScorePlayer.text = scorePlayer.ToString();
        textScoreComputer.text = scoreComputer.ToString();
        resultText.text = result;
        Debug.Log("Result: " + result);
    }

    Sprite GetSpriteFromChoice(Choice choice)
    {
        switch (choice)
        {
            case Choice.Scissors: return spriteScissors;
            case Choice.Rock: return spriteRock;
            case Choice.Paper: return spritePaper;
            default: return spriteRock;
        }
    }

    Choice GetComputerChoice()
    {
        int random = Random.Range(0, 3);
        switch (random)
        {
            case 0: return Choice.Scissors;
            case 1: return Choice.Rock;
            case 2: return Choice.Paper;
            default: return Choice.Rock;
        }
    }

    string DetermineWinner(Choice player, Choice computer)
    {
        if (player == computer)
            return "Draw!";

        bool playerWins = (player == Choice.Scissors && computer == Choice.Paper) ||
                          (player == Choice.Rock && computer == Choice.Scissors) ||
                          (player == Choice.Paper && computer == Choice.Rock);

        if (playerWins)
            scorePlayer++;
        else
            scoreComputer++;

        // 5점 달성 시 게임 종료
        if (scorePlayer >= 5 || scoreComputer >= 5)
        {
            string gameOverMsg = scorePlayer >= 5 ? "User Win!!!" : "Computer Win!!!";
            textGameOverResult.text = "Game Over!\n" + gameOverMsg;
            gameOverPanel.SetActive(true);
        }

        return playerWins ? "Player Win!" : "Computer Win!";
    }

    void OnGameRestart()
    {
        scorePlayer = 0;
        scoreComputer = 0;
        textScorePlayer.text = "0";
        textScoreComputer.text = "0";
        gameOverPanel.SetActive(false);
        OnRestart();
    }

    void OnGameQuit()
    {
        #if UNITY_EDITOR
                EditorApplication.isPlaying = false;
        #else
               Application.Quit();
        #endif
        
        }
}