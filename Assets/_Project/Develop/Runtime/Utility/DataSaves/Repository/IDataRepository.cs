#region

using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.DataSaves
{
    public interface IDataRepository
    {
        public UniTask<string> Load(string key);
        public UniTask Save(string key, string data);
        public UniTask Remove(string key);
        public UniTask<bool> Exists(string key);
    }
}