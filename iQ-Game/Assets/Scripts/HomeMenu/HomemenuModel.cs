using System;
using UnityEngine;

public class HomemenuModel : HomemenuApplicationElement
{
    public MainGameDataContainer Gamedatacontainer = null;
    public IqTrialUserRole IqTrialUserRole = IqTrialUserRole.TESTER;

    [Header("A flag whether the offline modus is activated or not")]
    public bool offlineModusActivated = false;

    [Header("A number that indicating the menu step")]
    public int HomemenuStep = 0;

    [Header("A number that indicating the total number of steps")]
    public int HomemenuStepsTotalNum = 5;

    [Header("A boolen that indicating whether the IQ Trial is reachable or not")]
    public bool ServerReachable = false;

    [Header("User ID of the tester")]
    public string testerUserId;

    [Header("Study ID of the tester")]
    public string studyId;
    public string studyName;

    //public Game.PlayerData Userdata = new Game.PlayerData("Init", "Init", "Init", "Init", "Init");
    // Use this for initialization
    void Start()
    {
        // recheck the instance of the PressuresManager
        if (!MainApp.PressuresManagerInitialized())
        {
            return;
        }
        startModel();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void startModel()
    {
        try
        {
            Gamedatacontainer = GameObject.Find("Donotdestroy").GetComponentInChildren<MainGameDataContainer>();
        }
        catch (Exception ex)
        {
            //Debug.Log(ex);
        }
    }


    public void SaveUserInputsToGameDataContainer(string probandId, string familyName, string givenName, string study, string testerId, int gameVersion, bool tutorial)
    {
        if (Gamedatacontainer != null)
        {
            Gamedatacontainer.Userdata = new Game.PlayerData(probandId, familyName, givenName, study, testerUserId);
            Gamedatacontainer.GameData.setGameLevel(gameVersion); // the first option is 0
            Gamedatacontainer.GameData.setWithTutorial(tutorial);
            Gamedatacontainer.initTestOrderList(gameVersion);

            if (probandId == null || probandId == "")
            {
                Debug.Log("invalid Patient ID !");
            }
            else
            {
                try
                {

                    String insole1_mac = Gamedatacontainer.firstInsoleMac;
                    String insole2_mac = Gamedatacontainer.secondInsoleMac;

                    // search for related calibration data 
                    string fileName = "/" + probandId + ".xml";
                    var path1 = System.IO.Path.Combine(Application.persistentDataPath, "UserCalibrationData");
                    CalibrationDataSet loadedCalibrationData = XmlIO.LoadFromPath<CalibrationDataSet>(path1 + fileName);
                    if (loadedCalibrationData == null)
                    {
                        Debug.Log("no calibration data belongs to " + probandId);
                        Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
                    }
                    else
                    {
                        if ((loadedCalibrationData.firstInsoleMac == insole1_mac && loadedCalibrationData.secondInsoleMac == insole2_mac)
                            || (loadedCalibrationData.firstInsoleMac == insole2_mac && loadedCalibrationData.secondInsoleMac == insole1_mac))
                        {
                            Gamedatacontainer.GameData.setCalibrationDataAvailable(true);
                            Gamedatacontainer.CalibrationDataSet = loadedCalibrationData;
                            Debug.Log("found a matched calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with insoles:  " + insole1_mac + "  " + insole2_mac);
                        }
                        else
                        {
                            Gamedatacontainer.GameData.setCalibrationDataAvailable(false);
                            Debug.Log("found a calibration data from " + loadedCalibrationData.sUserID + " on " + loadedCalibrationData.date + " with DIFFERENT paired insoles:  " + loadedCalibrationData.firstInsoleID + "  " + loadedCalibrationData.secondInsoleID);
                            Debug.Log("the current paired insoles are  " + insole1_mac + "  " + insole2_mac);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log(ex);
                }
            }

        }
    }


    public void saveTesterData()
    {
        saveTestData();
        saveUserData();
    }

    private void saveTestData()
    {
        try
        {
            if (Gamedatacontainer == null)
            {
                //Debug.LogError("Gamedatacontainer is null during saving tester data in the Main Menü");
            }
            else
            {
                String testId = Gamedatacontainer.Userdata.TestId;
                String playerId = Gamedatacontainer.Userdata.ProbandId;
                String loginDate = Gamedatacontainer.Userdata.LogininTime;
                String device = Gamedatacontainer.Userdata.TestDeviceId;


                String insole1_id = Gamedatacontainer.firstInsoleName;
                String insole2_id = Gamedatacontainer.secondInsoleName;

                String insole1_mac = Gamedatacontainer.firstInsoleMac;
                String insole2_mac = Gamedatacontainer.secondInsoleMac;

                String version = Gamedatacontainer.GameData.getGameLevel().ToString();
                String withTutorial = Gamedatacontainer.GameData.getWithTutorial() ? ("mit") : ("ohne");

                System.Text.StringBuilder sb = new System.Text.StringBuilder();
                string fileName = "TesterData.csv";
                string applicationFolder = Application.persistentDataPath;
                string folder_name = testId + Const.FOLDERNAME;
                var path1 = System.IO.Path.Combine(applicationFolder, folder_name);
                Gamedatacontainer.Userdata.SavedFolder = path1;
                Debug.Log("Score Path is set to: " + Gamedatacontainer.Userdata.SavedFolder);
                string CSV_filename_1 = "/" + fileName;

                sb.Append("testId");
                sb.Append(",");
                sb.Append("tester");
                sb.Append(",");
                sb.Append("playerId");
                sb.Append(",");
                sb.Append("testTime");
                sb.Append(",");
                sb.Append("testDeviceId");
                sb.Append(",");

                sb.Append("firstSoleId");
                sb.Append(",");
                sb.Append("secondSoleId");
                sb.Append(",");

                sb.Append("firstSoleMac");
                sb.Append(",");
                sb.Append("secondSoleMac");
                sb.Append(",");

                sb.Append("gameVersion");
                sb.Append(",");
                sb.Append("tutorial");
                sb.Append(",");
                sb.Append("dataPath");
                sb.AppendLine();

                sb.Append(testId);
                sb.Append(",");
                sb.Append(testerUserId);
                sb.Append(",");
                sb.Append(playerId);
                sb.Append(",");
                sb.Append(loginDate);
                sb.Append(",");
                sb.Append(device);
                sb.Append(",");

                sb.Append(insole1_id);
                sb.Append(",");
                sb.Append(insole2_id);
                sb.Append(",");

                sb.Append(insole1_mac);
                sb.Append(",");
                sb.Append(insole2_mac);
                sb.Append(",");

                sb.Append(version);
                sb.Append(",");
                sb.Append(withTutorial);
                sb.Append(",");
                sb.Append(path1);
                sb.AppendLine();

                //Debug.Log(path1 + CSV_filename_1 + "saved!");
                Csv_IO.Save<String>(path1 + CSV_filename_1, sb.ToString());

                TestProtocol testProtocol = new TestProtocol(testId, testerUserId, playerId, device, loginDate, insole1_id, insole2_id, insole1_mac, insole2_mac, version, withTutorial, path1);
                JsonIO.save(path1 + Const.TESTPROTOCOLFILENAME + Const.TXTFILE, testProtocol.ToJsonString());


            }
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }

    private void saveUserData()
    {
        try
        {
            if (Gamedatacontainer.Userdata != null)
            {
                var path1 = System.IO.Path.Combine(Application.persistentDataPath, Const.USER_DATA_FOLDER);
                string fileName = "/" + Gamedatacontainer.Userdata.ProbandId + ".xml";
                XmlIO.Save<Game.PlayerData>(path1 + fileName, Gamedatacontainer.Userdata);
            }
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }

    }













    //---------------------------- Delete codes below --------------------- //


    public string GetNextProbandId()
    {
        System.Random r = new System.Random();
        return "P"+ r.Next(1, 999);
    }

    public bool LoadProbandData(string probandId)
    {
        try
        {
            var path1 = System.IO.Path.Combine(Application.persistentDataPath, Const.USER_DATA_FOLDER);
            string fileName = "/" + probandId + ".xml";
            Gamedatacontainer.Userdata = XmlIO.LoadFromPath<Game.PlayerData>(path1 + fileName);
            Debug.Log(Gamedatacontainer.Userdata.ProbandId + " User data is loaded successfully...");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("Unable to find data of proband: " + probandId + " \r\n Error: " + ex);
            return false;
        }
    }

    public void SetNextStepNum()
    {
        if (this.HomemenuStep < HomemenuStepsTotalNum - 1)
        {
            this.HomemenuStep++;
        }
        else
        {
            this.HomemenuStep = HomemenuStepsTotalNum - 1;
        }
    }

    public void SetLastStepNum()
    {
        if (this.HomemenuStep > 1)
        {
            this.HomemenuStep--;
        }
        else
        {
            this.HomemenuStep = 1;
        }
    }
}
