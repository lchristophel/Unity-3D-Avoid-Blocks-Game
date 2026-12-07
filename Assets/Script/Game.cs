using UnityEngine;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    [SerializeField] private float speed = 6f;
    [SerializeField] private float laneEdge = 4f;
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private float spawnEvery = 1f;
    [SerializeField] private float fallSpeed = 5f;
    [SerializeField] private float speedUp = 0.2f;
    private float score;
    private List<GameObject> blocks = new List<GameObject>();
    private float timer;

    void Update()
    {
        score += Time.deltaTime;
        fallSpeed += speedUp * Time.deltaTime;
        timer += Time.deltaTime;

        if(timer >= spawnEvery)
        {
            timer -= spawnEvery;
            Vector3 spot = new Vector3(Random.Range(-laneEdge, laneEdge), 10f, 0f);
            blocks.Add(Instantiate(blockPrefab, spot, Quaternion.identity));
        }
        
        Vector3 RunnerPosition = transform.position;
        RunnerPosition.x += Input.GetAxisRaw("Horizontal") * speed * Time.deltaTime;
        RunnerPosition.x = Mathf.Clamp(RunnerPosition.x, -laneEdge, laneEdge);
        transform.position = RunnerPosition;

        for(int i = blocks.Count -1; i >= 0 ; i--) 
        {
            blocks[i].transform.position += Vector3.down * fallSpeed * Time.deltaTime;

            Vector3 CubeTempPos = blocks[i].transform.position;

            if(Mathf.Abs(CubeTempPos.x - transform.position.x) < 1f && Mathf.Abs(CubeTempPos.y - transform.position.y) < 1f)
            {
                Debug.Log("Game Over ! Score = " + (int)score);
                enabled = false;
                return;
            }

            if(blocks[i].transform.position.y < 0f)
            {
                Destroy(blocks[i]);
                blocks.RemoveAt(i);
            }
        }
    }
}
