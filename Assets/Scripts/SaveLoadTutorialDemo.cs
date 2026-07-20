using UnityEngine;

public class SaveLoadTutorialDemo: MonoBehaviour
{
	float veryImportant = 100f;
	
	public void SaveSomething()
	{
		PlayerPrefs.SetFloat("SomeFloat", veryImportant);
		PlayerPrefs.Save();
	}
	
	void LoadSomething()
	{
		if(PlayerPrefs.HasKey("SomeFloat"))
			veryImportant = PlayerPrefs.GetFloat("SomeFloat");
		else 
			veryImportant = Random.Range(0f, 100f);
	}
	
	void Awake()
	{
		// load data here
		LoadSomething();
	}
	
	void Start()
	{
		// or here
		LoadSomething();
	}
	
	void OnApplicationQuit()
	{
		// Save data here
		SaveSomething();
	}
	
	void OnApplicationPause(bool paused)
	{
		// depending on the value of paused we want to save or load
		if (paused)
		{
			SaveSomething();
		}
		else
			LoadSomething();
	}
	
	void OnApplicationFocused(bool focused)
	{
		
	}
	
	
}