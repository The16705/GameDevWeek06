using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class walk : MonoBehaviour
{

    Animator anim;
    Vector3 maju = Vector3.zero;
    float kecepatan = 1f;
    Transform tubuhChar;
    Transform targetLook = null;

    [Range(0, 1f)] public float distanceToGround;
    public LayerMask layerMask;
    void Start()
    {
        anim = this.GetComponent<Animator>();
        tubuhChar = this.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Chest);
    }

    // Update is called once per frame
    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        if (h != 0 || v != 0)
        {
            Vector3 targetDirection = new Vector3(h, 0f, v);
            targetDirection = Camera.main.transform.TransformDirection(targetDirection);
            targetDirection.y = 0.0f;
            Quaternion targetRotation = Quaternion.LookRotation(targetDirection, Vector3.up);
            this.transform.rotation = targetRotation;
            this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up) * v * Time.deltaTime * kecepatan;
            this.transform.position += Vector3.ProjectOnPlane(Camera.main.transform.right, Vector3.up) * h * Time.deltaTime * kecepatan;
            this.GetComponent<Animator>().SetBool("stat_jalan", true);
        }
        else
        {
            this.GetComponent<Animator>().SetBool("stat_jalan", false);

            if (Input.GetMouseButtonDown(1))
            {
                this.GetComponent<Animator>().SetBool("stat_aim", true);
            }
            if (Input.GetMouseButtonUp(1))
            {
                this.GetComponent<Animator>().SetBool("stat_aim", false);
            }

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.gameObject.tag);
        if (other.gameObject.tag == "Item")
        {
            targetLook = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        targetLook = null;
    }

    private void LateUpdate()
    {
        if (targetLook != null)
        {
            Vector3 dirToTarget = (targetLook.position - tubuhChar.position).normalized;

            Vector3 localDir = transform.InverseTransformDirection(dirToTarget);

            float maxYaw = 45f;
            float maxPitch = 20f;

            float yaw = Mathf.Clamp(Mathf.Atan2(localDir.x, localDir.z) * Mathf.Rad2Deg, -maxYaw, maxYaw);
            float pitch = Mathf.Clamp(-Mathf.Asin(localDir.y) * Mathf.Rad2Deg, -maxPitch, maxPitch);

            Quaternion limitedRot = Quaternion.Euler(pitch, yaw, 0);
            tubuhChar.localRotation = limitedRot;
        }
    }

    
    private void OnAnimatorIK(int layerIndex)
    {
        AdjustFootIK(AvatarIKGoal.LeftFoot);
        AdjustFootIK(AvatarIKGoal.RightFoot);
    }


    private void AdjustFootIK(AvatarIKGoal foot)
    {
        anim.SetIKPositionWeight(foot, 1f);
        anim.SetIKRotationWeight(foot, 1f);

        Vector3 footPosition = anim.GetIKPosition(foot);

        Ray ray = new Ray(footPosition + Vector3.up * 0.5f, Vector3.down);

        Debug.DrawRay(ray.origin, ray.direction * (distanceToGround + 1f), Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, distanceToGround + 2f, layerMask))
        {
            if (hit.transform.CompareTag("Walkable"))
            {
                float footOffset = 0.1f;
                Vector3 newFootPos = hit.point + hit.normal * footOffset;
                anim.SetIKPosition(foot, newFootPos);

                Quaternion footRot = Quaternion.LookRotation(Vector3.ProjectOnPlane(transform.forward, hit.normal), hit.normal);
                anim.SetIKRotation(foot, footRot);

                distanceToGround = hit.distance;
            }
        }
    }

}
