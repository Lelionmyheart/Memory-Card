using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class SceneManager : MonoBehaviour
{
    public Sprite[] images;
    int[] numbers = { 0, 0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5 };
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI scoreText;
    private int score, step;
    public UnityEngine.UI.Image victoryImage;
    public GameObject restartButton;

    public int gridRows = 3;
    public int gridCols = 4;
    public float offsetX = 2.0f;
    public float offsetY = 2.5f;
    public float orignalX = -3.0f;
    public float orignalY = 0f;
    public MemoryCard card;
    private MemoryCard firstRevealCard, secondRevealCard;

    // Start is called before the first frame update
    void Start()
    {
        numbers = ShuffleCards(numbers);
        ArrangeCards();
        score = step = 0;
    }

    int[] ShuffleCards(int[] numbers)
    {
        int[] tempNums = numbers.Clone() as int[];
        for (int i = 0; i < tempNums.Length; i++)
        {
            int temp = tempNums[i];
            int r = Random.Range(i, tempNums.Length);
            tempNums[i] = tempNums[r];
            tempNums[r] = temp;
        }
        for (int i = 0; i < numbers.Length; i++)
        {
            Debug.Log(numbers[i]);
        }
        return tempNums;
    }

    void ArrangeCards()
    {
        MemoryCard cardPrefabToUse = this.card;
        for (int i = 0; i < gridRows; i++)
        {
            for (int j = 0; j < gridCols; j++)
            {
                MemoryCard temCard;
                temCard = Instantiate(cardPrefabToUse) as MemoryCard;
                temCard.GetComponent<MemoryCard>().InitCardImage(numbers[i * gridCols + j], images[numbers[i * gridCols + j]]);
                temCard.GetComponent<MemoryCard>().Unreveal();
                float posX = (offsetX * j) + orignalX;
                float posY = (offsetY * i) + orignalY;
                temCard.transform.position = new Vector3(posX, posY, 0f);
            }
        }
    }

    public bool CardReveal()
    {
        return secondRevealCard == null;
    }

    public void CardReveal(MemoryCard card)
    {
        if (firstRevealCard == null)
        {
            firstRevealCard = card;
            Debug.Log("firstRevealCard ID=" + firstRevealCard.getID());
        }
        else
        {
            secondRevealCard = card;
            Debug.Log("secondRevealCard ID=" + secondRevealCard.getID());
            step++;
            stepText.text = "Step:" + step;

            StartCoroutine(CheckMatch());
        }
    }

    void victory()
    {
        if (score == (gridRows * gridCols) / 2)
        {
            victoryImage.gameObject.SetActive(true);
            restartButton.gameObject.SetActive(true);
        }
    }

    private IEnumerator CheckMatch()
    {
        if (firstRevealCard.getID() == secondRevealCard.getID())
        {
            firstRevealCard.Matched();
            secondRevealCard.Matched();
            score++;
            scoreText.text = "Score:" + score;
            victory();
        }
        else
        {
            yield return new WaitForSeconds(0.4f);
            firstRevealCard.Unreveal();
            secondRevealCard.Unreveal();
        }
        firstRevealCard = null;
        secondRevealCard = null;
    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}