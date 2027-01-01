using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class MainMenuIntro : MonoBehaviour
{
    private static readonly int IntroState =
        Animator.StringToHash("Base Layer.Intro");

    private Animator animator;
    private bool isPlaying;

    public event Action Completed;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Play()
    {
        isPlaying = true;

        animator.Play(IntroState, 0, 0f);
    }

    // Called by the Animation Event.
    public void NotifyIntroCompleted()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        Completed?.Invoke();
    }
}