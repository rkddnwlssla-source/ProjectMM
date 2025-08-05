using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Define;

public class ObjectManager
{
    //public HashSet<Hero> Heroes { get; } = new HashSet<Hero>();
    //public HashSet<Monster> Monsters { get; } = new HashSet<Monster>();

    public HashSet<Player> Hash_Player { get; } = new HashSet<Player>();
    public HashSet<Enemy> Hash_Enemy { get; } = new HashSet<Enemy>();
    public HashSet<Skill> Hash_Skill { get; } = new HashSet<Skill>();

    #region Roots
    public Transform GetRootTransform(string name)
    {
        GameObject root = GameObject.Find(name);
        if (root == null)
            root = new GameObject { name = name };

        return root.transform;
    }

    //public Transform HeroRoot { get { return GetRootTransform("@Heroes"); } }
    //public Transform MonsterRoot { get { return GetRootTransform("@Monsters"); } }

    public Transform PlayerRoot { get { return GetRootTransform("@Player"); } }
    public Transform EnemyRoot { get { return GetRootTransform("@Enemy"); } }
    public Transform SkillRoot { get { return GetRootTransform("@Skill"); } }
    #endregion

    //씬에서 오브젝트 hierarchy에 생성(배틀씬에서 사용예정)
    public T CreateObject<T>(Vector3 position) where T : BaseObject
    {
        string prefabName = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(prefabName);
        go.name = prefabName;
        go.transform.position = position;

        BaseObject obj = go.GetComponent<BaseObject>();

        if (obj.ObjectType == EObjectType.Character)
        {
            Character character = go.GetComponent<Character>();
            switch (character.CharacterType)
            {
                case ECharacterType.Player:
                    obj.transform.parent = PlayerRoot;
                    Player player = character as Player;
                    Hash_Player.Add(player);
                    break;
                case ECharacterType.Enemy:
                    obj.transform.parent = EnemyRoot;
                    Enemy enemy = character as Enemy;
                    Hash_Enemy.Add(enemy);
                    break;
            }
        }
        else if (obj.ObjectType == EObjectType.Skill)
        {
            Skill skill = go.GetComponent<Skill>();
            switch (skill.ESkillType)
            {
                case ESkillType.Attack:
                    obj.transform.parent = SkillRoot;
                    Skill attackSkill = skill as Skill;
                    Hash_Skill.Add(attackSkill);
                    break;
            }

            // TODO
        }


        else if (obj.ObjectType == EObjectType.Projectile)
        {
            // TODO
        }
        else if (obj.ObjectType == EObjectType.Item)
        {
            // TODO
        }

        return obj as T;
    }

    public T Spawn<T>(Vector3 position) where T : BaseObject
    {
        string prefabName = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(prefabName);
        go.name = prefabName;
        go.transform.position = position;

        BaseObject obj = go.GetComponent<BaseObject>();


        if (obj.ObjectType == EObjectType.Skill)
        {
            Skill skill = go.GetComponent<Skill>();

            go.name = skill.SkillName;

            switch (skill.ESkillType)
            {
                case ESkillType.Attack:
                    obj.transform.parent = SkillRoot;
                    Skill attackSkill = skill as Skill;
                    Hash_Skill.Add(attackSkill);
                    break;
            }

            // TODO
        }

        else if (obj.ObjectType == EObjectType.Projectile)
        {
            // TODO
        }


        return obj as T;
    }

    public T SpawnSkill<T>(Vector3 position, int skill_ID) where T : BaseObject
    {
        string prefabName = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(prefabName + skill_ID.ToString());
        go.name = prefabName;
        go.transform.position = position;

        BaseObject obj = go.GetComponent<BaseObject>();


        if (obj.ObjectType == EObjectType.Skill)
        {
            Skill skill = go.GetComponent<Skill>();

            go.name = skill.SkillName;

            switch (skill.ESkillType)
            {
                case ESkillType.Attack:
                    obj.transform.parent = SkillRoot;
                    Skill attackSkill = skill as Skill;
                    Hash_Skill.Add(attackSkill);
                    break;
            }

            // TODO
        }

        else if (obj.ObjectType == EObjectType.Projectile)
        {
            // TODO
        }


        return obj as T;
    }
    public T SpawnEnemySkill<T>(Vector3 position, int skill_ID) where T : BaseObject
    {
        string prefabName = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate("Enemy" + prefabName + (skill_ID).ToString());
        go.name = prefabName;
        go.transform.position = position;

        BaseObject obj = go.GetComponent<BaseObject>();


        if (obj.ObjectType == EObjectType.Skill)
        {
            Skill skill = go.GetComponent<Skill>();

            go.name = skill.SkillName;

            switch (skill.ESkillType)
            {
                case ESkillType.Attack:
                    obj.transform.parent = SkillRoot;
                    Skill attackSkill = skill as Skill;
                    Hash_Skill.Add(attackSkill);
                    break;
            }

            // TODO
        }

        else if (obj.ObjectType == EObjectType.Projectile)
        {
            // TODO
        }


        return obj as T;
    }
    public GameObject SpawnEnemySkillObject(Vector3 position, int skill_ID)
    {
        string prefabName = "EnemySkill" + skill_ID.ToString();
        GameObject go = Managers.Resource.Instantiate(prefabName);
        go.name = prefabName;
        go.transform.position = position;
        return go;
    }
    //public void Despawn<T>(T obj) where T : BaseObject
    //{
    //	EObjectType objectType = obj.ObjectType;

    //	if (obj.ObjectType == EObjectType.Creature)
    //	{
    //		Creature creature = obj.GetComponent<Creature>();
    //		switch (creature.CreatureType)
    //		{
    //			case ECreatureType.Hero:
    //				Hero hero = creature as Hero;
    //				Heroes.Remove(hero);
    //				break;
    //			case ECreatureType.Monster:
    //				Monster monster = creature as Monster;
    //				Monsters.Remove(monster);
    //				break;
    //		}
    //	}
    //	else if (obj.ObjectType == EObjectType.Projectile)
    //	{
    //		// TODO
    //	}
    //	else if (obj.ObjectType == EObjectType.Env)
    //	{
    //		// TODO
    //	}

    //	Managers.Resource.Destroy(obj.gameObject);
    //}
}
