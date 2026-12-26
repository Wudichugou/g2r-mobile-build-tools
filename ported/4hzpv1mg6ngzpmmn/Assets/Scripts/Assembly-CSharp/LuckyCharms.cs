using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LuckyCharms : MonoBehaviour
{
	private float delay;

	public TMP_Text wow;

	public TMP_Text Gib1;

	public TMP_Text Gib2;

	public TMP_Text Gib3;

	public RawImage Why;

	private void Start()
	{
		delay = 10f;
		wow.CrossFadeAlpha(0f, 0f, ignoreTimeScale: false);
		wow.CrossFadeAlpha(1f, 1f, ignoreTimeScale: false);
		Gib1.CrossFadeAlpha(0f, 0f, ignoreTimeScale: false);
		Gib2.CrossFadeAlpha(0f, 0f, ignoreTimeScale: false);
		Gib3.CrossFadeAlpha(0f, 0f, ignoreTimeScale: false);
		Why.CrossFadeAlpha(0f, 0f, ignoreTimeScale: false);
		Invoke("ImImpressed", 3f);
	}

	private void Update()
	{
		delay -= Time.deltaTime;
		if (delay <= 0f)
		{
			Application.Quit();
			Debug.Log("The game is closed");
		}
	}

	private void ImImpressed()
	{
		Gib1.CrossFadeAlpha(1f, 1f, ignoreTimeScale: false);
		Gib2.CrossFadeAlpha(1f, 1f, ignoreTimeScale: false);
		Gib3.CrossFadeAlpha(1f, 1f, ignoreTimeScale: false);
		Why.CrossFadeAlpha(1f, 30f, ignoreTimeScale: false);
	}
}
