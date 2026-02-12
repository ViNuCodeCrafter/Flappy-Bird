using UnityEngine;

public class GameAssets : MonoBehaviour
{
   private static GameAssets instance;

    public static GameAssets getInstance()
    {
        return instance; 
    }

    private void Awake()
    {
        instance = this;
    }

    private Sprite pipeHeadSprite;
    public Transform pfPipeHead;
    public Transform pfPipeBody;

}
