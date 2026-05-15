using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class SpriteRendererCameraFitter : MonoBehaviour
{
	[SerializeField] private Camera targetCamera;
	[SerializeField] private bool coverScreen = true;

	private SpriteRenderer spriteRenderer;

	private void Awake()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();

		if (targetCamera == null)
			targetCamera = Camera.main;

		Fit();
	}

	private void OnValidate()
	{
		spriteRenderer = GetComponent<SpriteRenderer>();

		if (targetCamera == null)
			targetCamera = Camera.main;

		Fit();
	}

	private void LateUpdate()
	{
		Fit();
	}

	private void Fit()
	{
		if (targetCamera == null || spriteRenderer == null || spriteRenderer.sprite == null)
			return;

		if (!targetCamera.orthographic)
		{
			Debug.LogWarning("SpriteRendererCameraFitter works best with an orthographic camera.", this);
			return;
		}

		float cameraHeight = targetCamera.orthographicSize * 2f;
		float cameraWidth = cameraHeight * targetCamera.aspect;

		Vector2 spriteSize = spriteRenderer.sprite.bounds.size;

		float scaleX = cameraWidth / spriteSize.x;
		float scaleY = cameraHeight / spriteSize.y;

		float finalScale = coverScreen
			? Mathf.Max(scaleX, scaleY)
			: Mathf.Min(scaleX, scaleY);

		transform.localScale = new Vector3(finalScale, finalScale, 1f);

		Vector3 cameraPosition = targetCamera.transform.position;
		transform.position = new Vector3(
			cameraPosition.x,
			cameraPosition.y,
			transform.position.z
		);
	}
}