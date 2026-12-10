using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RedroomGameState))]
public class RedroomPhotoEvidence : MonoBehaviour
{
    [Header("Crash Evidence")]
    [SerializeField] private string _photoFlag = "photo_car_taken";

    public static RedroomPhotoEvidence Instance { get; private set; }
    public Texture2D Photo { get; private set; }
    public bool HasPhoto => Photo != null;

    private RedroomGameState _gameState;

    private void Awake()
    {
        // GameState owns this object's persistence and duplicate handling.
        if (Instance != null && Instance != this)
        {
            return;
        }
        Instance = this;
        _gameState = GetComponent<RedroomGameState>();
    }

    // The caller transfers ownership of the texture only when this returns true.
    public bool TryStorePhoto(Texture2D photo)
    {
        if (Instance != this || _gameState == null || photo == null ||
            HasPhoto || string.IsNullOrWhiteSpace(_photoFlag))
        {
            return false;
        }

        Photo = photo;
        // Assign the image first so Changed listeners see both image and note.
        _gameState.SetFlag(_photoFlag);
        return true;
    }

    private void OnDestroy()
    {
        if (Photo != null)
        {
            Destroy(Photo);
            Photo = null;
        }
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
