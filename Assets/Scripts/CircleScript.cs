using UnityEngine;

public class CircleScript : MonoBehaviour
{
    private GameManager gameManager;

    private SpriteRenderer spriteRenderer;
   
    [SerializeField]
    private TMPro.TextMeshProUGUI stageText;

    public int stage = 1;
    public float scaleFactor = 1.3f;

    private Sprite[] sprites;
    private Color32[] spriteColors;

    void Start()
    {
        gameManager = GameManager.instance.GetComponent<GameManager>();
        stageText.text = stage.ToString();
        spriteRenderer = GetComponent<SpriteRenderer>();
        sprites = GameObject.Find("CircleSprites").GetComponent<CircleSprites>().circleSprites;
        spriteColors = GameObject.Find("CircleSprites").GetComponent<CircleSprites>().circleColors;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && collision.gameObject.transform.localScale.x == this.transform.localScale.x)
        {
            Merge(collision.gameObject);
        }
        
        if (collision.gameObject.CompareTag("GameOver"))
        {
            Debug.Log("Game Over");
            gameManager.GameOver();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && collision.gameObject.transform.localScale.x == this.transform.localScale.x)
        {
            Merge(collision.gameObject);
        }

        if (collision.gameObject.CompareTag("GameOver"))
        {
            Debug.Log("Game Over");
            gameManager.GameOver();
        }
    }

    private void Merge(GameObject otherBall)
    {
        // SoundManager.instance.merge.Play();
        SoundManager.instance.PlayLaindonSound();
        if (stage <= 10)
        {
            Destroy(otherBall);
            gameManager.UpdateScore(stage * 10);
            this.transform.localScale *= scaleFactor;
            stage++;
            this.GetComponent<SpriteRenderer>().sprite = sprites[stage - 1];
            this.GetComponent<SpriteRenderer>().color = spriteColors[stage - 1];
            stageText.text = stage.ToString();
        }
        else
        {
            Destroy(this.gameObject);
            gameManager.UpdateScore(1000);
        }
    }
}
