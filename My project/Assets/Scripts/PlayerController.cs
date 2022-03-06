using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float flapForce;
    public bool isDead;
    public bool canFlap;

    private Rigidbody2D playerRb2d;
    private Animator anim;    

    // Start is called before the first frame update
    void Start()
    {
        playerRb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        isDead = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            canFlap = true;
        }

        HandleAnimations();
    }

    private void FixedUpdate()
    {
        if (!isDead && canFlap)
        {            
            playerRb2d.velocity = Vector2.zero;
            playerRb2d.AddForce(transform.up * flapForce);
            canFlap = false;
        }        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isDead = true;
        canFlap = false;
        GameManager.instance.PlayerDied();
        playerRb2d.velocity = Vector2.zero;
    }

    private void HandleAnimations ()
    {
        if (canFlap)
        {
            anim.SetTrigger("flap");
        }

        if (isDead)
        {
            anim.SetTrigger("dead");
        }
    }

}
