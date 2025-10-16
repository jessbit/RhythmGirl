using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[Serializable]
public class GameData
{
        public int initHearts;
        public LevelData[] levels;
        public SerializableDictionary<string,bool> skillsManager;
        public string createdAt;
        public string updatedAt;

        public static GameData Create()
        {
                GameManager.Instance.skills.InitSkillManager();
                return new GameData()
                {
                        initHearts = GameManager.Instance.initialRetries,
                        createdAt = DateTime.UtcNow.ToString(),
                        updatedAt = DateTime.UtcNow.ToString(),
                        skillsManager = new(SkillManager.skillActiveManager),
                        levels = GameManager.Instance.levels.Select((level) =>
                        {
                                return new LevelData()
                                {
                                        locked = level.locked,
                                };
                        }).ToArray(),
                };
        }

        public virtual string ToJSON()
        {
                return JsonUtility.ToJson(this);
        }
        public static GameData FromJson(string json)
        {
                return JsonUtility.FromJson<GameData>(json);
        }
}
