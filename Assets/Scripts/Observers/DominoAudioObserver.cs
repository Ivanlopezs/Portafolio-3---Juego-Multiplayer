using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DominoAudioObserver : MonoBehaviour, IDominoObserver
{
    [Header("References")]
    [SerializeField] private DominoGameEvents gameEvents;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip turnChangedSound;
    [SerializeField] private AudioClip tilePlacedSound;
    [SerializeField] private AudioClip tilesDrawnSound;
    [SerializeField] private AudioClip playerPassedSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (gameEvents != null)
        {
            gameEvents.RegisterObserver(this);
        }
    }

    private void OnDisable()
    {
        if (gameEvents != null)
        {
            gameEvents.UnregisterObserver(this);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void OnTurnChanged(int playerIndex, string playerName, PlayerHand handToShow)
    {
        PlaySound(turnChangedSound);
    }

    public void OnTilePlaced(DominoTile tile, int playerIndex, DominoPlacementSide side)
    {
        PlaySound(tilePlacedSound);
    }

    public void OnTilesDrawn(int playerIndex, int amount)
    {
        if (amount > 0)
        {
            PlaySound(tilesDrawnSound);
        }
    }

    public void OnPlayerPassed(int playerIndex, string playerName)
    {
        PlaySound(playerPassedSound);
    }

    public void OnReserveChanged(int remainingTiles)
    {
    }

    public void OnGameBlocked()
    {
    }

    public void OnFeedback(string message)
    {
    }
}
