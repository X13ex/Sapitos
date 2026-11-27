
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class SceneController : MonoBehaviour
{
    public enum Direction
    {
        North,
        South,
        East,
        West
    }

    [System.Serializable]
    public class SceneRoute
    {
        public string sceneName;

        public bool north;
        public bool south;
        public bool east;
        public bool west;
    }

    [Header("Player")]
    public GameObject player;

    [Header("Botões")]
    public GameObject northButton;
    public GameObject southButton;
    public GameObject eastButton;
    public GameObject westButton;

    [Header("Configuração dos cenários")]
    public SceneRoute[] scenes;

    private static Vector3 spawnPosition = Vector3.zero;

    void Start()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player != null)
        {
            player.transform.position = spawnPosition;
        }
        else
        {
            Debug.LogError("Player não encontrado!");
        }


        SceneRoute currentScene = GetCurrentScene();

        if (currentScene == null)
        {
            Debug.LogError("Configuração do cenário atual não encontrada!");
            return;
        }

        if (northButton != null)
            northButton.SetActive(currentScene.north);

        if (southButton != null)
            southButton.SetActive(currentScene.south);

        if (eastButton != null)
            eastButton.SetActive(currentScene.east);

        if (westButton != null)
            westButton.SetActive(currentScene.west);
    }

    SceneRoute GetCurrentScene()
    {
        string currentName = SceneManager.GetActiveScene().name;

        foreach (SceneRoute scene in scenes)
        {
            if (scene.sceneName == currentName)
                return scene;
        }

        return null;
    }

    bool HasExit(SceneRoute scene, Direction direction)
    {
        switch (direction)
        {
            case Direction.North: return scene.north;
            case Direction.South: return scene.south;
            case Direction.East: return scene.east;
            case Direction.West: return scene.west;
        }

        return false;
    }

    Direction GetOpposite(Direction direction)
    {
        switch (direction)
        {
            case Direction.North: return Direction.South;
            case Direction.South: return Direction.North;
            case Direction.East: return Direction.West;
            default: return Direction.East;
        }
    }

    Vector3 GetSpawnPosition(Direction entrance)
    {
        switch (entrance)
        {
           case Direction.West:
            return new Vector3(-4f, 0f, 0f);

        case Direction.East:
            return new Vector3(4f, 0f, 0f);

        case Direction.North:
            return new Vector3(0f, 3f, 0f);

        case Direction.South:
            return new Vector3(0f, -3f, 0f);
        }

        return Vector3.zero;
    }

    public void GoNorth()
    {
        Travel(Direction.North);
    }

    public void GoSouth()
    {
        Travel(Direction.South);
    }

    public void GoEast()
    {
        Travel(Direction.East);
    }

    public void GoWest()
    {
        Travel(Direction.West);
    }

    void Travel(Direction direction)
    {
        SceneRoute currentScene = GetCurrentScene();

        if (currentScene == null || !HasExit(currentScene, direction))
            return;

        Direction requiredEntrance = GetOpposite(direction);

        List<SceneRoute> validScenes = new List<SceneRoute>();

        foreach (SceneRoute scene in scenes)
        {
            if (scene.sceneName == currentScene.sceneName)
                continue;

            if (HasExit(scene, requiredEntrance))
            {
                validScenes.Add(scene);
            }
        }

        if (validScenes.Count == 0)
        {
            Debug.LogWarning("Não existem cenários compatíveis com essa direção!");
            return;
        }

        SceneRoute selectedScene =
            validScenes[Random.Range(0, validScenes.Count)];

        spawnPosition = GetSpawnPosition(requiredEntrance);

        SceneManager.LoadScene(selectedScene.sceneName);
    }
}
