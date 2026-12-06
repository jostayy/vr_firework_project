using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public struct Question
    {
        [TextArea] public string questionText;
        public string optionA;
        public string optionB;
        public string optionC;
        [Tooltip("0 = A, 1 = B, 2 = C")]
        public int correctAnswerIndex; 
    }

    [Header("Questions")]
    public List<Question> questions = new List<Question>();

    [Header("UI Panels")]
    public GameObject questionPanel;
    public GameObject resultPanel;

    [Header("UI Texts")]
    public TMP_Text questionTextUI;
    public TMP_Text optionAText;
    public TMP_Text optionBText;
    public TMP_Text optionCText;
    public TMP_Text resultText;

    [Header("3D Button Visuals")]
    public QuizButtonVisuals buttonA_Visuals;
    public QuizButtonVisuals buttonB_Visuals;
    public QuizButtonVisuals buttonC_Visuals;

    [Header("Settings")]
    public string mainSceneName = "Fireworks";

    private int _currentIndex = 0;
    private int _score = 0;
    private bool _isAnswering = false;

    void Start()
    {
        resultPanel.SetActive(false);
        questionPanel.SetActive(true);
        LoadQuestion(0);
    }

    void LoadQuestion(int index)
    {
        if (index >= questions.Count)
        {
            EndQuiz();
            return;
        }

        _isAnswering = false;
        
        // Reset button colors
        if (buttonA_Visuals != null) buttonA_Visuals.ResetColor();
        if (buttonB_Visuals != null) buttonB_Visuals.ResetColor();
        if (buttonC_Visuals != null) buttonC_Visuals.ResetColor();

        Question q = questions[index];
        questionTextUI.text = q.questionText;
        optionAText.text = "A: " + q.optionA;
        optionBText.text = "B: " + q.optionB;
        optionCText.text = "C: " + q.optionC;
    }

    public void SubmitAnswer(int selectedIndex)
    {
        if (_isAnswering) return;
        _isAnswering = true;

        bool isCorrect = (selectedIndex == questions[_currentIndex].correctAnswerIndex);
        if (isCorrect) _score++;

        // Change Colors (Green for correct, Red for wrong)
        // We figure out which one is correct to show the green one
        int correctIdx = questions[_currentIndex].correctAnswerIndex;

        if (buttonA_Visuals != null) 
            buttonA_Visuals.SetColor(selectedIndex == 0 && isCorrect ? Color.green : (correctIdx == 0 ? Color.green : Color.red));
        
        if (buttonB_Visuals != null) 
            buttonB_Visuals.SetColor(selectedIndex == 1 && isCorrect ? Color.green : (correctIdx == 1 ? Color.green : Color.red));
        
        if (buttonC_Visuals != null) 
            buttonC_Visuals.SetColor(selectedIndex == 2 && isCorrect ? Color.green : (correctIdx == 2 ? Color.green : Color.red));

        StartCoroutine(NextQuestionDelay());
    }

    IEnumerator NextQuestionDelay()
    {
        yield return new WaitForSeconds(2.0f);
        _currentIndex++;
        LoadQuestion(_currentIndex);
    }

    void EndQuiz()
    {
        questionPanel.SetActive(false);
        resultPanel.SetActive(true);
        resultText.text = "Quiz Finished!\nScore: " + _score + " / " + questions.Count;
    }

    public void ReturnToMainScene()
    {
        SceneManager.LoadScene(mainSceneName);
    }
}