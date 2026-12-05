
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;
using System.Collections;

public class ButtonActions : MonoBehaviour
{
    public UIDocument uiDocument;

    [Header("TextMeshPro")]
    public TMP_Text answerText;
    public TMP_Text feedbackText;

    [Header("Math Generator")]
    public MathQuestionGenerator mathGenerator;

    private string playerAnswer = "";
    private bool checkingAnswer = false;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;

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

        feedbackText.text = "Correct!";

        yield return new WaitForSeconds(3f);

        feedbackText.text = "";

        playerAnswer = "";
        answerText.text = "";

        mathGenerator.GenerateQuestion();

        checkingAnswer = false;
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
