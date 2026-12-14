using FMOD.Studio;
using FMODUnity;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(BuoyancyController))]
[RequireComponent(typeof(SailingForceControler))]
[RequireComponent(typeof(SailRopeControler))]
[RequireComponent(typeof(BoatStunControler))]
[RequireComponent(typeof(BoatControler))]
public class BoatSoundController : MonoBehaviour
{
    [SerializeField]
    EventReference boatTravelEvent;
    EventInstance boatTravelInstance;

    [SerializeField] EventReference splashEvent;
    [SerializeField] EventReference crashEvent;

    PARAMETER_ID velocityParameterID;
    PARAMETER_ID submersionParameterID;
    PARAMETER_ID sailTensionParameterID;
    PARAMETER_ID submersionSpeedParameterID;
    PARAMETER_ID ropeExtensionSpeedParameterID;

    [Header("FMOD Parameter Names")]
    [SerializeField] string velocityParameterString;
    [SerializeField] string submersionParameterString;
    [SerializeField] string submersionSpeedParameterString;
    [SerializeField] string sailTensionParameterString;
    [SerializeField] string ropeExtensionSpeedParameterString;

    [Header("FMOD Parameter Settings")]
    [SerializeField] float maxVelocity;
    [SerializeField] float minSubmersion, maxSubmersion;
    [SerializeField] float maxSubmersionSpeed;
    [Range(1, 5)] public float ropeExtensionSpeedScale;

    [Header("FMOD Parameter Values (read only)")]
    public float fmodVelocity;
    public float fmodSubmersion;
    public float fmodSubmersionSpeed;
    public float fmodSailTension;
    public float fmodRopeExtensionSpeed;

    //Boat Components to calculate FMOD parameter values from
    Rigidbody rigidBody;
    BuoyancyController buoyancyController;
    BoatControler boatController;
    SailingForceControler sailingForceController;
    BoatStunControler boatStundController;
    SailRopeControler sailRopeController;

    //Variables that keep track of state
    bool wasStunned = false;
    bool wasSubmerged = true;
    float ropeLengthOld = 0.0f;
    float rudderInputOld = 0.0f;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody>();
        buoyancyController = GetComponent<BuoyancyController>();
        sailingForceController = GetComponent<SailingForceControler>();
        boatStundController = GetComponent<BoatStunControler>();
        sailRopeController = GetComponent<SailRopeControler>();
        boatController = GetComponent<BoatControler>();
        boatTravelInstance = RuntimeManager.CreateInstance(boatTravelEvent);
        RuntimeManager.AttachInstanceToGameObject(boatTravelInstance, this.gameObject);

        //Using parameter IDs performs better than using parameter names (string)
        //Especially for paramters that are updated every frame
        velocityParameterID = AudioManager.GetParameterID(boatTravelInstance, velocityParameterString);
        submersionParameterID = AudioManager.GetParameterID(boatTravelInstance, submersionParameterString);
        sailTensionParameterID = AudioManager.GetParameterID(boatTravelInstance, sailTensionParameterString);
        submersionSpeedParameterID = AudioManager.GetParameterID(boatTravelInstance, submersionSpeedParameterString);
        ropeExtensionSpeedParameterID = AudioManager.GetParameterID(boatTravelInstance, ropeExtensionSpeedParameterString);
    }

    private void Start()
    {
        boatTravelInstance.start();
    }

    private void FixedUpdate()
    {
        boatTravelInstance.setParameterByID(velocityParameterID, CalculateVelocity());
        boatTravelInstance.setParameterByID(submersionParameterID, CalculateSubmersion());
        boatTravelInstance.setParameterByID(sailTensionParameterID, CalculateSailTension());
        boatTravelInstance.setParameterByID(ropeExtensionSpeedParameterID, CalculateRopeExtensionSpeed());

        if (IsNewlyStunned()) AudioManager.PlayOneShotWithParameters(crashEvent, this.gameObject.transform.position, (velocityParameterID, CalculateVelocity()));
        if (IsNewlySubmerged()) AudioManager.PlayOneShotWithParameters(splashEvent, this.gameObject.transform.position, (submersionParameterID, CalculateSubmersionSpeed()));
        if (IsRudderAdjusting()) AudioManager.PlayOneShotWithParameters(splashEvent, this.gameObject.transform.position);
    }

    private float CalculateVelocity()
    {
        Vector3 vel = rigidBody.linearVelocity;
        float paramVal =  new Vector2(vel.x, vel.z).magnitude / maxVelocity;
        paramVal = Mathf.Clamp01(paramVal);

        fmodVelocity = paramVal;
        return paramVal;
    }
    private float CalculateSubmersion()
    {
        float paramVal = buoyancyController.submergedFrac;
        paramVal = Mathf.Clamp01(paramVal);

        fmodSubmersion = paramVal;
        return paramVal;
    }
    private float CalculateSubmersionSpeed()
    {
        Vector3 vel = rigidBody.linearVelocity;
        if (vel.y >= 0) return 0;

        float paramVal = Mathf.Abs(vel.y) / maxSubmersionSpeed;
        paramVal = Mathf.Clamp01(paramVal);

        fmodSubmersionSpeed = paramVal;
        return paramVal;
    }

    public float CalculateSailTension()
    {
        float paramVal =  Mathf.Abs(sailingForceController.sailWindDot);
        
        paramVal = Mathf.Clamp01(paramVal);

        fmodSailTension = paramVal;
        return paramVal;
    }
    public float CalculateRopeExtensionSpeed()
    {
        float paramVal = sailRopeController.ropeLength - ropeLengthOld;
        ropeLengthOld = sailRopeController.ropeLength;

        paramVal *= ropeExtensionSpeedScale;
        paramVal = Mathf.Clamp(paramVal, -1, 1);

        fmodRopeExtensionSpeed = paramVal;
        return paramVal;
    }

    public bool IsRudderAdjusting()
    {
        //could be improved but is going to require a lot of testing and iteration

        //some of these floats can be used to make rudder sound more interactive
        float rudderAngleY = boatController.rudder.rotation.y;
        float inputXMag = Mathf.Abs(boatController.currentInput.x);
        float maxRudderAngle = boatController._maxRudderAngle;
        float deadZone = 0.1f;

        //if (inputXMag < deadZone && rudderInputOld > deadZone)
        //{
        //    //rudder resets
        //    Debug.Log("RUDDER RESET");

        //}

        //simplest trigger, activates only when rudder adjusts by input from the initial position
        if (inputXMag > deadZone && rudderInputOld < deadZone)
        {
            //rudder active adjustment
            return true;
        }

        rudderInputOld = inputXMag;


        return false;
    }

    public bool IsNewlyStunned()
    {
        if (boatStundController.stunned && !wasStunned)
        {
            wasStunned = true;
            return true;
        } 
        
        if(!boatStundController.stunned && wasStunned)
        {
            wasStunned = false;
        }

        return false;
    }

    public bool IsNewlySubmerged()
    {
        if (buoyancyController.submergedFrac > 0 && !wasSubmerged)
        {
            wasSubmerged = true;
            return true;
        }
        
        if(buoyancyController.submergedFrac == 0)
        {
            wasSubmerged = false;
        }

        return false;
    }

    private void OnDestroy()
    {
        AudioManager.CleanUp(boatTravelInstance);
    }
}
