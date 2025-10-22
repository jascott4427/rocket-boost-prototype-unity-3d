using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;

    [SerializeField] float thrustStrength = 50f;
    [SerializeField] float turnSpeed = 100f;

    [SerializeField] AudioClip thrustAudio;

    [SerializeField] ParticleSystem mainThrustParticles;
    [SerializeField] ParticleSystem leftThrustParticles;
    [SerializeField] ParticleSystem rightThrustParticles;

    Rigidbody rb;
    AudioSource audioSource;

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void FixedUpdate()
    {
        handleThrust();
        handleRotation();
    }

    private void handleThrust()
    {
        float ft = Time.fixedDeltaTime;
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * ft);
            if (!audioSource.isPlaying) 
            {
                audioSource.PlayOneShot(thrustAudio);
            }
            if (!mainThrustParticles.isPlaying) 
            {
                mainThrustParticles.Play();
            }
        } 
        else 
        {
            audioSource.Stop();
            mainThrustParticles.Stop();
        }
    }

    private void handleRotation()
    {
        
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            applyRotation(turnSpeed, rightThrustParticles);
        } 
        else if (rotationInput > 0)
        {
            applyRotation(-turnSpeed, leftThrustParticles);
        }
        else {
            leftThrustParticles.Stop();
            rightThrustParticles.Stop();
        }
    }

    private void applyRotation(float rotation, ParticleSystem particles) {
        rb.freezeRotation = true;
        float ft = Time.fixedDeltaTime;
        transform.Rotate(Vector3.forward * rotation * ft);
        if (!particles.isPlaying) {
            particles.Play();
        }
        rb.freezeRotation = false;
    }
}
