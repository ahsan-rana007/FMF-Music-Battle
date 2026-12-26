using System.Collections;
using UnityEngine;

public class lvlmanagerr : MonoBehaviour
{
    public bool gamerun;
    public float playertimer = 20;
    public float enemytimer = 10;
    public bool msclvl;
    int i;
    public float mscTimer;

    public bool onetime;
    bool buzzerone;
    public Animator boy, girl;
    // Start is called before the first frame update
    void Start()
    {
        SoundManager.instance.Play("startmusic");
    }

    // Update is called once per frame
    void Update()
    {
        if(gamerun)
        {
            if(!msclvl)
            {
                
                msclvl = true;
                if(gamemanager.instance.getLevel()<17)
                {
                    
                    i = gamemanager.instance.getLevel();
                    SoundManager.instance.Play(i.ToString());
                }
                else
                {
                    i = Random.Range(0, gamemanager.instance.music.Length);
                    SoundManager.instance.Play(i.ToString());
                }
                
            }

            if(!FindObjectOfType<AiEnemy>().AiActive && playertimer>=0)
            {
                boy.Play("Sing");
                girl.Play("stand");
                gamemanager.instance.boylight.SetActive(true);
                gamemanager.instance.girllight.SetActive(false);
                playertimer -= Time.deltaTime;
                
                gamemanager.instance.control.SetActive(true);
                gamemanager.instance.girlturn.SetActive(false);
                

            }
            else if(playertimer < 0)
            {
                FindObjectOfType<AiEnemy>().AiActive = true;
                playertimer = 20;
                enemytimer = 10;
            }
            
            if (FindObjectOfType<AiEnemy>().AiActive && enemytimer >= 0)
            {
                boy.Play("laug");
                girl.Play("Sing");
                gamemanager.instance.boylight.SetActive(false);
                gamemanager.instance.girllight.SetActive(true);
                gamemanager.instance.control.SetActive(false);
                gamemanager.instance.girlturn.SetActive(true);
                enemytimer -= Time.deltaTime;
                

            }
            else if (enemytimer < 0)
            {
                SoundManager.instance.Play("go");
                FindObjectOfType<AiEnemy>().AiActive = false;
                playertimer = 20;
                enemytimer = 10;
            }


            

        }

        if (msclvl)
        {
            mscTimer += Time.deltaTime;
            //print(gamemanager.instance.music[gamemanager.instance.getLevel()].length);
            if (mscTimer >= gamemanager.instance.music[i].length) 
            {
                gamerun = false;
                gamemanager.instance.control.SetActive(false);
                gamemanager.instance.girlturn.SetActive(false);
                FindObjectOfType<AiEnemy>().AiActive = false;
                if(gamemanager.instance.playerbar.fillAmount>0.5f && !onetime)
                {
                    onetime = true;
                    gamemanager.instance.confetti.SetActive(true);
                    gamemanager.instance.boylight.SetActive(true);
                    gamemanager.instance.girllight.SetActive(false);
                    //SoundManager.instance.Play("confetti");
                    SoundManager.instance.Play("win");
                    boy.Play("dance1");
                    girl.Play("defeat");
                    StartCoroutine(winanim());
                }
                else if (gamemanager.instance.playerbar.fillAmount <= 0.5f && !onetime)
                {
                    onetime = true;
                    gamemanager.instance.boylight.SetActive(false);
                    gamemanager.instance.girllight.SetActive(true);
                    SoundManager.instance.Play("lose");
                    SoundManager.instance.Play("lose2");
                    SoundManager.instance.Play("lose3");
                    boy.Play("Defeat");
                    girl.Play("dance1");
                    StartCoroutine(loseanim());
                }
            }

            if (mscTimer+1.5f >= gamemanager.instance.music[i].length && !buzzerone)
            {
                buzzerone = true;
                SoundManager.instance.Play("buzzer");
            }
        }
    }

    IEnumerator winanim()
    {
        yield return new WaitForSeconds(8f);
        Advertisements.Instance.ShowInterstitial();
        gamemanager.instance.winpanel.SetActive(true);
    }

    IEnumerator loseanim()
    {
        yield return new WaitForSeconds(6f);
        Advertisements.Instance.ShowInterstitial();
        gamemanager.instance.losepanel.SetActive(true);
    }
}
