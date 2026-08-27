using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YanJiang : MonoBehaviour
{
    public GameObject yanJiangBottom;
    public GameObject yanJiangTop;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Player.Instance.isDown)
        {
            yanJiangBottom.SetActive(true);
            yanJiangTop.SetActive(false);
        }
        else
        {
            yanJiangBottom.SetActive(false);
            yanJiangTop.SetActive(true);
        }
    }
}
