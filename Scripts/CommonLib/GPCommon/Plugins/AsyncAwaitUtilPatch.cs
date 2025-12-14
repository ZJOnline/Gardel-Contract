using GPCommon;
using UnityAsyncAwaitUtil;
using UnityEngine;

// 注意：不要放到命名空间里面，会影响await
// 注意：不要放到命名空间里面，会影响await
// 注意：不要放到命名空间里面，会影响await


public class WaitForUpdateCustomRunner : CustomYieldInstruction
{
    public MonoBehaviour CoroutineRunner;

    public WaitForUpdateCustomRunner(MonoBehaviour runner)
    {
        CoroutineRunner = runner;
    }

    public override bool keepWaiting
    {
        get { return false; }
    }
}


public class WaitForSecondCustomRunner : YieldInstruction
{
    public MonoBehaviour CoroutineRunner;
    public float Time;

    public WaitForSecondCustomRunner(MonoBehaviour runner, float time)
    {
        CoroutineRunner = runner;
        Time = time;
    }
}


public static class AsyncAwaitUtilPatchExtension
{
    public static WaitForUpdateCustomRunner WaitForUpdate(this MonoBehaviour runner)
    {
        return new WaitForUpdateCustomRunner(runner);
    }

    public static WaitForSecondCustomRunner WaitForSeconds(this MonoBehaviour runner, float time)
    {
        return new WaitForSecondCustomRunner(runner, time);
    }

    public static IEnumeratorAwaitExtensions.SimpleCoroutineAwaiter GetAwaiter(
        this WaitForUpdateCustomRunner instruction)
    {
        return GetAwaiterReturnVoid(instruction, instruction.CoroutineRunner);
    }

    public static IEnumeratorAwaitExtensions.SimpleCoroutineAwaiter GetAwaiter(
        this WaitForSecondCustomRunner instruction)
    {
        var t = new WaitForSeconds(instruction.Time);
        return GetAwaiterReturnVoid(t, instruction.CoroutineRunner);
    }

    static IEnumeratorAwaitExtensions.SimpleCoroutineAwaiter GetAwaiterReturnVoid(object instruction,
        MonoBehaviour runner)
    {
        var awaiter = new IEnumeratorAwaitExtensions.SimpleCoroutineAwaiter();

        if (runner.IsDestroyed())
            return awaiter;

        var r = runner;
        if (!r.isActiveAndEnabled)
        {
            Debug.LogWarning($"{r.name} {r.gameObject.name} 没有激活，会导致协程启动失败。使用全局runner替换之，请速处理!");
            r = AsyncCoroutineRunner.Instance;
        }

        IEnumeratorAwaitExtensions.RunOnUnityScheduler(() => r.StartCoroutine(
            IEnumeratorAwaitExtensions.InstructionWrappers.ReturnVoid(awaiter, instruction)));
        return awaiter;
    }
}