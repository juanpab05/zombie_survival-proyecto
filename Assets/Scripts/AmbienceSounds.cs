using System.Collections;
using UnityEngine;

public class AmbienceSounds : MonoBehaviour
{
    public GameObject audio1GameObject;
    public GameObject audio2GameObject;
    public GameObject audio3GameObject;
    private AudioSource audio1;
    private AudioSource audio2;
    private AudioSource audio3;
    private int randomAudio;
    private float randomTime;
    private Coroutine playSoundRoutine;
    private bool isWaiting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audio1 = audio1GameObject.GetComponent<AudioSource>();
        audio2 = audio2GameObject.GetComponent<AudioSource>();
        audio3 = audio3GameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isWaiting)
        {
          generateNumbers();  
        }
    }

    private void generateNumbers()
    {
        isWaiting = true;
        randomAudio = Random.Range(0, 3);
        randomTime = Random.Range(30f, 120f);

        playSoundRoutine = StartCoroutine(playSound(randomTime, randomAudio));
        return;
    }

    private IEnumerator playSound(float seconds, int sound)
    {
        yield return new WaitForSeconds(seconds);
        switch (sound)
        {
            case 0:
                audio1.Play(0);
                break;
            case 1:
                audio2.Play(0);
                break;
            case 2:
                audio3.Play(0);
                break;
        }
        StopCoroutine(playSoundRoutine);

        isWaiting = false;
        playSoundRoutine = null;
    }
}
