
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public partial class FBS_2_View : FbsElement
{
    private const float ARROW_MAX_Y = 360.0f;
    private const float ARROW_MIN_Y = -330.0f;
    private const float ARROW_Y_CHANGE_SPEED = 3.0f;
    private const float TASK_DURATION = 4.5f;

    [Header("Practice/Game panels")]
    public GameObject PracticePanel;
    public GameObject GamePanel;
    [Header("Text field displaying the number of the current task")]
    public Text GameTaskNumberText;
    [Header("Black arrows indicating the realtime pressures")]
    public GameObject LeftArrow;
    public GameObject RightArrow;
    [Header("Colorful circles and black rectangles presenting the task requirements")]
    public GameObject LeftMtkGreen;
    public GameObject LeftCalGreen;
    public GameObject LeftMtkYellow;
    public GameObject LeftCalYellow;
    public GameObject RightMtkGreen;
    public GameObject RightCalGreen;
    public GameObject RightMtkYellow;
    public GameObject RightCalYellow;
    [Header("Texts describing the task phases")]
    public GameObject ReactionPhaseText;
    public GameObject ExecutionPhaseText;
    public GameObject ReleasePhaseText;
    [Header("Countdown showing the rest time of execution phase")]
    public GameObject CountdownTimer;
    public Text CountdownText;
    [Header("Countdown showing the correct pressure during the execution phase")]
    public GameObject Smiley;
    [Header("Countdown showing the success of the task")]
    public GameObject Checkmark;
    [Header("Game Audio Resources")]
    public GameObject GameStartAudio;
    public GameObject NoWelcomeGameStartAudio;
    public GameObject GameEndAudio;
    [Header("Game start&end panel")]
    public GameObject LoadGamePanel;
    public GameObject GameFinishedPanel;

    /// <summary>
    /// set up the enabled panel according to the game status (tutorial, game or finished...)
    /// </summary>
    /// <param name="status"></param>
    public void SetUpPanel(FbsGameStatus status)
    {
        switch (status)
        {
            case FbsGameStatus.TUTORIAL:
                PracticePanel.SetActive(true);
                GamePanel.SetActive(false);
                break;
            case FbsGameStatus.GAME:
                PracticePanel.SetActive(false);
                GamePanel.SetActive(true);
                break;
            case FbsGameStatus.FINISHED:
                PracticePanel.SetActive(false);
                GamePanel.SetActive(false);
                break;
        }
    }

    public float PlayGameStartAudio()
    {
        GameStartAudio.SetActive(true);
        NoWelcomeGameStartAudio.SetActive(false);
        GameEndAudio.SetActive(false);
        return GameStartAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    public float PlayNoWelcomeGameStartAudio()
    {
        GameStartAudio.SetActive(false);
        NoWelcomeGameStartAudio.SetActive(true);
        GameEndAudio.SetActive(false);
        return NoWelcomeGameStartAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    public float PlayGameEndAudio()
    {
        GameStartAudio.SetActive(false);
        NoWelcomeGameStartAudio.SetActive(false);
        GameEndAudio.SetActive(true);
        return GameEndAudio.GetComponentInChildren<AudioSource>().clip.length;
    }

    /// <summary>
    /// show the number of the current task
    /// </summary>
    /// <param name="current">number of the current task</param>
    /// <param name="total">number of the total tasks</param>
    public void ShowTaskNumber(int current, int total)
    {
        GameTaskNumberText.text = "Belastungsspiel " + current + "/" + total;
    }

    /// <summary>
    /// UI functions: set up the status of colorful circles and black rectangles presenting the task requirements
    /// </summary>
    /// <param name="order"></param>
    public void ShowTaskRequiredPressureLevelsAndAreas(FbsFeetOrder order)
    {
        if (order.LeftFootOrder.FootRegion == FootRegions.empty || order.LeftFootOrder.FootPressure == PressureLevels.empty)
        {
            LeftMtkGreen.SetActive(false);
            LeftCalGreen.SetActive(false);
            LeftMtkYellow.SetActive(false);
            LeftCalYellow.SetActive(false);
        }
        else
        {
            if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(true);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lf && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(true);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.low)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(true);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
            else if (order.LeftFootOrder.FootRegion == FootRegions.lb && order.LeftFootOrder.FootPressure == PressureLevels.middle)
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(true);
            }
            else
            {
                LeftMtkGreen.SetActive(false);
                LeftCalGreen.SetActive(false);
                LeftMtkYellow.SetActive(false);
                LeftCalYellow.SetActive(false);
            }
        }

        if (order.RightFootOrder.FootRegion == FootRegions.empty || order.RightFootOrder.FootPressure == PressureLevels.empty)
        {
            RightMtkGreen.SetActive(false);
            RightCalGreen.SetActive(false);
            RightMtkYellow.SetActive(false);
            RightCalYellow.SetActive(false);
        }
        else
        {
            if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(true);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rf && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(true);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.low)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(true);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
            else if (order.RightFootOrder.FootRegion == FootRegions.rb && order.RightFootOrder.FootPressure == PressureLevels.middle)
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(true);
            }
            else
            {
                RightMtkGreen.SetActive(false);
                RightCalGreen.SetActive(false);
                RightMtkYellow.SetActive(false);
                RightCalYellow.SetActive(false);
            }
        }
    }

    /// <summary>
    /// UI functions: change the staus of the text describing the task phases
    /// </summary>
    /// <param name="order"></param>
    public void ShowTaskStatusText(bool reaction, bool execution, bool release)
    {
        ReactionPhaseText.SetActive(reaction);
        ExecutionPhaseText.SetActive(execution);
        ReleasePhaseText.SetActive(release);
    }

    /// <summary>
    /// UI functions: update the positions of the left and right arrows according to the measured pressure values
    /// </summary>
    /// <param name="leftPre"></param>
    /// <param name="rightPre"></param>
    public void MoveArrowBasedOnPressure(float leftPre, float rightPre)
    {
        Vector3 leftArrowPos = LeftArrow.gameObject.transform.localPosition;
        if (leftPre > PressureNormalizationThresholds.PRE_MAX)
        {
            leftArrowPos.y = ARROW_MAX_Y;
        }
        else if (leftPre < PressureNormalizationThresholds.PRE_MIN)
        {
            leftArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            leftArrowPos.y = ARROW_MIN_Y + (leftPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        LeftArrow.gameObject.transform.localPosition = leftArrowPos;


        Vector3 rightArrowPos = RightArrow.gameObject.transform.localPosition;
        if (rightPre > PressureNormalizationThresholds.PRE_MAX)
        {
            rightArrowPos.y = ARROW_MAX_Y;
        }
        else if (rightPre < PressureNormalizationThresholds.PRE_MIN)
        {
            rightArrowPos.y = ARROW_MIN_Y;
        }
        else
        {
            rightArrowPos.y = ARROW_MIN_Y + (rightPre - PressureNormalizationThresholds.PRE_MIN) / (PressureNormalizationThresholds.PRE_MAX - PressureNormalizationThresholds.PRE_MIN) * (ARROW_MAX_Y - ARROW_MIN_Y);
        }
        RightArrow.gameObject.transform.localPosition = rightArrowPos;
    }

    /// <summary>
    /// UI function: show the rest time of the required execution phase
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="executedTime"></param>
    public void ShowTimeRestClock(bool enable, float executedTime)
    {
        if (enable)
        {
            this.CountdownTimer.gameObject.SetActive(true);
            this.CountdownText.text = ((int)executedTime).ToString();
        }
        else
        {
            this.CountdownTimer.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// UI function: show a smiley that indicating the correct applied pressures
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="taskOrder"></param>
    public void ShowSmiley(bool enable, FbsFeetOrder taskOrder)
    {
        if (enable)
        {
            if (taskOrder.OutOfRange)
            {
                this.Smiley.SetActive(false);
            }
            else
            {
                float scale = (taskOrder.ExecutionTime - taskOrder.ErrorTime) / FbsConsts.TASK_EXECUTION_DURATION;
                this.Smiley.transform.localScale = new Vector3(scale, scale, 1.0f);
                this.Smiley.SetActive(true);
            }
        }
        else
        {
            this.Smiley.SetActive(false);
            this.Smiley.transform.localScale = new Vector3(0, 0, 0);
        }
    }

    /// <summary>
    /// UI function: show a check mark if the task is finished
    /// </summary>
    /// <param name="enable"></param>
    /// <param name="disappearAni"></param>
    public void ShowCheckMark(bool enable, bool disappearAni)
    {
        this.Checkmark.SetActive(enable);
        this.Checkmark.GetComponentInChildren<Animator>().SetBool("disappear", disappearAni);
    }

    /// <summary>
    /// enable or disable the loading game panel
    /// </summary>
    /// <param name="activated"></param>
    public void SetUpLoadGamePanel(bool activated)
    {
        LoadGamePanel.SetActive(activated);
    }

    /// <summary>
    /// enable or disable the GameFinishedPanel
    /// </summary>
    /// <param name="activated"></param>
    public void SetUpGameFinishedPanel(bool activated)
    {
        GameFinishedPanel.SetActive(activated);
    }
}

///// <summary>
///// class for the control fun. of all the elements in the Tutorial Panel
///// </summary>
//public partial class FBS_2_View : FbsElement
//{
//    public void ViewPresenter_Tutorial_Step1_Fun()
//    {

//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte wählen Sie, ob Sie im Sitzen oder im Stehen spielen möchten und tippen Sie anschließend auf \"Weiter\".");

//    }
//    public void ViewPresenter_Tutorial_Step2_Fun()
//    {
//        if (FBS_2_MainApp.FBS_2_model.Fbs_settingdata.GetSitorStand() == Setting.FBS_Setting_Parameters.Sit)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte setzen Sie sich bequem hin. Ziehen Sie nun die Schuhe mit den Sohlen an. Tippen Sie auf \"Weiter\", wenn Sie starten wollen!");
//        }
//        else if (FBS_2_MainApp.FBS_2_model.Fbs_settingdata.GetSitorStand() == Setting.FBS_Setting_Parameters.Stand)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte stellen Sie sich hin. Ziehen Sie nun die Schuhe mit den Sohlen an. Tippen Sie auf \"Weiter\", wenn Sie starten wollen!");
//        }
//        else
//        {
//            //Debug.Log("wrong setting of SitorStand");
//        }
//    }
//    public void ViewPresenter_Tutorial_Step3_Fun()
//    {
//        string Step3Text = "Mit den Füßen soll Druck auf die Sohle ausgeübt werden, der den angezeigten Druckbereichen entspricht. Es gibt zwei Druckbereiche: Grün = geringer Druck, gelb = hoher Druck." + "\r\n";
//        Step3Text += "Diese sollen entweder mit dem VorFuss oder mit der Ferse eingestellt werden." + "\r\n";
//        Step3Text += "Der angezeigte Druckbereich soll mit dem entsprechenden Fussbereich fünf Sekunden gehalten werden. " + "\r\n";
//        //FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Der Spieler soll mit seinen Füßen Druck auf die Sohle ausüben, um die angezeigten Druckbereiche einzustellen. Ziel des Spiels ist es, so schnell wie möglich den richtigen Quadranten im korrekten Druckbereich einzustellen und dem Druck fünf Sekunden zu halten.");
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, Step3Text);


//    }
//    public void ViewPresenter_Tutorial_Step4_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Die Füße werden links und rechts in jeweils VorFuss und Ferse unterschieden.");

//    }
//    public void ViewPresenter_Tutorial_Step5_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Die Drucksäulen zeigen an, welcher Druckbereich eingestellt werden soll. Die rechte Säule bezieht sich auf den rechten Fuss, die linke Säule auf den linken Fuss." + "\r\n" + "Es gibt zwei Druckbereiche: Grün = geringer Druck, gelb = hoher Druck." + "\r\n");

//    }
//    public void ViewPresenter_Tutorial_Step6_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Im abgebildeten Beispiel soll geringer Druck mit dem linken VorFuss ausgeübt werden. " + "\r\n" + "Der geringe Druck wird zusätzlich durch den grünen Rahmen kenntlich gemacht." + "\r\n");

//    }
//    public void ViewPresenter_Tutorial_Step7_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, " Der Pfeil bewegt sich entsprechend der Druckausübung. Erhöhen Sie den Druck auf die Sohle wird sich der schwarze Pfeil nach oben bewegen. Vermindern Sie den Druck auf die Sohle, wird der Pfeil absinken.");

//    }
//    public void ViewPresenter_Tutorial_Step8_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Schwieriger wird es, wenn zwei unterschiedliche Fussbereiche aufleuchten:" + "\r\n" + "In diesem Beispiel soll der Spieler mit dem linken und dem rechten VorFuss geringen Druck ausüben.");

//    }
//    public void ViewPresenter_Tutorial_Step9_Fun()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Wenn die Aufgabe korrekt gelöst wurde, erscheint ein grüner Haken. Dann müssen Sie die Füße entspannen und auf die nächste Aufgabe warten.");

//    }
//    public void ViewPresenter_Tutorial_Step10_Fun(FootAreasInputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Nun haben Sie die Möglichkeit sich mit der Steuerung vertraut zu machen. Versuchen Sie alle Druckbereiche zu erreichen. Sobald Sie sich mit der Steuerung sicher fühlen, drücken Sie „Weiter“.");
//        //_______________View Elements_______________________________________________________________________________
//        //public string Fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 2, 0, 2, 0);
//        //___________________________________________________________________________________________________________
//        lf_value = Inputdata.LeftFront_InputValue > Inputdata.LeftBack_InputValue ? Inputdata.LeftFront_InputValue : Inputdata.LeftBack_InputValue;
//        //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//        lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//        rf_value = Inputdata.RightFront_InputValue > Inputdata.RightBack_InputValue ? Inputdata.RightFront_InputValue : Inputdata.RightBack_InputValue;
//        //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//        rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________ 
//        //check mark
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 0.0f, false, false, 0);
//    }
//    public void ViewPresenter_Tutorial_Step11_Balance_Fun(int tasknum)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        if (tasknum == 0)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Versuchen Sie die Aufgabe zu lösen, indem Sie den angezeigten Druckbereich einstellen.");
//        }
//        else if (tasknum < 3)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "");
//        }
//        else
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte tippen Sie auf \"Weiter\", um das eigentliche Spiel zu starten!");
//        }
//        //___________________________________________________________________________________________________________


