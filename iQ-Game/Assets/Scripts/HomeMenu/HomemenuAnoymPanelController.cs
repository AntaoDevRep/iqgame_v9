using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
 * This script controls the elements in the Anoym Panel
 */
public class HomemenuAnoymPanelController : HomemenuApplicationElement
{
    private const int PROBAND_DATA_NOT_FOUND = 1;
    private const int PROBAND_ID_IS_EMAPTY = 2;

    [Header("GameObjects in the LogginPanel")]
    public GameObject Panel;
    [Header("---------2--------")]
    public Dropdown GameVersionDropDown;
    [Header("---------3--------")]
    public Toggle WithTutorialToggle;
    public Toggle NoTutorialToggle;
    [Header("---------4--------")]
    public Button NextStepButton;

    public string ProbandId;
    public string GivenName;
    public string FamilyName;
    public string Study;
    public string TesterId;
    public bool TutorialEnabled;
    public int GameVersion;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        if (this.HomemenuApp.Model.Gamedatacontainer != null)
        {
            ProbandId = Const.ANONYMOUS_ID + System.DateTime.Now.ToString(Const.TIME_FORMART);
            GivenName = Const.NOT_SET_STRING;
            FamilyName = Const.NOT_SET_STRING;
            Study = Const.NOT_SET_STRING;
            TesterId = Const.NOT_SET_STRING;
            TutorialEnabled = this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial();
            GameVersion = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber();
        }
        AddEventsToToggles();
    }

    /********************************************/
    /***   Functions to change the view UIs   ***/
    /********************************************/
    // a method to programmly add event listener to toggles in a Toggle group
    // in this way, the repeated event of unchecking the toggle will be ignored properly
    private void AddEventsToToggles()
    {
        if (WithTutorialToggle != null && NoTutorialToggle != null)
        {
            if (TutorialEnabled)
            {
                WithTutorialToggle.isOn = true;
            }
            else
            {
                NoTutorialToggle.isOn = true;
            }

            WithTutorialToggle.onValueChanged.AddListener((bool on) => {
                if (on)
                {
                    TutorialEnabled = true;
                    Debug.Log(" enable ");
                }
                else
                {
                    Debug.Log("ignore");
                }
            });
            NoTutorialToggle.onValueChanged.AddListener((bool on) => {
                if (on)
                {
                    TutorialEnabled = false;
                    Debug.Log(" enable ");
                }
                else
                {
                    Debug.Log("ignore");
                }
            });
        }

    }


    /********************************************/
    /*****     Event handler of view UIs    *****/
    /********************************************/
    // a event handler when the user changes the version of game with "VersionDropDown" 
    public void OnGameVersionDropDownChanged()
    {
        if (GameVersionDropDown != null)
        {
            GameVersion = GameVersionDropDown.value + 1;
        }
    }

    // a event handler when the user clicks on the "Weiter" button
    public void OnNextStepButtonClicked()
    {
        Debug.Log("user clickes the next step button...");
        HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, FamilyName, GivenName, Study, TesterId, GameVersion, TutorialEnabled);
        HomemenuApp.View.EnablePanel(HomemenuView.SECOND_PANEL);
    }

    /// <summary>
    /// event handler of the go to gait analysis button
    /// </summary>
    public void OnStartGaitAnalysisButtonClicked()
    {
        Debug.Log("user clickes the next step button...");
        HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, FamilyName, GivenName, Study, TesterId, GameVersion, TutorialEnabled);
        HomemenuApp.Model.saveTesterData();
        MainApp.MyMenuManager.NextScene = Scenes.GAIT;
        MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
    }

}
