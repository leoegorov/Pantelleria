using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [System.Serializable]
    public class Loop
    {
        public AudioClip clip;
        public bool progressAfterEnd; // Whether to progress to the next loop when this one ends
    }

    public Loop[] loops;
    private AudioSource audioSource;
    private int currentLoop = 0;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        PlayLoop(currentLoop);
    }

    void Update()
    {
        if (!audioSource.isPlaying)
        {
            if (loops[currentLoop].progressAfterEnd)
            {
                currentLoop++;
                if (currentLoop >= loops.Length)
                {
                    currentLoop = 0; // Restart from the beginning
                }
            }

            PlayLoop(currentLoop);
        }
    }

    private void PlayLoop(int loopIndex)
    {
        audioSource.clip = loops[loopIndex].clip;
        audioSource.loop = !loops[loopIndex].progressAfterEnd; // Use Unity's looping if not progressing to the next loop
        audioSource.Play();
    }

    public void PlayNextLoop()
    {
        currentLoop++;
        if (currentLoop >= loops.Length)
        {
            currentLoop = 0; // Restart from the beginning if you've reached the end
        }
        PlayLoop(currentLoop);
    }
}