//    }


//    /**
//     * Event Functions in Tutorial Panel
//     */
//    public void Tutorial_Step1_Toggles_Event_Func()
//    {
//        if (FBS_2_MainApp.FBS_2_viewpresenter.Sitting_Option_Toggle.isOn == true && FBS_2_MainApp.FBS_2_viewpresenter.Standing_Option_Toggle.isOn == false)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.SittingPanel.GetComponent<Image>().color = FBS_2_MainApp.FBS_2_viewpresenter.Panel_Enable_Color;
//            FBS_2_MainApp.FBS_2_viewpresenter.StandingPanel.GetComponent<Image>().color = FBS_2_MainApp.FBS_2_viewpresenter.Panel_Disable_Color;
//            FBS_2_MainApp.FBS_2_viewpresenter.SittingPanel_Step2.SetActive(true);
//            FBS_2_MainApp.FBS_2_viewpresenter.StandingPanel_Step2.SetActive(false);
//            //Debug.Log("During the test, the user will " + FBS_2_MainApp.FBS_2_model.Fbs_settingdata.SetSitorStand(Setting.FBS_Setting_Parameters.Sit));
//        }
//        else if (FBS_2_MainApp.FBS_2_viewpresenter.Sitting_Option_Toggle.isOn == false && FBS_2_MainApp.FBS_2_viewpresenter.Standing_Option_Toggle.isOn == true)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.SittingPanel.GetComponent<Image>().color = FBS_2_MainApp.FBS_2_viewpresenter.Panel_Disable_Color;
//            FBS_2_MainApp.FBS_2_viewpresenter.StandingPanel.GetComponent<Image>().color = FBS_2_MainApp.FBS_2_viewpresenter.Panel_Enable_Color;
//            FBS_2_MainApp.FBS_2_viewpresenter.SittingPanel_Step2.SetActive(false);
//            FBS_2_MainApp.FBS_2_viewpresenter.StandingPanel_Step2.SetActive(true);
//            //Debug.Log("During the test, the user will" + FBS_2_MainApp.FBS_2_model.Fbs_settingdata.SetSitorStand(Setting.FBS_Setting_Parameters.Stand));
//        }
//        else
//        {
//            //Debug.Log("Wrong Input String from the toggles of Tutorial Step 1.");
//        }

