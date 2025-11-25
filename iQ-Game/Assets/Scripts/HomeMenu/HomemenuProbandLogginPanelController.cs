using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/**
 * This script controls the elements in the Proband LogginPanel
 */
public class HomemenuProbandLogginPanelController : HomemenuApplicationElement, IWebRequestCallback, IMyDialogCallback, ScrollListViewCallback
{
    private const int PROBAND_DATA_NOT_FOUND = 1;
    private const int PROBAND_ID_IS_EMAPTY = 2;

    [Header("GameObjects in the LogginPanel")]
    public GameObject Panel;
    [Header("---------1--------")]
    public InputField ProbandIdInputField;
    public Button ProbandLogginButton;
    public Text ProbandServerIDText;
    public Text StudyNameText;
    public Text CreatedOnText;
    public Text GroupText;
    public GameObject SuccedCheckMark;
    [Header("---------2--------")]
    public Dropdown GameVersionDropDown;
    [Header("---------3--------")]
    public Toggle WithTutorialToggle;
    public Toggle NoTutorialToggle;
    [Header("---------4--------")]
    public Button NextStepButton;
    [Header("Patient Data")]
    public string ProbandId;
    public string ProbandServerId;
    public string ProbandStudyName;
    public string CreatedOnDate;
    public string ProbandStudyGroup;
    //public string Study;
    //public string TesterId;
    public bool TutorialEnabled;
    public int GameVersion;
    [Header("Flag value to track whether the user has clicked on Proband Einloggen button")]
    public bool ProbandLoggedIn;
    [Header("Controller of the list view that shows the registered proband ids")]
    public ScrollListViewController ProbandsListViewController;
    public List<string> pseudonyms;
    public List<string> probandIds;
    // Start is called before the first frame update
    void Start()
    {
        AddEventsToToggles();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        probandIds = new List<string>();
        SuccedCheckMark.SetActive(false);
        if (this.HomemenuApp.Model.Gamedatacontainer != null)
        {
            ProbandId = Const.NOT_SET_STRING;
            ProbandServerId = Const.NOT_SET_STRING;
            ProbandStudyName = Const.NOT_SET_STRING;
            CreatedOnDate = Const.NOT_SET_STRING;

            //GivenName = Const.NOT_SET_STRING;
            //FamilyName = Const.NOT_SET_STRING;
            //Study = Const.NOT_SET_STRING;
            //TesterId = Const.NOT_SET_STRING;
            TutorialEnabled = this.HomemenuApp.Model.Gamedatacontainer.GameData.getWithTutorial();
            GameVersion = this.HomemenuApp.Model.Gamedatacontainer.GameData.getGameLevelNumber();
            ProbandLoggedIn = false;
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

    // a method to display the load proband data that is received from the server
    private void showLoadedProbandData()
    {
        this.ProbandIdInputField.text = ProbandId;
        this.ProbandServerIDText.text = ProbandServerId;
        this.StudyNameText.text = ProbandStudyName;
        this.CreatedOnText.text = CreatedOnDate;
        this.GroupText.text = ProbandStudyGroup;
        //ProbandServerIDText.text = GivenName;
        //StudyNameText.text = FamilyName;
        //CreatedOnText.text = HomemenuApp.Model.studyName;
        //CreatedByText.text = TesterId;
    }

    // a sub method that will be called if the web request to load the proband data is finished
    private void onLoadProbandsListFromServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            ProbandLoggedIn = true;
            Debug.Log("succeed to get probands list by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                //jSONObject = jSONObject.GetField("data");
                bool probandFound = false;
                if (jSONObject.IsArray)
                {
                    probandIds = new List<string>();
                    pseudonyms = new List<string>();
                    for (int i = 0; i < jSONObject.list.Count; i++)
                    {
                        JSONObject proband = jSONObject.list[i];
                        if (proband.HasField("pseudonym"))
                        {
                            String pseudonym = proband.GetField("pseudonym").str;
                            pseudonyms.Add(pseudonym);
                            if (proband.HasField("_id"))
                            {
                                JSONObject id = proband.GetField("_id");
                                if (id.IsString)
                                {
                                    probandIds.Add(id.str);
                                }
                                else if (id.IsNumber)
                                {
                                    probandIds.Add(id.n.ToString());
                                }
                            }
                        }
                    }
                    if (ProbandsListViewController != null)
                    {
                        ProbandsListViewController.RemoveAllData();
                        ProbandsListViewController.SetListView(true);
                        ProbandsListViewController.SetCallback(this);
                        ProbandsListViewController.SetListData(pseudonyms);
                        ProbandsListViewController.ShowDataOnList();
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }

        }
        else
        {
            Debug.Log("failed to load data from server with proband id: " + downloadText);
            //show dialog to notice user
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe", "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);
        }
    }

    private void onProbandSelected(int pos)
    {
        if (pos >= probandIds.Count)
        {
            Debug.LogError("wrong selected item position from the proband list view... ");
        }
        else if (pseudonyms.Count != probandIds.Count)
        {
            Debug.LogError("wrong count of downloaded pseudonyms or probandIds from the server.. ");
        }
        else
        {
            string id = probandIds[pos];
            string probandId = pseudonyms[pos];
            string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
            //this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(id);
            this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(studyId, probandId);
        }

        if (ProbandsListViewController != null)
        {
            ProbandsListViewController.SetListView(false);
        }
    }
    // a sub method that will be called if the web request to load the proband data is finished
    private void onLoadProbandDataFromServerFinished(long responseCode, string error, string downloadText)
    {
        if (responseCode == Const.SUCCESS || responseCode == Const.SUCCESS_CREATE)
        {
            ProbandLoggedIn = true;
            Debug.Log("succeed to get proband data by id: " + downloadText);
            try
            {
                JSONObject jSONObject = new JSONObject(downloadText);
                //jSONObject = jSONObject.GetField("data");

                if (this.HomemenuApp.Model.Gamedatacontainer != null)
                {
                    if (jSONObject.HasField("pseudonym"))
                    {
                        JSONObject id = jSONObject.GetField("pseudonym");
                        if (id.IsString)
                        {
                            this.ProbandId = id.str;
                        }
                        else if (id.IsNumber)
                        {
                            this.ProbandId = id.n.ToString();
                        }
                    }
                    if (jSONObject.HasField("studyId"))
                    {
                        this.ProbandStudyName = jSONObject.GetField("studyId").str;
                    }
                    if (jSONObject.HasField("group"))
                    {
                        this.ProbandStudyGroup = jSONObject.GetField("group").str;
                    }
                    if (jSONObject.HasField("registrationDate"))
                    {
                        this.CreatedOnDate = jSONObject.GetField("registrationDate").str;
                    }
                    if (jSONObject.HasField("_id"))
                    {
                        this.ProbandServerId = jSONObject.GetField("_id").str;
                    }

                    showLoadedProbandData();
                    SuccedCheckMark.SetActive(true);
                }
            }
            catch (Exception e)
            {
                Debug.Log("Unable to parse the web response to a instance of the Game.ServerUserData");
            }

        }
        else
        {
            Debug.Log("failed to load data from server with proband id: " + downloadText);
            //show dialog to notice user
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_DATA_NOT_FOUND, "Fehleingabe", "Die Probandendaten mit der angegebenen ID sind auf dem Server nicht verfügbar.", "Ok", "", this);
        }
    }


