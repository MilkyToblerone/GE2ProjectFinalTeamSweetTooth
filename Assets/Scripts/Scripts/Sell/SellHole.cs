using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class SellHole : MonoBehaviour
{
    public GameObject sellParticles;
    public CinemachineBasicMultiChannelPerlin shake;
    public AudioClip rockSound, grinderSound;
    AudioSource audioSource;
    public GameObject crusherSoundInstance;

    public void PlaySounds(AudioClip audioClip) // incase i add a sound manager which would probably not happen lol
    {
        
    }

    private void TrySell(Collider collision)
    {
        if (collision.gameObject.GetComponent<ChunkValue>())
        {
            StartCoroutine(StartSellingRoutine(collision));
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        TrySell(collision);
    }

    private IEnumerator StartSellingRoutine(Collider collision)
    {
        GameObject thisInstance = Instantiate(crusherSoundInstance);
        audioSource = thisInstance.GetComponent<AudioSource>(); 
        audioSource.PlayOneShot(rockSound);
        audioSource.PlayOneShot(grinderSound);

        shake.AmplitudeGain = 2f;
        Instantiate(sellParticles, transform.position, Quaternion.Euler(-90, 0, 0));

        yield return new WaitForSeconds(2f);

        collision.gameObject.GetComponent<ChunkValue>().SellDebris();

        yield return new WaitForSeconds(3f);

        shake.AmplitudeGain = 0f;
        Destroy(thisInstance);
    }
}
