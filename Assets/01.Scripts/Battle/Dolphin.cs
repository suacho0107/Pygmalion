using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dolphin : Enemy //돌고래
{
    protected override void Awake()
    {
        base.Awake();
        mainPart = GetPart(PartType.FirstFin);
    }

    protected override IEnumerator EnemySkill()
    {
        ResetSkill();

        //공격 데이터 받아와서 먼저 WaterBarrage
        if (battleManager.lastAttackedPart == PartType.SecondHead || battleManager.lastAttackedPart == PartType.SecondFin || battleManager.lastAttackedPart == PartType.SecondTail)
        {
            if(!IsPartDestroyed(PartType.ThirdFin))
            {
                WaterBarrage(PartType.ThirdFin);
                yield break;
            }
        }
        else if (battleManager.lastAttackedPart == PartType.FirstHead || battleManager.lastAttackedPart == PartType.FirstFin || battleManager.lastAttackedPart == PartType.FirstTail)
        {
            if (!IsPartDestroyed(PartType.SecondFin))
            {
                WaterBarrage(PartType.SecondFin);
                yield break;
            }
        }

        //파괴 로직 구현
        AddSkill(1f, () => WaterJet(PartType.SecondHead), IsPartDestroyed(PartType.ThirdHead) && !IsPartDestroyed(PartType.SecondHead));
        AddSkill(1f, () => RagingWave(PartType.SecondFin), IsPartDestroyed(PartType.ThirdFin) && !IsPartDestroyed(PartType.SecondFin));
        AddSkill(1f, () => Splash(PartType.SecondTail), IsPartDestroyed(PartType.ThirdTail) && !IsPartDestroyed(PartType.SecondTail));
        AddSkill(1f, () => WaterJet(PartType.FirstHead), IsPartDestroyed(PartType.SecondHead) && !IsPartDestroyed(PartType.FirstHead));
        AddSkill(1f, () => RagingWave(PartType.FirstFin), IsPartDestroyed(PartType.SecondFin) && !IsPartDestroyed(PartType.FirstFin));
        AddSkill(1f, () => Splash(PartType.FirstTail), IsPartDestroyed(PartType.SecondTail) && !IsPartDestroyed(PartType.FirstTail));

        if (skills.Count > 0)
        {
            RandomSkill(SkillSelectionType.Weight);
            yield break;
        }

        //else if (IsPartDestroyed(PartType.ThirdHead) && !IsPartDestroyed(PartType.SecondHead))
        //{
        //    WaterJet(PartType.SecondHead);
        //}
        //else if (IsPartDestroyed(PartType.ThirdFin) && !IsPartDestroyed(PartType.SecondFin))
        //{
        //    if (Random.value <= 0.2f)
        //    {
        //        RagingWave(PartType.SecondFin);
        //    }
        //}
        //else if (IsPartDestroyed(PartType.ThirdTail) && !IsPartDestroyed(PartType.SecondTail))
        //{
        //    if (Random.value <= 0.2f)
        //    {
        //        Splash(PartType.SecondTail);
        //    }
        //}
        //else if (IsPartDestroyed(PartType.SecondHead) && !IsPartDestroyed(PartType.FirstHead))
        //{
        //    WaterJet(PartType.FirstHead);
        //}
        //else if (IsPartDestroyed(PartType.SecondFin) && !IsPartDestroyed(PartType.FirstFin))
        //{
        //    if (Random.value <= 0.2f)
        //    {
        //        RagingWave(PartType.FirstFin);
        //    }
        //}
        //else if (IsPartDestroyed(PartType.SecondTail) && !IsPartDestroyed(PartType.FirstTail))
        //{
        //    if (Random.value <= 0.2f)
        //    {
        //        Splash(PartType.FirstTail);
        //    }
        //}
        else
        {
            //상시 로직 구현
            AddSkill(0.2f, () => RagingWave(PartType.ThirdFin), !IsPartDestroyed(PartType.ThirdFin));
            AddSkill(0.2f, () => Splash(PartType.ThirdTail), !IsPartDestroyed(PartType.ThirdTail));

            if (!RandomProbabilitySkill() && !IsPartDestroyed(PartType.ThirdHead))
            {
                WaterJet(PartType.ThirdHead);
            }
        }

        yield return null;
    }

    #region Dolphin_Skills
    public void WaterJet(PartType _part) //물줄기 발사
    {
        StartCoroutine(battleUI.TypeWriter("돌고래가 당신에게 강한 물줄기를 뿜어냅니다."));

        int damage;
        if (_part == PartType.ThirdHead)
        {
            damage = 15;
        }
        else if (_part == PartType.SecondHead)
        {
            damage = 20;
                }
        else //if (_part == PartType.FirstHead)
        {
            damage = 25;
        }
        Deal(damage);
    }

    public void WaterBarrage(PartType _part) //물줄기 폭격
    {
        StartCoroutine(battleUI.TypeWriter("돌고래가 당신에게 해로운 물줄기를 뿜어냅니다.\n모든 일에는 순서가 있습니다."));

        //매 턴 최대체력 7% 감소
        // maxhp=maxhp*0.7

        int damage;
        if (_part == PartType.ThirdHead)
        {
            damage = 35;
        }
        else //if (_part == PartType.SecondHead)
        {
            damage = 40;
        }
        Deal(damage);
    }

    public void RagingWave(PartType _part) //요란한 파도
    {
        StartCoroutine(battleUI.TypeWriter("돌고래가 지느러미를 찰박이며 강한 파도를 일으킵니다.\n당신은 몸이 무거워집니다."));

        //다음 턴 반드시 후공
        //State 로직 손봐야 해서....

        int damage;
        if (_part == PartType.ThirdFin)
        {
            damage = 10;
        }
        else if (_part == PartType.SecondFin)
        {
            damage = 15;
        }
        else //if (_part == PartType.FirstFin)
        {
            damage = 20;
        }
        Deal(damage);
    }

    public void Splash(PartType _part) //찰박이기
    {
        StartCoroutine(battleUI.TypeWriter("돌고래가 꼬리를 귀엽게 찰박입니다.\n당신은 자신도 모르게 무장해제됩니다."));

        //다음 턴 반드시 후공
        //공격력 10% 증가
        //increaseAttackPoser는 Player거인가?
        //정신력 소폭 증가

        int damage;
        if (_part == PartType.ThirdTail)
        {
            damage = 5;
        }
        else if (_part == PartType.SecondTail)
        {
            damage = 10;
        }
        else //if (_part == PartType.FirstTail)
        {
            damage = 15;
        }
        Deal(damage);
    }
    #endregion
}
