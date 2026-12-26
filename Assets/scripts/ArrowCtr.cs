using UnityEngine;

public class ArrowCtr : MonoBehaviour
{
    public float[] xpos;
    RectTransform rect;
    public float speed;

    public bool animstart;
    // Start is called before the first frame update
    void Start()
    {
        rect = GetComponent<RectTransform>();
        rect.anchoredPosition3D = new Vector3(xpos[Random.Range(0,xpos.Length)], 0, 0);
        
    }

    // Update is called once per frame
    void Update()
    {
        rect.anchoredPosition3D = new Vector3(rect.anchoredPosition3D.x, rect.anchoredPosition3D.y - gamemanager.instance.ArrowSpeed * Time.deltaTime + FindObjectOfType<lvlmanagerr>().mscTimer*0.015f, 0);
        if(animstart)
        {
            transform.GetChild(0).gameObject.SetActive(true);
            Destroy(gameObject, 0.3f);
        }

        if(rect.anchoredPosition.y<-800)
        {
            Destroy(gameObject);
        }
    }
}