//    }

//}


///// <summary>
///// class for the control fun. of all the elements in the Game Panel
///// </summary>
//public partial class FBS_2_View : FbsElement
//{
//    public int lf_num = PublicConstance.Int_Null;
//    public int lb_num = PublicConstance.Int_Null;
//    public int rf_num = PublicConstance.Int_Null;
//    public int rb_num = PublicConstance.Int_Null;

//    public float lf_value = PublicConstance.Float_Null;
//    public float rf_value = PublicConstance.Float_Null;

//    public float lf_value_percent = PublicConstance.Float_Null;
//    public float rf_value_percent = PublicConstance.Float_Null;


//    public void ViewPresenter_Init()
//    {
//        //init the elements in the view
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(false, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(false, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(false, 0, 36);
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(false, "Game is Inited");
//        ViewPanels_Navigation_Fun(FBS_2_MainApp.FBS_2_model.Game_Step);
//        //GameLevelThreshold_SettingPanel_Init();
//    }
//    public void ViewPresenter_InMission_Init()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte halte deine Füße in Balance und bereit zum Testen!");
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Balance()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte entspannen Sie Ihre Füße und warten auf die Aufgabe. Viel Spaß!");
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Reaction(FootAreasInputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        //public string Fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        switch (Missiondata.LeftFoot_Command.Fussbereiche)
//        {
//            case "LV":
//                lf_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            case "LH":
//                lb_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.Fussbereiche)
//        {
//            case "RV":
//                rf_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            case "RH":
//                rb_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, lf_num, lb_num, rf_num, rb_num);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.Fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.Fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }

//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 0.0f, false, false, 0);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        if (Missiondata.Score_DoubleFeet_Flag == false)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Belasten Sie den angezeigten Fussbereich für 5 Sekunden!");
//        }
//        else
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Belasten Sie die angezeigten Fussbereiche für 5 Sekunden!");
//        }        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Execution(FootAreasInputData Inputdata, Score.FBS_MissionData Missiondata)
//    { //_______________View Elements_______________________________________________________________________________
//        //public string Fussbereiche { set; get; } //LV;LH;RV;RH
//        //public string ZielDruck { set; get; }   //Grün,Gelb,Rot
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        switch (Missiondata.LeftFoot_Command.Fussbereiche)
//        {
//            case "LV":
//                lf_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            case "LH":
//                lb_num = Missiondata.LeftFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.Fussbereiche)
//        {
//            case "RV":
//                rf_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            case "RH":
//                rb_num = Missiondata.RightFoot_Command.ZielDruck;
//                break;
//            default:
//                break;
//        }
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, lf_num, lb_num, rf_num, rb_num);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.Fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.Fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 0.0f, false, true, Convert.ToInt32(Missiondata.Score_TrackedTime));
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        if (Missiondata.Score_DoubleFeet_Flag == false)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Belasten Sie den angezeigten Fussbereich für 5 Sekunden!");
//        }
//        else
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Belasten Sie die angezeigten Fussbereiche für 5 Sekunden!");
//        }
//        //___________________________________________________________________________________________________________
//    }
//    public void ViewPresenter_InMission_Release(FootAreasInputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        lf_num = PublicConstance.Int_Null;
//        lb_num = PublicConstance.Int_Null;
//        rf_num = PublicConstance.Int_Null;
//        rb_num = PublicConstance.Int_Null;

//        lf_value = PublicConstance.Float_Null;
//        rf_value = PublicConstance.Float_Null;

//        lf_value_percent = PublicConstance.Float_Null;
//        rf_value_percent = PublicConstance.Float_Null;

//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        //___________________________________________________________________________________________________________
//        switch (Missiondata.LeftFoot_Command.Fussbereiche)
//        {
//            case "LV":
//                lf_value = Inputdata.LeftFront_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            case "LH":
//                lf_value = Inputdata.LeftBack_InputValue;
//                //lf_value_percent = (lf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                lf_value_percent = View_Pressurebar_Value_Precent_Transfer(lf_value);
//                break;
//            default:
//                break;
//        }
//        switch (Missiondata.RightFoot_Command.Fussbereiche)
//        {
//            case "RV":
//                rf_value = Inputdata.RightFront_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            case "RH":
//                rf_value = Inputdata.RightBack_InputValue;
//                //rf_value_percent = (rf_value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value) / (FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value - FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value);
//                rf_value_percent = View_Pressurebar_Value_Precent_Transfer(rf_value);
//                break;
//            default:
//                break;
//        }
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, lf_value_percent, rf_value_percent);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(true, 0.0f, false, false, 0);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Bitte entspannen Sie ihre Füße und warten auf die nächste Aufgabe.");
//        //___________________________________________________________________________________________________________    }


