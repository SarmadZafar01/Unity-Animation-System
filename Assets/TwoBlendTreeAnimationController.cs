using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TwoBlendTreeAnimationController : MonoBehaviour
{
    Animator animator;
    float VelocityZ = 0.0f;
    float VelocityX = 0.0f;
    public float accelration = 2.0f;
    public float dccelration = 2.0f;
    public float MaximumwalkVelocity = 0.5f;
    public float MaximumwRunVelocity = 2.0f;

    int velocityzHash;
    int velocityxHash;

    // Start is called before the first frame update
    void Start()
    {
        animator=GetComponent<Animator>();


        velocityzHash = Animator.StringToHash("velocity z");
        velocityxHash = Animator.StringToHash("Velocity x");
    }

    // Update is called once per frame
    void Update()
    {
        //input

        bool Frowardpress = Input.GetKey(KeyCode.W);
        bool Leftpress = Input.GetKey(KeyCode.A);
        bool rightpress = Input.GetKey(KeyCode.D);
        bool runpress = Input.GetKey(KeyCode.LeftShift);

        float currentvelocity = runpress? MaximumwRunVelocity : MaximumwalkVelocity;

        //INput & increase velocity with limit
        if (Frowardpress&& VelocityZ< currentvelocity ) {

            VelocityZ += Time.deltaTime * accelration;   
        }
        if (Leftpress && VelocityX>-currentvelocity )
        {
            VelocityX-= Time.deltaTime * accelration;
        }

        if (rightpress && VelocityX < currentvelocity ) {
            VelocityX += Time.deltaTime * accelration;
                
          }
        //Decrease Velocity
        if(!Frowardpress && VelocityZ > 0.0f)
        {
            VelocityZ -= Time.deltaTime * dccelration;
        }
        //Reset velocity
        if (!Frowardpress && VelocityZ < 0.0f)
        {
            VelocityZ = 0.0f;
        }

//Left Press
        if (!Leftpress && VelocityX < 0.0f)
        {
            VelocityX += Time.deltaTime * dccelration;
        }
//Right Press
        if(!rightpress && VelocityX > 0.0f)
        {
            VelocityX-= Time.deltaTime * dccelration;
        }

// Left press aND RIGHT PRESS velocity decrease
        if (!Leftpress &&!rightpress && VelocityX !=0.0f &&(VelocityX>-0.05f && VelocityX<0.05f))
        {
            VelocityX = 0.0f;
        }


// Run input velocity with forward
        if(Frowardpress&& runpress && VelocityZ > currentvelocity)
        {
            VelocityZ = currentvelocity;
        }
        else if(Frowardpress && VelocityZ > currentvelocity){
            VelocityZ-= Time.deltaTime * dccelration;
            if(VelocityZ>currentvelocity&& VelocityZ < (currentvelocity + 0.05))
            {
                VelocityZ = currentvelocity;
            }
        }else if(Frowardpress&& VelocityZ<currentvelocity && VelocityZ>(currentvelocity - 0.05f))
        {
            VelocityZ = currentvelocity;
        }

// Run input velocity with left press
        if (Leftpress && runpress && VelocityX < -currentvelocity)
        {
            VelocityX = currentvelocity;
        }
        else if (Leftpress && VelocityX < -currentvelocity)
        {
            VelocityX += Time.deltaTime * dccelration;
            if (VelocityX < -currentvelocity && VelocityX > (-currentvelocity - 0.05))
            {
                VelocityX= -currentvelocity;
            }
        }
        else if (Leftpress && VelocityX > -currentvelocity && VelocityX < (-currentvelocity + 0.05f))
        {
            VelocityX = -currentvelocity;
        }



// Run input velocity with right press
        if (rightpress && runpress && VelocityX > currentvelocity)
        {
            VelocityX = currentvelocity;
        }
        else if (rightpress && VelocityX > currentvelocity)
        {
            VelocityX -= Time.deltaTime * dccelration;
            if (VelocityX > currentvelocity && VelocityX < (currentvelocity + 0.05))
            {
                VelocityX = currentvelocity;
            }
        }
        else if (rightpress && VelocityX < currentvelocity && VelocityX > (currentvelocity -0.05f))
        {
            VelocityX = currentvelocity;
        }




        animator.SetFloat(velocityzHash, VelocityZ);
        animator.SetFloat(velocityxHash, VelocityX);
        
    }
}
