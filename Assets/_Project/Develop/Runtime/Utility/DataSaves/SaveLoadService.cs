#region

using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class SaveLoadService : ISaveLoadService
    {
        private readonly IKeysProvider _keysProvider;
        private readonly IDataSerializer _serializer;
        private readonly IDataRepository _repository;

        public SaveLoadService(IKeysProvider keysProvider, IDataSerializer serializer, IDataRepository repository)
        {
            _keysProvider = keysProvider;
            _serializer = serializer;
            _repository = repository;
        }

        public async UniTask<TData> Load<TData>() where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();
            string serializedData = await _repository.Load(key);

            TData data = _serializer.Deserialize<TData>(serializedData);

            return data;
        }

        public async UniTask Save<TData>(TData data) where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();
            string serializedData = _serializer.Serialize(data);

            await _repository.Save(key, serializedData);
        }

        public async UniTask Remove<TData>() where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();

            await _repository.Remove(key);
        }

        public async UniTask<bool> Exists<TData>() where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();

            bool exists = await _repository.Exists(key);

            return exists;
        }
    }
}