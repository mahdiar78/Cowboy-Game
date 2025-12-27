using TMPro;
using UnityEditor;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int speed;
    public int jump;
    Animator myAnim;
    Rigidbody2D myRig;
    public bool ground;
    AudioSource audioPlayer;
    public AudioClip sound_jump;
    public GameObject menu;
    public GameObject Win;
    bool Go_Left , Go_Right;
    bool Move = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myRig = GetComponent<Rigidbody2D>();
        myAnim = GetComponent<Animator>();
        audioPlayer = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Move)
        {
            if (Go_Left)
            {
                transform.Translate(new Vector2(-speed * Time.deltaTime, 0));
                transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z);
                myAnim.SetBool("Run", true);
            }
            if (Go_Right)
            {
                transform.Translate(new Vector2(speed * Time.deltaTime, 0));
                transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
                myAnim.SetBool("Run", true);
            }
            if (Input.GetKey(KeyCode.D))
            {
                transform.Translate(new Vector2(speed * Time.deltaTime, 0));
                transform.localScale = new Vector3(1, transform.localScale.y, transform.localScale.z);
                myAnim.SetBool("Run", true);
            }
            if (Input.GetKey(KeyCode.A))
            {
                transform.Translate(new Vector2(-speed * Time.deltaTime, 0));
                transform.localScale = new Vector3(-1, transform.localScale.y, transform.localScale.z);
                myAnim.SetBool("Run", true);
            }
            if ((!Input.GetKey(KeyCode.D)) && (!Input.GetKey(KeyCode.A)) && Go_Left == false && Go_Right == false)
            {
                myAnim.SetBool("Run", false);
            }
            if (Input.GetKeyDown(KeyCode.Space) && ground)
            {
                myRig.linearVelocity = new Vector2(myRig.linearVelocityX, jump);
                myAnim.Play("jump");
                audioPlayer.PlayOneShot(sound_jump);
            }
            if (transform.position.y < -5)
            {
                menu.SetActive(true);
                Destroy(gameObject);
            }
        }
        if (Move == false)
        {
            myAnim.SetBool("Run",false);
        }
    }

    void OnTriggerEnter2D(Collider2D tagsPlaye) 
    {
        if (tagsPlaye.tag == "Win")
        {
            Move = false;
            Win.SetActive(true);
        }
        if (tagsPlaye.tag == "Enemy")
        {
            Destroy(gameObject);
            menu.SetActive(true);
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground")
        {
            ground = true;
        }
    }
    void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.tag == "Ground")
        {
            ground = false;
        }
    }
    public void click_down_right()
    {
        Go_Right = true;
    }
    public void click_up_right()
    {
        Go_Right = false;
    }
    public void click_down_left()
    {
        Go_Left = true;
    }
    public void click_up_left()
    {
        Go_Left = false;
    }
    public void click_jump()
    {
        if (ground)
        {
            myRig.linearVelocity = new Vector2(myRig.linearVelocityX, jump);
            myAnim.Play("jump");
            audioPlayer.PlayOneShot(sound_jump);
        }
    }
}

