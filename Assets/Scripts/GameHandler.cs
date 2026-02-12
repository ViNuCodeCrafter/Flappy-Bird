
using UnityEngine;
using VinuPackage;
using VinuPackage.Utils;

public class GameHandler : MonoBehaviour
{
    private void Start()
    {
        Debug.Log("GameHandler.Start");

        GameObject gameObject = new GameObject("Pipe", typeof(SpriteRenderer));
        //gameObject.GetComponent<SpriteRenderer>().sprite = GameAssets.getInstance().pipeHeadSprite;
       /* int count = 0;
        FunctionPeriodic.Create(() => {
            CMDebug.TextPopupMouse("Ding! " + count);
            count++;
        }, .300f); */
       
    }

}