//    }


//    public void ViewPresenter_InMission_Skip(FootAreasInputData Inputdata, Score.FBS_MissionData Missiondata)
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, true, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(true, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, /*"Schade!*/ "Sie vervollständigen diese Aufgabe nicht. Bitte entspannen Sie Ihre Füße und warten auf die nächste Aufgabe.");
//        //___________________________________________________________________________________________________________    }


//    }

//    public void ViewPresenter_AllMissionsFinish()
//    {
//        //_______________View Elements_______________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_TargetPressureRelated_Color_Fun(true, 0, 0, 0, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.FootArea_RealtimePressure_Bardisplay_Fun(true, 0.0f, 0.0f);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_CheckMark_Fun(false, 1.0f, false, false, 0);
//        FBS_2_MainApp.FBS_2_viewpresenter.GamePanel_TaskPanel_Fun(false, FBS_2_MainApp.FBS_2_model.Task_Num, FBS_2_MainApp.FBS_2_model.Task_TotalNum);
//        //FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Herzlichen Glückwunsch ! Sie haben alle Aufgaben fertig. Bitte klicken Sie auf \"Weiter\", um das Ergebnis zu sehen.");
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(true, "Herzlichen Glückwunsch ! Sie haben alle Aufgaben fertig.");
//        //___________________________________________________________________________________________________________
//        FBS_2_MainApp.FBS_2_viewpresenter.playEndAudio();
//    }


