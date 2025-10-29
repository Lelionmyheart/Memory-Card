using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MemoryCard : MonoBehaviour
{
    public Sprite cardBackImage;
    public Sprite cardImage;
    public enum CardState{Reveal, Unreveal, Matched};
    public CardState cardState;
    private int ID;
    private  SceneManager sceneManager;
    // Start is called before the first frame update
    void Start()
    {
        sceneManager=GameObject.FindObjectOfType<SceneManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnMouseDown()
    {
        if(cardState == CardState.Unreveal&&cardState!=CardState.Matched&&sceneManager.CardReveal())
        {
            Reveal();
            sceneManager.CardReveal(this);
        }
    }
    public void InitCardImage(int id,Sprite image)
    {
        ID = id;
        cardImage = image;
        Debug.Log("ID=" + ID);
    }
    public int getID()
    {
        return ID;
    }
    public void Unreveal()
    {
        GetComponent<SpriteRenderer>().sprite=cardBackImage;
        cardState = CardState.Unreveal;
    }
    public void Reveal() 
    {
        GetComponent<SpriteRenderer>().sprite = cardImage;
        cardState = CardState.Reveal;
    }
    public void Matched()
    {
        cardState = CardState.Matched;
    }
}
