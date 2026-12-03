using System;
using System.Collections.Generic;
using UnityEngine;

public enum ESceneId
{
	Title = 0,
	Battle,
}

[Serializable]
public class SceneEntry
{
	public ESceneId id;
	public string sceneName;
}

public class CSceneCatalog : MonoBehaviour
{

	#region Inspector
	[Header("Scene Catalog")]
	[SerializeField] private List<SceneEntry> _scenes = new List<SceneEntry>();
	#endregion

	#region Field
	private Dictionary<ESceneId, string> _idToName = new Dictionary<ESceneId, string>();
	private Dictionary<string, ESceneId> _nameToId = new Dictionary<string, ESceneId>();
	#endregion

	#region Property
	public IReadOnlyList<SceneEntry> Entries => _scenes;
	#endregion


	private void Awake()
    {
		BuildMap();
    }

	[ContextMenu("BuildMaps (RebuildCatalog)")]
	public void BuildMap()
	{
		_idToName.Clear();
		_nameToId.Clear();

		for (int i = 0; i < _scenes.Count; i++)
		{
			SceneEntry e = _scenes[i];

			if (e == null)
			{
				continue;
			}

			if (string.IsNullOrEmpty(e.sceneName))
			{
				CPrint.Warn("Entry Name Empty.");
				continue;
			}

			if (_idToName.ContainsKey(e.id))
			{
				CPrint.Warn($"Entry [{e.id}] ID already contain. [Contain: {_idToName[e.id]}] /  [New: {e.sceneName}]");
				continue;
			}

			if (_nameToId.ContainsKey(e.sceneName))
			{
                CPrint.Warn($"Entry [{e.sceneName}] SceneName already contain. [Contain: {_nameToId[e.sceneName]}] /  [New: {e.id}]");
                continue;
            }

			_idToName.Add(e.id, e.sceneName);
			_nameToId.Add(e.sceneName, e.id);
		}

		CPrint.Log($"List Count : {_scenes.Count}");
		CPrint.Log($"Map Count (ID ¡æ Name) {_idToName.Count}");
		CPrint.Log($"Map Count (Name ¡æ ID) {_nameToId.Count}");
	}

	public bool TryGetSceneName(ESceneId id, out string sceneName)
	{
		return _idToName.TryGetValue(id, out sceneName);
	}

	public bool TryGetSceneId(string sceneName, out ESceneId id)
	{
		return _nameToId.TryGetValue(sceneName, out id);
	}

}
