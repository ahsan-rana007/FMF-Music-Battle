using UnityEngine;

public class ArrowInstant : MonoBehaviour
{
    public float OurTimer = 0.8f;
    public GameObject[] arrows;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(OurTimer<0 && FindObjectOfType<lvlmanagerr>().gamerun)
        {
            Instantiate(arrows[Random.Range(0, arrows.Length)], transform);
            OurTimer = 0.8f - FindObjectOfType<lvlmanagerr>().mscTimer * 0.0025f;
        }
        OurTimer -= Time.deltaTime;
    }
}
