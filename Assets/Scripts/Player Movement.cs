using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    //Serialized Tuning Variables

    //movement
    [SerializeField] float movementSpeed = 10f;
    [SerializeField] float xClampRange = 10f;
    [SerializeField] float yClampRange = 10f;

    //rotation
    [SerializeField] float controlRollFactor = 10f;
    [SerializeField] float controlPitchFactor = 10f;
    [SerializeField] float rotationSpeed = 10f;


    //Cache Variables
    Vector2 movement;




    void Update()
    {
        ProcessTranslation();
        ProcessRotation();
    }

    //Public Function
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }




    //Private Function
    void ProcessTranslation()
    {
        float xOffset = movement.x * movementSpeed * Time.deltaTime;
        float rawXPos = transform.localPosition.x + xOffset;
        float clampXPos = Mathf.Clamp(rawXPos, -xClampRange, xClampRange);

        float yOffset = movement.y * movementSpeed * Time.deltaTime;
        float rawYPos = transform.localPosition.y + yOffset;
        float clampYPos = Mathf.Clamp(rawYPos, -yClampRange, yClampRange);

        transform.localPosition = new Vector3(clampXPos, clampYPos, 0f);
    }

    void ProcessRotation()
    {
        float pitch = -controlPitchFactor * movement.y;
        float roll = -controlRollFactor * movement.x;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
    
}
