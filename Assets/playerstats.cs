using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class playerstats : MonoBehaviour
{
    public GameObject actionmenu;
    [SerializeField]TextMeshProUGUI HPtext;
    [SerializeField]TextMeshProUGUI ATKtext;
    public string[] linesTosay;
    public GameObject dialogueBoxObject;
    [SerializeField] dialogueBox dialogueBox;
    Transform PlayerImagePos;
    public GameObject hitIndicator;
    public GameObject spawnerMenu;
    public NoteSpawner[] spawners;
    public float ATK;
    public int encounteredEnemy;
    public float HP = 100;
    float MaxHP;
    public float DEF=1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        MaxHP = HP;
    }

    // Update is called once per frame
    void Update()
    {
       
        HPtext.text = "HP : " + HP;
        ATKtext.text = "HEAL : " + ATK;
    }
    public void HealAttack()
    {
        PlayerImagePos = GameObject.FindWithTag("PlayerImage").transform;
        actionmenu.SetActive(false);
        Enemy[] Enemies = Object.FindObjectsByType<Enemy>();
        for (int i = 0; i < Enemies.Length; i++)
        {
            if (this.encounteredEnemy == Enemies[i].enemycode)
            {
                Enemies[i].Damage(ATK);
                dialogueBox = dialogueBoxObject.GetComponentInChildren<dialogueBox>();
                dialogueBox.StartDialogue(0.05f, linesTosay);
            }
        }
        for (int b = 0;b < spawners.Length; b++)
        {
            spawnerMenu.SetActive(true);
            spawners[b].StartSpawning();
        }
    }
    public void Damage(float damage)
    {
        if(HP-damage > 0)
        {
            Instantiate(hitIndicator, PlayerImagePos.position, Quaternion.identity).GetComponent<TextMeshPro>().text = "-" + damage.ToString();
            HP -= damage/DEF;
        }
        else
        {
            Death();
        }
    }
    public void Heal()
    {
        actionmenu.SetActive(false);
        PlayerImagePos = GameObject.FindWithTag("PlayerImage").transform;
        for (int b = 0; b < spawners.Length; b++)
        {
            spawnerMenu.SetActive(true);
            spawners[b].StartSpawning();
        }
        if (HP + ATK>100)
        {
            HP = 100;
        }
        else
        {
            HP += ATK;
        }
    }
    public void Death()
    {
        SceneManager.LoadScene(3);
    }
}
