using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle : MonoBehaviour
{
    [SerializeField] private AudioSource expl;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Hikouki" && Manager.Instance.score == 0)
        {
            Manager.Instance.score = 1;
            expl.Play();
        }
    }
}
