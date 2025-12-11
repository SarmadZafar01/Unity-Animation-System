using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{

    Animator animator;
    float velocity = 0.0f;
    [SerializeField] private float accelration = 0.1f;
    [SerializeField] private float deaccelration = 0.5f;
    int VelocityHash;

    //int isWalkingHash;
    //int isRunningHash;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        VelocityHash = Animator.StringToHash("velocity");

       // bool Value hash Key
        //isWalkingHash = Animator.StringToHash("isWalking");
        //isRunningHash = Animator.StringToHash("isRunning");
    }

    // Update is called once per frame
    void Update()

    {

        bool Forward = Input.GetKey(KeyCode.W);
        //bool isWalking = animator.GetBool(isWalkingHash);
        bool Running = Input.GetKey(KeyCode.LeftShift);
        //bool isRunning = animator.GetBool(isRunningHash);


        //short From
        //animator.SetBool(isWalkingHash, isWalking);
        //animator.SetBool(isRunningHash, isRunning);

        //With Bool Parameter
        //if (!isWalking && Forward)
        //{

        //    animator.SetBool(isWalkingHash, true);

        //}

        //if (isWalking && !Forward)
        //{
        //    animator.SetBool(isWalkingHash, false);
        //}


        //if (!isRunning && (Forward && Running))
        //{
        //    animator.SetBool(isRunningHash, true);
        //}


        //if (isRunning && (!Forward || !Running))
        //{
        //    animator.SetBool(isRunningHash, false);
        //}


        if (Forward && velocity <1.0f)
        {
            velocity += Time.deltaTime * accelration;
        }

        if (!Forward && velocity > 0.0f)
        {
            velocity -= Time.deltaTime * deaccelration;
        }

        if(!Forward && velocity < 0.0f)
        {
            velocity = 0.0f;
        }
        animator.SetFloat(VelocityHash, velocity);
    }
}
