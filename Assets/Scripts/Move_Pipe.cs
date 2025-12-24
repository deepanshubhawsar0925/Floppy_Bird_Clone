using UnityEngine;

public class Move_Pipe : MonoBehaviour
{
    public float speed = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 7);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position+=  Vector3.left * speed * Time.deltaTime;
    }
}
