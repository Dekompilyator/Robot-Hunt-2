using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    public float speed;
    public float gravity;
    [SerializeField] Joystick joystick;
    private CharacterController characterController;
    [SerializeField] Animation animation;
    [SerializeField] AnimationClip walk, idle;
    [SerializeField] string walkAnimName;
    [SerializeField] float walkAnimSpeedMultiplier;
    public bool isMoving = false;
    public bool isStartedPlayingWalkAnim = false;
    public bool isStartedPlayingIdleAnim = false;

    private float joystickMagnitude;
    private float deadZone = 0f;

    [SerializeField] PlayerFootsteps playerFootsteps;

    [Header("Gun")]
    [SerializeField] PlayerGunAnimations gunAnimations;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
        float horizontal = joystick.Horizontal();
        float vertical = joystick.Vertical();
        joystickMagnitude = new Vector2(horizontal, vertical).magnitude;

        Vector3 move = new Vector3(horizontal, 0, vertical);
        move = transform.TransformDirection(move);
        move *= speed * joystickMagnitude;

        if (!characterController.isGrounded)
        {
            move.y -= gravity * Time.deltaTime;
        }

        isMoving = joystickMagnitude > 0;

        characterController.Move(move * Time.deltaTime);

        if (isMoving)
        {
            isStartedPlayingWalkAnim = true;
            playerFootsteps.playFoot(joystickMagnitude);
            if (isStartedPlayingWalkAnim)
            {
                gunAnimations.playWalk(joystickMagnitude);

                animation.clip = walk;
                animation[walkAnimName].speed = joystickMagnitude * walkAnimSpeedMultiplier;
                animation.Play();
                isStartedPlayingWalkAnim = false;

            }
        }
        else if (!isMoving)
        {
            isStartedPlayingIdleAnim = true;
            playerFootsteps.disableFoot();
            if (isStartedPlayingIdleAnim)
            {
                gunAnimations.playIdle();

                animation.clip = idle;
                animation.Play();
                isStartedPlayingIdleAnim = false;
            }
        }

    }
}
