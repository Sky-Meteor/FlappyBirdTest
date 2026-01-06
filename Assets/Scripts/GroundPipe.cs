using UnityEngine;

public class GroundPipe : MonoBehaviour
{
    public GameObject groundParent;

    private Transform[] grounds;
    private Transform[][] pipes;
    private const float GroundSpeed = 2f;
    private const float GroundWidth = 9.24f;
    
    // Start is called before the first frame update
    void Start()
    {
        if (groundParent == null)
        {
            Debug.LogError("Ground Parent not set");
            return;
        }

        int groundsCount = groundParent.transform.childCount;
        grounds = new Transform[groundsCount];
        pipes = new Transform[groundsCount][];
        for (int i = 0; i < groundsCount; i++)
        {
            grounds[i] = groundParent.transform.GetChild(i);
            int pipesCount = grounds[i].childCount;
            pipes[i] = new Transform[pipesCount];
            for (int j = 0; j < pipesCount; j++)
            {
                pipes[i][j] = grounds[i].GetChild(j);
                if (i == 0)
                    pipes[i][j].localPosition += new Vector3(0f, 114f);
                else
                {
                    SetRandomPipeHeight(pipes[i][j]);
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Transform ground in grounds)
        {
            ground.Translate(Vector3.left * (GroundSpeed * Time.deltaTime));
            if (ground.position.x <= -GroundWidth)
            {
                ground.position += new Vector3(GroundWidth * 2, 0f, 0f);
                int groundIndex = ground.GetSiblingIndex();
                for (int i = 0; i < ground.childCount; i++)
                {
                    SetRandomPipeHeight(pipes[groundIndex][i]);
                }
            }
        }
    }
    
    void SetRandomPipeHeight(Transform pipe)
    {
        float randomY = Random.Range(-2.8f, 1.3f);
        pipe.localPosition = new Vector3(pipe.localPosition.x, randomY, pipe.localPosition.z);
    }
}
