#region

using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public interface IConfigsLoader
    {
        public UniTask LoadAsync(CancellationToken cancellationToken, Action<Dictionary<Type, object>> callback);
    }
}