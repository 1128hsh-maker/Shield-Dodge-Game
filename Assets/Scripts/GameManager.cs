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
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

    }

    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1.0f;
        InvokeRepeating("MakeBox", 0f, 1f);


    }

    // Update is called once per frame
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

        //최고점수가 있다면
        if (PlayerPrefs.HasKey(key))
        {
            float best = PlayerPrefs.GetFloat(key);
            //최고점수< 현재 점수
            if (best < time)
            {
                //현재점수를 최고 점수에 저장한다.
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
        //최고점수가 없다면
        //현재 점수를 저장한다.


        EndPanel.SetActive(true);
    }
    void TimeStop()
    {
          Time.timeScale = 0.0f;
    }

}

