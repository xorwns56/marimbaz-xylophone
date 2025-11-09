using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Android;

public class Track : MonoBehaviour
{
    public RectTransform touch;
    public RectTransform mic;
    public RectTransform setting_pitchDisplay;
    public RectTransform setting_gameSetting;
    public RectTransform addBtn;
    public Transform shiny;
    private bool onPermissionCheck;

    void Start()
    {
        InfiniteScrollingCustomListView.Instance.List = Resource.Instance.trackList;
        InfiniteScrollingCustomListView.Instance.Index = Resource.Instance.trackIdx;
        Toast.Instance.SetButtonText(Resource.Instance.GetGameScript(12), Resource.Instance.GetGameScript(13));
        touch.GetComponentInChildren<Text>().text = Resource.Instance.GetGameScript(19);
        mic.GetComponentInChildren<Text>().text = Resource.Instance.GetGameScript(20);
        SetMicrophoneEnabled(string.IsNullOrEmpty(Resource.Instance.GetSettingData(0)));
        setting_pitchDisplay.GetChild(0).GetComponent<Text>().text = Resource.Instance.GetGameScript(24);
        SetPitchTextEnabledInGame(string.IsNullOrEmpty(Resource.Instance.GetSettingData(1)));
        setting_gameSetting.GetChild(0).GetComponent<Text>().text = string.Concat(Resource.Instance.GetGameScript(20), " ", Resource.Instance.GetGameScript(32));
        setting_gameSetting.GetChild(1).GetComponentInChildren<Text>().text = Resource.Instance.GetGameScript(21);
        shiny.position = new Vector3(Camera.main.orthographicSize * Screen.width / Screen.height - 0.4f, 0.4f - Camera.main.orthographicSize, 0);
        shiny.localScale = Vector3.one * 0.8f;
    }

    private void Update()
    {
        Ad.RewardedAdState rewardedAdState = Ad.Instance.GetRewardedAdState();
        shiny.gameObject.SetActive(rewardedAdState == Ad.RewardedAdState.Loaded);
        Animation anim = addBtn.GetComponent<Animation>();
        if (rewardedAdState == Ad.RewardedAdState.Loading)
        {
            if (!anim.isPlaying) anim.Play();
        }
        else
        {
            if (anim.isPlaying) anim.Stop();
            addBtn.GetComponent<Image>().color = rewardedAdState == Ad.RewardedAdState.Loaded ? Color.white : new Color(1, 1, 1, 0.5f);
        }
    }

    public void Back()
    {
        Application.Quit();
    }

