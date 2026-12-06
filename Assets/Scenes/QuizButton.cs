using UnityEngine;

public class QuizButton : Interactive
{
    public QuizManager quizManager;
    public int buttonIndex; // 0 for A, 1 for B, 2 for C

    public new void Interact()
    {
        if (quizManager != null)
        {
            quizManager.SubmitAnswer(buttonIndex);
        }
    }
}