using UnityEngine;
using UnityEngine.UI;
public class GameController : MonoBehaviour
{
    public RectTransform backBtn;
    public RectTransform flagBtn;
    public RectTransform playBtn;
    public Sprite[] playSprite;
    public RectTransform readBtn;
    public RectTransform writeBtn;
    public RectTransform deleteBtn;
    public Texture line;
    public GameObject malletPrefab;
    public GameObject meteorPrefab;
    public GameObject hitPrefab;
    public GameObject breakPrefab;
    public RectTransform growShrinkText;
    public GameObject shinyPrefab;
    public Transform marimba;
    public Camera marimbaCam;
    public LineRenderer lineRenderer;
    void Start()
    {
        float screenHeightInUnits = Camera.main.orthographicSize * 2;
        float screenWidthInUnits = screenHeightInUnits * Screen.width / Screen.height;
        Toast.Instance.SetButtonText(Resource.Instance.GetGameScript(12), Resource.Instance.GetGameScript(13));
        if (Resource.Instance.gameMode == Resource.GameMode.Editor)
        {
            Destroy(lineRenderer.gameObject);
            GameEditor gameEditor = gameObject.AddComponent<GameEditor>();
            gameEditor.backBtn = backBtn;
            gameEditor.flagBtn = flagBtn;
            gameEditor.playBtn = playBtn;
            gameEditor.playSprite = playSprite;
            gameEditor.readBtn = readBtn;
            gameEditor.writeBtn = writeBtn;
            gameEditor.deleteBtn = deleteBtn;
            gameEditor.line = line;
            gameEditor.malletPrefab = malletPrefab;
            gameEditor.meteorPrefab = meteorPrefab;
            gameEditor.hitPrefab = hitPrefab;
            gameEditor.breakPrefab = breakPrefab;
            gameEditor.marimba = marimba;
            gameEditor.marimbaCam = marimbaCam;
            gameEditor.screenHeightInUnits = screenHeightInUnits;
            gameEditor.screenWidthInUnits = screenWidthInUnits;
        }
        else if (Resource.Instance.gameMode == Resource.GameMode.Game)
        {
            Destroy(lineRenderer.gameObject);
            Game game = gameObject.AddComponent<Game>();
            game.backBtn = backBtn;
            game.malletPrefab = malletPrefab;
            game.meteorPrefab = meteorPrefab;
            game.hitPrefab = hitPrefab;
            game.breakPrefab = breakPrefab;
            game.growShrinkText = growShrinkText;
            game.shinyPrefab = shinyPrefab;
            game.marimba = marimba;
            game.marimbaCam = marimbaCam;
            game.screenHeightInUnits = screenHeightInUnits;
            game.screenWidthInUnits = screenWidthInUnits;
            game.isMicrophoneEnabled = string.IsNullOrEmpty(Resource.Instance.GetSettingData(0));
            game.isPitchTextEnabledInGame = string.IsNullOrEmpty(Resource.Instance.GetSettingData(1));
        }
        else if(Resource.Instance.gameMode == Resource.GameMode.Setting)
        {
            GameSetting gameSetting = gameObject.AddComponent<GameSetting>();
            gameSetting.backBtn = backBtn;
            gameSetting.marimba = marimba;
            gameSetting.marimbaCam = marimbaCam;
            gameSetting.screenHeightInUnits = screenHeightInUnits;
            gameSetting.screenWidthInUnits = screenWidthInUnits;
            gameSetting.line = line;
            gameSetting.lineRenderer = lineRenderer;
        }
    }
}
