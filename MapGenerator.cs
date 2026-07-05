using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    public GameObject chunkStart;
    public GameObject[] chunkMiddle;
    public GameObject chunkFinish;

    public int TrackLength = 5;

    [ContextMenu("Generate Map")]
    
    public void GenerateMap()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        GameObject currentChunk = Instantiate(chunkStart, transform.position, transform.rotation, transform);

        Transform connectiononPoint = FindExitPoint(currentChunk);

        for (int i = 0; i < TrackLength; i++)
        {
            if (chunkMiddle.Length == 0) break;

            int randomIndex = Random.Range(0, chunkMiddle.Length);
            GameObject selectedChunk = chunkMiddle[randomIndex];

            currentChunk = Instantiate(selectedChunk, connectiononPoint.position, connectiononPoint.rotation, transform);

            connectiononPoint = FindExitPoint(currentChunk);
        }

        if (chunkFinish != null)
        {
            Instantiate(chunkFinish, connectiononPoint.position, connectiononPoint.rotation, transform);
        }
        Debug.Log("Map Successfully generated");
    }

    private Transform FindExitPoint(GameObject chunkObject)
    {
        Transform exit = chunkObject.transform.Find("ExitPoint");

        if (exit == null)
        {
            Debug.LogError("Warning chunk " + chunkObject.name + "is missing");
            return chunkObject.transform;
        }
        return exit;
    }
}
