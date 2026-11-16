using UnityEngine;

public class GambaSlot : MonoBehaviour
{
    //Really should use pooling for these but no time
    [SerializeField] private SpriteRenderer star_renderer;
    [SerializeField] private Transform starCenter;

    public Turret SlotTurret;

    [SerializeField] private Sprite star_unc;
    [SerializeField] private Sprite star_rare;
    [SerializeField] private Sprite star_epic;
    [SerializeField] private Sprite star_leg;


    public void SetStuff(Turret o)
    {
        if(SlotTurret) Destroy(SlotTurret.gameObject);
        SlotTurret = o;
        o.transform.parent = transform;
        o.transform.position = transform.position;

        foreach(var x in o.GetComponentsInChildren<Transform>())
        {
            x.gameObject.layer = gameObject.layer;
        }

        foreach(var t in starCenter.GetComponentsInChildren<SpriteRenderer>())
        {
            if (t!= null)
            {
                Destroy(t.gameObject);
            }
        }

        for(int i = 0; i < SlotTurret.GetTotalStars(); i++)
        {
            var s = Instantiate(star_renderer.gameObject, starCenter);
            s.transform.position = starCenter.transform.position + new Vector3(i * 0.5f, 0, 0);
        }
    }
}
