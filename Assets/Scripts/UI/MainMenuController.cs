using UnityEngine;

public sealed class MainMenuController : MonoBehaviour
{
    private enum MenuState
    {
        Intro,
        Ready
    }

    [SerializeField] private MainMenuView view;
    [SerializeField] private MainMenuIntro intro;

    private MenuState state;

    private void OnEnable()
    {
        intro.Completed += OnIntroCompleted;
    }

    private void OnDisable()
    {
        intro.Completed -= OnIntroCompleted;
    }

    private void Start()
    {
        BeginIntro();
    }

    private void BeginIntro()
    {
        state = MenuState.Intro;

        view.HideButtons();

        intro.Play();
    }

    private void OnIntroCompleted()
    {
        if (state != MenuState.Intro)
            return;

        state = MenuState.Ready;

        view.ShowButtons();
    }

    public void OnPlayPressed()
    {
        if (state != MenuState.Ready)
            return;
        CoreRuntime.Instance.SceneFlow.LoadScene(SceneNames.TestsDau, true);
    }

    public void OnSettingsPressed()
    {
        if (state != MenuState.Ready)
            return;

        CoreRuntime.Instance.SceneFlow.LoadScene(SceneNames.TestsYoking, true);
    }

    public void OnCreditsPressed()
    {
        if (state != MenuState.Ready)
            return;

        Debug.Log("Credits requested.");
    }

    public void OnExitPressed()
    {
        if (state != MenuState.Ready)
            return;

        Debug.Log("Exit requested.");

        Application.Quit();
    }
}