using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public abstract class Enemy : MonoBehaviour
{
    #region References
    [Header("References")]
    [SerializeField] protected BattleManager battleManager;
    [SerializeField] protected BattleUI battleUI;
    [SerializeField] protected BattleSFX battleSFX;
    [SerializeField] protected Player player;
    #endregion

    #region Enemy Info
    [Header("Enemy Info")]
    public EnemyType enemyType;

    public int hp;
    private int maxHp;
    //[SerializeField] protected Image hpBar;
    [SerializeField] protected HpBarUI hpBar;
    #endregion

    #region Parts
    [Header("Parts")]
    public List<Part> parts = new();
    protected Part mainPart;
    #endregion

    #region Skill System
    protected enum SkillSelectionType
    {
        Probability,
        Weight
    }

    protected class SkillEntry
    {
        public float value;
        public Action skill;

        public SkillEntry(float value, Action skill)
        {
            this.value = value;
            this.skill = skill;
        }
    }

    [Header("Skill System")]
    protected List<SkillEntry> skills = new();

    protected float increaseAttackPower = 1.0f;
    #endregion

    #region Unity Methods
    protected virtual void Awake()
    {
        // 하위 파츠 자동 수집
        parts.AddRange(GetComponentsInChildren<Part>());
    }
    #endregion

    #region Initialization
    public void SetEnemy() // 전투 시작 시 1회 호출
    {
        increaseAttackPower = 1.0f;

        // 파츠 정렬
        parts.Sort((a, b) => a.sort.CompareTo(b.sort));

        maxHp = 0;

        foreach (Part part in parts)
        {
            part.SetPart();
            maxHp += part.maxHp;
        }

        hp = maxHp;
    }

    public void UpdateEnemy() // 매 턴마다 호출 (HP 갱신)
    {
        hp = 0;

        foreach (Part part in parts)
        {
            if (!part.IsDestroyed)
                hp += part.hp;
        }

        StartCoroutine(battleUI.UpdateHpBar(hpBar, hp, maxHp));
    }
    #endregion

    #region Turn Flow
    public IEnumerator StartTurn()
    {
        yield return new WaitForSeconds(0.3f);

        yield return EnemySkill();

        yield return new WaitUntil(() => !battleUI.isTyping);
        yield return new WaitForSeconds(1.5f);

        EndTurn();
    }

    private void EndTurn()
    {
        // 패배 조건
        if (player.hp <= 0)
        {
            battleManager.ChangeState(BattleManager.State.LOSE);
            return;
        }

        // 승리 조건
        if (IsMainPartDestroyed())
        {
            battleManager.ChangeState(BattleManager.State.WIN);
            return;
        }

        // 상태 처리
        if (player.isCharmed)
        {
            player.isCharmed = false;
            battleManager.ChangeState(BattleManager.State.ENEMYTURN);
        }
        else
        {
            battleManager.ChangeState(BattleManager.State.PLAYERTURN_START);
        }

    }
    #endregion

    #region Part Logic
    protected Part GetPart(PartType type)
    {
        return parts.Find(p => p.partType == type);
    }

    public bool IsPartDestroyed(PartType type)
    {
        Part part = GetPart(type);
        return part == null || part.IsDestroyed;
    }

    public bool IsMainPartDestroyed()
    {
        return mainPart == null || mainPart.IsDestroyed;
    }
    #endregion

    #region Skill Logic
    protected abstract IEnumerator EnemySkill();

    protected void AddSkill(float value, Action skill, bool partAlive)
    {
        if (!partAlive || value <= 0f)
        {
            return;
        }

        skills.Add(new SkillEntry(value, skill));
    }

    protected void RandomSkill(SkillSelectionType type)
    {
        if (skills.Count == 0)
        {
            return;
        }

        switch (type)
        {
            case SkillSelectionType.Probability:
                RandomProbabilitySkill();
                break;

            case SkillSelectionType.Weight:
                RandomWeightSkill();
                break;
        }
    }

    // 확률 기반
    protected bool RandomProbabilitySkill()
    {
        if (skills.Count == 0)
        {
            return false;
        }

        float randomValue = Random.value;
        float cumulativeProbability = 0f;

        foreach (SkillEntry skill in skills)
        {
            cumulativeProbability += skill.value;

            if (randomValue <= cumulativeProbability)
            {
                skill.skill();
                return true;
            }
        }

        return false;
    }

    //protected void RandomProbabilitySkill()
    //{
    //    List<SkillEntry> availableSkills = new();

    //    // 각 스킬의 발동 확률 개별 판정
    //    foreach (SkillEntry skill in skills)
    //    {
    //        if (Random.value <= skill.value)
    //        {
    //            availableSkills.Add(skill);
    //        }
    //    }

    //    skills.Clear();
    //    skills.AddRange(availableSkills);

    //    if (skills.Count == 0)
    //    {
    //        return;
    //    }

    //    skills[Random.Range(0, skills.Count)].skill();

    //    //// 발동에 성공한 스킬이 없다면 종료
    //    //if (availableSkills.Count == 0)
    //    //{
    //    //    return;
    //    //}

    //    //// 성공한 스킬 중 하나만 선택
    //    //SkillEntry selectedSkill =
    //    //    availableSkills[Random.Range(0, availableSkills.Count)];

    //    //selectedSkill.skill();
    //}

    //protected void AddSkill(float? probability, Action skill, bool partAlive)
    //{
    //    if (!partAlive)
    //    {
    //        return;
    //    }

    //    if (probability == null)
    //    {
    //        skills.Add(skill);
    //    }
    //    else if (Random.value <= probability)
    //    {
    //        skills.Add(skill);
    //    }
    //}

    //protected void RandomSkill()
    //{
    //    if (skills.Count <= 0)
    //    {
    //        return;
    //    }

    //    skills[Random.Range(0, skills.Count)]();
    //}

    // 가중치 기반
    protected bool RandomWeightSkill()
    {

        // 현재 살아있는 스킬들의 전체 가중치
        float totalWeight = 0f;

        foreach (SkillEntry skill in skills)
        {
            totalWeight += skill.value;
        }

        if (totalWeight <= 0f)
        {
            return false;
        }

        // 0 ~ totalWeight 사이에서 랜덤 선택
        float randomValue = Random.Range(0f, totalWeight);

        foreach (SkillEntry skill in skills)
        {
            randomValue -= skill.value;

            if (randomValue <= 0f)
            {
                skill.skill();
                return true;
            }
        }

        return false;
    }

    protected void ResetSkill()
    {
        skills.Clear();
    }
    #endregion

    #region Damage
    protected void Deal(int baseDamage)
    {
        battleSFX.Play(battleSFX.enemyAttack);

        int Damage = Mathf.RoundToInt(baseDamage * increaseAttackPower);
        player.Damaged(Damage);
    }

    public void Die()
    {
        hp = 0;
        StartCoroutine(battleUI.UpdateHpBar(hpBar, hp, maxHp));
    }
    #endregion
}
