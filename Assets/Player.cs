using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody2D rbody;
    public float moveSpeed;
    public float rotateAmount;
    private int foodEaten;
    float rot;
    public GameObject winText;


    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>(); 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, 0);
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            
            if (mousePosition.x < 0)
            {
                rot = rotateAmount;
            }
            else if (mousePosition.x > 0)
            {
                rot = -rotateAmount;
            }
            transform.Rotate(0, 0, rot * Time.deltaTime);
        }

    }
    private void FixedUpdate()
    {
        rbody.linearVelocity = transform.up * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Food")
        {
            Destroy(collision.gameObject);
            foodEaten++;
            if (foodEaten >= 4)
            {
                winText.SetActive(true);
            }
            
        } else if (collision.gameObject.tag == "Danger")
        {
            SceneManager.LoadScene("Game");
        }
    }


}
