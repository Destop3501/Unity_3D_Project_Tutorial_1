using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RabbitAIMovement : MonoBehaviour
{
    private const float MOVEMENT_SPEED = 0.2f;

    private Animator animator;

    private Vector3 stopPosition;

    private float walkTime;
    private float waitTime;
    private float WalkCounter;
    private float WaitCounter;

    private int WalkDirection;

    private bool isWalking;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        animator = GetComponent<Animator>();

        walkTime = Random.Range(3f, 6f);
        waitTime = Random.Range(5f, 7f);

        WaitCounter = waitTime;
        WalkCounter = walkTime;

        ChooseDirection();

    }

    // Update is called once per frame
    private void Update()
    {
        if (isWalking)
        {
            animator.SetBool("isWalking", true);
            WalkCounter -= Time.deltaTime;
            switch (WalkDirection)
            {
                case 0:
                    transform.localRotation = Quaternion.Euler(0, 0, 0);
                    transform.position += transform.forward * MOVEMENT_SPEED * Time.deltaTime;
                    break;
                case 1:
                    transform.localRotation = Quaternion.Euler(0, 90, 0);
                    transform.position += transform.forward * MOVEMENT_SPEED * Time.deltaTime;
                    break;
                case 2:
                    transform.localRotation = Quaternion.Euler(0, 180, 0);
                    transform.position += transform.forward * MOVEMENT_SPEED * Time.deltaTime;
                    break;
                case 3:
                    transform.localRotation = Quaternion.Euler(0, -90, 0);
                    transform.position += transform.forward * MOVEMENT_SPEED * Time.deltaTime;
                    break;
            }
            if (WalkCounter < 0f)
            {
                stopPosition = new Vector3(transform.position.x, transform.position.y, transform.position.z);
                isWalking = false;

                transform.position = stopPosition;
                animator.SetBool("isWalking", false);

                WaitCounter = waitTime;
            }
        }
        else
        {
            WaitCounter -= Time.deltaTime;
            if (WaitCounter < 0f)
            {
                ChooseDirection();
            }
        }
    }

    private void ChooseDirection()
    {
        WalkDirection = Random.Range(0, 4);

        isWalking = true;
        WalkCounter = walkTime;
    }
}
