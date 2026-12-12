using System.Collections;
using TMPro;
using UnityEngine;

public class dialogueBox : MonoBehaviour
{
    AudioSource source;
    public TextMeshProUGUI text;
    public string[] lines;
    int index;
    float currentSpeed;

    void Start()
    {
        source = GetComponent<AudioSource>();
        if (text == null)
            text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {}

    public void StartDialogue(float speed, string[] linestosay)
    {
        index = 0;
        currentSpeed = speed;
        text.text = "";


        if (linestosay != null)
        {
            lines = linestosay;
        }

        StartCoroutine(enumerator(currentSpeed, lines));
    }

    IEnumerator enumerator(float speed, string[] linestosay)
    {
        if (linestosay == null || linestosay.Length <= index) yield break;

        foreach (char c in linestosay[index].ToCharArray())
        {
            source.Play();
            text.text += c;
            yield return new WaitForSeconds(speed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            text.text = string.Empty;
            StartCoroutine(enumerator(currentSpeed, lines));
        }
        else
        {
            text.text = "";
        }
    }
}