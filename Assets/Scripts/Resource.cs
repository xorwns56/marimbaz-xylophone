using System.Collections.Generic;
using UnityEngine;
using PlayerPrefs = PreviewLabs.PlayerPrefs;

public class Resource : MonoBehaviour
{
    public enum GameMode
    {
        Editor,
        Game,
        Setting
    }
    public Color[] colors;
    public AudioClip[] audioClips;
    public int sampleRate;
    public int bufferLength;
    public float G;
    public float zero;
    public float recognition;
    public float coefficient;
    [HideInInspector]
    public int trackIdx;
    [HideInInspector]
    public GameMode gameMode;
    [HideInInspector]
    public List<TrackClass> trackList;
    public static Resource Instance;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        trackList = new List<TrackClass>
        {
            new TrackClass("Twinkle Twinkle Little Star", 1, "E6E6L6L6N6N6LcJ6J6I6I6G6G6EcL6L6J6J6I6I6GcL6L6J6J6I6I6GcE6E6L6L6N6N6LcJ6J6I6I6G6G6E"),
            new TrackClass("Silent Night", 1, "L9N3L6I12L9N3L6I12ScS6P12QcQ6L12NcN6Q9P3N6L9N3L6I12NcN6Q9P3N6L9N3L6I12ScS6V9S3P6Q12U12Q6L6I6L9J3G6E"),
            new TrackClass("Oh My Darling, Clementine", 1, "L6L3L9G9P6P3P9L9L6P3S9S9Q6P3N12N6P3Q9Q9P6N3P9L9L6P3N9G9K6N3L12L6L3L9G9P6P3P9L9L6P3S9S9Q6P3N12N6P3Q9Q9P6N3P9L9L6P3N9G9K6N3L"),
            new TrackClass("Jingle Bells", 1, "E3N3L3J3EcE3N3L3J3GcG3O3N3L3IcQ3Q3O3L3N6J6E3N3L3J3EcE3N3L3J3GcG3O3N3L3Q4Q1Q3Q3S3Q3O3L3JcN3N3N6N3N3N6N3Q3J4L1NcO3O3O4O1O3N3N3N3N3L3L3J3L6Q6N3N3N6N3N3N6N3Q3J4L1NcO3O3O4O1O3N3N3N3Q3Q3O3L3J"),
            new TrackClass("My Grandfather's Clock", 1, "L6Q6P3Q3S6Q3S3U6V3U3N6S3S3Q6Q3Q3P6N3P3Q12L6Q6P3Q3S6Q3S3U6V3U3N6S3S3Q6Q3Q3P6N3P3Q12Q3U3X6U3S3Q6P3Q3S3Q3P3N3L6Q3U3X6U3S3Q6P3Q3S12L6QcScU3U3V3U3N6S3S3Q6Q3Q3P6N3P3Q12L3L3Q6L3L3N3N3L6I6L6I6L6Q6L3L3N3N3L6I6L6I6L6QcScU3U3V3U3N6S3S3Q6Q3Q3P6N3P3Q")
        };
        string trackListStr = PlayerPrefs.GetString("$");
        if (!string.IsNullOrEmpty(trackListStr) && trackListStr.Length > 2)
        {
            string[] trackNames = trackListStr.Substring(1, trackListStr.Length - 2).Split('$');
            for (int i = 0; i < trackNames.Length; i++)
            {
                trackList.Add(new TrackClass(trackNames[i], 0, PlayerPrefs.GetString(trackNames[i]) ?? string.Empty));
            }
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool CharIsPitch(char c)
    {
        return '@' <= c && c <= 'Z';
    }

    public bool CharIsHex(char c)
    {
        return ('0' <= c && c <= '9') || ('a' <= c && c <= 'f');
    }

    public int HexCharToInt(char c)
    {
        return '0' <= c && c <= '9' ? (c - '0') : (c - 'a' + 10);
    }

    public int PitchCharToInt(char c)
    {
        return c - '@';
    }

    private string[] english =
    {
        "G",
        "G#",
        "A",
        "A#",
        "B",
        "C",
        "C#",
        "D",
        "D#",
        "E",
        "F",
        "F#",
        "OK", //12
        "CANCEL", //13
        "Title:", //14
        "The data on the clipboard is not valid. Please check again.", //15
        "Do you want to import [{0}] from clipboard?", //16
        "[{0}] has been copied to clipboard.", //17
        "Are you sure you want to delete all current jobs?", //18
        "Touch", //19
        "MIC", //20
        "START", //21
        "Enable", //22
        "Disable", //23
        "Pitch Display In Game", //24
        "Are you sure you want to delete [{0}]?", //25
        "(The advertisement will be displayed)", //26
        "[{0}] added successfully.", //27
        "There are no advertisements available.", //28
        "Please try again later.", //29
        "Microphone permission is required to use Sound Recognition.", //30
        "Mission complete", //31
        "Advanced Settings", //32
        "All sounds above the ZERO are recognized as musical instrument sounds.", //33
        "A musical instrument is considered to be played when there is a sound above the REC.", //34
        "An OVERTONE is any frequency greater than the fundamental frequency of a sound. To set the ratio of OVERTONE to the fundamental frequency, Play the {0}({1}) and press OK. (Current setting value : {2})", //35
        "Are you sure you want to restore the default settings?" //36
    };
    private string[] korean =
    {
        "솔",
        "솔#",
        "라",
        "라#",
        "시",
        "도",
        "도#",
        "레",
        "레#",
        "미",
        "파",
        "파#",
        "확인", //12
        "취소", //13
        "제목:", //14
        "클립보드에 잘못된 형식의 데이터가 있습니다. 다시 확인해주세요.", //15
        "클립보드에서 [{0}]을(를) 불러오시겠습니까?", //16
        "[{0}]이(가) 클립보드에 복사되었습니다.", //17
        "현재 작업을 모두 삭제하시겠습니까?", //18
        "터치", //19
        "마이크", //20
        "시작하기", //21
        "활성화", //22
        "비활성화", //23
        "게임 내 음계 표시", //24
        "[{0}]을(를) 삭제하시겠습니까?", //25
        "(광고가 표시됩니다)", //26
        "[{0}]이(가) 추가되었습니다.", //27
        "이용 가능한 광고가 없습니다.", //28  -------21.5.10일 부터 사용하지않음
        "잠시 후에 다시 시도해주십시오.", //29 -------21.5.10일 부터 사용하지않음
        "사운드 인식을 사용하려면 마이크 권한이 필요합니다.",//30
        "임무 완료", //31
        "고급 설정", //32
        "ZERO 이상의 모든 소리는 악기 소리로 인식됩니다.", //33
        "REC 이상의 소리가 있어야 악기를 연주하는 것으로 간주합니다.", //34
        "OVERTONE은 소리의 기본 주파수보다 큰 주파수를 말합니다. 기본 주파수에 대한 OVERTONE의 비율을 설정하려면 {0}({1})을(를) 치고 확인을 누르세요. (현재 설정 값 : {2})", //35
        "기본 설정을 복원하시겠습니까?" //36
    };

    public string GetGameScript(int index)
    {
        return Application.systemLanguage == SystemLanguage.Korean ? korean[index] : english[index];
    }

    public string GetSettingData(int index)
    {
        return PlayerPrefs.GetString(string.Concat("$s", index.ToString())) ?? string.Empty;
    }

    public void SetSettingData(int index, string data)
    {
        PlayerPrefs.SetString(string.Concat("$s", index.ToString()), data);
        PlayerPrefs.Flush();
    }
    public string GetEditorData()
    {
        return PlayerPrefs.GetString("$e") ?? string.Empty;
    }

    public void SetEditorData(string data)
    {
        PlayerPrefs.SetString("$e", data);
        PlayerPrefs.Flush();
    }

    public string AddTrack(string name, string value)
    {
        if (PlayerPrefs.HasKey(name))
        {
            int i = 1;
            string newName;
            do
            {
                newName = string.Format("{0}({1})", name, i++);
            } while (PlayerPrefs.HasKey(newName));
            name = newName;
        }
        if (PlayerPrefs.HasKey("$")) PlayerPrefs.SetString("$", string.Concat(PlayerPrefs.GetString("$"), name, "$"));
        else PlayerPrefs.SetString("$", string.Concat("$", name, "$"));
        PlayerPrefs.SetString(name, value);
        PlayerPrefs.Flush();
        trackList.Add(new TrackClass(name, 0, value));
        return name;
    }

    public void DeleteTrack(string name)
    {
        if (PlayerPrefs.HasKey(name)) PlayerPrefs.DeleteKey(name);
        string trackListStr = PlayerPrefs.GetString("$");
        int idx = trackListStr.IndexOf(string.Concat("$", name, "$"));
        if (idx >= 0) PlayerPrefs.SetString("$", trackListStr.Remove(idx + 1, name.Length + 1));
        PlayerPrefs.Flush();
        TrackClass track = trackList.Find(t => t.title == name && t.isDefault == 0);
        if(track != null) trackList.Remove(track);
    }

    public string TrackValidationCheck(string s)
    {
        int idx = s.IndexOf("$");
        if (idx < 0) return null;
        string name = s.Substring(0, s.IndexOf("$"));
        if (string.IsNullOrWhiteSpace(name)) return null;
        s = s.Substring(idx + 1);
        int pitchCount = 0;
        for (int i = 0; i < s.Length; i++)
        {
            bool isHex = CharIsHex(s[i]);
            bool isPitch = CharIsPitch(s[i]);
            if (!isHex && !isPitch) return null;
            else if (isPitch)
            {
                pitchCount++;
                if (pitchCount > 2) return null;
            }
            else if (isHex) pitchCount = 0;
        }
        return name;
    }
}
