using UnityEngine;

public class HpBarGUI : MonoBehaviour
{
    Material _mat;

    void Start()
    {
        //Make unique material to display hp
        _mat =  Instantiate(GetComponent<Renderer>().material);
        GetComponent<Renderer>().material = _mat;
    }

    public void SetHpRatio(float h)
    {
        if (_mat)
            _mat.SetFloat("_Ratio", h);
    }
}
