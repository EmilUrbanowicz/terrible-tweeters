using UnityEngine;

public class Crate : MonoBehaviour
{
    [SerializeField] AudioClip[] _clips;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.relativeVelocity.magnitude > 5f)
        {
            int index = UnityEngine.Random.Range(0, _clips.Length);
            var clip = _clips[index];
            GetComponent<AudioSource>().PlayOneShot(clip);
        }
        else
        {
            Debug.Log("collision was too slow to play a sound" + collision.relativeVelocity.magnitude); 
        }
    }
}
