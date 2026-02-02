using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickBrokenController : MonoBehaviour
{
    [SerializeField] private Sprite brokenImage;
    [SerializeField] GameObject brokenEffect;

    GameManager gameManager;

    [SerializeField]
    GameObject scoreUpPrefab;

    public void Awake()
    {
        gameManager = Object.FindObjectOfType<GameManager>();
    }

    int count;
    private void Start()
    {
        count = 0;
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if(target.gameObject.tag == "Ball")
        {
            count++;
            if (count == 1)
            {
                GetComponent<SpriteRenderer>().sprite = brokenImage;
            }
            else if (count == 2)
            {
                Instantiate(brokenEffect, transform.position, transform.rotation);
                gameManager.UpdateScore(100);


                int random = Random.Range(1, 101);
                if (random > 80)
                {
                    Instantiate(scoreUpPrefab, transform.position, transform.rotation);
                }


                Destroy(gameObject);
            } 
        }
    }
}
