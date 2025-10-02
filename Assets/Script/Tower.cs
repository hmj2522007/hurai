using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hikouki" && Manager.Instance.score != 1)
        {
            Manager.Instance.score = -1;
        }
    }
}
