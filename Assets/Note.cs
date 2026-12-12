using UnityEngine;
using UnityEngine.InputSystem;

public class Note : MonoBehaviour
{
    public GameObject HitEffect;
    bool enemy = true;
    playerstats playerstat;
    bool hit = false;
    public InputAction neededAction;
    public float speed = 50;
    public float distance;
    public Vector3 NoteTarget;
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();

        // Fixed: Subscribe to the input action once here instead of every frame
        if (neededAction != null)
        {
            neededAction.Enable();
            neededAction.performed += OnInteract;
        }
    }

    private void OnDestroy()
    {
        // Clean up the subscription when the note is destroyed
        if (neededAction != null)
        {
            neededAction.performed -= OnInteract;
        }
    }

    // Update is called once per frame
    void Update()
    {
        distance = Vector3.Distance(transform.position, new Vector2(NoteTarget.x - 1, NoteTarget.y));
        if (distance > 1)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector2(NoteTarget.x - 1, NoteTarget.y), speed * Time.deltaTime);
            // (Removed the subscription line that was here)
        }
        else if (!hit && enemy)
        {
            playerstat = GameObject.FindWithTag("Player").GetComponent<playerstats>();
            Enemy[] Enemies = Object.FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            for (int i = 0; i < Enemies.Length; i++)
            {
                if (playerstat.encounteredEnemy == Enemies[i].enemycode)
                {
                    Enemies[i].Attack();
                }
            }
            Destroy(gameObject);
        }
    }

    private void Hit()
    {
        hit = true;
        animator.SetTrigger("Hit");
        GetComponent<AudioSource>().pitch = Random.Range(0.4f, 1.5f);
        GetComponent<AudioSource>().Play();
        Vector3 PlayerImage = GameObject.FindWithTag("PlayerImage").transform.position;
        Instantiate(HitEffect, PlayerImage, Quaternion.identity);
    }

    private void DestroyNote()
    {
        Destroy(gameObject);
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && distance < 4f && !hit)
        {
            Hit();
        }
    }
}