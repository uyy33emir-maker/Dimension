using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NoteSpawner : MonoBehaviour
{
    public GameObject actionmenu;
    public GameObject NoteEffect;
    int MinSpawnCount = 5;
    public Enemy Enemy;
    public bool end;
    public NoteSpawner otherSpawner;
    GameObject canvas;
    bool canspawn = true;
    public GameObject NoteObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        canvas = GameObject.FindWithTag("Canvas");
    }
    IEnumerator SpawnNote()
    {
        int spawnCount = Random.Range(MinSpawnCount, MinSpawnCount + 10);
        playerstats playerstat = GameObject.FindWithTag("Player").GetComponent<playerstats>();
        float Health = playerstat.HP;
        playerstat = GameObject.FindWithTag("Player").GetComponent<playerstats>();
        Enemy[] Enemies = Object.FindObjectsByType<Enemy>();
        for (int i = 0; i < Enemies.Length; i++)
        {
            if (playerstat.encounteredEnemy == Enemies[i].enemycode)
            {
                Enemy = Enemies[i];
                MinSpawnCount = Enemy.MinSpawnCount;
            }
        }

        for (int i = 0; i < spawnCount; i++)
        {
            yield return new WaitForSeconds(Random.Range(0.2f, Enemy.attackspeed));

            Vector3 PlayerImage = GameObject.FindWithTag("EnemyImage").transform.position;
            Instantiate(NoteEffect, PlayerImage, Quaternion.identity);
            Note note = Instantiate(NoteObject, new Vector2(transform.position.x + 7, transform.position.y), Quaternion.identity).GetComponent<Note>();
            note.NoteTarget = transform.position;
            note.gameObject.transform.SetParent(canvas.transform, true);
        }

        end = true;
        if (otherSpawner != null && otherSpawner.end)
        {
            actionmenu.SetActive(true);
            if (playerstat.HP == Health)
            {
                Enemy.Damage(playerstat.ATK * 2);
            }
        }
    }

    public void StartSpawning()
    {
        StartCoroutine(SpawnNote());
    }


        // Update is called once per frame
        void Update()
    {

    }
}