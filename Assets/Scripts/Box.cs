using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Box : MonoBehaviour
{
    //이건 챗gpt한테 다른방법도 물어보면서 공부하면서 쓴겁니다
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }


    // Start is called before the first frame update
    void Start()
    {
        float x = Random.Range(-3.0f, 3.0f);
        float y = Random.Range(3.0f, 5.0f);

        transform.position = new Vector2(x, y);
        float size = Random.Range(0.5f, 1.5f);
        transform.localScale = new Vector2(size, size);
    } 

    // Update is called once per frame
    void Update()
    { 
        //이게 제가 직접 코딩한겁니다
        //if (transform.position.y < -6.0f)
        //{
        //   Destroy(gameObject);
        // }
        


    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameManager.instance.GameOver();
        }
    }
}
