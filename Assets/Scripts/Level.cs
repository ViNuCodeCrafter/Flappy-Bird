using System.Collections.Generic;
using UnityEngine;
using VinuPackage;
using VinuPackage.Utils;

public class Level : MonoBehaviour
{
    private const float CAMERA_ORTHO_SIZE = 50f;
    private const float PIPE_WIDTH = 7.8f;
    private const float PIPE_HEAD_HEIGHT = 3.75f;
    private const float PIPE_MOVE_SPEED = 30f;
    private const float PIPE_DESTROY_X_POSITION = -100f;
    private const float PIPE_SPAWN_X_POSITION = +100f;
    private const float BIRD_X_POSITION = 0f;

    private static Level instance;

    public static Level GetInstance()
    {
        return instance;
    }

    private List<Pipe> pipeList;
    private int pipesPassedCount;
    private int pipeSpawned;
    private float pipeSpawnTimer;
    private float pipeSpawnTimerMax;
    private float gapSize;
    private State state;

    public enum Difficulty
    {
        Easy,
        Medium,
        Hard,
        Impossible,
    }

    private enum State
    {
        WaitingToStart,
        Playing,
        BirdDead,
    }

    private void Awake()
    {
        instance = this;
        pipeList = new List<Pipe>();
        pipeSpawnTimerMax = 1f;
        pipeSpawnTimer = pipeSpawnTimerMax;
        setDifficulty(Difficulty.Easy);
        state = State.WaitingToStart;
    }

    private void Start()
    {
        Bird.GetInstance().OnDied += Bird_OnDied;
        Bird.GetInstance().OnStartedPlaying += Bird_OnStartedPlaying;
    }

    private void Bird_OnStartedPlaying(object sender, System.EventArgs e)
    {
        state = State.Playing;
    }

    private void Bird_OnDied(object sender, System.EventArgs e)
    {
        state = State.BirdDead;
        FunctionTimer.Create(() =>
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }, 1f);

        
    }

    private void Update()
    {
        if (state == State.Playing)
        {
            HandlePipeMovement();
            HandlePipeSpawning();
        }
    }

    private void HandlePipeSpawning()
    {
        pipeSpawnTimer -= Time.deltaTime;

        if (pipeSpawnTimer < 0)
        {
            pipeSpawnTimer += pipeSpawnTimerMax;

            float heightEdgeLimit = 10f;
            float minHeight = gapSize * .5f + heightEdgeLimit;
            float totalHeight = CAMERA_ORTHO_SIZE * 2f;
            float maxHeight = totalHeight - gapSize * .5f - heightEdgeLimit;

            float height = Random.Range(minHeight, maxHeight);
            createGapPipes(height, gapSize, PIPE_SPAWN_X_POSITION);
        }
    }

    private void HandlePipeMovement()
    {
        for (int i = 0; i < pipeList.Count; i++)
        {
            Pipe pipe = pipeList[i];

            bool isToTheRightOfBird = pipe.GetXPosition() > BIRD_X_POSITION;

            pipe.Move();

            if (isToTheRightOfBird &&
                pipe.GetXPosition() <= BIRD_X_POSITION &&
                pipe.IsBottom())
            {
                pipesPassedCount++;
            }

            if (pipe.GetXPosition() < PIPE_DESTROY_X_POSITION)
            {
                pipe.DestroySelf();
                pipeList.RemoveAt(i);
                i--;
            }
        }
    }

    private void setDifficulty(Difficulty difficulty)
    {
        switch (difficulty)
        {
            case Difficulty.Easy:
                gapSize = 50f;
                pipeSpawnTimerMax = 1.2f;
                break;
            case Difficulty.Medium:
                gapSize = 40f;
                pipeSpawnTimerMax = 1.1f;
                break;
            case Difficulty.Hard:
                gapSize = 33f;
                pipeSpawnTimerMax = 1.0f;
                break;
            case Difficulty.Impossible:
                gapSize = 24f;
                pipeSpawnTimerMax = .8f;
                break;
        }
    }

    private Difficulty GetDifficulty()
    {
        if (pipeSpawned >= 30) return Difficulty.Impossible;
        if (pipeSpawned >= 20) return Difficulty.Hard;
        if (pipeSpawned >= 10) return Difficulty.Medium;
        return Difficulty.Easy;
    }

    private void createGapPipes(float gapY, float gapSize, float xPosition)
    {
        createPipe(gapY - gapSize * .5f, xPosition, true);
        createPipe(CAMERA_ORTHO_SIZE * 2f - gapY - gapSize * .5f, xPosition, false);

        pipeSpawned++;
        setDifficulty(GetDifficulty());
    }

    private void createPipe(float height, float xPosition, bool createBottom)
    {
        Transform pipeHead = Instantiate(GameAssets.getInstance().pfPipeHead);
        float pipeHeadY;

        if (createBottom)
            pipeHeadY = -CAMERA_ORTHO_SIZE + height - PIPE_HEAD_HEIGHT * .5f;
        else
            pipeHeadY = CAMERA_ORTHO_SIZE - height + PIPE_HEAD_HEIGHT * .5f;

        pipeHead.position = new Vector3(xPosition, pipeHeadY);

        Transform pipeBody = Instantiate(GameAssets.getInstance().pfPipeBody);
        float pipeBodyY;

        if (createBottom)
            pipeBodyY = -CAMERA_ORTHO_SIZE;
        else
            pipeBodyY = CAMERA_ORTHO_SIZE;

        pipeBody.position = new Vector3(xPosition, pipeBodyY);

        SpriteRenderer sr = pipeBody.GetComponent<SpriteRenderer>();
        sr.size = new Vector2(PIPE_WIDTH, height);

        if (!createBottom)
        {
            sr.flipY = true;   // ✅ FIXED (no negative scale)
        }

        BoxCollider2D col = pipeBody.GetComponent<BoxCollider2D>();
        col.size = new Vector2(PIPE_WIDTH, height);

        if (createBottom)
            col.offset = new Vector2(0f, height * .5f);
        else
            col.offset = new Vector2(0f, -height * .5f);

        Pipe pipe = new Pipe(pipeHead, pipeBody, createBottom);
        pipeList.Add(pipe);
    }

    public int GetPipeSpawned()
    {
        return pipeSpawned;
    }

    public int GetPipesPassedCount()
    {
        return pipesPassedCount;
    }

    private class Pipe
    {
        private Transform pipeHeadTransform;
        private Transform pipeBodyTransform;
        private bool isBottom;

        public Pipe(Transform head, Transform body, bool isBottom)
        {
            pipeHeadTransform = head;
            pipeBodyTransform = body;
            this.isBottom = isBottom;
        }

        public void Move()
        {
            Vector3 move = Vector3.left * PIPE_MOVE_SPEED * Time.deltaTime;
            pipeHeadTransform.position += move;
            pipeBodyTransform.position += move;
        }

        public float GetXPosition()
        {
            return pipeHeadTransform.position.x;
        }

        public bool IsBottom()
        {
            return isBottom;
        }

        public void DestroySelf()
        {
            Destroy(pipeHeadTransform.gameObject);
            Destroy(pipeBodyTransform.gameObject);
        }
    }
}
