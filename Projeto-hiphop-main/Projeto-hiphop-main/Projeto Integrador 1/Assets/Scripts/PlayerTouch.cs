using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTouch : MonoBehaviour
{
    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            Vector3 touchPosWorld = GetTouchWorldPosition();

            touchPosWorld.z = transform.position.z;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    transform.position = touchPosWorld;
                    break;

                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        transform.position = Vector3.Lerp(transform.position, touchPosWorld, Time.deltaTime * 10f);
                        break;
            }
        }
    }

    Vector3 GetTouchWorldPosition()
    {
        Vector3 touchPosScreen = Input.GetTouch(0).position;

        Vector3 touchPosWorld = Camera.main.ScreenToWorldPoint(new Vector3(touchPosScreen.x, 
        touchPosScreen.y, 
        Mathf.Abs(transform.position.z - Camera.main.transform.position.z)));

        return touchPosWorld;
    }    
}