//    private float View_Pressurebar_Value_Precent_Transfer(float inputvalue)
//    {
//        float Bar_Related_MaxVale = FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value;
//        float Bar_Related_MinVale = FBS_2_MainApp.FBS_2_model.Pressurebar_Min_Value;
//        float Bar_Related_InputVale = inputvalue > Bar_Related_MaxVale ? Bar_Related_MaxVale : inputvalue;

//        return ((Bar_Related_InputVale - Bar_Related_MinVale) / (Bar_Related_MaxVale - Bar_Related_MinVale));
//        //return ((inputvalue - FBS_2_MainApp.FBS_2_model.Pressurebar_Min_Value) / (FBS_2_MainApp.FBS_2_model.Pressurebar_Max_Value - FBS_2_MainApp.FBS_2_model.Pressurebar_Min_Value));
//    }

//}

///// <summary>
/////  class for the control fun. of all the elements in the Result Panel
///// </summary>
//public partial class FBS_2_View : FbsElement
//{
//    public void ResultsPanel_ViewPresenter()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.ConsolePanel_Fun(false, "Here is the summary of the game results  according to related foot areas.");
//        FBS_2_MainApp.FBS_2_viewpresenter.Task_result_panel_Update();
//        FBS_2_MainApp.FBS_2_viewpresenter.ResultsPanel_Ergebnis_Function(FBS_2_MainApp.FBS_2_model.FBS_ScoreData);
//    }

