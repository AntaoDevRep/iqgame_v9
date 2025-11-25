using System;
using System.Collections.Generic;
using UnityEngine;

public partial class BFS_Model : BFS_Element
{
    //score variables
    public Score.BFS_ScoreData BFS_Scoredata;
    public Score.BFS_Data bfs_data;
    public Setting.BFS_Settingdata BFS_settingdata;

    public void InitModelbeforePlayingGame()
    {
        this.BFS_settingdata = new Setting.BFS_Settingdata();
        this.bfs_data = new Score.BFS_Data();
        this.bfs_data.BFS_Data_Init(BfsApp.Controller.Playerdata, BfsApp.Controller.ControlFootArea, this.BFS_settingdata, BfsApp.Controller.gameLevel);
        this.bfs_data.bfsGameData.initBfsCalibationThresholds(
            MainApp.MyPressuresManager.LeftMtkMaxPre,
            MainApp.MyPressuresManager.LeftMtkMinPre,
            MainApp.MyPressuresManager.LeftHeelMaxPre,
            MainApp.MyPressuresManager.LeftHeelMinPre,
            MainApp.MyPressuresManager.RightMtkMaxPre,
            MainApp.MyPressuresManager.RightMtkMinPre,
            MainApp.MyPressuresManager.RightHeelMaxPre,
            MainApp.MyPressuresManager.RightHeelMinPre
            );
        BFS_Scoredata = new Score.BFS_ScoreData(BfsApp.Controller.ControlFootArea, BfsApp.Controller.gameLevel);
    }

    public void SaveBfsData(PressuresInput pressuresInput)
    {
        try
        {
            Debug.Log("MainApp.MyPressuresManager: saveBfsData" + MainApp.MyPressuresManager.LeftMtkMaxPre + MainApp.MyPressuresManager.LeftMtkMinPre);

            bfs_data.SetInputType(pressuresInput);
            if (this.bfs_data.bfsGameData != null)
            {
                Debug.Log("MainApp.MyPressuresManager: saveBfsData" + "bfs_data.bfsGameData is not null!");
                this.bfs_data.bfsGameData.initBfsCalibationThresholds(MainApp.MyPressuresManager.LeftMtkMaxPre,
                    MainApp.MyPressuresManager.LeftMtkMinPre,
                    MainApp.MyPressuresManager.LeftHeelMaxPre,
                    MainApp.MyPressuresManager.LeftHeelMinPre,
                    MainApp.MyPressuresManager.RightMtkMaxPre,
                    MainApp.MyPressuresManager.RightMtkMinPre,
                    MainApp.MyPressuresManager.RightHeelMaxPre,
                    MainApp.MyPressuresManager.RightHeelMinPre);
            } else
            {
                Debug.LogError("MainApp.MyPressuresManager: saveBfsData" + "bfs_data.bfsGameData is  null!");
            }
            bfs_data.SaveBfsSkylineAndData(BfsApp.Controller.Gamedatacontainer.Userdata.SavedFolder, false, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().PerfectPositions, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().UpEdge_Positions, ref BfsApp.View.Selected_Skyline.GetComponent<Skyline_ViewPresenter>().DownEdge_Positions);
        }
        catch (Exception ex)
        {
            Debug.Log(ex);
        }
    }

    private float timeToLastSavedFrame = 0;
    private float timeIntervalOfSaving = 0.1f;

    public void SetSavingInterval(float freq)
    {
        this.timeIntervalOfSaving = freq;
    }
    public void SaveFrameData()
    {
        if (timeToLastSavedFrame < timeIntervalOfSaving)
        {
            timeToLastSavedFrame += Time.deltaTime;
        } else
        {
           if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.IEE_INSOLE)
            {
                // save frame data once
                Score.BfsFrameRecord2 Bfs_analysedaten = new Score.BfsFrameRecord2();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.leftIeeSoleData,
                   MainApp.MyPressuresManager.rightIeeSoleData,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre
                );
                bfs_data.bfsFrameRecords2.Add(Bfs_analysedaten);
            }
            else if (MainApp.MyPressuresManager.CurrentPressuresInput == PressuresInput.THORSIS_INSOLE2)
            {
                // save frame data once
                Score.BfsFrameRecord3 Bfs_analysedaten = new Score.BfsFrameRecord3();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.InsoleDataV2,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre
                );
                bfs_data.bfsFrameRecords3.Add(Bfs_analysedaten);
            }
            else 
            {
                // save frame data once
                Score.BfsFrameRecord1 Bfs_analysedaten = new Score.BfsFrameRecord1();
                Bfs_analysedaten.BFS_Analysedaten_Init(
                   BfsApp.Controller.SmileyMissionNum,
                   BfsApp.Controller.Playerdata,
                   bfs_data.bfsGameData.footArea.ToString(),
                   BfsApp.Controller.TaskStatus.ToString(),
                   Time.time,
                   MainApp.MyPressuresManager.InsoleDataV1,
                   BfsApp.PlayerController.gameObject.transform.position,
                   MainApp.MyPressuresManager.NormalizedLeftMtkPre,
                   MainApp.MyPressuresManager.NormalizedLeftCalPre,
                   MainApp.MyPressuresManager.NormalizedRightMtkPre,
                   MainApp.MyPressuresManager.NormalizedRightCalPre
                );
                bfs_data.bfsFrameRecords1.Add(Bfs_analysedaten);
            }
                // reset timer
                timeToLastSavedFrame = 0.0f;
        }
    }

}
