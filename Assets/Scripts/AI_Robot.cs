using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AI_Robot : MonoBehaviour
{
    public NavMeshAgent agent;

    [Header("Robot Move Paramaters")]
    public float patroolSpeed;
    public float chaseSpeed;
    public float stoppingDistance;
    public float stoppingDistanceChase;

    [Header("Destination")]
    [SerializeField] bool isReachedDestination = false;
    [SerializeField] bool isMovingToDestination = false;
    [SerializeField] bool isIdling = false;
    [SerializeField] bool isSetChaseParameters = false;
    [SerializeField] float idleTime;

    [Header("Animations")]
    [SerializeField] RobotAnimations robotAnimations;
    public bool isPlayingPatroolAnim = false;
    public bool isPlayingIdleAnim = false;
    public bool isPlayingPulemetUpAnim = false;

    [Header("Chase Parameters")]
    public bool isChaseStarted = false;
    [SerializeField] Transform player;
    [SerializeField] RobotLookAt lookAt;

    [Header("Shoot Paramaters")]
    public bool isShooting = false;

    [Header("Waypoints")]
    [SerializeField] GameObject[] waypoints;
    [SerializeField] int waypointID;
    [SerializeField] bool isGeneratedWaypoint = false;

    [Header("Vision")]
    [SerializeField] RobotVision robotVision;

    [Header("Audio")]
    [SerializeField] AudioSource robotSFXSource;


    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {

        if (!isGeneratedWaypoint && !isMovingToDestination && !isIdling && !isChaseStarted)
        {
            isGeneratedWaypoint = true;
            isMovingToDestination = true;
            isReachedDestination = false;
            lookAt.start = false;

            if (!isPlayingPatroolAnim)
            {
                robotAnimations.playPatrool();
                isPlayingPatroolAnim = true;
            }

            waypointID = Random.Range(0, waypoints.Length);
            agent.speed = patroolSpeed;
            agent.stoppingDistance = stoppingDistance;
            agent.SetDestination(waypoints[waypointID].transform.position);
        }
        if (isMovingToDestination && !agent.pathPending && agent.remainingDistance < 0.35f && !isChaseStarted)
        {
            isReachedDestination = true;
            isMovingToDestination = false;
            isIdling = true;
            agent.isStopped = true;

            if (!isPlayingIdleAnim)
            {
                robotAnimations.playIdle();
                isPlayingIdleAnim = true;
            }


            StartCoroutine("Idle");
        }

        if (isChaseStarted && !isShooting)
        {
            StopCoroutine("Idle");
            if (agent.isStopped && !isShooting)
            {
                agent.isStopped = false;
            }
            if (!isSetChaseParameters)
            {

                agent.speed = chaseSpeed;
                agent.stoppingDistance = stoppingDistanceChase;
                isSetChaseParameters = true;
            }
            if (!isPlayingPulemetUpAnim)
            {
                robotAnimations.playPulemetUp();
                isPlayingPulemetUpAnim = true;
            }

            agent.SetDestination(player.position);
        }
        if (isShooting)
        {
            agent.isStopped = true;
        }
    }

    public void AlertRobot()
    {
        isChaseStarted = true;
        isGeneratedWaypoint = false;
        isIdling = false;
        isReachedDestination = false;
        isMovingToDestination = false;

        lookAt.start = true;
    }

    IEnumerator Idle()
    {
        yield return new WaitForSeconds(idleTime);
        isIdling = false;
        isPlayingIdleAnim = false;
        isPlayingPatroolAnim = false;
        isGeneratedWaypoint = false;
        isMovingToDestination = false;
        agent.isStopped = false;
    }
}
