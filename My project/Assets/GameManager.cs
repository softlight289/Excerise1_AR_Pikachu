using UnityEngine;

using UnityEngine.XR.ARFoundation;


public class GameManager : MonoBehaviour

//above is a an AR image tracking manager 
//This script is based OnEnable - to create the image scanner 
//public is not safe, cannot clear the variable when not in use 
// [SerializeField] - is to drag the component in inspector so that it's draggable to Private class
{
[SerializeField] private ARTrackedImageManager _trackedImageManager; 
[SerializeField] private GameObject capsule;
[SerializeField] private AudioSource audioSource;
private void OnEnable()

// AddListener <-- is for the continues to scan the AR tracker 

	{
		_trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
	}

private void OnDisable()
//always remove the Listner so that the script will shut down 
	{
		_trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
	}

private void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)

	{
	foreach (var newImage in eventArgs.added)
		{
			if(newImage.referenceImage.name == "pikachu_red")
				{
					Instantiate(capsule, newImage.transform);
					audioSource.Play();
				}
				//Instantiate = spawn 
		}
			
	}

}