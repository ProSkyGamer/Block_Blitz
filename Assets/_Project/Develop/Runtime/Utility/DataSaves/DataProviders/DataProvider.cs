#region

using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.DataSaves.DataProviders
{
    public abstract class DataProvider<TData> where TData : ISaveData
    {
        private readonly ISaveLoadService _saveLoadService;
        private TData _data;

        private readonly List<IDataReader<TData>> _readers = new();
        private readonly List<IDataWriter<TData>> _writers = new();

        public DataProvider(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }

        public void RegisterWriter(IDataWriter<TData> writer)
        {
            if (_writers.Contains(writer))
                throw new ArgumentException($"Writer already registered: {typeof(TData)}");

            _writers.Add(writer);
        }

        public void RegisterReader(IDataReader<TData> reader)
        {
            if (_readers.Contains(reader))
                throw new ArgumentException($"Reader already registered: {typeof(TData)}");

            _readers.Add(reader);
        }

        private void SendDataToReaders()
        {
            foreach (IDataReader<TData> reader in _readers)
            {
                reader.ReadFrom(_data);
            }
        }

        private void ReceiveDataFromWriters()
        {
            foreach (IDataWriter<TData> writer in _writers)
            {
                writer.WriteTo(_data);
            }
        }

        public async UniTask LoadAsync()
        {
            _data = await _saveLoadService.Load<TData>();

            SendDataToReaders();
        }

        public async UniTask SaveAsync()
        {
            ReceiveDataFromWriters();

            await _saveLoadService.Save<TData>(_data);
        }

        public async UniTask<bool> ExistsAsync()
        {
            return await _saveLoadService.Exists<TData>();
        }

        public void Reset()
        {
            _data = GetResetData();

            SendDataToReaders();
        }

        protected abstract TData GetResetData();
    }
}