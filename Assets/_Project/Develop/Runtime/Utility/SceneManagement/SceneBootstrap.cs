#region

using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public abstract class SceneBootstrap : MonoBehaviour
    {
        public abstract UniTask InitializeAsync(CancellationToken token);
        public abstract void Run();
    }
}