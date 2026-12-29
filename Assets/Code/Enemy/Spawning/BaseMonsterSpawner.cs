using UnityEngine;
using System.Collections;
public class BaseMonsterSpawner : MonoBehaviour
{
    public Texture2D texture;
    public float textureScale = 0.06f;

    public Color Filter;

    public float spawnTimer = 3f;

    private float spawnTimerMult = 1f;

    public virtual float GetProbability()
    {
        if (MonsterManagerServiceLocator.Instance == null)
            return 0;

        if (MonsterManagerServiceLocator.Instance.TryGet(out var service))
            return 0;

        var pos = service.GetMonsterSpawnPosition();

        var mapValue = SampleSpawnTexture(pos);



        return mapValue * spawnTimerMult;
    }
    
    private void OnSpawnTick()
    {
        var r = Random.value;

        if (r < GetProbability()) Spawn();
    }


    protected virtual void Spawn()
    {

    }

    private void FixedUpdate()
    {
        Vector2 pos = new Vector2(transform.position.x, transform.position.z);

    }



    public float SampleSpawnTexture(Vector2 position)
    {
        var uv = position / textureScale - Vector2.one * 0.5f;
        
        var pix = texture.GetPixelBilinear(uv.x, uv.y);

        var result = pix * Filter;

        return result.r + result.g + result.b + result.a;
    }

    private IEnumerator CooldownTimer(float time)
    {
        spawnTimerMult = 0;

        yield return new WaitForSeconds(time * 60);

        spawnTimerMult = 1;
    }



}
