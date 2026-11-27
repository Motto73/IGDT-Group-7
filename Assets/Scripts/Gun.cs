using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    public string GunName = "Default Gun";
    public Sprite GunSprite;
    public GameObject DisplayModel;
    public GambaScene.Rarity rarity;
    [SerializeField] private float SellValue = 100f;
    [SerializeField] private float BuyValue = 200f;
    [SerializeField] private float FireRate = 2f;
    [SerializeField] private int Pellets = 1;
    [SerializeField] private float Accuracy = 1;
    [SerializeField] private float RecoilPerShot = .025f;
    [SerializeField] public float Damage = 10f;
    [SerializeField] public float BulletThickness = 0.05f;
    [SerializeField] public Transform muzzle;
    [SerializeField] public GameObject mzlFlash;
    [SerializeField] public GameObject hitSurface;
    [SerializeField] public GameObject bulletCube;

    private float _timer;
    private bool spent;
    public float recoil;

    Vector3 sway;

    private void Start()
    {
        _timer = 1 / FireRate;
    }

    private void Update()
    {
        _timer += Time.deltaTime;
        if(_timer > 1 / FireRate)
        {
            if (spent)
            {
                spent = false;
                OnFireReady();
            }
            if (Mouse.current.leftButton.isPressed && !InteractionController.menuOpen)
            {
                _timer = 0;
                Fire();
                OnRecoil();
                spent = true;
            }
        }
        GameManager.Singleton.LocalPlayer.isAiming = Mouse.current.rightButton.isPressed;
        OnUpdate(Time.deltaTime);
    }

    private void OnDisable()
    {
        GameManager.Singleton.LocalPlayer.isAiming = false;
    }

    public float GetSellValue()
    {
        return SellValue;
    }
    public float GetBuyValue()
    {
        return BuyValue;
    }

    public virtual void Fire()
    {
        var m = Instantiate(mzlFlash);
        m.transform.SetParent(GameManager.Singleton.transform);
        m.transform.position = muzzle.transform.position;
        m.transform.rotation = Camera.main.transform.rotation;

        SoundManager.PlayGunSound();

        for (int i = 0; i < Pellets; i++)
        {

            var hp = Camera.main.transform.position + Camera.main.transform.forward * 1000;
            var deviate = i * (1f - Accuracy);
            var r = Random.Range(0, deviate);
            var d = Random.Range(0, 2 * Mathf.PI);
            var add = Camera.main.transform.up * Mathf.Sin(d) * r + Camera.main.transform.right * Mathf.Cos(d) * r;

            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward + add, out RaycastHit hit, 1000))
            {
                hp = hit.point;
                var enemy = hit.collider.GetComponentInParent<PhysicsEnemy>();
                //Hit enemy, deal damage and effects
                if (enemy)
                {
                    enemy.DealDamage(Damage, hit.point, hit.normal);
                }
                else
                {
                    var splat = hit.collider.GetComponent<TerrainSplatTest>();
                    //Hit terrain, draw a bullet splat
                    if (splat)
                        splat.ApplySplat(TerrainSplatTest.SplatType.Bullet, hit.point, 0.1f);
                    var h = Instantiate(hitSurface);
                    h.transform.SetParent(GameManager.Singleton.transform);
                    h.transform.position = hit.point;
                    h.transform.LookAt(h.transform.position + hit.normal);
                }
            }
            var bc = Instantiate(bulletCube, GameManager.Singleton.transform);
            bc.transform.position = muzzle.transform.position + (hp - muzzle.transform.position) * 0.5f;
            bc.transform.LookAt(hp);
            bc.transform.localScale = new Vector3(BulletThickness, BulletThickness, (hp - muzzle.transform.position).magnitude);
            Destroy(bc, 1f / 30f);
        }
    }

    public virtual void OnRecoil()
    {
        recoil += RecoilPerShot;
    }

    public virtual void OnUpdate(float dt)
    {
        recoil *= 1f - dt * 20;
        recoil -= dt;
        if(recoil < 0) recoil = 0;
        transform.localPosition = new Vector3(0, 0, -recoil);
    }

    public virtual void OnFireReady()
    {

    }

    private void LateUpdate()
    {
        //TODO weapon sway
        transform.localPosition = new Vector3(0, 0, -recoil);
        transform.position += sway;
    }
}