    public void AskDelete(int i)
    {
        if (i < Resource.Instance.trackList.Count)
        {
            string trackTitle = Resource.Instance.trackList[i].title;
            Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(25), trackTitle), () => Resource.Instance.DeleteTrack(trackTitle));
        }
    }

    public void AskReadFromClipboard()
    {
        string clipboard = UniClipboard.GetText().Trim();
        string trackTitle = Resource.Instance.TrackValidationCheck(clipboard);
        if (trackTitle == null) Toast.Instance.Show(Resource.Instance.GetGameScript(15));
        else Toast.Instance.Show(string.Concat(string.Format(Resource.Instance.GetGameScript(16), trackTitle), " ", Resource.Instance.GetGameScript(26)), () => ReadFromClipboard(trackTitle, clipboard.Substring(trackTitle.Length + 1)));
    }

    private void ReadFromClipboard(string trackTitle, string trackData)
    {
        Ad.Instance.ShowRewardedAd(() =>
        {
            trackTitle = Resource.Instance.AddTrack(trackTitle, trackData);
            InfiniteScrollingCustomListView.Instance.Index = InfiniteScrollingCustomListView.Instance.List.Count - 1;
            Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(27), trackTitle));
        });
    }

    public void WriteToClipboard(int i)
    {
        if (i < Resource.Instance.trackList.Count)
        {
            TrackClass track = Resource.Instance.trackList[i];
            UniClipboard.SetText(string.Concat(track.title, "$", track.data));
            Toast.Instance.Show(string.Format(Resource.Instance.GetGameScript(17), track.title));
        }
    }

    public void TogglePitchTextEnabledInGame()
    {
        SetPitchTextEnabledInGame(!string.IsNullOrEmpty(Resource.Instance.GetSettingData(1)));
    }

    public void SetPitchTextEnabledInGame(bool isPitchTextEnabledInGame)
    {
        Resource.Instance.SetSettingData(1, isPitchTextEnabledInGame ? string.Empty : "X");
        setting_pitchDisplay.GetChild(1).GetComponentInChildren<Text>().color = isPitchTextEnabledInGame ? Color.white : new Color(1, 1, 1, 0.3f);
        setting_pitchDisplay.GetChild(1).GetComponentInChildren<Text>().text = Resource.Instance.GetGameScript(isPitchTextEnabledInGame ? 22 : 23);
    }

    public void SetMicrophoneEnabled(bool isMicrophoneEnabled)
    {
        Resource.Instance.SetSettingData(0, isMicrophoneEnabled ? string.Empty : "X");
        Color micCol = isMicrophoneEnabled ? Color.white : new Color(1, 1, 1, 0.3f);
        Color touchCol = isMicrophoneEnabled ? new Color(1, 1, 1, 0.3f) : Color.white;
        mic.GetComponentInChildren<Text>().color = micCol;
        mic.GetComponentInChildren<Image>().color = micCol;
        touch.GetComponentInChildren<Text>().color = touchCol;
        touch.GetComponentInChildren<Image>().color = touchCol;
    }

    public void Editor()
    {
        Resource.Instance.gameMode = Resource.GameMode.Editor;
        SceneManager.LoadScene("Game");
    }

    public void MICAdvancedSetting()
    {
        if (!onPermissionCheck) StartCoroutine(PermissionCheckCoroutine(() =>
        {
            Resource.Instance.gameMode = Resource.GameMode.Setting;
            SceneManager.LoadScene("Game");
        }));
    }

    public void Play(int i)
    {
        if (i < Resource.Instance.trackList.Count)
        {
            if (string.IsNullOrEmpty(Resource.Instance.GetSettingData(0)))
            {
                if (!onPermissionCheck) StartCoroutine(PermissionCheckCoroutine(() =>
                {
                    Resource.Instance.gameMode = Resource.GameMode.Game;
                    Resource.Instance.trackIdx = i;
                    SceneManager.LoadScene("Game");
                }));
            }
            else
            {
                Resource.Instance.gameMode = Resource.GameMode.Game;
                Resource.Instance.trackIdx = i;
                SceneManager.LoadScene("Game");
            }
        }
    }

    IEnumerator PermissionCheckCoroutine(UnityAction action)
    {
        onPermissionCheck = true;
        yield return new WaitForEndOfFrame();
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
            yield return new WaitForSeconds(0.2f);
            yield return new WaitUntil(() => Application.isFocused == true);
            if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
            {
                Toast.Instance.Show(Resource.Instance.GetGameScript(30),
                    () =>
                    {
                        AndroidJavaClass unityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                        AndroidJavaObject currentActivityObject = unityClass.GetStatic<AndroidJavaObject>("currentActivity");
                        string packageName = currentActivityObject.Call<string>("getPackageName");
                        AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri");
                        AndroidJavaObject uriObject = uriClass.CallStatic<AndroidJavaObject>("fromParts", "package", packageName, null);
                        AndroidJavaObject intentObject = new AndroidJavaObject("android.content.Intent", "android.settings.APPLICATION_DETAILS_SETTINGS", uriObject);
                        intentObject.Call<AndroidJavaObject>("addCategory", "android.intent.category.DEFAULT");
                        intentObject.Call<AndroidJavaObject>("setFlags", 0x10000000);
                        currentActivityObject.Call("startActivity", intentObject);
                        onPermissionCheck = false;
                    },
                    () => { onPermissionCheck = false; }
                );
                yield break;
            }
        }
        action();
        onPermissionCheck = false;
    }
}
