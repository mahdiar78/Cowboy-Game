using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float Speed;
    public bool Go_Left, Go_Right;
    public float scale_x;
    public float Xpose_Right ,Xpose_Left;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scale_x = transform.localScale.x;
        int my_Random = Random.Range(0,2);
        switch (my_Random)
        {
            case 0:
                {
                    Go_Left = true;
                    Go_Right = false;
                    break;
                }
            case 1:
                {
                    Go_Left = false;
                    Go_Right = true;
                    break;
                }
            default:
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Go_Left)
        {
            transform.localScale = new Vector3(scale_x, transform.localScale.y, transform.localScale.z);
            transform.Translate(new Vector2(-Speed * Time.deltaTime, 0));
        }
        if (Go_Right)
        {
            transform.localScale = new Vector3(-scale_x, transform.localScale.y, transform.localScale.z);
            transform.Translate(new Vector2(Speed * Time.deltaTime, 0));
        }
        if (transform.position.x > Xpose_Right)
        {
            Go_Right = false;
            Go_Left = true;
        }
        if (transform.position.x < Xpose_Left)
        {
            Go_Right = true;
            Go_Left = false;
        }
    }
}
