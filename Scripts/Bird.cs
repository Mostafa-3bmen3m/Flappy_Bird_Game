using UnityEngine;
using TMPro;

public class Bird : MonoBehaviour
{

    public float flapForce = 5f;
    public float rotationSpeed = 5f;
    public Vector3 flapAngle = new Vector3(0, 0, 30);
    public Vector3 fallAngle = new Vector3(0, 0, -30);

    public AudioClip hitSound;
    public AudioClip pointSound;

    public UIManger uiManger;

    public TextMeshProUGUI scoreText;

    private Rigidbody2D rb;
    private Quaternion flapRotation;
    private Quaternion fallRotation;
    private AudioSource audioSource;

    private int score;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        flapRotation = Quaternion.Euler(flapAngle);
        fallRotation = Quaternion.Euler(fallAngle);
        scoreText.text = "0";
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = Vector2.up * flapForce;
            transform.rotation = flapRotation;
        }

        transform.rotation = Quaternion.Lerp(transform.rotation, fallRotation, rotationSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlayOneShot(hitSound);
        uiManger.endScreen.SetActive(true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Score")
        {
            audioSource.PlayOneShot(pointSound);
            score++;
            scoreText.text = score.ToString();
        }
    }
}
