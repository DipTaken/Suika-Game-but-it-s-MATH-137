using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Spawn : MonoBehaviour
{
    private Vector3 mousePos;

    [SerializeField]
    private GameObject spawnObject;

    [SerializeField]
    private float spawnDelay;

    [SerializeField]
    private float spawnDelayTimer;

    [SerializeField]
    private float xBounds;

    private Transform circles;
    private int currentRandomStage;
    private int nextRandomStage;
    private Sprite[] sprites;
    private Color32[] spriteColors;
    private Image nextBall;
    private GameObject pointer;
    private SpriteRenderer pointerSprite;

    private float spawnVariance = 0.005f;

    void Start()
    {
        circles = GameObject.Find("Circles").transform;
        sprites = GameObject.Find("CircleSprites").GetComponent<CircleSprites>().circleSprites;
        spriteColors = GameObject.Find("CircleSprites").GetComponent<CircleSprites>().circleColors;
        nextBall = GameObject.Find("DisplayImage").GetComponent<Image>();
        pointer = GameObject.Find("Spawner");
        pointerSprite = pointer.GetComponent<SpriteRenderer>();
        
        currentRandomStage = Random.Range(1, 5);
        nextRandomStage = Random.Range(1, 5);
        UpdateDisplay(currentRandomStage - 1 , nextRandomStage - 1);
    }

    // Update is called once per frame
    void Update()
    {
       if (Time.timeScale == 0) return;
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        this.transform.position = new Vector3(Mathf.Clamp(mousePos.x, -xBounds, xBounds), this.transform.position.y, 0);
        spawnDelayTimer += Time.deltaTime;
        
        if (Keyboard.current.spaceKey.wasPressedThisFrame && spawnDelayTimer > spawnDelay)
        {
            SpawnBall(spawnObject, currentRandomStage);
            currentRandomStage = nextRandomStage;
            nextRandomStage = Random.Range(1, 5);
            UpdateDisplay(currentRandomStage - 1, nextRandomStage - 1);
            spawnDelayTimer = 0;
        }
    }

    private void SpawnBall(GameObject spawnObject, int stage)
    {     
        SoundManager.instance.drop.Play();
        Vector3 spawnPosition = new Vector3(this.transform.position.x + Random.Range(-spawnVariance, spawnVariance),
                                            this.transform.position.y,
                                            this.transform.position.z);
        GameObject ball = Instantiate(spawnObject, spawnPosition, this.transform.rotation, circles);
        CircleScript circleScript = ball.GetComponent<CircleScript>();
        float scaleMultiplier = Mathf.Pow(circleScript.scaleFactor, stage - 1);

        ball.transform.localScale = new Vector3(ball.transform.localScale.x * scaleMultiplier,
                                                ball.transform.localScale.y * scaleMultiplier,
                                                ball.transform.localScale.z);
        circleScript.stage = stage;
        ball.GetComponent<SpriteRenderer>().sprite = sprites[stage - 1];
        ball.GetComponent<SpriteRenderer>().color = spriteColors[stage - 1];
    }

    private void UpdateDisplay(int current, int next)
    {
        float currentScaleMultiplier = Mathf.Pow(1.3f, current - 1);
        pointerSprite.sprite = sprites[current];
        pointerSprite.color = spriteColors[current];
        pointer.transform.localScale = new Vector3(0.4f * currentScaleMultiplier,
                                                   0.4f * currentScaleMultiplier,
                                                   0.4f);

        float nextScaleMultiplier = Mathf.Pow(1.3f, next - 1);
        nextBall.sprite = sprites[next];
        nextBall.color = spriteColors[next];
        nextBall.rectTransform.localScale = new Vector3(0.4f * nextScaleMultiplier,
                                                        0.4f * nextScaleMultiplier,
                                                        0.4f);
    }
}
