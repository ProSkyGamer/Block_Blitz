#region

using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.DataSaves
{
    public interface ISaveLoadService
    {
        public UniTask<TData> Load<TData>() where TData : ISaveData;
        public UniTask Save<TData>(TData data) where TData : ISaveData;
        public UniTask Remove<TData>() where TData : ISaveData;
        public UniTask<bool> Exists<TData>() where TData : ISaveData;
    }
}