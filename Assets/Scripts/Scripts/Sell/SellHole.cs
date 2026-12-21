using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class SellHole : MonoBehaviour
{
    public bool isWorthy;
    public bool isMute;
    public float timeToRespawn;
    public TextMeshProUGUI TopText,BottomText,FinishTop,FinishBottom;
    public GameObject sellParticles,deathScreen,respawnPoint;
    public CinemachineBasicMultiChannelPerlin shake;
    public AudioClip rockSound, grinderSound,screamSound,angelic;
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
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(StartDeathRoutine(timeToRespawn));
        }
    }

    void OnTriggerEnter(Collider collision)
    {
        TrySell(collision);
    }

    private IEnumerator StartSellingRoutine(Collider collision)
    {
        if (!collision.gameObject.GetComponent<ChunkValue>().isSold)
        {
            collision.gameObject.GetComponent<ChunkValue>().isSold = true;
            GameObject thisInstance = Instantiate(crusherSoundInstance);
            audioSource = thisInstance.GetComponent<AudioSource>();
            if (!isMute)
            {
                audioSource.PlayOneShot(rockSound);
                audioSource.PlayOneShot(grinderSound);
            }

            shake.AmplitudeGain = 2f;
            Instantiate(sellParticles, transform.position, Quaternion.Euler(-90, 0, 0));

            yield return new WaitForSeconds(2f);

            collision.gameObject.GetComponent<ChunkValue>().SellDebris();

            yield return new WaitForSeconds(3f);

            shake.AmplitudeGain = 0f;
            Destroy(thisInstance);
        }
    }
    private IEnumerator StartDeathRoutine(float timeToRespawn)
    {
        if (!isWorthy)
        {
            GameObject thisInstance = Instantiate(crusherSoundInstance);
            audioSource = thisInstance.GetComponent<AudioSource>();
            audioSource.PlayOneShot(screamSound);
            if (!isMute) audioSource.PlayOneShot(grinderSound);
            deathScreen.SetActive(true);
            SetAlpha(TopText, 0f);
            SetAlpha(BottomText, 0f);
            yield return new WaitForSeconds(2f);
            float timer = 0;
            float half = timeToRespawn / 2f;
            while (timer < timeToRespawn)
            {
                timer += Time.deltaTime;
                SetAlpha(TopText, Mathf.Clamp01(timer / half));

                SetAlpha(BottomText, Mathf.Clamp01((timer - half) / half));

                yield return null;
            }
            SetAlpha(TopText, 1f);
            SetAlpha(BottomText, 1f);
            GameManager.Instance.player.GetComponent<CharacterController>().enabled = false;
            GameManager.Instance.player.transform.position = respawnPoint.transform.position;
            GameManager.Instance.player.GetComponent<CharacterController>().enabled = true;
            yield return new WaitForSeconds(1f);
            deathScreen.SetActive(false);
        }
        else
        {
            SetAlpha(TopText, 0f);
            SetAlpha(BottomText, 0f);
            GameObject thisInstance = Instantiate(crusherSoundInstance);
            audioSource = thisInstance.GetComponent<AudioSource>();
            audioSource.PlayOneShot(angelic);
            if (!isMute) audioSource.PlayOneShot(grinderSound);
            deathScreen.SetActive(true);
            float timer = 0;
            float half = timeToRespawn / 2f;
            yield return new WaitForSeconds(1f);
            while (timer < timeToRespawn)
            {
                timer += Time.deltaTime;
                SetAlpha(FinishTop, Mathf.Clamp01(timer / half));

                SetAlpha(FinishBottom, Mathf.Clamp01((timer - half) / half));

                yield return null;
            }
            SetAlpha(FinishTop, 1f);
            SetAlpha(FinishBottom, 1f);
        }
    }
    private void SetAlpha(TextMeshProUGUI text, float alpha)
    {
        Color c = text.color;
        c.a = alpha;
        text.color = c;
    }
}
