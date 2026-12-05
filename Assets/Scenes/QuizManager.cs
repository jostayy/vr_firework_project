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

    [Header("Settings")]
    public string mainSceneName = "Fireworks"; // Make sure this matches your actual main scene name exactly

    private int _currentIndex = 0;
    private int _score = 0;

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

        Question q = questions[index];
        questionTextUI.text = q.questionText;
        optionAText.text = "A: " + q.optionA;
        optionBText.text = "B: " + q.optionB;
        optionCText.text = "C: " + q.optionC;
    }

    // This is called by the buttons
    public void SubmitAnswer(int selectedIndex)
    {
        if (selectedIndex == questions[_currentIndex].correctAnswerIndex)
        {
            _score++;
        }
        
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