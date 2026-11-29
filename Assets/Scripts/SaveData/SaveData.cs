using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SaveData
{
    [Serializable]
    public struct DayRecord
    {
        public List<string> monsiterTypes;
        public List<int> monisterIdxBehaviourAppears;

        internal static DayRecord Create()
        {
            return new DayRecord
            {
                monsiterTypes = new(),
                monisterIdxBehaviourAppears = new(),
            };
        }

        internal void Clear()
        {
            monsiterTypes?.Clear();
            monisterIdxBehaviourAppears?.Clear();
        }
    }

    //BBR: monster book unlocks
    [Serializable]
    public struct BookUnlock
    {
        public int behaviour; 
        public int mask; 
    }
    //BBR: One entry per event

    public int day;
    public int san;
    public string playerName; //BBR: add a name of player
    public List<DayRecord> records = new();
    public List<BookUnlock> bookUnlocks;

    public GameProgress.GameProgressState Result { get; internal set; }
    public int ResultSan { get; internal set; }

    internal static SaveData New(GameProgressConfig config)
    {
        return new SaveData
        {
            day = 0,
            san = config.SanInit,
            playerName = "",
            records = new(),
            bookUnlocks = new(),
        };
    }
}
