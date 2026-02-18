using UnityEngine;
using UnityEngine.UI;

public class GachaManager : MonoBehaviour
{
    public int money;

    [SerializeField]
    private int costPerRoll;

    private int THREE_STAR_RATE = 40;
    private int FOUR_STAR_RATE = 90;
    private int FIVE_STAR_RATE = 98;
    private int SIX_STAR_RATE = 100;

    [SerializeField]
    private int pity;

    private int MAX_PITY = 70;

    [SerializeField]
    private TMPro.TextMeshProUGUI moneyText;
    [SerializeField]
    private TMPro.TextMeshProUGUI pityText;

    private Button rollButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        money = PlayerPrefs.GetInt("Money", 0);
        pity = PlayerPrefs.GetInt("Pity", 0);
        moneyText.text = "Money: " + money.ToString();
        pityText.text = "Pity: " + pity.ToString() + "/" + MAX_PITY.ToString();
        
        rollButton = GameObject.Find("RollButton").GetComponent<Button>();
        rollButton.onClick.AddListener(Roll);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Roll()
    {
        if (money < costPerRoll)
        {
            Debug.Log("Not enough money to roll.");
        }
        else
        {
            money -= costPerRoll;
            pity++;

            int roll = Random.Range(1, 101);

            if (pity == MAX_PITY)
            {
                Debug.Log("Guaranteed 6-star!");
                pity = 0;

            }
            else if (roll <= THREE_STAR_RATE)
            {
                Debug.Log("You got a 3-star item!");
            }
            else if (roll <= FOUR_STAR_RATE)
            {
                Debug.Log("You got a 4-star item!");
            }
            else if (roll <= FIVE_STAR_RATE)
            {
                Debug.Log("You got a 5-star item!");
            }
            else if (roll <= SIX_STAR_RATE)
            {
                Debug.Log("You got a 6-star item!");
                pity = 0;
            }

            PlayerPrefs.SetInt("Money", money);
            PlayerPrefs.SetInt("Pity", pity);
        }
    }

}
