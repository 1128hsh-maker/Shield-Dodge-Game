🛡️ Shield Dodge Game

Unity로 제작된 간단한 기록형 미니게임입니다.
마우스를 따라 움직이는 Shield를 조작해 떨어지는 Box를 피하며 최대한 오래 생존하세요!

🎮 게임 설명

Shield는 마우스 위치를 그대로 따라 이동합니다.

Box가 일정 시간마다 랜덤 위치에 생성되어 아래로 떨어집니다.

Box와 충돌하면 Game Over!

생존 시간은 초 단위로 증가하며, 최고 기록은 PlayerPrefs에 저장됩니다.

게임 종료 후 현재 기록과 최고 기록을 확인할 수 있습니다.

🗂️ 스크립트 구성
ReStart.cs

게임 재시작 (MainScene 로드)

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReStart : MonoBehaviour
{
    public void Retry()
    {
        SceneManager.LoadScene("MainScene");
    }
}

GameManager.cs

게임의 전체 로직(시간, 점수, 최고점수, 게임오버 화면, 오브젝트 생성)을 관리하는 핵심 매니저

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject box;
    public GameObject EndPanel;
    public Text timeTxt;
    public Text NowScore;
    public Text BestScore;

    public Animator anim;

    bool isPlay = true;

    float time = 0.0f;

    string key = "BestScore";

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1.0f;
        InvokeRepeating("MakeBox", 0f, 1f);
    }

    void Update()
    {
        if (isPlay)
        {
            time += Time.deltaTime;
            timeTxt.text = time.ToString("N2");
        }
    }

    void MakeBox()
    {
        Instantiate(box);
    }

    public void GameOver()
    {
        isPlay = false;
        anim.SetBool("isDie", true);
        Invoke("TimeStop", 0.5f);

        NowScore.text = time.ToString("N2");

        // 최고 점수 저장 로직
        if (PlayerPrefs.HasKey(key))
        {
            float best = PlayerPrefs.GetFloat(key);
            if (best < time)
            {
                PlayerPrefs.SetFloat(key, time);
                BestScore.text = time.ToString("N2");
            }
            else
            {
                BestScore.text = best.ToString("N2");
            }
        }
        else
        {
            PlayerPrefs.SetFloat(key, time);
            BestScore.text = time.ToString("N2");
        }

        EndPanel.SetActive(true);
    }

    void TimeStop()
    {
        Time.timeScale = 0.0f;
    }
}

Shield.cs

마우스 위치를 따라 이동하는 플레이어 오브젝트

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : MonoBehaviour
{
    void Update()
    {
        Vector2 mousePOS = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = mousePOS;
    }
}

Box.cs

랜덤 위치에서 생성되어 아래로 떨어지는 장애물
플레이어와 충돌 시 게임 오버

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }

    void Start()
    {
        float x = Random.Range(-3.0f, 3.0f);
        float y = Random.Range(3.0f, 5.0f);

        transform.position = new Vector2(x, y);
        float size = Random.Range(0.5f, 1.5f);
        transform.localScale = new Vector2(size, size);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameManager.instance.GameOver();
        }
    }
}

▶️ 실행 방법

Unity에서 프로젝트 열기

MainScene 실행

마우스를 움직여 Shield를 조작

떨어지는 Box를 피할수록 기록이 길어짐

Box와 충돌하면 게임 종료 → 기록 확인 가능

💾 저장 기능

최고 기록은 PlayerPrefs를 통해 자동 저장됩니다.

BestScore 키로 관리됩니다.
