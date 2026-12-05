using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class ButtonActions : MonoBehaviour
{
    public UIDocument uiDocument;

    [Header("TextMeshPro")]
    public TMP_Text answerText;
    public TMP_Text feedbackText;
    public TMP_Text scoreText;

    [Header("Score & End Scene")]
    [Tooltip("Optional: exact name of a UI Toolkit Label if your score box is in UXML instead of TMP_Text")]
    [SerializeField] private string scoreLabelName = "scoreLabel";
    [SerializeField] private int targetCorrectAnswers = 4;
    [SerializeField] private string endSceneName = "EndScene";

    [Header("Math Generator")]
    public MathQuestionGenerator mathGenerator;

    private Label scoreLabel;
    private int currentCorrectAnswers = 0;
    private string playerAnswer = "";
    private bool checkingAnswer = false;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;
        scoreLabel = root.Q<Label>(scoreLabelName);

        root.Q<Button>("btn0").clicked += () => NumberClicked(0);
        root.Q<Button>("btn1").clicked += () => NumberClicked(1);
        root.Q<Button>("btn2").clicked += () => NumberClicked(2);
        root.Q<Button>("btn3").clicked += () => NumberClicked(3);
        root.Q<Button>("btn4").clicked += () => NumberClicked(4);
        root.Q<Button>("btn5").clicked += () => NumberClicked(5);
        root.Q<Button>("btn6").clicked += () => NumberClicked(6);
        root.Q<Button>("btn7").clicked += () => NumberClicked(7);
        root.Q<Button>("btn8").clicked += () => NumberClicked(8);
        root.Q<Button>("btn9").clicked += () => NumberClicked(9);

        root.Q<Button>("btncheck").clicked += checkClicked;
        root.Q<Button>("btnx").clicked += xClicked;

        root.Q<Button>("btnrun").clicked += runClicked;
        root.Q<Button>("btnhint").clicked += hintClicked;
        root.Q<Button>("btnheart").clicked += heartClicked;
        root.Q<Button>("btnSuper").clicked += SuperClicked;
        root.Q<Button>("btnpause").clicked += pauseClicked;
        root.Q<Button>("btnsetting").clicked += settingClicked;
    }

    void Start()
    {
        answerText.text = "";
        feedbackText.text = "";
        UpdateScoreDisplay();
    }

    void NumberClicked(int number)
    {
        if (checkingAnswer) return;

        playerAnswer += number.ToString();

        answerText.text = playerAnswer;
    }

    void xClicked()
    {
        if (checkingAnswer) return;

        playerAnswer = "";
        answerText.text = "";
    }

    void checkClicked()
    {
        if (checkingAnswer) return;

        if (string.IsNullOrEmpty(playerAnswer))
        {
            feedbackText.text = "Enter an answer!";
            return;
        }

        int clickedValue;

        if (!int.TryParse(playerAnswer, out clickedValue))
        {
            feedbackText.text = "Invalid answer!";
            return;
        }

        if (clickedValue == mathGenerator.result)
        {
            StartCoroutine(CorrectAnswer());
        }
        else
        {
            feedbackText.text = "Try Again!";
        }
    }

    IEnumerator CorrectAnswer()
    {
        checkingAnswer = true;

        currentCorrectAnswers++;
        UpdateScoreDisplay();
        feedbackText.text = "Correct!";

        yield return new WaitForSeconds(3f);

        if (currentCorrectAnswers >= targetCorrectAnswers)
        {
            SceneManager.LoadScene(endSceneName);
            yield break;
        }

        feedbackText.text = "";

        playerAnswer = "";
        answerText.text = "";

        mathGenerator.GenerateQuestion();

        checkingAnswer = false;
    }

    private void UpdateScoreDisplay()
    {
        string formattedScore = $"{currentCorrectAnswers}/{targetCorrectAnswers}";

        if (scoreText != null)
        {
            scoreText.text = formattedScore;
        }

        if (scoreLabel != null)
        {
            scoreLabel.text = formattedScore;
        }
    }

    void runClicked()
    {
        Debug.Log("run button clicked!");
    }

    void hintClicked()
    {
        Debug.Log("hint button clicked!");
    }

    void heartClicked()
    {
        Debug.Log("heart button clicked!");
    }

    void SuperClicked()
    {
        Debug.Log("SUPER button clicked!");
    }

    void pauseClicked()
    {
        Debug.Log("pause button clicked!");
    }

    void settingClicked()
    {
        Debug.Log("setting button clicked!");
    }
}