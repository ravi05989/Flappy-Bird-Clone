using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ColumnPool : MonoBehaviour
{
    public int columnPoolSize = 5;
    public GameObject columnPrefab;
    public float spawnSpeed = 4f;
    public float columnMin;
    public float columnMax;

    private GameObject[] columns;
    private Vector2 objectPoolPosition = new Vector2(-15f,-25f);
    private float timeLastSpwaned;
    private float spwanPositionX= 10f;
    private int currentColumn = 0;

    // Start is called before the first frame update
    void Start()
    {
        columns = new GameObject[columnPoolSize];

        for (int i = 0; i < columnPoolSize; i++)
        {
            columns[i] = GameObject.Instantiate(columnPrefab, objectPoolPosition, Quaternion.identity);
        }
    }

    // Update is called once per frame
    void Update()
    {
        timeLastSpwaned += Time.deltaTime;

        if (!GameManager.instance.gameOver && timeLastSpwaned >= spawnSpeed)
        {
            timeLastSpwaned = 0;
            float spawnPostionY = Random.Range(columnMin, columnMax);
            columns[currentColumn].transform.position = new Vector2(spwanPositionX, spawnPostionY);
            currentColumn++;
            if (currentColumn >= columnPoolSize)
            {
                currentColumn = 0;
            }
        }
    }
}
