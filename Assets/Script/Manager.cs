using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    [SerializeField] GameObject Circle;
    [SerializeField] GameObject Spriite;
    [SerializeField] GameObject Camera;

    [SerializeField] GameObject kekka;
    [SerializeField] GameObject mukizu;
    [SerializeField] GameObject taiha;
    [SerializeField] GameObject pressR;
    public static Manager Instance;
    public int game = 0;
    public int score = 0;
    public int timer = 0;


    void Start()
    {
      
        Instantiate(Circle, new Vector3(10.5f, 0f, 0f), Quaternion.identity);
        Application.targetFrameRate = 60;

    }

    private void Update()
    {

        if (game == 0)
        {
            timer++;
            if (timer >= 40)
            {
                Camera.transform.position += Vector3.left * 18 * Time.deltaTime;
            }
            if (timer == 60)
            {
                Destroy(Spriite);
            }
            if (timer == 120)
            {
                game = 1;
                timer = 0;
            }
        }
        if (game == 4)
        {
            timer++;
            kekka.SetActive(true);
            if(timer >= 60 && score <= 0) mukizu.SetActive(true);
            if(timer >= 60 && score == 1) taiha.SetActive(true);
            if (timer >= 120) pressR.SetActive(true);
        }

    }



    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("新しいシーンが読み込まれました：" + scene.name);
        game = 0;
        score = 0;
        timer = 0;

    }


    void Awake()
    {
        // シングルトンを作成（重複防止）
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // シーン切り替えでも破壊されない
        }
        else
        {
            Destroy(gameObject); // 2個目以降を削除
        }
    }
}