//    private void CaptureScreenshot_ResultPanel(string file_name)
//    {
//        if (file_name == null || file_name == "")
//        {
//            //Debug.LogError("The file_name is empty.");
//        }
//        if (File.Exists(file_name))
//        {
//            //Debug.Log(file_name + "is already existed.");
//        }
//        else
//        {
//            ScreenCapture.CaptureScreenshot(file_name);

//        }
//    }


//}

///// <summary>
///// class for the control fun. of all the elements for Panels´ Navigation
///// </summary>
//public partial class FBS_2_View : FbsElement
//{
//    public bool ViewPanels_Navigation_Fun(int step)
//    {
//        switch (step)
//        {
//            case 0://Start panel
//                FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gBackButton.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(false);
//                break;

//            case 1:
//            case 2:
//            case 3:
//            case 4:
//            case 5:
//            case 6:
//            case 7:
//            case 8:
//            case 9:
//            case 10:
//            case 11:
//            case 12:
//                FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(false);
//                foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//                {
//                    Step.SetActive(false);
//                }
//                break;
//            ////Tutorila 1~9 the game panel will be disbaled
//            //case 1:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    Tutorial_Step1_Toggles_Event_Func();
//            //    break;
//            //case 2:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 3:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 4:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 5:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 6:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 7:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 8:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            //case 9:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    break;
//            ////step 10 of tutorial the game panel will be enabled for practise, but only pressure bar and its array, also foot profiles
//            //case 10:
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    //enable some elements in the game panel
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gFeet.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gLeftCircles.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gRightCircles.SetActive(false);

//            //    FBS_2_MainApp.FBS_2_viewpresenter.gPressureBar.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gCheckMark.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTaskPanel.SetActive(false);
//            //    break;
//            //case 11:

//            //    FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//            //    //enable the related step of tutorials
//            //    foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//            //    {
//            //        if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//            //        {
//            //            Step.SetActive(true);
//            //        }
//            //        else
//            //        {
//            //            Step.SetActive(false);
//            //        }
//            //    }
//            //    //enable some elements in the game panel
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gFeet.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gLeftCircles.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gRightCircles.SetActive(true);

//            //    FBS_2_MainApp.FBS_2_viewpresenter.gPressureBar.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gCheckMark.SetActive(true);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.gTaskPanel.SetActive(false);
//            //    break;


//            case 20://Game Panel
//                FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gBackButton.SetActive(false);


//                FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//                //enable all elements in the game panel
//                FBS_2_MainApp.FBS_2_viewpresenter.gFeet.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gLeftCircles.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gRightCircles.SetActive(true);

//                FBS_2_MainApp.FBS_2_viewpresenter.gPressureBar.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gCheckMark.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gTaskPanel.SetActive(true);
//                break;

//            case 30://Result Panel
//                FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(true);
//                FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(false);
//                FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(false);


//                ///save the screenshot of results
//                ///
//                //if (Application.platform == RuntimePlatform.Android)
//                //{
//                //    Screenshot_IO.Save_a_Screenshot_Result_onAndroid(FBS_2_MainApp.FBS_2_model.Result_Output_ScreenshotName);
//                //}
//                //else
//                //{
//                //    Screenshot_IO.Save_a_Screenshot_Result_onWindows(FBS_2_MainApp.FBS_2_model.Result_Output_FilePath, FBS_2_MainApp.FBS_2_model.Result_Output_ScreenshotName);
//                //}

