using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lasersc : MonoBehaviour
{
    private LineRenderer lr;
    public bool aiming = false;

    [SerializeField] private GameObject barrel;
    [SerializeField] private float laserLength = 100f;



    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.enabled = false;
    }

    void Update()
    {

        if (Input.GetMouseButtonDown(1))
        {
            aiming = true;
            lr.enabled = true;
        }

        if (Input.GetMouseButtonUp(1))
        {
            aiming = false;
            lr.enabled = false;
        }

        if (aiming)
        {
            lr.SetPosition(0, barrel.transform.position);

            RaycastHit hit;
            if (Physics.Raycast(barrel.transform.position, barrel.transform.forward, out hit, laserLength))
            {
                lr.SetPosition(1, hit.point);
            }
            else
            {
                lr.SetPosition(1, barrel.transform.position + barrel.transform.forward * laserLength);
            }
        }
    }
}
