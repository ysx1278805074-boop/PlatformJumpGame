using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RawExit : MonoBehaviour
{
    public GameObject raw;
    public Transform startPosition;
    public float timer = 3f;
    public float lifetime = 2f;

    private float timeCount = 0f;

    // Start is called before the first frame update
    void Start()
    {
        SpawnRaw();
    }

    // Update is called once per frame
    void Update()
    {
        if (timeCount < timer)
        {
            timeCount += Time.deltaTime;
        }
        else
        {
            timeCount = 0f;
            SpawnRaw();
        }
    }

    private void SpawnRaw()
    {
        GameObject rawOb = Instantiate(raw, startPosition.position, startPosition.rotation);
        Destroy(rawOb, lifetime);
    }
}
