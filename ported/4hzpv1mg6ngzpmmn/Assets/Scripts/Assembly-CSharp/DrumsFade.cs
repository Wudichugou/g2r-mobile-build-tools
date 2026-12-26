using FluidMidi;
using UnityEngine;

public class DrumsFade : MonoBehaviour
{
	[Header("References")]
	public Transform target;

	public SongPlayer Drums;

	[Header("Distance")]
	public float maxDistance = 20f;

	[Header("Fade")]
	public float fadeSpeed = 5f;

	private void Update()
	{
		if (!(target == null) && !(Drums == null))
		{
			float num = Vector3.Distance(base.transform.position, target.position);
			float b = 1f - Mathf.Clamp01(num / maxDistance);
			float gain = Drums.Gain;
			gain = Mathf.Lerp(gain, b, fadeSpeed * Time.deltaTime);
			Drums.Gain = gain;
		}
	}
}
