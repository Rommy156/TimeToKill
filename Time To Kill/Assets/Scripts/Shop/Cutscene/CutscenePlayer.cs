using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

// Plays a Timeline cutscene and tells you when it's done.
// Use it two ways:
//   1. From code: cutscene.Play(() => { /* runs when it ends or is skipped */ });  (the Shop does this)
//   2. As a level trigger: tick "Play On Player Enter" and give this object a trigger collider.
// The component switches itself off between cutscenes, so it costs nothing when idle.
public class CutscenePlayer : MonoBehaviour
{
    [Header("Cutscene")]
    [Tooltip("The Timeline to play. Leave empty to use the Playable Director on this object. Set its Play On Awake off and Wrap Mode to None or Hold.")]
    [SerializeField] private PlayableDirector director;
    [Tooltip("Optional Cinemachine camera switched on for the cutscene and off when it ends.")]
    [SerializeField] private GameObject cutsceneCamera;

    [Header("Skip")]
    [Tooltip("Optional. Pressing this jumps to the end of the cutscene.")]
    [SerializeField] private InputActionReference skipAction;

    [Header("Trigger (optional)")]
    [Tooltip("Play when the player walks into this object's trigger collider. Leave off for shop cutscenes.")]
    [SerializeField] private bool playOnPlayerEnter = false;
    [SerializeField] private bool playOnce = true;
    [SerializeField] private string playerTag = "Player";

    [Header("Events")]
    [Tooltip("Good for turning off player movement and look.")]
    public UnityEvent onStarted;
    [Tooltip("Good for giving control back to the player.")]
    public UnityEvent onFinished;

    public bool IsPlaying { get; private set; }

    private Action onDone;
    private bool hasPlayed;
    private int startFrame;

    private void Awake()
    {
        if (!director) director = GetComponent<PlayableDirector>();
        if (cutsceneCamera) cutsceneCamera.SetActive(false);
        enabled = false; // Update only runs while a cutscene plays
    }

    private void OnEnable() => skipAction?.action?.Enable();

    // Trigger messages still arrive while this component is switched off.
    private void OnTriggerEnter(Collider other)
    {
        if (!playOnPlayerEnter || IsPlaying || (playOnce && hasPlayed)) return;
        if (!other.CompareTag(playerTag)) return;
        Play();
    }

    // Plays the cutscene. whenDone runs once it ends or is skipped (or straight away if there's nothing to play).
    public void Play(Action whenDone = null)
    {
        if (IsPlaying) Stop();

        if (!director || director.playableAsset == null)
        {
            whenDone?.Invoke();
            return;
        }

        onDone = whenDone;
        hasPlayed = true;
        IsPlaying = true;
        startFrame = Time.frameCount;
        enabled = true;

        if (cutsceneCamera) cutsceneCamera.SetActive(true);
        onStarted?.Invoke();

        director.time = 0;
        director.Play();
    }

    // Jumps to the last frame; it finishes on the next frame.
    public void Skip()
    {
        if (!IsPlaying) return;
        director.time = director.duration;
        director.Evaluate();
    }

    // Cuts the cutscene off without running its whenDone (used when the shop closes mid-cutscene).
    public void Stop()
    {
        if (!IsPlaying) return;
        onDone = null;
        if (director) director.Stop();
        Finish();
    }

    private void Update()
    {
        // Ignore the press that started the cutscene (e.g. Interact is also Skip).
        if (Time.frameCount > startFrame && skipAction != null && skipAction.action != null
            && skipAction.action.WasPressedThisFrame())
            Skip();

        // Checking time instead of the 'stopped' event works with Wrap Mode Hold too,
        // where 'stopped' never fires.
        if (!director || director.state != PlayState.Playing || director.time >= director.duration)
            Finish();
    }

    private void Finish()
    {
        IsPlaying = false;
        enabled = false;
        if (cutsceneCamera) cutsceneCamera.SetActive(false);

        Action callback = onDone;
        onDone = null;
        onFinished?.Invoke();
        callback?.Invoke();
    }
}