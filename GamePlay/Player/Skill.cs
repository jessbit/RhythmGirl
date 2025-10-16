using System;
using UnityEngine;

public enum SkillType{
    overall = 0,
    stage = 1
}
[Serializable]
[CreateAssetMenu(fileName = "Skill",menuName = "Skill")]
public class Skill: ScriptableObject{
    public string skillName;
    public SkillType Type;
    public string skillKeys;
    public AttackData attackData;
    public Skill(string skillName,SkillType Type,string skillKeys,AttackData attackData)
    {
        this.skillName = skillName;
        this.Type = Type;
        this.skillKeys = skillKeys;
        this.attackData = attackData;
    }
}