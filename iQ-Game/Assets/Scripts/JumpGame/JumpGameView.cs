using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public partial class JumpGameView : JumpAppElement
{
    public GameObject TutorialViewElement;
    public GameObject GameViewElement;


    public Text LeftForefootPressure;
    public Text RightForefootPressure;
    public Text LeftHeelPressure;
    public Text RightHeelPressure;

    public Text CurrentStatuText;
    public Text TotalPressure;

    public Text ScoreText;
    public Text RestartText;
    public Text CongratulationText;

    public Slider TouchSensibilitySlider;
    public Slider InsoleSensibilitySlider;
    public Slider KeyboardSensibilitySlider;

    public ToggleGroup ConsoleToggleGroup;
    public Toggle[] toggels;
    public GameObject SettingPanel;
    public GameObject ReloadImage;

    public GameObject WelcomeAudio;
    public GameObject CongratulationAudio;
    public GameObject FinishedAudio;
    public GameObject FallToWaterAudio;

    public GameObject DebugWindow;
    public Toggle DebugWindowToggle;

    // Use this for initialization
    void Start () {
        //Debug.Log("JumpGameView Start");
        //this.MainApp = GameObject.FindObjectOfType<MainApplication>();
        //this.JumpApp = GameObject.FindObjectOfType<JumpGameApp>();
        ReloadImage.SetActive(false);
    }

    // Update is called once per frame
    void Update () {
		
	}

    /// <summary>
    /// enable the elements that are related to the tutorials
    /// </summary>
    public void EnableTutorialView()
    {
        TutorialViewElement.SetActive(true);
        GameViewElement.SetActive(false);
    }

    /// <summary>
    /// enable the elements that are related to the game
    /// </summary>
    public void EnableGameView()
    {
        TutorialViewElement.SetActive(false);
        GameViewElement.SetActive(true);
    }


    public void enableWelcomeAudio(bool enable)
    {
        if (WelcomeAudio != null)
        {
            WelcomeAudio.SetActive(enable);
        }
    }

    public void enableCongratulationAudio(bool enable)
    {
        if (CongratulationAudio != null)
        {
            CongratulationAudio.SetActive(enable);
        }
    }

    public void enableFinishedAudio(bool enable)
    {
        if (FinishedAudio != null)
        {
            FinishedAudio.SetActive(enable);
        }
    }

    public void enableFallToWaterAudio(bool enable)
    {
        if (FallToWaterAudio != null)
        {
            FallToWaterAudio.SetActive(enable);
        }
    }

    private void initElements()
    {
        this.toggels = ConsoleToggleGroup.GetComponentsInChildren<Toggle>();
        if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.INSOLE)
        {
            if (toggels.Length == 3)
            {
                toggels[0].isOn = false;
                toggels[1].isOn = true;
                toggels[2].isOn = false;
            }
        }
        else if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.TOUCH)
        {
            if (toggels.Length == 3)
            {
                toggels[0].isOn = true;
                toggels[1].isOn = false;
                toggels[2].isOn = false;
            }
        }
        else if (this.JumpApp.Model.SettingData.GetControlModus() == ControlModus.KEYBOARD_SPACE)
        {
            if (toggels.Length == 3)
            {
                toggels[0].isOn = false;
                toggels[1].isOn = false;
                toggels[2].isOn = true;
            }
        }
    }

    public void ShowInsolePressures(FootAreasInputData footAreasInput)
    {
        if (LeftForefootPressure != null && LeftHeelPressure != null && RightForefootPressure != null && RightHeelPressure != null )
        {
            LeftForefootPressure.text = footAreasInput.LeftFront_InputValue.ToString();
            LeftHeelPressure.text = footAreasInput.LeftBack_InputValue.ToString();
            RightForefootPressure.text = footAreasInput.RightFront_InputValue.ToString();
            RightHeelPressure.text = footAreasInput.RightBack_InputValue.ToString();
        }
    }

    public void ShowCurrentStatu(JumpGameStatus jumpGameStatus)
    {
        if (CurrentStatuText != null)
        {
            CurrentStatuText.text = jumpGameStatus.ToString();
        }
    }

    public void ShowTotalPressure(float pressure)
    {
        TotalPressure.text = pressure.ToString();
    }

    public void EnableReloadImage(string text)
    {
        ReloadImage.SetActive(true);
        ReloadImage.GetComponentInChildren<Text>().text = text;
    }

    public void DisableReloadImge()
    {
        ReloadImage.SetActive(false);
    }

    private IEnumerator wait(int seconds)
    {
        yield return new WaitForSeconds(seconds);
        this.JumpApp.Controller.isPaused = false;
        this.DisableReloadImge();
    }

    public void ChangeScoreText(bool enable, string text)
    {
        if (this.ScoreText != null)
        {
            this.ScoreText.gameObject.SetActive(enable);
            if (enable)
            {
                this.ScoreText.text = text;
            }
        }
    }

    public void ChangeRestartText(bool enable, string text)
    {
        if (this.RestartText != null)
        {
            this.RestartText.gameObject.SetActive(enable);
            if (enable)
            {
                this.RestartText.text = text;
            }
        }
    }

    public void ChangeCongratulationText(bool enable, string text)
    {
        if (this.CongratulationText != null)
        {
            this.CongratulationText.gameObject.SetActive(enable);
            if (enable)
            {
                this.CongratulationText.text = text;
            }
        }
    }

    public void ChangeDebugWindow()
    {
        DebugWindow.SetActive(DebugWindowToggle.isOn);
    }
}

