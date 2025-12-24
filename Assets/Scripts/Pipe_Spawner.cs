using UnityEngine;

public class Pipe_Spawner : MonoBehaviour
{
    public GameObject pipe;

    public float spawnTime;
    public float height;
    float timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > spawnTime)
        {
            Spawn_Pipe();
            timer = 0;
        }

        
    }

    private void Spawn_Pipe()
    {
        Instantiate(pipe, transform.position + new Vector3(0, Random.Range(-height, height), 0), Quaternion.identity);
    }
}