    /********************************************/
    /*****     Event handler of view UIs    *****/
    /********************************************/

    // an event handler when the user clicked on "Probandenliste" to request all registered probands from the server
    public void OnGetProbandIdsButtonClicked()
    {
        // load data from IQ-Trial server...
        if (this.HomemenuApp.WebRequestManager == null)
        {
            Debug.LogError("webRequestManager is null...");
            return;
        }
        if (this.HomemenuApp.Model.Gamedatacontainer == null)
        {
            Debug.LogError("Gamedatacontainer is null...");
            return;
        }
        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
        this.HomemenuApp.WebRequestManager.GetProbandsListFromServer(studyId);
        SuccedCheckMark.SetActive(false);
        this.ProbandIdInputField.text = "";
    }


    // a event handler when the user clicks on the "Proband Einloggen" button
    public void OnProbandLogginButtonClicked()
    {
        string inputedProbandId = this.ProbandIdInputField.text;
        if (inputedProbandId == "" || inputedProbandId == null)
        {
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte geben Sie eine gültige Probanden-ID an.", "Ok", "", this);
            return;
        }

        // load data from IQ-Trial server...
        if (this.HomemenuApp.WebRequestManager == null)
        {
            Debug.LogError("webRequestManager is null...");
            return;
        }

        if (this.HomemenuApp.Model.Gamedatacontainer == null)
        {
            Debug.LogError("Gamedatacontainer is null...");
            return;
        }
        this.ProbandId = inputedProbandId;

        if (HomemenuApp.Model.offlineModusActivated)
        {
            ProbandLoggedIn = true;
            SuccedCheckMark.SetActive(true);
            return;
        }

        this.HomemenuApp.WebRequestManager.SetWebRequestCallback(this);
        string studyId = this.HomemenuApp.Model.Gamedatacontainer.Userdata.Study;
        this.HomemenuApp.WebRequestManager.GetProbandDataFromServer(studyId, this.ProbandId);
        //this.HomemenuApp.WebRequestManager.GetProbandsListFromServer();
        SuccedCheckMark.SetActive(false);
    }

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
        if (ProbandLoggedIn)
        {
            Debug.Log("user clickes the next step button...");
            HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, "FamilyName", "GivenName", ProbandStudyName, HomemenuApp.Model.testerUserId, GameVersion, TutorialEnabled);
            HomemenuApp.View.EnablePanel(HomemenuView.SECOND_PANEL);
        }
        else
        {
            Debug.Log("user has to loggin firstly...");
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte loggen Sie sich zunächst mit Ihrer Probanden-ID an.", "Ok", "", this);
        }
    }


    /// <summary>
    /// event handler of the go to gait analysis button
    /// </summary>
    public void OnStartGaitAnalysisButtonClicked()
    {
        if (ProbandLoggedIn)
        {
            Debug.Log("user clickes the next step button...");
            HomemenuApp.Model.SaveUserInputsToGameDataContainer(ProbandId, "FamilyName", "GivenName", ProbandStudyName, HomemenuApp.Model.testerUserId, GameVersion, TutorialEnabled);
            HomemenuApp.Model.saveTesterData();
            MainApp.MyMenuManager.NextScene = Scenes.GAIT;
            MainApp.MyMenuManager.OnLoadNextSceneButtonClicked();
        }
        else
        {
            Debug.Log("user has to loggin firstly...");
            this.HomemenuApp.Dialog.ShowDialog(PROBAND_ID_IS_EMAPTY, "Fehleingabe", "Bitte loggen Sie sich zunächst mit Ihrer Probanden-ID an.", "Ok", "", this);
        }
    }

    /********************************************/
    /**** Callbacks of web requests/ dialog  ****/
    /********************************************/
    // callbacks of the web request
    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        if (requestType == WebRequestType.GET_PROBANDS_LIST)
        {
            onLoadProbandsListFromServerFinished(responseCode, error, downloadText);
        }
        else if (requestType == WebRequestType.GET_PROBAND_DATA)
        {
            onLoadProbandDataFromServerFinished(responseCode, error, downloadText);
        }
        else
        {
            Debug.LogError("Wrong call back was set to the " + this.name);
        }
    }

    public void OnServerReachable()
    {

    }

    public void OnServerUnreachable(long responseCode, string error)
    {

    }

    // callbacks of the dialog manager
    public void OnDialogPositiveButtonClicked(int dialogId)
    {
        if (dialogId == PROBAND_DATA_NOT_FOUND)
        {
            // write the next step ...
        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == PROBAND_DATA_NOT_FOUND)
        {
            // write the next step ...
        }
    }

    // call back of the proband ids list view
    public void onButtonClicked(int position)
    {
        onProbandSelected(position);

    }
}
