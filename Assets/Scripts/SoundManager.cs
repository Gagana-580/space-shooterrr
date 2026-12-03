using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Combat Sounds")]
    public AudioClip playerShoot;
    public AudioClip enemyShoot;
    public AudioClip enemyHit;
    public AudioClip enemyDestroy;
    public AudioClip bossDestroy;
    public AudioClip playerHit;
    public AudioClip gameOver;

    [Header("Loot & Ability Sounds")]
    public AudioClip itemCollect;
    public AudioClip permanentUpgrade;
    public AudioClip specialAbilityEnd;

    [Header("UI & Alert Sounds")]
    public AudioClip startMenuPlay;
    public AudioClip menuHoverSelect;
    public AudioClip gamePause;
    public AudioClip gameUnpause;
    public AudioClip bossWarning;

    void Awake()
    {
        // Singleton setup so any script can access SoundManager.Instance
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
    }

    // Core helper method (safely ignores unassigned slots)
    private void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volume);
        }
    }

    // --- Public Methods to Call from Other Scripts ---
    public void PlayPlayerShoot() => PlaySFX(playerShoot, 0.7f);
    public void PlayEnemyShoot() => PlaySFX(enemyShoot, 0.6f);
    public void PlayEnemyHit() => PlaySFX(enemyHit, 0.8f);
    public void PlayEnemyDestroy() => PlaySFX(enemyDestroy, 1f);
    public void PlayBossDestroy() => PlaySFX(bossDestroy, 1f);
    public void PlayPlayerHit() => PlaySFX(playerHit, 1f);
    public void PlayGameOver() => PlaySFX(gameOver, 1f);

    public void PlayItemCollect() => PlaySFX(itemCollect, 0.9f);
    public void PlayPermanentUpgrade() => PlaySFX(permanentUpgrade, 1f);
    public void PlaySpecialAbilityEnd() => PlaySFX(specialAbilityEnd, 0.8f);

    public void PlayStartMenu() => PlaySFX(startMenuPlay, 1f);
    public void PlayMenuSelect() => PlaySFX(menuHoverSelect, 0.7f);
    public void PlayPause() => PlaySFX(gamePause, 0.8f);
    public void PlayUnpause() => PlaySFX(gameUnpause, 0.8f);
    public void PlayBossWarning() => PlaySFX(bossWarning, 1f);
}