//                break;
//            default: break;

//        }
//        return true;
//    }

//    public void TutorialPanels_Step1_Event_Fun(string buttoninput)
//    {
//        if (buttoninput == "sit")
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.SitorStandSlider.value = 0.0f;
//            Color buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color;
//            buttoncolor.a = 0.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color = buttoncolor;
//            // FBS_2_MainApp.FBS_2_viewpresenter.SitImage.SetActive(true);
//            // FBS_2_MainApp.FBS_2_viewpresenter.StandImage.SetActive(false);

//        }
//        else if (buttoninput == "stand")
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.SitorStandSlider.value = 1.0f;
//            Color buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color;
//            buttoncolor.a = 0.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color = buttoncolor;
//            //   FBS_2_MainApp.FBS_2_viewpresenter.SitImage.SetActive(false);
//            //   FBS_2_MainApp.FBS_2_viewpresenter.StandImage.SetActive(true);
//        }
//    }

//    public void TutorialPanel_Step1_Slider_Event()
//    {
//        if (FBS_2_MainApp.FBS_2_viewpresenter.SitorStandSlider.value == 0.0f)
//        {
//            Color buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color;
//            buttoncolor.a = 0.2f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color = buttoncolor;
//            //  FBS_2_MainApp.FBS_2_viewpresenter.SitImage.SetActive(true);
//            // FBS_2_MainApp.FBS_2_viewpresenter.StandImage.SetActive(false);
//        }
//        else
//        {
//            Color buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color;
//            buttoncolor.a = 0.2f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Sit_Button.image.color = buttoncolor;
//            buttoncolor = FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color;
//            buttoncolor.a = 1.0f;
//            FBS_2_MainApp.FBS_2_viewpresenter.Stand_Button.image.color = buttoncolor;
//            //     FBS_2_MainApp.FBS_2_viewpresenter.SitImage.SetActive(false);
//            //    FBS_2_MainApp.FBS_2_viewpresenter.StandImage.SetActive(true);
//        }
//    }
//}

///// <summary>
///// class for the control fun. of all the UI elements in Setting Panel 
///// </summary>
//public partial class FBS_2_View : FbsElement
//{

//    private void GameLevelThreshold_SettingPanel_Init()
//    {
//        //FBS_2_MainApp.FBS_2_viewpresenter.MaxInputValue_Setting_Slider.maxValue = FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value;
//        //FBS_2_MainApp.FBS_2_viewpresenter.MaxInputValue_Setting_Slider.minValue = 0;
//        //FBS_2_MainApp.FBS_2_viewpresenter.MaxInputValue_Setting_Slider.value = FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value;

//        //FBS_2_MainApp.FBS_2_viewpresenter.MinInputValue_Setting_Slider.maxValue = FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value;
//        //FBS_2_MainApp.FBS_2_viewpresenter.MinInputValue_Setting_Slider.minValue = 0;
//        //FBS_2_MainApp.FBS_2_viewpresenter.MinInputValue_Setting_Slider.value = FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value;

//        //FBS_2_MainApp.FBS_2_viewpresenter.LevelBandSetting_Slider.maxValue = 1;
//        //FBS_2_MainApp.FBS_2_viewpresenter.LevelBandSetting_Slider.minValue = 0;
//        //FBS_2_MainApp.FBS_2_viewpresenter.LevelBandSetting_Slider.value = FBS_2_MainApp.FBS_2_model.Get_Band_Level;
//    }
//    private void GameLevelThreshold_SettingPanel_fun()
//    {
//        FBS_2_MainApp.FBS_2_model.Set_Max_Input_Value = FBS_2_MainApp.FBS_2_viewpresenter.MaxInputValue_Setting_Slider.value;
//        FBS_2_MainApp.FBS_2_model.Set_Min_Input_Value = FBS_2_MainApp.FBS_2_viewpresenter.MinInputValue_Setting_Slider.value;
//        FBS_2_MainApp.FBS_2_model.Set_Band_Level = FBS_2_MainApp.FBS_2_viewpresenter.LevelBandSetting_Slider.value;

