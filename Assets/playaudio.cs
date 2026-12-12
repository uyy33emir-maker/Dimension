using UnityEngine;

public class playaudio : MonoBehaviour
{
    public AudioClip fallsound;
    public AudioClip hitsound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void PlayFall()
    {
        gameObject.GetComponent<AudioSource>().clip = fallsound;
        gameObject.GetComponent<AudioSource>().Play();
    }
    public void PlayHit()
    {
        gameObject.GetComponent<AudioSource>().clip = hitsound;
        gameObject.GetComponent<AudioSource>().Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
