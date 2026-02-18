using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    public AudioSource buttonClick, merge, drop;
    public AudioSource[] laindonSFX;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    public void PlayLaindonSound()
    {
        int randomIndex = Random.Range(0, laindonSFX.Length);
        laindonSFX[randomIndex].Play();
    }
}
