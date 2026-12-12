using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    public bool isboss;
    public GameObject actionmenu;

    float MaxHP;
    [SerializeField] TextMeshProUGUI HPtext;
    public int MinSpawnCount = 5;
    public float attackspeed = 5f;
    [SerializeField] dialogueBox dialogueBox;
    public GameObject TeamMemberObject;
    public Sprite DeadSprite;
    public GameObject EnemyImagePos;
    public GameObject hitIndicator;
    TextMeshProUGUI DialogueText;
    public string[] lines;
    public float HP = 100;
    public int enemycode;
    GameObject canvas;
    public float damage = 10;
    public playerstats Player;
    public GameObject fightmenu;

    private bool isDead = false; // Guard flag
    private Collider2D enemyCollider;

    void Start()
    {
        
        MaxHP = HP;
        canvas = GameObject.FindWithTag("Canvas");
        enemyCollider = GetComponent<Collider2D>();
        checkEnemies();
    }

    void checkEnemies()
    {
        Enemy[] Enemies = GameObject.FindObjectsByType<Enemy>();
        for (int i = 0; i < Enemies.Length; i++)
        {
            int random = Random.Range(0, 1000);
            if (Enemies[i].enemycode != random)
            {
                enemycode = random;
            }
        }
    }

    void Update()
    {
        if (isDead) return; // Stops Update instantly if dead


        EnemyImagePos = GameObject.FindWithTag("EnemyImage");
    }

    public void Attack()
    {
        if (isDead) return;
        Player.Damage(damage);
    }

    void SayRandomLine()
    {

        dialogueBox = GameObject.FindWithTag("DialogueText").GetComponent<dialogueBox>();
        dialogueBox.gameObject.SetActive(true);
        string[] linetosay = { lines[Random.Range(0, lines.Length)] };
        dialogueBox.StartDialogue(0.05f, linetosay);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return; // Ignores triggers if already dead

        if (collision.CompareTag("Player"))
        {


            collision.gameObject.GetComponent<playerstats>().encounteredEnemy = enemycode;
            fightmenu.SetActive(true);
            actionmenu.SetActive(true);
            actionmenu = GameObject.FindWithTag("Actionmenu");
            EnemyImagePos = GameObject.FindWithTag("EnemyImage");
            DialogueText = GameObject.FindWithTag("DialogueText").GetComponent<TextMeshProUGUI>();
            EnemyImagePos.GetComponent<Image>().sprite = GetComponent<SpriteRenderer>().sprite;
            SayRandomLine();
        }
    }

    public void Damage(float amount)
    {
        if (isDead) return; // Prevent taking damage while already dying

        if (HP - amount > 0)
        {
            Instantiate(hitIndicator, EnemyImagePos.transform.position, Quaternion.identity).GetComponent<TextMeshPro>().text = "+" + amount.ToString();
            HP -= amount;
        }
        else
        {
          

            // Turn off collider instantly so it stops triggering
            if (enemyCollider != null) enemyCollider.enabled = false;

            if (!isboss)
            {

                StartCoroutine(Death());
            }
            else
            {
                SceneManager.LoadScene(5);
            }
        }
        HPtext.text = "HP : " + (MaxHP - HP) + "/" + MaxHP;
    }

    IEnumerator Death()
    {
        isDead = true; // Lock everything out immediately
        dialogueBox = GameObject.FindWithTag("DialogueText").GetComponent<dialogueBox>();
        dialogueBox.gameObject.SetActive(true);
        dialogueBox.StartDialogue(0.1f, new string[] { "Düþman bir anda eski saðlýðýna kavuþtu!", "Ýyileþtirme gücün yükseldi (5)" });
        Player.ATK += 5f;

        Transform PlayerImagePos = GameObject.FindWithTag("PlayerImage").transform;
        GameObject Member = Instantiate(TeamMemberObject, new Vector2(PlayerImagePos.transform.position.x + Random.Range(0f, 2f), PlayerImagePos.transform.position.y + Random.Range(0f, 2f)), Quaternion.identity);
        Member.GetComponent<Image>().sprite = DeadSprite;
        Member.transform.SetParent(fightmenu.transform, true);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        sr.sprite = DeadSprite;

        yield return new WaitForSeconds(5f);
        fightmenu.SetActive(false);
        actionmenu.SetActive(true);

        // Finally destroy the component
        this.enabled = false;
    }
}