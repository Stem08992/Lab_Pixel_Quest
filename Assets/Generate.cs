
using UnityEngine;
using TMPro;

public class MathQuestionGenerator : MonoBehaviour
{
    [Header("Equation Display")]
    public TMP_Text equationText;

    [Header("Question Values")]
    public int numberA;
    public int numberB;
    public int result;

    void Start()
    {
        GenerateQuestion();
    }

    public void GenerateQuestion()
    {
        // Generate random numbers
        numberA = Random.Range(1, 10);
        numberB = Random.Range(1, 10);

        // Calculate addition only
        result = numberA + numberB;

        // Display addition equation
        if (equationText != null)
        {
            equationText.text = numberA + " + " + numberB + " = ?";
        }
        else
        {
            Debug.LogError("Equation Text is not assigned!");
        }

        Debug.Log("Question: " + numberA + " + " + numberB + " = ?");
        Debug.Log("Correct Answer: " + result);
    }
}