//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text = "Setting Details:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "Whole Range:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += FBS_2_MainApp.FBS_2_model.Get_Min_Input_Value.ToString() + "~" + FBS_2_MainApp.FBS_2_model.Get_Max_Input_Value.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "Band Level:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += FBS_2_MainApp.FBS_2_model.Get_Band_Level.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "Blue Level:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += FBS_2_MainApp.FBS_2_model.Get_Min_Redlevel_Value.ToString() + "~" + FBS_2_MainApp.FBS_2_model.Get_Max_Redlevel_Value.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "Yellow Level:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += FBS_2_MainApp.FBS_2_model.Get_Min_Yellowlevel_Value.ToString() + "~" + FBS_2_MainApp.FBS_2_model.Get_Max_Yellowlevel_Value.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "Green Level:" + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += FBS_2_MainApp.FBS_2_model.Get_Min_Greenlevel_Value.ToString() + "~" + FBS_2_MainApp.FBS_2_model.Get_Max_Greenlevel_Value.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "L_F_Value" + FBS_2_MainApp.FBS_2_model.FootAreas_InputData.LeftFront_InputValue.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "L_B_Value" + FBS_2_MainApp.FBS_2_model.FootAreas_InputData.LeftBack_InputValue.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "R_F_Value" + FBS_2_MainApp.FBS_2_model.FootAreas_InputData.RightFront_InputValue.ToString() + "\r\n";
//        FBS_2_MainApp.FBS_2_viewpresenter.SettingPanelText.text += "R_B_Value" + FBS_2_MainApp.FBS_2_model.FootAreas_InputData.RightBack_InputValue.ToString() + "\r\n";
//    }
//    public void MaxInput_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void MinInput_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void BandWidth_Slider_Event()
//    {
//        //GameLevelThreshold_SettingPanel_fun();
//    }
//    public void InputLevelSettingPanel_Event()
//    {
//        if (FBS_2_MainApp.FBS_2_viewpresenter.InputLevelSettingPanel_Toggle.isOn == true)
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.InputLevelSettingPanel.SetActive(false);
//        }
//        else
//        {
//            FBS_2_MainApp.FBS_2_viewpresenter.InputLevelSettingPanel.SetActive(true);
//            GameLevelThreshold_SettingPanel_Init();
//            GameLevelThreshold_SettingPanel_fun();
//        }
//    }

//    public void InputLevelSettingPanel_ChangeButton_Event()
//    {
//        GameLevelThreshold_SettingPanel_fun();

//    }



//    public void SettingPanel_OK_Btn()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.InputLevelSettingPanel.SetActive(false);
//    }

//    public void SettingPanel_Cancel_Btn()
//    {
//        FBS_2_MainApp.FBS_2_viewpresenter.InputLevelSettingPanel.SetActive(false);
//    }




//    //public GameObject StartPanel; //0
//    //public GameObject TutorialPanel; //1
//    //public GameObject GamePanel; //20
//    //public GameObject ResultPanel; //30
//    //public GameObject SettingPanel; //40
//    //public GameObject NavigationPanel;
//    //public List<GameObject> Tutorials;//11~19
//    //data saving panel
//    public GameObject Scoresaving_Console;
//    //public void GamePanels_Navigation(int Step)
//    //{
//    //    if (Step == 0)
//    //    {
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(true);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(false);
//    //    }
//    //    else if (Step >= 1 && Step < 20)//Tutorial
//    //    {
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gStartPanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gTutorial.SetActive(true);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gGamePanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gResultPanel.SetActive(false);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gNavigationPanel.SetActive(true);
//    //        FBS_2_MainApp.FBS_2_viewpresenter.gConsolePanel.SetActive(true);
//    //        //enable the related step of tutorials
//    //        foreach (GameObject Step in FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps)
//    //        {
//    //            if (FBS_2_MainApp.FBS_2_viewpresenter.lTutorialsteps.IndexOf(Step) == step - 1)
//    //            {
//    //                Step.SetActive(true);
//    //            }
//    //            else
//    //            {
//    //                Step.SetActive(false);
//    //            }
//    //        }
//    //    }
//    //    else if (Step == 20)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(true);
//    //        ResultPanel.SetActive(false);
//    //        SettingPanel.SetActive(false);
//    //        NavigationPanel.SetActive(true);
//    //    }
//    //    else if (Step == 30)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(false);
//    //        ResultPanel.SetActive(true);
//    //        SettingPanel.SetActive(false);
//    //        NavigationPanel.SetActive(true);
//    //    }
//    //    else if (Step == 40)
//    //    {
//    //        StartPanel.SetActive(false);
//    //        TutorialPanel.SetActive(false);
//    //        GamePanel.SetActive(false);
//    //        ResultPanel.SetActive(false);
//    //        SettingPanel.SetActive(true);
//    //        NavigationPanel.SetActive(false);
//    //    }


//    //}

//}

