using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager instance;
    public Text LevelText,secondmessage;
    public bool skinEnter;
    public GameObject ingamepanel;
    public GameObject playerSelectionPanel;
    public GameObject startpanel,gameplaypanel,losepanel,winpanel , g1;
    
    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        Advertisements.Instance.Initialize();
        Advertisements.Instance.ShowBanner(BannerPosition.BOTTOM);
        LevelText.text = "Level " + (gamemanager.instance.getLevel() + 1);
    }

    

    //public void skinmenu()
    //{
    //    // sound
    //    SoundManager.instance.Play("click");
    //    skinEnter = true;
    //    playerSelectionPanel.SetActive(true);
    //    ingamepanel.SetActive(false);
    //}

    public void btn_retry()
    {
        // sound
        //SoundManager.instance.Play("click");
        SoundManager.instance.stop("lose3");
        SoundManager.instance.Play("tap");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void nextlvl()
    {
        SoundManager.instance.stop("win");
        SoundManager.instance.Play("tap");
        gamemanager.instance.setLevel(gamemanager.instance.getLevel() + 1);
        //if (gamemanager.instance.LevelsContenu.Length <= gamemanager.instance.getLevel())
        //    return;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void arrowBtn(string dirct)
    {
        if(GameObject.FindGameObjectWithTag(dirct)!=null)
        {
            GameObject.FindGameObjectWithTag(dirct).GetComponent<ArrowCtr>().animstart=true;

            if(gamemanager.instance.playerbar.fillAmount<1)
            {
                gamemanager.instance.playerbar.fillAmount += 0.03f;
                RectTransform rc = gamemanager.instance.playerbar.gameObject.transform.GetChild(0).GetComponent<RectTransform>();
                rc.anchoredPosition = new Vector2(rc.anchoredPosition.x - 12f, 0);
                gamemanager.instance.enemybar.fillAmount -= 0.03f;
            } 
        }
        else if (GameObject.FindGameObjectWithTag(dirct) == null)
        {
            if (gamemanager.instance.playerbar.fillAmount > 0)
            {
                gamemanager.instance.playerbar.fillAmount -= 0.03f;
                RectTransform rc = gamemanager.instance.playerbar.gameObject.transform.GetChild(0).GetComponent<RectTransform>();
                rc.anchoredPosition = new Vector2(rc.anchoredPosition.x + 12f, 0);
                gamemanager.instance.enemybar.fillAmount += 0.03f;
            }
            
        }
    }


    public void startbtn(GameObject g)
    {
        //print("Level " + (gamemanager.instance.getLevel() + 1).ToString());
        SoundManager.instance.stop("startmusic");
        SoundManager.instance.Play("tap");
        FindObjectOfType<lvlmanagerr>().girl.Play("stand");
        FindObjectOfType<lvlmanagerr>().boy.Play("laug");
        g.SetActive(false);
	g1.SetActive(false);
        StartCoroutine(animgo(g.transform.parent.GetChild(1).gameObject));
    }

    IEnumerator animgo(GameObject t)
    {
        yield return new WaitForSeconds(0.3f);
        t.SetActive(true);
        SoundManager.instance.Play("tree");
        yield return new WaitForSeconds(1f);
        SoundManager.instance.Play("two");
        yield return new WaitForSeconds(1f);
        SoundManager.instance.Play("one");
        yield return new WaitForSeconds(1f);
        SoundManager.instance.Play("go");
        yield return new WaitForSeconds(0.5f);
        startpanel.SetActive(false);
        gameplaypanel.SetActive(true);
        FindObjectOfType<lvlmanagerr>().gamerun = true;
    }
}
