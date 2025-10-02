using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] GameObject hiko;
    // Update is called once per frame
    void Update()
    {
        if (Manager.Instance.game == 3)
        {
            Vector3 playerPos = hiko.transform.position;
            transform.position = new Vector3(playerPos.x, transform.position.y, transform.position.z);
        }
    }
}
