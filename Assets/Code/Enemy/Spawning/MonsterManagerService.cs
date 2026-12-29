using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class MonsterManagerService : MonoBehaviour, IMonsterManagerService
{
    private MonsterBlackboard monsterBlackboard;

    private UnityEvent SpawnTick;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        monsterBlackboard.spawnProbMult = 1;

        MonsterManagerServiceLocator.Instance.Register(this);
    }

    public MonsterBlackboard GetBlackboard() => monsterBlackboard;

    public UnityEvent GetMonsterSpawnTick() => SpawnTick;
    public Vector2 GetMonsterSpawnPosition()
    {
        return Vector2.zero;
    }

    public void AddMonsterCount(int delta)
    {
        monsterBlackboard.monsterCount += delta;
    }


    

}
