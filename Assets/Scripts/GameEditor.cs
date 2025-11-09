using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
public class GameEditor : MonoBehaviour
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
    public Transform marimba;
    public Camera marimbaCam;
    public float screenHeightInUnits;
    public float screenWidthInUnits;
    private float[] x;
    private Transform meteorGrandParent;
    private int flag;
    private float savedPosition;
    private bool isPlaying;
    private int limit;
    private int touchId;
    private float touchTime;
    private float touchSpeed;
    private float touchSpeedOrigin;
    private float Position
    {
        get { return -meteorGrandParent.position.y; }
        set
        {
            float prev = Position;
            float curr = value;
            int prevY = Mathf.RoundToInt(prev);
            int currY = Mathf.RoundToInt(curr);
            int expectedIndex = -1;
            if(prevY == currY && prev <= prevY && curr > currY)
            {
                expectedIndex = ExpectedIndex(currY);
                for (int i = expectedIndex - 1; i >= 0; i--)
                {
                    Transform meteor = meteorGrandParent.GetChild(i);
                    if (currY == (int)meteor.localPosition.y) GetComponent<AudioSource>().PlayOneShot(Resource.Instance.audioClips[int.Parse(meteor.name)]);
                    else break;
                }
            }
            if (isPlaying && expectedIndex == meteorGrandParent.childCount) Play(false);
            else meteorGrandParent.position = Vector3.down * Mathf.Clamp(curr, 0, limit);
        }
    }
    void Start()
    {
        limit = 3600;
        touchId = -1;
        meteorPrefab.transform.localScale = Vector3.one;
        hitPrefab.transform.localScale = Vector3.one;
        breakPrefab.transform.localScale = Vector3.one;
        Camera.main.transform.position = Vector3.up * (Camera.main.orthographicSize - screenHeightInUnits * marimbaCam.rect.height - 1);
        meteorGrandParent = new GameObject().transform;
        meteorGrandParent.parent = transform;
        meteorGrandParent.position = Vector3.zero;
        x = new float[27];
        for (int i = 0; i < 27; i++)
        {
            Transform bar = marimba.GetChild(i);
            Material mat = bar.GetComponent<Renderer>().material;
            mat.SetColor("_Color", Resource.Instance.colors[i % 12]);
            Vector2 barScreenPos = marimbaCam.WorldToScreenPoint(bar.position);
            RectTransform textRect = backBtn.parent.GetChild(i).GetComponent<RectTransform>();
            textRect.anchoredPosition = barScreenPos - new Vector2(Screen.width, Screen.height) * 0.5f;
            Vector2 textScale = new Vector2(Screen.width * 0.04f, Screen.height * 0.15f);
            textRect.sizeDelta = textScale;
            Text text = backBtn.parent.GetChild(i).GetComponent<Text>();
            text.text = Resource.Instance.GetGameScript(i % 12);
            text.resizeTextMaxSize = (int)(textScale.x * 0.4f);
            x[i] = screenWidthInUnits * barScreenPos.x / Screen.width - screenWidthInUnits * 0.5f;
        }
        backBtn.GetComponent<Button>().onClick.AddListener(Back);
        flagBtn.GetComponent<Button>().onClick.AddListener(Flag);
        playBtn.GetComponent<Button>().onClick.AddListener(() => Play(!isPlaying));
        readBtn.GetComponent<Button>().onClick.AddListener(AskReadFromClipboard);
        writeBtn.GetComponent<Button>().onClick.AddListener(AskWriteToClipboard);
        deleteBtn.GetComponent<Button>().onClick.AddListener(AskDelete);
        float buttonHeight = Screen.height * 0.2f;
        float buttonWidth = Screen.width * 0.1f;
        Vector2 buttonSize = new Vector2(buttonWidth, buttonHeight);
        backBtn.sizeDelta = buttonSize;
        flagBtn.sizeDelta = buttonSize;
        playBtn.sizeDelta = buttonSize;
        readBtn.sizeDelta = buttonSize;
        writeBtn.sizeDelta = buttonSize;
        deleteBtn.sizeDelta = buttonSize;
        Vector2 buttonPos = new Vector2(-buttonWidth, 0);
        writeBtn.anchoredPosition = buttonPos;
        buttonPos.x -= buttonWidth;
        readBtn.anchoredPosition = buttonPos;
        buttonPos.x -= buttonWidth;
        playBtn.anchoredPosition = buttonPos;
        buttonPos.x -= buttonWidth;
        flagBtn.anchoredPosition = buttonPos;
        isPlaying = false;
        ReadFromClipboard(Resource.Instance.GetEditorData());
    }
    void OnGUI()
    {
        float topInUnits = Camera.main.orthographicSize + Camera.main.transform.position.y;
        int baseRoundInUnits = (int)Mathf.Round(Position);
        float dp = baseRoundInUnits - Position;
        float boxWidth = Screen.width * 0.06f;
        float boxHeight = Screen.height / screenHeightInUnits;
        float lineThickness = boxHeight * 0.1f;
        GUIStyle labelStyle = GUI.skin.GetStyle("label");
        labelStyle.alignment = TextAnchor.MiddleCenter;
        labelStyle.fontStyle = FontStyle.Bold;
        labelStyle.fontSize = (int)(boxHeight * 0.8f);
        int expectedIndex = ExpectedIndex(baseRoundInUnits);
        for (int i = 0; i <= topInUnits; i++)
        {
            int lineNum = baseRoundInUnits + i;
            if (lineNum > limit) break;
            float thickness = lineNum % 10 == 0 ? lineThickness : (lineNum % 5 == 0 ? lineThickness * 0.8f : lineThickness * 0.4f);
            float y = (topInUnits - (i + dp)) / screenHeightInUnits * Screen.height;
            if (0 <= flag && lineNum == flag)
            {
                GUI.color = Color.white;
                GUI.DrawTexture(new Rect(0, y - boxWidth * 0.75f, boxWidth, boxWidth), flagBtn.GetComponent<Image>().sprite.texture);
            }
            float lineStart = 0;
            float lineWidth = Screen.width;
            GUI.color = i == 0 ? new Color(1f, 0.2f, 0.6f, 0.8f) : new Color(0f, 0f, 0f, 0.6f);
            if (i == 0 || lineNum % 10 == 0)
            {
                lineStart = boxWidth;
                lineWidth -= boxWidth;
                if (i == 0 && expectedIndex > 0 && baseRoundInUnits != (int)meteorGrandParent.GetChild(expectedIndex - 1).localPosition.y)
                {
                    lineWidth -= boxWidth;
                    GUI.Label(new Rect(Screen.width - boxWidth, y - boxHeight * 0.5f, boxWidth, boxHeight), string.Format("+{0:0.0}s", (baseRoundInUnits - (int)meteorGrandParent.GetChild(expectedIndex - 1).localPosition.y) / 10f));
                }
                if (i == 0)
                {
                    GUI.DrawTexture(new Rect(0, y - boxHeight * 0.5f, boxWidth, boxHeight), line);
                    Color tmpCol = GUI.color;
                    GUI.color = Color.white;
                    if (GUI.Button(new Rect(0, y - boxHeight, boxWidth, boxHeight * 2), string.Format("{0}.{1}s", lineNum / 10, lineNum % 10), labelStyle))
                    {
                        Toast.Instance.Show("Move to:", 1, Move);
                    }
                    GUI.color = tmpCol;
                }
                else GUI.Label(new Rect(0, y - boxHeight * 0.5f, boxWidth, boxHeight), string.Format("{0}m {1:00}s", lineNum / 600, lineNum / 10 % 60));
            }
            GUI.DrawTexture(new Rect(lineStart, y - thickness * 0.5f, lineWidth, thickness), line);
        }
        GUI.color = new Color(1f, 1f, 1f, 0.6f);
        labelStyle.alignment = TextAnchor.MiddleLeft;
        for (int i = expectedIndex; i < meteorGrandParent.childCount; i++)
        {
            if (i < 1) continue;
            int preY = (int)meteorGrandParent.GetChild(i - 1).localPosition.y;
            int currY = (int)meteorGrandParent.GetChild(i).localPosition.y;
            if (preY == currY) continue;
            else if (preY > baseRoundInUnits + topInUnits) break;
            float preScreenX1;
            float preScreenX2;
            preScreenX1 = preScreenX2 = (meteorGrandParent.GetChild(i - 1).localPosition.x / screenWidthInUnits + 0.5f) * Screen.width;
            for (int j = i - 2; j >= 0; j--)
            {
                if (preY != (int)meteorGrandParent.GetChild(j).localPosition.y) break;
                float x = (meteorGrandParent.GetChild(j).localPosition.x / screenWidthInUnits + 0.5f) * Screen.width;
                preScreenX1 = Mathf.Min(preScreenX1, x);
                preScreenX2 = Mathf.Max(preScreenX2, x);
            }
            float preScreenX = preScreenX1 + (preScreenX1 == preScreenX2 ? 0 : (preScreenX2 - preScreenX1) * 0.5f);
            float preScreenY = (topInUnits - (preY - baseRoundInUnits + dp)) / screenHeightInUnits * Screen.height;
            float currScreenY = (topInUnits - (currY - baseRoundInUnits + dp)) / screenHeightInUnits * Screen.height;
            if (preY >= baseRoundInUnits) GUI.DrawTexture(new Rect(preScreenX - (boxWidth * 0.2f + lineThickness) * 0.5f, preScreenY - lineThickness * 0.5f, boxWidth * 0.2f, lineThickness), line);
            if (currY <= baseRoundInUnits + topInUnits) GUI.DrawTexture(new Rect(preScreenX - (boxWidth * 0.2f + lineThickness) * 0.5f, currScreenY - lineThickness * 0.5f, boxWidth * 0.2f, lineThickness), line);
            preScreenY = Mathf.Min(preScreenY, (topInUnits - dp) / screenHeightInUnits * Screen.height);
            currScreenY = Mathf.Max(currScreenY, 0);
            GUI.DrawTexture(new Rect(preScreenX - lineThickness * 0.5f, currScreenY - lineThickness * 0.5f, lineThickness, preScreenY - currScreenY), line);
            GUI.Label(new Rect(preScreenX + lineThickness * 2f, currScreenY + (preScreenY - currScreenY - boxHeight) * 0.5f, boxWidth, boxHeight), string.Format("{0:0.0}s", (currY - preY) / 10f));
        }
    }
    void Update()
    {
        if (isPlaying) return;
        foreach (Touch t in Input.touches)
        {
            if (t.phase == TouchPhase.Began && t.position.y / Screen.height <= marimbaCam.rect.height)
            {
                Ray ray = marimbaCam.ScreenPointToRay(t.position);
                RaycastHit hit;
                if (Physics.Raycast(ray, out hit, Mathf.Infinity, 1 << LayerMask.NameToLayer("Marimba")))
                {
                    int hitIndex = hit.transform.GetSiblingIndex();
                    Vector3 effectVec = new Vector3(x[hitIndex], 0, -1f);
                    int y = (int)Mathf.Round(Position);
                    int expectedIndex = ExpectedIndex(y);
                    int count = 0;
                    Transform exist = null;
                    for (int i = expectedIndex - 1; i >= 0; i--)
                    {
                        Transform meteor = meteorGrandParent.GetChild(i);
                        if (y == (int)meteor.localPosition.y)
                        {
                            count++;
                            if (hitIndex == int.Parse(meteor.name)) exist = meteor;
                        }
                        else break;
                    }
                    if(exist != null)
                    {
                        Destroy(exist.gameObject);
                        GameObject breakGO = Instantiate(breakPrefab, transform, false);
                        breakGO.transform.localPosition = effectVec;
                        Destroy(breakGO, breakGO.transform.GetChild(0).GetComponent<ParticleSystem>().main.duration);
                    }
                    else
                    {
                        if (count > 1) continue;
                        Transform meteor = Instantiate(meteorPrefab, meteorGrandParent, false).transform;
                        meteor.name = hitIndex.ToString();
                        meteor.localPosition = new Vector3(x[hitIndex], y, 0);
                        meteor.SetSiblingIndex(expectedIndex);
                        ParticleSystem.MainModule flamePsMain = meteor.GetComponentInChildren<ParticleSystem>().main;
                        flamePsMain.startColor = Resource.Instance.colors[hitIndex % 12];
                        string pitchStr = Resource.Instance.GetGameScript(hitIndex % 12);
                        TextMesh textMesh = meteor.GetComponentInChildren<TextMesh>();
                        textMesh.text = pitchStr;
                        textMesh.color = pitchStr.Length > 1 ? Color.yellow : Color.white;
                        GetComponent<AudioSource>().PlayOneShot(Resource.Instance.audioClips[hitIndex]);
                    }
                    GameObject hitGO = Instantiate(hitPrefab, transform, false);
                    hitGO.transform.localPosition = effectVec;
                    ParticleSystem.MainModule hitPsMain = hitGO.GetComponent<ParticleSystem>().main;
                    hitPsMain.startColor = Resource.Instance.colors[hitIndex % 12];
                    Destroy(hitGO, hitPsMain.duration);
                    GameObject malletGO = Instantiate(malletPrefab, marimba.parent);
                    malletGO.transform.localPosition = hit.transform.localPosition;
                    Destroy(malletGO, malletGO.GetComponentInChildren<Animation>().clip.length);
                }
            }
            else
            {
                if(t.phase == TouchPhase.Began && !EventSystem.current.IsPointerOverGameObject(t.fingerId))
                {
                    touchId = t.fingerId;
                    touchTime = Time.deltaTime;
                    touchSpeedOrigin = touchSpeed = 0;
                }
                else if (touchId == t.fingerId)
                {
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
                    {
                        touchId = -1;
                        touchSpeed /= touchTime;
                        touchSpeedOrigin = touchSpeed;
                        touchTime = 0;
                    }
                    else
                    {
                        float deltaPosY = -t.deltaPosition.y / Screen.height * screenHeightInUnits;
                        Position += deltaPosY;
                        if (touchSpeed == 0 || (touchSpeed > 0 && deltaPosY > 0) || (touchSpeed < 0 && deltaPosY < 0))
                        {
                            touchSpeed += deltaPosY;
                            touchTime += Time.deltaTime;
                        }
                        else
                        {
                            touchSpeed = deltaPosY;
                            touchTime = Time.deltaTime;
                        }
                    }
                }
            }
        }
        if (touchSpeedOrigin != 0)
        {
            Position += touchSpeed * Time.deltaTime;
            float mouseSpeedTemp = touchSpeed - touchSpeedOrigin * Time.deltaTime;
            if (touchSpeed < 0) touchSpeed = Mathf.Min(0, mouseSpeedTemp);
            else if (touchSpeed > 0) touchSpeed = Mathf.Max(0, mouseSpeedTemp);
            else touchSpeedOrigin = 0;
        }
    }

    private int ExpectedIndex(int y)
    {
        int low = 0;
        int high = meteorGrandParent.childCount - 1;
        int mid = 0;
        while (low <= high)
        {
            mid = (low + high) / 2;
            if (y < (int)meteorGrandParent.GetChild(mid).localPosition.y) high = mid - 1;
            else low = ++mid;
        }
        return mid;
    }

    void FixedUpdate()
    {
        if (isPlaying) Position += Time.fixedDeltaTime * 10;
    }

    void OnApplicationPause(bool pause)
    {
        if (pause) Resource.Instance.SetEditorData(Data(null));
    }

    private void Back()
    {
        Resource.Instance.SetEditorData(Data(null));
        SceneManager.LoadScene("Track");
    }

    private void Move()
    {
        string inputFieldText = Toast.Instance.GetInputFieldText();
        Position = float.Parse(inputFieldText) * 10;
    }

    private void Flag()
    {
        int baseRoundInUnits = (int)Mathf.Round(Position);
        flag = flag == baseRoundInUnits ? -1 : baseRoundInUnits;
    }

    private void Play(bool state)
    {
        if (state)
        {
            isPlaying = true;
            touchId = -1;
            touchTime = touchSpeedOrigin = touchSpeed = 0;
            savedPosition = Position;
            Position = Mathf.Max(meteorGrandParent.childCount > 0 ? meteorGrandParent.GetChild(0).localPosition.y : 0, flag);
            playBtn.GetComponent<Image>().sprite = playSprite[1];
        }
        else
        {
            isPlaying = false;
            Position = savedPosition;
            playBtn.GetComponent<Image>().sprite = playSprite[0];
        }
    }

    private void AskReadFromClipboard()
    {
        string clipboard = UniClipboard.GetText().Trim();
        string name = Resource.Instance.TrackValidationCheck(clipboard);
        if (name == null) Toast.Instance.Show(Resource.Instance.GetGameScript(15));
        else Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(16), name), () => ReadFromClipboard(clipboard.Substring(name.Length + 1)));
    }

    private void ReadFromClipboard(string data)
    {
        if (isPlaying) Play(false);
        flag = -1;
        Position = 0;
        for (int i = 0; i < meteorGrandParent.childCount; i++) Destroy(meteorGrandParent.GetChild(i).gameObject);
        meteorGrandParent.DetachChildren();
        int y = 0;
        int len = 0;
        for (int i = 0; i < data.Length; i++)
        {
            if (Resource.Instance.CharIsPitch(data[i]))
            {
                if (len > 0)
                {
                    y += len;
                    len = 0;
                }
                if (i == 0 || !data[i].Equals(data[i - 1]))
                {
                    int pitch = Resource.Instance.PitchCharToInt(data[i]);
                    Transform meteor = Instantiate(meteorPrefab, meteorGrandParent, false).transform;
                    meteor.name = pitch.ToString();
                    meteor.localPosition = new Vector3(x[pitch], y , 0);
                    ParticleSystem.MainModule flamePsMain = meteor.GetComponentInChildren<ParticleSystem>().main;
                    flamePsMain.startColor = Resource.Instance.colors[pitch % 12];
                    TextMesh textMesh = meteor.GetComponentInChildren<TextMesh>();
                    string pitchStr = Resource.Instance.GetGameScript(pitch % 12);
                    textMesh.text = pitchStr;
                    textMesh.color = pitchStr.Length > 1 ? Color.yellow : Color.white;
                }
            }
            else len = (len << 4) | Resource.Instance.HexCharToInt(data[i]);
        }
    }

    private void AskWriteToClipboard()
    {
        Toast.Instance.Show(Resource.Instance.GetGameScript(14), 0, WriteToClipboard);
    }

    private void WriteToClipboard()
    {
        string inputFieldText = Toast.Instance.GetInputFieldText();
        inputFieldText = inputFieldText.Replace("$", "").Trim();
        if (string.IsNullOrWhiteSpace(inputFieldText))
        {
            AskWriteToClipboard();
            return;
        }
        UniClipboard.SetText(Data(inputFieldText));
        Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(17), inputFieldText));
    }

    private void AskDelete()
    {
        Toast.Instance.Show(Resource.Instance.GetGameScript(18), () => ReadFromClipboard(string.Empty));
    }

    private string Data(string name)
    {
        StringBuilder stringBuilder = new StringBuilder();
        if (name != null)
        {
            stringBuilder.Append(name);
            stringBuilder.Append("$");
        }
        int prevY = 0;
        for (int i = 0; i < meteorGrandParent.childCount; i++)
        {
            Transform meteor = meteorGrandParent.GetChild(i);
            int currY = (int)meteor.localPosition.y;
            if (prevY != currY)
            {
                int delta = currY - prevY;
                string s = string.Empty;
                while (delta > 0)
                {
                    int value = delta & 0x0F;
                    s = string.Concat((char)((value < 10 ? '0' : ('a' - 10)) + value), s);
                    delta >>= 4;
                }
                stringBuilder.Append(s);
                prevY = currY;
            }
            stringBuilder.Append((char)('@' + int.Parse(meteor.name)));
        }
        return stringBuilder.ToString();
    }
}
