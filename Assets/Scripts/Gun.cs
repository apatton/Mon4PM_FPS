using UnityEngine;

public class Gun : MonoBehaviour
{
    // gun instance properties
    public GunType gunType;    
    public int currentAmmo = 30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentAmmo = gunType.maxAmmo;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
