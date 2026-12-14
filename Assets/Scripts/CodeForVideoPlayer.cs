using UnityEngine;
using UnityEngine.Video;

public class VideoStartButtonFix : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        // Ensure the VideoPlayer has a valid source BEFORE preparing
        if (videoPlayer.source == VideoSource.VideoClip && videoPlayer.clip == null)
        {
            Debug.LogError("VideoPlayer has no clip assigned.");
            return;
        }

        if (videoPlayer.source == VideoSource.Url && string.IsNullOrEmpty(videoPlayer.url))
        {
            Debug.LogError("VideoPlayer has no URL assigned.");
            return;
        }

        // Prepare once at startup so Play() works instantly
        videoPlayer.Prepare();
        videoPlayer.prepareCompleted += OnPrepared;
    }

    void OnPrepared(VideoPlayer vp)
    {
        Debug.Log("Video prepared and ready to play.");
    }

    public void StartVideo()
    {
        if (videoPlayer.isPrepared)
        {
            videoPlayer.Play();
        }
        else
        {
            // Fallback: prepare again and auto‑play when ready
            videoPlayer.prepareCompleted += vp => vp.Play();
            videoPlayer.Prepare();
        }
    }
}
