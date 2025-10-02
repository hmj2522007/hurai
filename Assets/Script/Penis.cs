using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Penis : MonoBehaviour
{
    [SerializeField] GameObject katamari;
    [SerializeField] private AudioSource nage;
    [SerializeField] private Transform child;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float forceAmount = 10f;
    private int timer = 0;
    void Start()
    {
        rb.gravityScale = 0f;

   
    }


    void Update()
    {
        if (Manager.Instance.game == 0)
        {
            rb.gravityScale = 0f;
        }
        if (Manager.Instance.game == 1)
        {
            if (child == null) return;

            SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
            if (sr == null) return;

            Vector3 size = sr.bounds.size;
            Vector3 offset = new Vector3(-size.x / 2f, -size.y / 2f, 0);
            Vector3 pivot = child.position + offset;


            timer += 1;
            if (timer <= 60)
            {
                timer++;
                katamari.transform.RotateAround(pivot, Vector3.forward, 1.5f);
                Debug.Log("1");
            }
            if (timer > 60)
            {
                timer++;
                katamari.transform.RotateAround(pivot, Vector3.forward, -1.5f);
                Debug.Log("0");

                if (timer == 120)
                {
                    timer = 0;
                }
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Manager.Instance.game = 2;
            }
        }
        if (Manager.Instance.game == 2)
        {
            nage.Play();
            rb.AddForce(katamari.transform.right * forceAmount, ForceMode2D.Impulse);
            rb.gravityScale = 2.0f;
            Manager.Instance.game = 3;
            timer = 0;
        }

        if (Manager.Instance.game == 3)
        {
            timer++;
            if (timer >= 360)
            {
                Manager.Instance.game = 4;
                timer = 0;
            }
        }

        if (Manager.Instance.game == 4)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Manager.Instance.game = -1;
                Manager.Instance.timer = 0;
                Manager.Instance.score = 0;
                SceneManager.LoadScene("Title");
            }
        }


    }
}
