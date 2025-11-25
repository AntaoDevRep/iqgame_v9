using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class EndSceneController : EndSceneElement, IWebRequestCallback, IMyDialogCallback
{
    [Header("Game background music controller")]
    public GameBackgroundMusicManager BackgroundMusicManager;

    private const int REPEAT_UPLOAD_ID = 12134;

    private bool resultUploaded = false;

    // Start is called before the first frame update
    void Start()
    {
        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }

        EndSceneApp.model.LoadGameData();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void LoadAndCheckGameResult()
    {
        this.EndSceneApp.viewPresenter.InitResultUploadingToggles();
        this.EndSceneApp.model.loadJson();
        this.EndSceneApp.model.CheckJson();
        this.EndSceneApp.viewPresenter.SetResultUploadingToggles(this.EndSceneApp.model.ValidationDict);
    }

    public void SendResultsToServer()
    {
        if (resultUploaded)
        {
            MainApp.MyDialogManager.ShowDialog(REPEAT_UPLOAD_ID, "Hinweis", "Sie haben bereits den Upload-Knopf gedrückt. Wollen Sie den Upload-Prozess erneut starten?", "Ja", "Nein", this);
            return;
        }

        uploadData();

    }


    private void uploadData()
    {
        // first check the reachability of the server, then upload test protocol at first, and thereafter the following game data...
        this.EndSceneApp.viewPresenter.InitResultUploadingToggles();
        if (this.EndSceneApp.webRequestManager != null)
        {
            this.EndSceneApp.webRequestManager.CheckIfServerIsReachable();
        }
        resultUploaded = true;
    }


    public void OnRequestFinished(WebRequestType requestType, long responseCode, string error, string downloadText)
    {
        Debug.Log(requestType.ToString() + (responseCode == 200 || responseCode == 201 ? " succeed (200)! " : " failed! Response code: " + responseCode + " error: " + error + " download: " + downloadText));

        this.EndSceneApp.viewPresenter.SetResultUploadingToggleByType(requestType, responseCode, error, downloadText);

        // if the item sent to the server was a test protocol, then check the response. If it was succeed, then upload the following game items
        if (requestType==WebRequestType.UPLOAD_TEST_PROTOCOL && (responseCode == 200|| responseCode == 201))
        {
            if (this.EndSceneApp.webRequestManager != null)
            {
                if (this.EndSceneApp.model.ResultDict != null && this.EndSceneApp.model.ResultDict.Count > 0)
                {
                    // upload study protocol first and then upload others when it is done
                    List<WebRequestType> itemsToUpload = new List<WebRequestType>();
                    itemsToUpload.Add(WebRequestType.UPLOAD_TEST_PROTOCOL);
                    var enumerator = this.EndSceneApp.model.ResultDict.GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        WebRequestType type = this.EndSceneApp.model.GetRequestTypeFromFileName(enumerator.Current.Key);
                        string value = enumerator.Current.Value;
                        bool isValid = this.EndSceneApp.model.ValidationDict[type];

                        if (isValid && type != WebRequestType.UPLOAD_TEST_PROTOCOL)
                        {
                            this.EndSceneApp.webRequestManager.SendRequestToServer(type, UnityWebRequest.kHttpVerbPOST, value);
                            if (!itemsToUpload.Contains(type))
                            {
                                itemsToUpload.Add(type);
                            }
                        }
                    }
                    this.EndSceneApp.viewPresenter.InitResultUploadingToggles(itemsToUpload);
                }
            }
        } else if (requestType == WebRequestType.UPLOAD_TEST_PROTOCOL && responseCode == 409)
        {
            Debug.LogError("EndSceneController:OnRequestFinished -> test protocol has already uploaded to the server, an re-upload is not allowed!!");
        }

    }

    public void OnServerReachable()
    {
        if (this.EndSceneApp.webRequestManager != null)
        {
            if (this.EndSceneApp.model.ResultDict != null && this.EndSceneApp.model.ResultDict.Count > 0)
            {
                // upload study protocol first and then upload others when it is done
                var enumerator = this.EndSceneApp.model.ResultDict.GetEnumerator();
                List<WebRequestType> itemsToUpload = new List<WebRequestType>();
                while (enumerator.MoveNext())
                {
                    WebRequestType type = this.EndSceneApp.model.GetRequestTypeFromFileName(enumerator.Current.Key);
                    string value = enumerator.Current.Value;
                    bool isValid = this.EndSceneApp.model.ValidationDict[type];

                    if (isValid && type==WebRequestType.UPLOAD_TEST_PROTOCOL)
                    {
                        Debug.Log("EndSceneController: OnServerReachable -> server is reachable, now first upload test protocol!!");
                        this.EndSceneApp.webRequestManager.SendRequestToServer(type, UnityWebRequest.kHttpVerbPOST, value);
                        if (!itemsToUpload.Contains(type))
                        {
                            itemsToUpload.Add(type);
                        }
                        break;
                    }
                }
                this.EndSceneApp.viewPresenter.InitResultUploadingToggles(itemsToUpload);
            }
       }
    }

    public void OnServerUnreachable(long responseCode, string error)
    {
        Debug.LogError("IQ-Trial server is not reachable. Response code " + responseCode + " Error: " + error);
        EndSceneApp.viewPresenter.FailedConsoleText.text = "IQ-Trial-Server ist nicht erreichbar. Bitte versuchen Sie es später erneut...";
    }

    public void OnDialogPositiveButtonClicked(int dialogId) { 
    
        if (dialogId == REPEAT_UPLOAD_ID)
        {
            uploadData();

        }
    }

    public void OnDialogNegativeButtonClicked(int dialogId)
    {
        if (dialogId == REPEAT_UPLOAD_ID)
        {

        }
    }
}
