using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
	[SerializeField] private AudioManager.VolumeChannel channel;

	private float lastVal;

	private void OnEnable()
	{
		if (TryGetComponent(out Slider slider))
		{
			lastVal = slider.value = AudioManager.GetPref(channel);
			slider.onValueChanged.AddListener((val) =>
			{
				AudioManager.SetVolume(channel, val);
				if (Mathf.Round(val * 10) != Mathf.Round(lastVal * 10))
				{
					AudioManager.Play("hoverUI", AudioManager.MixerTarget.UI);
					lastVal = val;
				}
			});
		}
	}
}