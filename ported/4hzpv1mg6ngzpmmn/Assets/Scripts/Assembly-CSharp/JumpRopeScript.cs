using TMPro;
using UnityEngine;

public class JumpRopeScript : MonoBehaviour
{
	public TMP_Text jumpCount;

	public Animator rope;

	public CameraScript cs;

	public PlayerScript ps;

	public PlaytimeScript playtime;

	public int jumps;

	public float jumpDelay;

	public float ropePosition;

	public bool ropeHit;

	public bool jumpStarted;

	public int RandJumps;

	private void OnEnable()
	{
		jumpDelay = 0.1f;
		ropeHit = true;
		jumpStarted = false;
		jumps = 0;
		jumpCount.text = 0 + "/NaN";
		cs.jumpHeight = 0f;
		playtime.audioDevice.PlayOneShot(playtime.aud_ReadyGo);
		RandJumps = Random.Range(1, 11);
	}

	private void Update()
	{
		if (jumpDelay > 0f)
		{
			jumpDelay -= Time.deltaTime;
		}
		else if (!jumpStarted)
		{
			jumpStarted = true;
			ropePosition = 1f;
			rope.SetTrigger("ActivateJumpRope");
			ropeHit = false;
		}
		if (ropePosition > 0f)
		{
			ropePosition -= Time.deltaTime;
		}
		else if (!ropeHit)
		{
			RopeHit();
		}
	}

	private void RopeHit()
	{
		ropeHit = true;
		if (cs.jumpHeight <= 0.2f)
		{
			Fail();
		}
		else
		{
			Success();
		}
		jumpStarted = false;
	}

	private void Success()
	{
		playtime.audioDevice.Stop();
		playtime.audioDevice.PlayOneShot(playtime.aud_Numbers[jumps]);
		jumps++;
		jumpCount.text = jumps + "/NaN";
		jumpDelay = 0.1f;
		if (jumps >= RandJumps)
		{
			playtime.audioDevice.Stop();
			playtime.audioDevice.PlayOneShot(playtime.aud_Congrats);
			ps.DeactivateJumpRope();
		}
	}

	private void Fail()
	{
		jumps = 0;
		jumpCount.text = jumps + "/NaN";
		jumpDelay = 2f;
		playtime.audioDevice.PlayOneShot(playtime.aud_Oops);
	}
}
