using UnityEngine;
using TMPro;

public class MathQuestionGenerator : MonoBehaviour
{
    public TextMeshProUGUI questionText;

    public int result = 0;

    void Start()
    {
        GenerateQuestion();
    }

    public void GenerateQuestion()
    {
        int num1 = Random.Range(1, 11);
        int num2 = Random.Range(1, 11);

        int operation = Random.Range(0, 2);

        if (operation == 0)
        {
            questionText.text = num1 + " + " + num2 + " = ?";
            result = num1 + num2;
        } }}
      