using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using UnityEngine;

public partial class FBS_2_Model : FbsElement
{
    public Score.FBS_Data FbsData;





   








}

public enum FbsTaskStatus
{
    WELCOME,
    REACTION,
    EXECUTION,
    RELEASE,
    SKIP,
    END,
    ALL_TASK_FINISHED
}

public enum FbsGameStatus
{
    TUTORIAL,
    GAME,
    FINISHED
}

public struct ZeroPressure
{
    public float LeftForefoot;
    public float RightForefoot;
    public float LeftHeel;
    public float RightHeel;

    public void ZeroPressureInit(float leftMtkBalance, float leftHeelBalance, float rightMtkBalance, float rightHeelBalance)
    {
        this.LeftForefoot = leftMtkBalance;
        this.LeftHeel = leftHeelBalance;
        this.RightForefoot = rightMtkBalance;
        this.RightHeel = rightHeelBalance;
    }
}