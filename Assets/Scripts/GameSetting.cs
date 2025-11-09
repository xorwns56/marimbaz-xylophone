using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
public class GameSetting : MonoBehaviour
{
    public RectTransform backBtn;
    public Transform marimba;
    public Camera marimbaCam;
    public float screenHeightInUnits;
    public float screenWidthInUnits;
    public Texture line;
    public LineRenderer lineRenderer;
    private AndroidJavaObject MicrophoneFFT;
    private float zero;
    private float recognition;
    private float coefficient;
    private int tone1;
    private int tone2;
    private int setIdx;
    private int type;
    private int[] startIdx;
    private int[] size;
    private int[] maxIdx;
    private float[] mag;
    private float graphRectHeight;
    private float paddingRectWidth;

    void Start()
    {
        type = -1;
        startIdx = new int[27];
        size = new int[27];
        maxIdx = null;
        for (int i = 0; i < 27; i++)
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
        }
        string s2 = Resource.Instance.GetSettingData(2);
        string s3 = Resource.Instance.GetSettingData(3);
        string s4 = Resource.Instance.GetSettingData(4);
        zero = string.IsNullOrEmpty(s2) ? Resource.Instance.zero : float.Parse(s2);
        recognition = string.IsNullOrEmpty(s3) ? Resource.Instance.recognition : float.Parse(s3);
        coefficient = string.IsNullOrEmpty(s4) ? Resource.Instance.coefficient : float.Parse(s4);
        tone1 = tone2 = -1;
        setIdx = 0;
        for (int i = 0; i < 27; i++)
        {
            Transform bar = marimba.GetChild(i);
            Material mat = bar.GetComponent<Renderer>().material;
            mat.SetColor("_Color", Resource.Instance.colors[i % 12]);
            RectTransform textRect = backBtn.parent.GetChild(i).GetComponent<RectTransform>();
            textRect.anchoredPosition = (Vector2)marimbaCam.WorldToScreenPoint(bar.position) - new Vector2(Screen.width, Screen.height) * 0.5f;
            Vector2 textScale = new Vector2(Screen.width * 0.04f, Screen.height * 0.15f);
            textRect.sizeDelta = textScale;
            Text text = backBtn.parent.GetChild(i).GetComponent<Text>();
            text.resizeTextMaxSize = (int)(textScale.x * 0.4f);
            text.text = i.ToString();
        }
        backBtn.sizeDelta = new Vector2(Screen.width * 0.1f, Screen.height * 0.2f);
        backBtn.GetComponent<Button>().onClick.AddListener(Back);
        graphRectHeight = 1 - (marimbaCam.rect.height + backBtn.sizeDelta.y / Screen.height);
        paddingRectWidth = 0.03f;
        AndroidJavaClass jc = new AndroidJavaClass("com.example.microphonefft.MainActivity");
        MicrophoneFFT = jc.CallStatic<AndroidJavaObject>("getInstance");
        MicrophoneFFT.Call("startRecord", Resource.Instance.sampleRate, Resource.Instance.bufferLength, startIdx, size);
    }

    void OnGUI()
    {
        if (type < 0)
        {
            float buttonX = (Screen.width - backBtn.sizeDelta.x) / 4;
            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = (int)(buttonX * 0.1f);
            GUI.color = Color.white;
            if (GUI.Button(new Rect(backBtn.sizeDelta.x + buttonX * 0.1f, backBtn.sizeDelta.y * 0.25f, buttonX * 0.8f, backBtn.sizeDelta.y * 0.5f), "ZERO", buttonStyle))
            {
                type = 0;
                Toast.Instance.Show(Resource.Instance.GetGameScript(33),
                    () => {
                        type = -1;
                        Resource.Instance.SetSettingData(2, zero.ToString("0.00"));
                    },
                    () => {
                        type = -1;
                        string s2 = Resource.Instance.GetSettingData(2);
                        zero = string.IsNullOrEmpty(s2) ? Resource.Instance.zero : float.Parse(s2);
                    }
                );
            }
            if (GUI.Button(new Rect(backBtn.sizeDelta.x + buttonX * 1.1f, backBtn.sizeDelta.y * 0.25f, buttonX * 0.8f, backBtn.sizeDelta.y * 0.5f), "REC", buttonStyle))
            {
                type = 1;
                Toast.Instance.Show(Resource.Instance.GetGameScript(34),
                    () => {
                        type = -1;
                        Resource.Instance.SetSettingData(3, recognition.ToString("0.00"));
                    },
                    () => {
                        type = -1;
                        string s3 = Resource.Instance.GetSettingData(3);
                        recognition = string.IsNullOrEmpty(s3) ? Resource.Instance.recognition : float.Parse(s3);
                    }
                );
            }
            if (GUI.Button(new Rect(backBtn.sizeDelta.x + buttonX * 2.1f, backBtn.sizeDelta.y * 0.25f, buttonX * 0.8f, backBtn.sizeDelta.y * 0.5f), "OVERTONE", buttonStyle))
            {
                type = 2;
                marimba.GetChild(setIdx).GetComponent<Renderer>().material.SetFloat("_Blink", 1);
                Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(35), Resource.Instance.GetGameScript(setIdx % 12), setIdx, coefficient.ToString("0.00")),
                    () => {
                        type = -1;
                        marimba.GetChild(setIdx).GetComponent<Renderer>().material.SetFloat("_Blink", 0);
                        if (tone1 < 0) return;
                        coefficient = GetCoefficient(tone1, tone2);
                        Resource.Instance.SetSettingData(4, coefficient.ToString("0.00"));
                        tone1 = tone2 = -1;
                    },
                    () => {
                        type = -1;
                        marimba.GetChild(setIdx).GetComponent<Renderer>().material.SetFloat("_Blink", 0);
                        tone1 = tone2 = -1;
                    }
                );
            }
            GUI.color = Color.red;
            if (GUI.Button(new Rect(backBtn.sizeDelta.x + buttonX * 3.1f, backBtn.sizeDelta.y * 0.25f, buttonX * 0.8f, backBtn.sizeDelta.y * 0.5f), "Reset", buttonStyle))
            {
                type = 3;
                Toast.Instance.Show(Resource.Instance.GetGameScript(36),
                    () => {
                        type = -1;
                        Resource.Instance.SetSettingData(2, string.Empty);
                        Resource.Instance.SetSettingData(3, string.Empty);
                        Resource.Instance.SetSettingData(4, string.Empty);
                        zero = Resource.Instance.zero;
                        recognition = Resource.Instance.recognition;
                        coefficient = Resource.Instance.coefficient;
                    },
                    () => { type = -1; }
                );
            }
        }
        GUIStyle labelStyle = GUI.skin.GetStyle("label");
        labelStyle.alignment = TextAnchor.MiddleCenter;
        labelStyle.fontStyle = FontStyle.BoldAndItalic;
        labelStyle.fontSize = (int)(Screen.height / screenHeightInUnits);
        float padding = Screen.width * paddingRectWidth;
        float interval = (Screen.width - padding * 2) / 27;
        float lineHeight = Screen.height * 0.005f;
        GUI.color = maxIdx == null ? Color.red : Color.green;
        GUI.DrawTexture(new Rect(padding, backBtn.sizeDelta.y + (2.5f - recognition) / 5f * Screen.height * graphRectHeight - lineHeight * 0.5f, Screen.width - padding * 2, lineHeight), line);
        if (maxIdx != null)
        {
            for (int i = 0; i < 27; i++)
            {
                if (maxIdx[i] >= 0)
                {
                    float x = padding + interval * i;
                    float y = backBtn.sizeDelta.y + (2.5f - mag[maxIdx[i]]) / 5f * Screen.height * graphRectHeight - labelStyle.fontSize * 0.5f;
                    int puretoneIdx = IndexOfTone(GetPuretone(maxIdx[i], coefficient));
                    bool overtoneDisplay = type != 2 && puretoneIdx >= 0 && maxIdx[puretoneIdx] >= 0;
                    GUI.color = Color.white;
                    GUI.DrawTexture(new Rect(x - lineHeight, y - lineHeight, interval + lineHeight * 2, labelStyle.fontSize + lineHeight * 2), line);
                    Color col = Resource.Instance.colors[(overtoneDisplay ? puretoneIdx : i) % 12];
                    GUI.color = new Color(col.r, col.g, col.b, 0.8f);
                    GUI.DrawTexture(new Rect(x, y, interval, labelStyle.fontSize), line);
                    if (overtoneDisplay)
                    {
                        float puretoneX = padding + interval * puretoneIdx;
                        float puretoneY = backBtn.sizeDelta.y + (2.5f - mag[maxIdx[puretoneIdx]]) / 5f * Screen.height * graphRectHeight - labelStyle.fontSize * 0.5f;
                        bool puretoneHigh = mag[maxIdx[puretoneIdx]] > mag[maxIdx[i]];
                        GUI.DrawTexture(new Rect(puretoneX + interval * 0.5f - lineHeight, puretoneY - lineHeight, lineHeight, (puretoneHigh ? 0 : (y - puretoneY)) - lineHeight * 2), line);
                        GUI.DrawTexture(new Rect(x + interval * 0.5f - lineHeight, y - lineHeight, lineHeight, (puretoneHigh ? (puretoneY - y) : 0) - lineHeight * 2), line);
                        GUI.DrawTexture(new Rect(puretoneX + interval * 0.5f - lineHeight, (puretoneHigh ? puretoneY : y) - lineHeight * 2, x - puretoneX, -lineHeight), line);
                        GUI.Label(new Rect(puretoneX + (interval + x - puretoneX - Screen.width) * 0.5f - lineHeight, (puretoneHigh ? puretoneY : y) - lineHeight * 2 - labelStyle.fontSize, Screen.width, labelStyle.fontSize), "OVERTONE");
                    }
                    GUI.color = Color.white;
                    GUI.Label(new Rect(x, y, interval, labelStyle.fontSize), overtoneDisplay ? puretoneIdx.ToString() : i.ToString());
                }
            }
        }
        GUI.color = new Color(0f, 0f, 0f, 0.8f);
        if (type == 0 || type == 1)
        {
            float val = type == 0 ? zero : recognition;
            GUI.Label(new Rect(0, backBtn.sizeDelta.y + (2.5f - val) / 5f * Screen.height * graphRectHeight - labelStyle.fontSize * 0.5f, Screen.width, labelStyle.fontSize), (type == 0 ? "ZERO" : "REC") + " (" + val.ToString("0.00") + ")");
        }
        else if (type == 2 && tone1 >= 0)
        {
            int indexOfTone1 = IndexOfTone(tone1);
            int indexOfTone2 = IndexOfTone(tone2);
            float tone1X = padding + indexOfTone1 * interval + (tone1 - startIdx[indexOfTone1] + startIdx[0]) * (interval / size[indexOfTone1]);
            float tone2X = padding + indexOfTone2 * interval + (tone2 - startIdx[indexOfTone2] + startIdx[0]) * (interval / size[indexOfTone2]);
            GUI.DrawTexture(new Rect(tone1X - lineHeight * 0.5f, backBtn.sizeDelta.y + labelStyle.fontSize * 2, lineHeight, Screen.height * graphRectHeight - labelStyle.fontSize * 4), line);
            GUI.Label(new Rect(tone1X - Screen.width * 0.5f, backBtn.sizeDelta.y + Screen.height * graphRectHeight - labelStyle.fontSize * 2, Screen.width, labelStyle.fontSize * 2), string.Concat(GetFrequency(tone1), "Hz"));
            GUI.DrawTexture(new Rect(tone2X - lineHeight * 0.5f, backBtn.sizeDelta.y + labelStyle.fontSize * 2, lineHeight, Screen.height * graphRectHeight - labelStyle.fontSize * 4), line);
            GUI.Label(new Rect(tone2X - Screen.width * 0.5f, backBtn.sizeDelta.y + Screen.height * graphRectHeight - labelStyle.fontSize * 2, Screen.width, labelStyle.fontSize * 2), string.Concat(GetFrequency(tone2), "Hz"));
            GUI.DrawTexture(new Rect(tone1X, backBtn.sizeDelta.y + Screen.height * graphRectHeight - labelStyle.fontSize * 3, tone2X - tone1X, lineHeight), line);
            GUI.Label(new Rect(tone1X + (tone2X - tone1X - Screen.width) * 0.5f, backBtn.sizeDelta.y + Screen.height * graphRectHeight - labelStyle.fontSize * 3, Screen.width, labelStyle.fontSize * 2), GetCoefficient(tone1, tone2).ToString("0.00"));
        }
    }

    public void ReceiveData(string s)
    {
        string[] data = s.Split('$');
        float interval = (screenWidthInUnits * (1 - paddingRectWidth * 2)) / 27;
        float startVecX = screenWidthInUnits * (paddingRectWidth - 0.5f);
        float startVecY = screenHeightInUnits * (marimbaCam.rect.height + graphRectHeight * 0.5f - 0.5f);
        List<Vector3> vectors = new List<Vector3>();
        float zero = this.zero;
        float recognition = this.recognition;
        float[] mag = new float[data.Length];
        int[] maxIdx = new int[27];
        bool rec = false;
        for (int i = 0; i < 27; i++)
        {
            float subInterval = interval / size[i];
            int start = startIdx[i] - startIdx[0];
            int max = start;
            for (int j = 0; j < size[i]; j++)
            {
                mag[start + j] = Math.Max(zero, float.Parse(data[start + j]));
                vectors.Add(new Vector3(startVecX + interval * i + subInterval * j, startVecY + screenHeightInUnits * graphRectHeight * 0.5f * mag[start + j] / 2.5f, 0));
                if (j > 0 && mag[max] < mag[start + j]) max = start + j;
            }
            maxIdx[i] = max;
        }
        List<int> idxList = new List<int>();
        for (int i = 0; i < 27; i++)
        {
            int max = maxIdx[i];
            if ((max == 0 || mag[max] > mag[max - 1]) && (max == mag.Length - 1 || mag[max] > mag[max + 1]))
            {
                if (!rec && mag[max] > recognition) rec = true;
                if (type == 2)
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
            else maxIdx[i] = -1;
        }
        if (type == 2 && rec && idxList.Count > 1 && (idxList[0] == setIdx || idxList[1] == setIdx))
        {
            int tone1Temp = maxIdx[idxList[idxList[0] == setIdx ? 0 : 1]];
            int tone2Temp = maxIdx[idxList[idxList[0] == setIdx ? 1 : 0]];
            if(GetCoefficient(tone1Temp, tone2Temp) > 2f)
            {
                tone2 = tone2Temp;
                tone1 = tone1Temp;
            }
        }
        this.mag = mag;
        this.maxIdx = rec ? maxIdx : null;
        lineRenderer.positionCount = vectors.Count;
        lineRenderer.SetPositions(vectors.ToArray());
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

    private int GetPuretone(int overtone, float coefficient)
    {
        return (int)Math.Round((startIdx[0] + overtone) / coefficient) - startIdx[0];
    }

    private int GetFrequency(int tone)
    {
        return (int)Math.Round((float)(startIdx[0] + tone) * Resource.Instance.sampleRate / Resource.Instance.bufferLength);
    }

    private float GetCoefficient(int puretone, int overtone)
    {
        return (float)(startIdx[0] + overtone) / (startIdx[0] + puretone);
    }

    private void Back()
    {
        MicrophoneFFT.Call("stopRecord");
        SceneManager.LoadScene("Track");
    }

    void Update()
    {
        foreach (Touch t in Input.touches)
        {
            if (Screen.height - t.position.y > backBtn.sizeDelta.y && t.position.y / Screen.height > marimbaCam.rect.height)
            {
                float y = (t.position.y - Screen.height * marimbaCam.rect.height) / (Screen.height * graphRectHeight / 5f) - 2.5f;
                if(type == 0) zero = Math.Min(recognition, Math.Max(-2.5f, y));
                else if(type == 1) recognition = Math.Min(2.5f, Math.Max(zero, y));
            }
        }
    }
}
