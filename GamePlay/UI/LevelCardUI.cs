using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class LevelCardUI :MonoBehaviour
{
        public SkeletonGraphic m_anim;
        public static float changeTime = 0.2f;
        public Text maxCombo;
        public Text score;
        public Text perfectPercent;
        public Button playButton;
        public Button lastButton;
        public Button nextButton;
        public List<GameLevel> levels;
        public int curIndex;
        public bool m_locked;
        public GameObject img;
        public virtual void Fill(GameLevel level)
        {
                m_anim.skeletonDataAsset = level.UICard;
                maxCombo.text=level.maxCombo.ToString();
                score.text=level.score.ToString();
                perfectPercent.text=level.perfectPercent.ToString("00%");
                m_anim.Initialize(true);
                if(!level.locked){ playButton.gameObject.GetComponent<Image>().color=Color.white;}
                else
                {
                        playButton.gameObject.GetComponent<Image>().color = Color.clear;
                }
                m_anim.AnimationState.SetAnimation(0,"idle",true);
        }

        public float timer;
        public bool locked
        {
                get { return m_locked; }
                set
                {
                        m_locked = value; 
                        
                }
        }

        public void Awake()
        {
                levels = GameManager.Instance.levels;
                curIndex = 0;
                Fill(levels[curIndex]);
                m_anim.AnimationState.SetAnimation(0,"idle",true);
                lastButton.onClick.AddListener(Last);
                nextButton.onClick.AddListener(Next);
                playButton.onClick.AddListener(() =>
                {
                        if (!levels[curIndex].locked)
                        {
                                GameManager.Instance.PlayEffect(0);
                                GameManager.Instance.Load(levels[curIndex].scene);
                        }
                });
                timer = 0;

        }

        public void Update()
        {
                timer += Time.deltaTime;
                if (timer > 60f)
                {
                        timer = 0;
                        GameManager.Instance.Load("Home");
                }
        }

        protected void Last()
        {
                curIndex--;
                m_anim.AnimationState.SetAnimation(0, "l-shake", false);
                GameManager.Instance.PlayEffect(1);
                if (curIndex < 0)
                {
                        StartCoroutine(ChangeCard(levels.Count-1));
                }
                else
                {
                        StartCoroutine(ChangeCard(curIndex));
                }
        }
        protected IEnumerator ChangeCard(int index)
        {
                yield return new WaitForSeconds(changeTime);
                curIndex = index;
                Fill(levels[curIndex]);
        }
        protected void Next()
        {
                curIndex++;
                m_anim.AnimationState.SetAnimation(0,"r-shake",false);
                GameManager.Instance.PlayEffect(1);
                if (curIndex >levels.Count-1)
                {
                        StartCoroutine(ChangeCard(0));
                }
                else
                {
                        StartCoroutine(ChangeCard(curIndex));
                }
        }

        public void OPen()
        {
                img.SetActive(!img.activeSelf);
        }
}