// partical class that contains all the event functions
public partial class JumpGameView : JumpAppElement
{
    public void OnTouchSensibilitySliderValueChanged()
    {
        if (this.TouchSensibilitySlider != null)
        {
            this.TouchSensibilitySlider.GetComponentInChildren<Text>().text = TouchSensibilitySlider.value.ToString();
        }
    }

    public void OnInsoleSensibilitySliderValueChanged()
    {
        if (this.InsoleSensibilitySlider != null)
        {
            this.InsoleSensibilitySlider.GetComponentInChildren<Text>().text = InsoleSensibilitySlider.value.ToString();
        }
    }

    public void OnKeyboardSensibilitySliderValueChanged()
    {
        if (this.KeyboardSensibilitySlider != null)
        {
            this.KeyboardSensibilitySlider.GetComponentInChildren<Text>().text = KeyboardSensibilitySlider.value.ToString();
        }
    }

    public void OnConsoleTouchToggleValueChanged()
    {
        foreach (Toggle toggle in ConsoleToggleGroup.ActiveToggles())
        {
            if (toggle.name.Contains("Touch"))
            {
                this.TouchSensibilitySlider.interactable = true;
                this.InsoleSensibilitySlider.interactable = false;
                this.KeyboardSensibilitySlider.interactable = false;
                this.TouchSensibilitySlider.value = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.TOUCH);
                this.TouchSensibilitySlider.GetComponentInChildren<Text>().text = TouchSensibilitySlider.value.ToString();
            }
            else if (toggle.name.Contains("Insole"))
            {
                this.TouchSensibilitySlider.interactable = false;
                this.InsoleSensibilitySlider.interactable = true;
                this.KeyboardSensibilitySlider.interactable = false;
                this.InsoleSensibilitySlider.value = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.INSOLE);
                this.InsoleSensibilitySlider.GetComponentInChildren<Text>().text = InsoleSensibilitySlider.value.ToString();
            }
            else if (toggle.name.Contains("Keyboard"))
            {
                this.TouchSensibilitySlider.interactable = false;
                this.InsoleSensibilitySlider.interactable = false;
                this.KeyboardSensibilitySlider.interactable = true;
                this.KeyboardSensibilitySlider.value = this.JumpApp.Model.SettingData.GetEnergyCollectionSpeed(ControlModus.KEYBOARD_SPACE);
                this.KeyboardSensibilitySlider.GetComponentInChildren<Text>().text = KeyboardSensibilitySlider.value.ToString();
            }
        }

    }

    public void OnSettingButtonClicked()
    {
        SettingPanel.SetActive(true);
        this.JumpApp.Controller.isPaused = true;
        initElements();
    }

    public void OnCloseSettingButtonClicked()
    {
        SettingPanel.SetActive(false);
        this.EnableReloadImage("Das Spiel wird geladen...");
        StartCoroutine(wait(3));
    }

    /**
     * The setting data will be updated only when user clicks on the "Speichern" button
     * **/
    public void OnSaveSettingButtonClicked()
    {
        saveSetting();
        SettingPanel.SetActive(false);
        this.EnableReloadImage("Das Spiel wird geladen...");
        StartCoroutine(wait(3));
    }

    private void saveSetting()
    {
        foreach (Toggle toggle in ConsoleToggleGroup.ActiveToggles())
        {
            if (toggle.name.Contains("Touch"))
            {
                this.JumpApp.Model.UpdateSetting(ControlModus.TOUCH, this.TouchSensibilitySlider.value);
            }
            else if (toggle.name.Contains("Insole"))
            {
                this.JumpApp.Model.UpdateSetting(ControlModus.INSOLE, this.InsoleSensibilitySlider.value);
            }
            else if (toggle.name.Contains("Keyboard"))
            {
                this.JumpApp.Model.UpdateSetting(ControlModus.KEYBOARD_SPACE, this.KeyboardSensibilitySlider.value);
            }
        }
    }
}