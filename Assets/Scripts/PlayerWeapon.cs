using System.Diagnostics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    //Serialized gameObject
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crosshair;
    [SerializeField] Transform targetPoint;
    [SerializeField] AudioClip fireSound;
    

    //Tuning Serialized Variables
    [SerializeField] float targetDistance = 100f;


    //State variable
    bool isFiring = false;
    bool controlEnabled = true;
    AudioSource audioSource;

    void Start()
    {
        Cursor.visible = false;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!controlEnabled) return;

        ProcessFire();
        MoveCrosshair();
        MoveTargetPoint();
        AimLasers();
    }




    public void OnFire(InputValue value)
    {
        if (!controlEnabled) return;
        isFiring = value.isPressed;
    }

    public void EnableControls()
    {
        controlEnabled = true;
        crosshair.gameObject.SetActive(true);
    }

    public void DisableControls()
    {
        controlEnabled = false;
        isFiring = false;
        crosshair.gameObject.SetActive(false);

        // Disable all lasers
        ProcessFire();
    }




    void ProcessFire()
    {
        foreach (GameObject laser in lasers)
        {
            var emissionModule = laser.GetComponent<ParticleSystem>().emission;
            emissionModule.enabled = isFiring;
            if (isFiring && !audioSource.isPlaying)
            {
                audioSource.PlayOneShot(fireSound);
            }
            else if (!isFiring && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }

    void MoveCrosshair()
    {
        crosshair.position = Input.mousePosition;
    }

    void MoveTargetPoint()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
    }

    void AimLasers()
    {
        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPoint.position - this.transform.position;
            Quaternion rotationToTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationToTarget;
        }
    }
}
