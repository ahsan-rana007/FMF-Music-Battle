using UnityEngine;

public class AiEnemy : MonoBehaviour
{
    public string[] dirc;
    float enmtimer = 0.2f;
    public bool AiActive;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(AiActive)
        {
            if (enmtimer < 0)
            {
                int i = Random.Range(0, dirc.Length);
                if (GameObject.FindGameObjectWithTag(dirc[i]) != null)
                {
                    GameObject.FindGameObjectWithTag(dirc[i]).GetComponent<ArrowCtr>().animstart = true;
                    //print("noneeeeeeeeee");
                    if (gamemanager.instance.playerbar.fillAmount > 0)
                    {
                        gamemanager.instance.playerbar.fillAmount -= 0.02f;
                        RectTransform rc = gamemanager.instance.playerbar.gameObject.transform.GetChild(0).GetComponent<RectTransform>();
                        rc.anchoredPosition = new Vector2(rc.anchoredPosition.x + 8f, 0);
                        gamemanager.instance.enemybar.fillAmount += 0.02f;
                    }
                }

                enmtimer = 0.2f;
            }

            enmtimer -= Time.deltaTime;
        }
        
    }
}
