using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Toast : MonoBehaviour
{
	public static Toast Instance;
	public Text toastText;
	public InputField inputField;
	public Text inputFieldText;
	public Button okBtn;
	public Button cancelBtn;
	private float counter = 0f;
	private float duration;
	private bool isToast = false;
	private RectTransform rt;

	void Awake()
	{
		Instance = this;
	}

	void Start()
	{
		rt = GetComponent<RectTransform>();
		rt.anchoredPosition = Vector2.up * transform.parent.GetComponent<RectTransform>().rect.height * 0.2f;
		rt.sizeDelta = Vector2.up * transform.parent.GetComponent<RectTransform>().rect.height * 0.2f;
		toastText.GetComponent<Text>().resizeTextMaxSize = (int)(rt.rect.height * 0.5f);
		inputFieldText.GetComponent<Text>().fontSize = (int)(rt.rect.height * 0.5f);
		okBtn.GetComponentInChildren<Text>().fontSize = (int)(rt.rect.height * 0.2f);
		cancelBtn.GetComponentInChildren<Text>().fontSize = (int)(rt.rect.height * 0.2f);
		okBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(rt.rect.width * 0.2f, rt.rect.height * 0.5f);
		cancelBtn.GetComponent<RectTransform>().sizeDelta = new Vector2(rt.rect.width * 0.2f, rt.rect.height * 0.5f);
		inputField.GetComponent<RectTransform>().offsetMin = new Vector2(rt.rect.width * 0.2f, rt.rect.height * 0.1f);
		inputField.GetComponent<RectTransform>().offsetMax = new Vector2(-rt.rect.width * 0.2f, -rt.rect.height * 0.1f);
		toastText.GetComponent<RectTransform>().anchoredPosition = new Vector2(rt.rect.width * 0.03f, -rt.rect.height * 0.1f);
	}

	void Update()
	{
		if (isToast)
		{
			if (rt.anchoredPosition.y > 0)
			{
				rt.anchoredPosition = new Vector2(0, rt.anchoredPosition.y - Time.deltaTime * rt.rect.height * 2);
				if (rt.anchoredPosition.y < 0)
				{
					rt.anchoredPosition = Vector2.zero;
				}
			}
			else if (duration > 0)
			{
				counter += Time.deltaTime;
				if (counter >= duration)
				{
					isToast = false;
					rt.anchoredPosition = new Vector2(0, rt.rect.height);
				}
			}
		}
	}

	public void SetButtonText(string okText, string cancelText)
    {
		okBtn.GetComponentInChildren<Text>().text = okText;
		cancelBtn.GetComponentInChildren<Text>().text = cancelText;
	}

	public void Show(string text)
    {
		Show(text, -1, null, null);
    }

	public void Show(string text, UnityAction okAction)
	{
		Show(text, -1, okAction, null);
	}

	public void Show(string text, UnityAction okAction, UnityAction cancelAction)
    {
		Show(text, -1, okAction, cancelAction);
	}

	public void Show(string text, int inputFieldType, UnityAction okAction)
    {
		Show(text, inputFieldType, okAction, null);
	}

	public void Show(string text, int inputFieldType, UnityAction okAction, UnityAction cancelAction)
	{
		bool useButton = okAction != null;
		duration = useButton ? 0f : 1f;
		counter = 0f;
		float toastTextWidth = rt.rect.width * 0.94f;
		inputField.gameObject.SetActive(inputFieldType >= 0);
		if (inputFieldType >= 0)
		{
			InitInputField();
			inputField.contentType = inputFieldType == 0 ? InputField.ContentType.Standard : InputField.ContentType.DecimalNumber;
			toastTextWidth -= rt.rect.width * 0.6f;
		}
		okBtn.gameObject.SetActive(useButton);
		cancelBtn.gameObject.SetActive(useButton);
		if (useButton)
		{
			okBtn.onClick.RemoveAllListeners();
			okBtn.onClick.AddListener(Cancel);
			okBtn.onClick.AddListener(okAction);
			cancelBtn.onClick.RemoveAllListeners();
			cancelBtn.onClick.AddListener(Cancel);
			if(cancelAction != null) cancelBtn.onClick.AddListener(cancelAction);
			toastTextWidth -= rt.rect.width * 0.2f;
		}
		toastText.text = text;
		toastText.GetComponent<RectTransform>().sizeDelta = new Vector2(toastTextWidth, rt.rect.height * 0.8f);
		isToast = true;
		rt.anchoredPosition = new Vector2(0, rt.rect.height);
	}



	public void Cancel()
	{
		isToast = false;
		rt.anchoredPosition = new Vector2(0, rt.rect.height);
	}

	public string GetInputFieldText()
	{
		return inputField.text;
	}

	public void InitInputField()
    {
		inputField.text = string.Empty;
    }
}
