using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BackgroundMusicPlayer : MonoBehaviour
{
    private static BackgroundMusicPlayer _instance;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            GetComponent<AudioSource>().Stop();
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }
}
