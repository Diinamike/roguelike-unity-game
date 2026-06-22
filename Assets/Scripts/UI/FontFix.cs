using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FontFix : MonoBehaviour
{
	void Start()
	{
		GetComponent<Text>().font.material.mainTexture.filterMode = FilterMode.Point;
	}
}
