using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class SkillManager
{
    [SerializeField]public List<Skill> skills;
    //按键对应招式
    private static Dictionary<string,string> skillsDic = new();
    //招式名对应技能细节
    //连招技能
    public readonly static Dictionary<string, Skill> m_overallSkills = new();
    //阶段技能
    public readonly static Dictionary<string,Skill> m_stageSkills = new();
    public static Dictionary<string,bool> skillActiveManager = new();

    public void InitSkillManager()
    {
        foreach (var skill in skills)
        {
            AddSkillKeys(skill.skillKeys, skill.skillName);
            AddSkill(skill);
        }

        var dict = GameManager.Instance.skillsManager.ToDictionary();
        if (dict.Count != 0)
        {
            skillActiveManager = GameManager.Instance.skillsManager.ToDictionary();
        }
        else
        {
            
        }
    }
    public static void AddSkillKeys(string skillKeys,string skillName)
    {
        if(skillsDic.ContainsValue(skillName)){
            return;
        }
        skillsDic[skillKeys] = skillName;
    }
    public static string GetSkillName(string skillKeys)
    {
        skillsDic.TryGetValue(skillKeys,out var skillName);
        return skillName;
    }

    protected void AddSkill(Skill skill)
    {
        if(skill.Type==SkillType.overall)
        {
            m_overallSkills.Add(skill.skillName, skill);
        }
        else if(skill.Type==SkillType.stage) 
        {
            m_stageSkills.Add(skill.skillName, skill);
        }
    }
    public static void AddSkill(string skillName,SkillType Type,string skillKeys,AttackData attackData,bool isActive = false)

    {
        if(Type==SkillType.overall)
        {
            if(m_overallSkills.ContainsKey(skillName)) return;
            m_overallSkills.Add(skillName,new Skill(skillName,Type,skillKeys,attackData));
            skillActiveManager[skillName] = isActive;

        }
        else if(Type==SkillType.stage) 
        {
            if(m_overallSkills.ContainsKey(skillName)) return;
            m_stageSkills.Add(skillName,new Skill(skillName,Type,skillKeys,attackData));
            skillActiveManager[skillName] = isActive;
        }
    }
    public static void ActiveSkill(string skillName,SkillType Type)
    {
        if(Type == SkillType.overall){
            if (m_overallSkills.ContainsKey(skillName))
            {
                skillActiveManager[skillName] = true;
            }else{
                Debug.LogError("missSkill");
            }
        }
        else if(Type == SkillType.stage){
            if (m_stageSkills.ContainsKey(skillName)) 
            {
                skillActiveManager[skillName] = true;
            }else{
                Debug.LogError("missSkill");
            }
        }

    }
    public static void DeactiveSkill(string skillName, SkillType Type)
    {
        if (Type == SkillType.overall)
        {
            if (m_overallSkills.ContainsKey(skillName))
            {
                skillActiveManager[skillName] = false;
            }else{
                Debug.LogError("missSkill");
            }
        }
        else if (Type == SkillType.stage)
        {
            if (m_stageSkills.ContainsKey(skillName))
            {
                skillActiveManager[skillName] = false;
            }else{
                Debug.LogError("missSkill");
            }
        }
    }

}
