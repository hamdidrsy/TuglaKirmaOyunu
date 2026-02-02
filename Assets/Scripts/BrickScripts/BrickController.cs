using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{

    [SerializeField] GameObject brickEffect;
    
    GameManager gameManager;

    [SerializeField]
    GameObject liveUpPrefab;

    public void Awake()
    {
        gameManager = Object.FindObjectOfType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "Ball")
        {
            Instantiate(brickEffect, transform.position, transform.rotation);
            gameManager.UpdateScore(50);

            int random = Random.Range(1, 101);
            if (random > 10)
            {
                Instantiate(liveUpPrefab, transform.position, transform.rotation);
            }



            Destroy(gameObject);
        }
    }
}
