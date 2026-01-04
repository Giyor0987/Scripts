using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D Playrb;
 
    public float _JumpPower;
    public float _moveSpped;
    public bool _IsGround;
    public bool _jumpRewuested;
    // Start is called before the first frame update
    void Start()
    {
        Playrb =  GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
        if (_IsGround && Input.GetKeyDown(KeyCode.UpArrow))
        {
            _jumpRewuested = true;
        }
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        //Inputclass is InputManager ClassÅB

        if (Input.GetKey(KeyCode.RightArrow))
        {
            Playrb.velocity = new  Vector2(_moveSpped, Playrb.velocity.y);
        }

        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            Playrb.velocity = new Vector2(-_moveSpped,Playrb.velocity.y);
        }

        else
        {
            Playrb.velocity = new Vector2 (0f, Playrb.velocity.y);
        }

        if (_jumpRewuested)
        {
            //Debug.Log("Jump");
            Playrb.AddForce(new Vector2(0, _JumpPower), ForceMode2D.Impulse);
            _jumpRewuested = false;
        }
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _IsGround = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        //Debug.Log("in sky");
        if (collision.gameObject.CompareTag("Ground"))
        {
            //Debug.Log("air");
            _IsGround = false;
        }
    }
}
