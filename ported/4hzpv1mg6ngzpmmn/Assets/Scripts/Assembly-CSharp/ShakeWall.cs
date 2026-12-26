using System.Collections;
using UnityEngine;

public class ShakeWall : MonoBehaviour
{
	private void Start()
	{
		StartCoroutine(NullBossShakeSchool());
	}

	private IEnumerator NullBossShakeSchool()
	{
		while (true)
		{
			yield return new WaitForSeconds(0.5f);
			MeshRenderer[] array = Object.FindObjectsOfType<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in array)
			{
				if (meshRenderer.gameObject.name.StartsWith("Wall") || meshRenderer.gameObject.name.StartsWith("Floor") || meshRenderer.gameObject.name.StartsWith("Ceiling") || meshRenderer.gameObject.name.StartsWith("Window") || meshRenderer.gameObject.name.StartsWith("_Door"))
				{
					StartCoroutine(SchoolShaking(meshRenderer, 4f, 0.3f));
				}
			}
		}
	}

	public IEnumerator SchoolShaking(MeshRenderer meshRenderer, float shakeAngle, float duration)
	{
		Mesh mesh = meshRenderer.GetComponent<MeshFilter>().mesh;
		Vector3[] originalVertices = mesh.vertices;
		Vector3[] distortedVertices = new Vector3[originalVertices.Length];
		_ = Quaternion.identity;
		Quaternion quaternion = Quaternion.Euler(Random.Range(0f - shakeAngle, shakeAngle), Random.Range(0f - shakeAngle, shakeAngle), Random.Range(0f - shakeAngle, shakeAngle));
		for (int i = 0; i < originalVertices.Length; i++)
		{
			distortedVertices[i] = quaternion * originalVertices[i];
		}
		mesh.vertices = distortedVertices;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		float elapsedTime = 0f;
		while (elapsedTime <= duration)
		{
			for (int j = 0; j < originalVertices.Length; j++)
			{
				distortedVertices[j] = Vector3.Slerp(distortedVertices[j], originalVertices[j], elapsedTime / duration);
			}
			mesh.vertices = distortedVertices;
			mesh.RecalculateNormals();
			mesh.RecalculateBounds();
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		mesh.vertices = originalVertices;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
	}
}
