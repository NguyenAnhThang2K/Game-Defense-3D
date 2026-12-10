using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerDefense.UI
{
	/// <summary>
	/// A button for exiting the game
	/// </summary>
	public class ExitButton : Button
	{
		/// <summary>
		/// Close the game when this button is clicked
		/// </summary>
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			QuitGame();
		}

		/// <summary>
		/// Close the game when submitted via keyboard or controller
		/// </summary>
		public override void OnSubmit(BaseEventData eventData)
		{
			base.OnSubmit(eventData);
			QuitGame();
		}

		static void QuitGame()
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
		}

		/// <summary>
		/// Disable this button on mobile platforms
		/// </summary>
		protected override void Awake()
		{
			base.Awake();

#if UNITY_ANDROID || UNITY_IOS
			if (Application.isPlaying)
			{
				gameObject.SetActive(false);
			}
#endif
		}
	}
}