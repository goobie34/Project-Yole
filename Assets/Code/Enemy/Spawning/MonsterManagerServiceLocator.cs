using UnityEngine;
using UnityEngine.Events;

public class MonsterManagerServiceLocator : ServiceLocator<IMonsterManagerService>
{
    
}

public interface IMonsterManagerService
{
    public MonsterBlackboard GetBlackboard();
    public void AddMonsterCount(int delta);
    public UnityEvent GetMonsterSpawnTick();

    public Vector2 GetMonsterSpawnPosition();
}

public struct MonsterBlackboard
{
    public float dayNightFraction;

    public int monsterCount;

    public int progression;


    public float spawnProbMult;
}