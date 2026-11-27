using UnityEngine;

public class HpBarGUI : MonoBehaviour
{
    Material _mat;
    float r = 1;

    void Start()
    {
        //Make unique material to display hp
        _mat =  Instantiate(GetComponent<Renderer>().material);
        GetComponent<Renderer>().material = _mat;
    }

    public void SetHpRatio(float h)
    {
        r = h;
    }

    //Didn't work same frame as enabling, so just do it in fixedupdate
    private void FixedUpdate()
    {
        if (_mat)
            _mat.SetFloat("_Ratio", r);
    }
}
