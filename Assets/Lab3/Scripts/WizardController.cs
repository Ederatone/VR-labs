using System;
using UnityEngine;
using UnityEngine.UI;

public class WizardController : MonoBehaviour
{
    [Serializable]
    public class Question
    {
        public string text;
        public string[] answers;
        public int correct;
    }

    private enum State { Intro, Question, Result }

    public Text title;
    public Text body;
    public Text feedback;
    public Button[] answerButtons;
    public Button nextButton;

    public Question[] questions =
    {
        new Question { text = "What must you wear before working at the stand?", answers = new[] { "Nothing", "Safety goggles", "Headphones" }, correct = 1 },
        new Question { text = "Where should a finished part be placed?", answers = new[] { "On the floor", "In the snap zone", "On the stand" }, correct = 1 },
        new Question { text = "What do you do if the device is damaged?", answers = new[] { "Keep working", "Fix it yourself", "Report to supervisor" }, correct = 2 },
    };

    private State state;
    private int index;
    private bool answered;
    private float startTime;

    public event Action Finished;

    public int Score { get; private set; }
    public int Errors => questions.Length - Score;
    public float Duration { get; private set; }

    private void Start()
    {
        ShowIntro();
    }

    public void Next()
    {
        switch (state)
        {
            case State.Intro:
                startTime = Time.time;
                index = 0;
                Score = 0;
                ShowQuestion();
                break;
            case State.Question:
                if (!answered) return;
                index++;
                if (index < questions.Length) ShowQuestion();
                else ShowResult();
                break;
            case State.Result:
                ShowIntro();
                break;
        }
    }

    public void Answer(int answerIndex)
    {
        if (state != State.Question || answered) return;

        answered = true;
        Question q = questions[index];
        bool correct = answerIndex == q.correct;
        if (correct) Score++;

        feedback.text = correct ? "Correct" : $"Wrong. Correct answer: {q.answers[q.correct]}";
        feedback.color = correct ? Color.green : Color.red;

        foreach (Button b in answerButtons) b.interactable = false;
        SetNext(true, index == questions.Length - 1 ? "Finish" : "Next");
    }

    private void ShowIntro()
    {
        state = State.Intro;
        title.text = "Safety briefing";
        body.text = $"Answer {questions.Length} questions about workshop safety.";
        feedback.text = "";
        SetAnswersVisible(false);
        SetNext(true, "Start");
    }

    private void ShowQuestion()
    {
        state = State.Question;
        answered = false;
        Question q = questions[index];

        title.text = $"Question {index + 1}/{questions.Length}";
        body.text = q.text;
        feedback.text = "";

        for (int i = 0; i < answerButtons.Length; i++)
        {
            bool visible = i < q.answers.Length;
            answerButtons[i].gameObject.SetActive(visible);
            answerButtons[i].interactable = true;
            if (visible) answerButtons[i].GetComponentInChildren<Text>().text = q.answers[i];
        }

        SetNext(false, "Next");
    }

    private void ShowResult()
    {
        state = State.Result;
        Duration = Time.time - startTime;
        bool passed = Errors <= 1;

        title.text = "Result";
        body.text = $"Score: {Score}/{questions.Length}\nErrors: {Errors}\nTime: {Duration:0.0} s";
        feedback.text = passed ? "Passed" : "Failed";
        feedback.color = passed ? Color.green : Color.red;

        SetAnswersVisible(false);
        SetNext(true, "Restart");
        Debug.Log($"Wizard finished: score {Score}/{questions.Length}, errors {Errors}, time {Duration:0.0}s");
        Finished?.Invoke();
    }

    private void SetAnswersVisible(bool visible)
    {
        foreach (Button b in answerButtons) b.gameObject.SetActive(visible);
    }

    private void SetNext(bool visible, string label)
    {
        nextButton.gameObject.SetActive(visible);
        nextButton.GetComponentInChildren<Text>().text = label;
    }
}
