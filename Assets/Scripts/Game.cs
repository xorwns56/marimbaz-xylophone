using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
public class Game : MonoBehaviour
{
    public RectTransform backBtn;
    public GameObject malletPrefab;
    public GameObject meteorPrefab;
    public GameObject hitPrefab;
    public GameObject breakPrefab;
    public RectTransform growShrinkText;
    public GameObject shinyPrefab;
    public Transform marimba;
    public Camera marimbaCam;
    public float screenHeightInUnits;
    public float screenWidthInUnits;
    public bool isMicrophoneEnabled;
    public bool isPitchTextEnabledInGame;
    private float[] x;
    private float meteorScale;
    private Transform meteorGrandParent;
    private bool adShow;
    private AndroidJavaObject MicrophoneFFT;
    private float zero;
    private float recognition;
    private float coefficient;
    private int[] startIdx;
    private int[] size;
    private bool[] record;
    private bool[] rise;
    private float[] savedMag;

    void Start()
    {
        meteorScale = 2f;
        meteorPrefab.transform.localScale = Vector3.one * meteorScale;
        hitPrefab.transform.localScale = Vector3.one * meteorScale;
        breakPrefab.transform.localScale = Vector3.one * meteorScale;
        Camera.main.transform.position = Vector3.up * (Camera.main.orthographicSize - screenHeightInUnits * marimbaCam.rect.height - meteorScale);
        meteorGrandParent = new GameObject().transform;
        meteorGrandParent.parent = transform;
        meteorGrandParent.position = Vector3.up * Camera.main.orthographicSize;
        x = new float[27];
        int i;
        for (i = 0; i < 27; i++)
        {
            Transform bar = marimba.GetChild(i);
            Material mat = bar.GetComponent<Renderer>().material;
            mat.SetColor("_Color", Resource.Instance.colors[i % 12]);
            Vector2 barScreenPos = marimbaCam.WorldToScreenPoint(bar.position);
            if (isPitchTextEnabledInGame)
            {
                RectTransform textRect = backBtn.parent.GetChild(i).GetComponent<RectTransform>();
                textRect.anchoredPosition = barScreenPos - new Vector2(Screen.width, Screen.height) * 0.5f;
                Vector2 textScale = new Vector2(Screen.width * 0.04f, Screen.height * 0.15f);
                textRect.sizeDelta = textScale;
                Text text = backBtn.parent.GetChild(i).GetComponent<Text>();
                text.text = Resource.Instance.GetGameScript(i % 12);
                text.resizeTextMaxSize = (int)(textScale.x * 0.4f);
            }
            x[i] = screenWidthInUnits * barScreenPos.x / Screen.width - screenWidthInUnits * 0.5f;
        }
        backBtn.GetComponent<Button>().onClick.AddListener(Back);
        backBtn.sizeDelta = new Vector2(Screen.width * 0.1f, Screen.height * 0.2f);
        Vector2 textVector = new Vector2(Screen.width, Screen.height * 0.3f);
        growShrinkText.sizeDelta = textVector;
        growShrinkText.anchoredPosition = Screen.height * marimbaCam.rect.height * 0.5f * Vector2.up;
        growShrinkText.GetComponent<Text>().resizeTextMaxSize = (int)(textVector.y * 0.5f);
        growShrinkText.GetComponent<Text>().text = Resource.Instance.GetGameScript(31);
        adShow = false;
        if (isMicrophoneEnabled)
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            startIdx = new int[27];
            size = new int[27];
            record = new bool[27];
            rise = new bool[27];
            savedMag = new float[27];
            for (i = 0; i < 27; i++)
            {
                size[i] = 0;
                bool first = true;
                for (int j = (int)(Resource.Instance.G * Math.Pow(2, (i - 0.5) / 12) / Resource.Instance.sampleRate * Resource.Instance.bufferLength); j < (int)(Resource.Instance.G * Math.Pow(2, (i + 0.5) / 12) / Resource.Instance.sampleRate * Resource.Instance.bufferLength); j++)
                {
                    if (first)
                    {
                        startIdx[i] = j;
                        first = false;
                    }
                    size[i]++;
                }
                savedMag[i] = zero;
            }
            string s2 = Resource.Instance.GetSettingData(2);
            string s3 = Resource.Instance.GetSettingData(3);
            string s4 = Resource.Instance.GetSettingData(4);
            zero = string.IsNullOrEmpty(s2) ? Resource.Instance.zero : float.Parse(s2);
            recognition = string.IsNullOrEmpty(s3) ? Resource.Instance.recognition : float.Parse(s3);
            coefficient = string.IsNullOrEmpty(s4) ? Resource.Instance.coefficient : float.Parse(s4);
            AndroidJavaClass jc = new AndroidJavaClass("com.example.microphonefft.MainActivity");
            MicrophoneFFT = jc.CallStatic<AndroidJavaObject>("getInstance");
            MicrophoneFFT.Call("startRecord", Resource.Instance.sampleRate, Resource.Instance.bufferLength, startIdx, size);
        }
        string data = Resource.Instance.trackIdx < Resource.Instance.trackList.Count ? Resource.Instance.trackList[Resource.Instance.trackIdx].data : string.Empty;
        i = 0;
        int y = 0;
        int len = 0;
        Transform meteorParent = null;
        while (i < data.Length && !Resource.Instance.CharIsPitch(data[i])) i++;
        while (i < data.Length)
        {
            if (Resource.Instance.CharIsPitch(data[i]))
            {
                if (len > 0)
                {
                    y += len;
                    len = 0;
                }
                if (meteorParent == null)
                {
                    GameObject meteorParentGO = new GameObject();
                    meteorParent = meteorParentGO.transform;
                    meteorParent.parent = meteorGrandParent;
                    meteorParent.localPosition = y * meteorScale * Vector3.up;
                }
                if (i == 0 || !data[i].Equals(data[i - 1]))
                {
                    int pitch = Resource.Instance.PitchCharToInt(data[i]);
                    Transform meteor = Instantiate(meteorPrefab, meteorParent, false).transform;
                    meteor.name = pitch.ToString();
                    meteor.localPosition = x[pitch] * Vector3.right;
                    ParticleSystem.MainModule flamePsMain = meteor.GetComponentInChildren<ParticleSystem>().main;
                    flamePsMain.startColor = Resource.Instance.colors[pitch % 12];
                    if (isPitchTextEnabledInGame)
                    {
                        TextMesh textMesh = meteor.GetComponentInChildren<TextMesh>();
                        string pitchStr = Resource.Instance.GetGameScript(pitch % 12);
                        textMesh.text = pitchStr;
                        textMesh.color = pitchStr.Length > 1 ? Color.yellow : Color.white;
                    }
                }
            }
            else
            {
                if (meteorParent != null) meteorParent = null;
                len = (len << 4) | Resource.Instance.HexCharToInt(data[i]);
            }
            i++;
        }
    }

    private void FixedUpdate()
    {
        if (meteorGrandParent.childCount > 0)
        {
            Transform meteorParent = meteorGrandParent.GetChild(0);
            if (meteorParent.position.y <= meteorScale && !meteorParent.name.Equals("R"))
            {
                if (isMicrophoneEnabled)
                {
                    for (int i = 0; i < 27; i++) record[i] = false;
                }
                meteorParent.name = "R";
                for (int i = 0; i < meteorParent.childCount; i++)
                {
                    marimba.GetChild(int.Parse(meteorParent.GetChild(i).name)).GetComponent<Renderer>().material.SetFloat("_Blink", 1);
                }
            }
            if (meteorParent.position.y > 0)
            {
                meteorGrandParent.Translate(Vector3.down * meteorScale * 10 * Time.fixedDeltaTime);
                if (meteorParent.position.y <= 0) meteorGrandParent.Translate(Vector3.down * meteorParent.position.y);
            }
        }
        else if (!growShrinkText.gameObject.activeSelf)
        {
            growShrinkText.gameObject.SetActive(true);
            Transform shiny = Instantiate(shinyPrefab, transform, false).transform;
            shiny.localPosition = screenHeightInUnits * 0.25f * Vector2.up;
            shiny.localScale = screenHeightInUnits * Vector3.one;
            Invoke(nameof(Back), 3f);
        }
    }
    void Update()
    {
        if (!isMicrophoneEnabled)
        {
            foreach (Touch t in Input.touches)
            {
                if (t.position.y / Screen.height <= marimbaCam.rect.height)
                {
                    if (t.phase == TouchPhase.Began)
                    {
                        Ray ray = marimbaCam.ScreenPointToRay(t.position);
                        RaycastHit hit;
                        if (Physics.Raycast(ray, out hit, Mathf.Infinity, 1 << LayerMask.NameToLayer("Marimba")))
                        {
                            int barIdx = hit.transform.GetSiblingIndex();
                            bool destroy = false;
                            Transform meteorParent = meteorGrandParent.childCount > 0 ? meteorGrandParent.GetChild(0) : null;
                            if (meteorParent != null && meteorParent.name.Equals("R"))
                            {
                                int indexOfMeteor = IndexOfMeteor(meteorParent, barIdx);
                                if (indexOfMeteor >= 0)
                                {
                                    if (meteorParent.childCount > 1)
                                    {
                                        Transform meteor = meteorParent.GetChild(indexOfMeteor);
                                        meteor.parent = null;
                                        Destroy(meteor.gameObject);
                                    }
                                    else Destroy(meteorParent.gameObject);
                                    destroy = true;
                                    marimba.GetChild(barIdx).GetComponent<Renderer>().material.SetFloat("_Blink", 0);
                                    if (!adShow) adShow = true;
                                }
                            }
                            GetComponent<AudioSource>().PlayOneShot(Resource.Instance.audioClips[barIdx]);
                            DisplayEffect(barIdx, destroy);
                        }
                    }
                }
            }
        }
    }

    public void ReceiveData(string s)
    {
        string[] data = s.Split('$');
        float[] mag = new float[data.Length];
        int[] maxIdx = new int[27];
        bool[] preRise = (bool[])rise.Clone();
        for (int i = 0; i < 27; i++)
        {
            int start = startIdx[i] - startIdx[0];
            int max = start;
            for (int j = 0; j < size[i]; j++)
            {
                mag[start + j] = Math.Max(zero, float.Parse(data[start + j]));
                if (j > 0 && mag[max] < mag[start + j]) max = start + j;
            }
            maxIdx[i] = max;
            if (savedMag[i] + 0.1f < mag[max])
            {
                rise[i] = true;
                if (!record[i] && !preRise[i]) record[i] = true;
            }
            else rise[i] = false;
            savedMag[i] = mag[max];
        }
        Transform meteorParent = meteorGrandParent.childCount > 0 ? meteorGrandParent.GetChild(0) : null;
        if (meteorParent == null || !meteorParent.name.Equals("R")) return;
        List<int> idxList = new List<int>();
        for (int i = 0; i < 27; i++)
        {
            int max = maxIdx[i];
            if (record[i] && (max == 0 || mag[max] > mag[max - 1]) && (max == mag.Length - 1 || mag[max] > mag[max + 1]))
            {
                int insertIdx = 0;
                for (int j = 0; j < idxList.Count; j++)
                {
                    if (mag[max] > mag[maxIdx[idxList[j]]]) break;
                    else insertIdx++;
                }
                idxList.Insert(insertIdx, i);
            }
        }
        List<int> validIdxList = new List<int>();
        for (int i = 0; i < idxList.Count; i++)
        {
            int idx = idxList[i];
            if (i == 0 && mag[maxIdx[idx]] < recognition) return;
            int parentIdx = IndexOfTone((int)Math.Round((startIdx[0] + maxIdx[idx]) / coefficient) - startIdx[0]);
            if ((IndexOfMeteor(meteorParent, idx) < 0 || IndexOfMeteor(meteorParent, parentIdx) < 0) && idxList.Contains(parentIdx)) idx = parentIdx;
            if (IndexOfMeteor(meteorParent, idx) < 0) break;
            else if (!validIdxList.Contains(idx)) validIdxList.Add(idx);
        }
        for (int i = 0; i < validIdxList.Count; i++)
        {
            DisplayEffect(validIdxList[i], meteorParent.childCount == validIdxList.Count);
            if (meteorParent.childCount == validIdxList.Count) marimba.GetChild(validIdxList[i]).GetComponent<Renderer>().material.SetFloat("_Blink", 0);
        }
        if (meteorParent.childCount != validIdxList.Count) return;
        Destroy(meteorParent.gameObject);
        if (!adShow) adShow = true;
    }

    private int IndexOfMeteor(Transform meteorParent, int meteor)
    {
        for (int i = 0; i < meteorParent.childCount; i++)
        {
            if (meteor == int.Parse(meteorParent.GetChild(i).name)) return i;
        }
        return -1;
    }

    private int IndexOfTone(int tone)
    {
        if (tone < 0) return -1;
        int low = 0;
        int high = 26;
        while (low <= high)
        {
            int mid = (low + high) / 2;
            int start = startIdx[mid] - startIdx[0];
            if (start <= tone && tone < start + size[mid]) return mid;
            if (tone < start) high = mid - 1;
            else low = mid + 1;
        }
        return -1;
    }

    private void DisplayEffect(int barIdx, bool destroy)
    {
        Vector3 effectVec = new Vector3(x[barIdx], 0, -1f);
        GameObject hitGO = Instantiate(hitPrefab, transform, false);
        hitGO.transform.localPosition = effectVec;
        ParticleSystem.MainModule hitPsMain = hitGO.transform.GetComponent<ParticleSystem>().main;
        hitPsMain.startColor = Resource.Instance.colors[barIdx % 12];
        Destroy(hitGO, hitPsMain.duration);
        GameObject malletGO = Instantiate(malletPrefab, marimba.parent, false);
        malletGO.transform.localPosition = marimba.GetChild(barIdx).localPosition;
        Destroy(malletGO, malletGO.GetComponentInChildren<Animation>().clip.length);
        if (destroy)
        {
            GameObject breakGO = Instantiate(breakPrefab, transform, false);
            breakGO.transform.localPosition = effectVec;
            Destroy(breakGO, breakGO.transform.GetChild(0).GetComponent<ParticleSystem>().main.duration);
        }
    }

    private void Back()
    {
        if (isMicrophoneEnabled)
        {
            MicrophoneFFT.Call("stopRecord");
            Screen.sleepTimeout = SleepTimeout.SystemSetting;
        }
        if (adShow) Ad.Instance.ShowInterstitialAd();
        SceneManager.LoadScene("Track");
    }
}
