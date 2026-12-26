#region

using System.IO;
using Cysharp.Threading.Tasks;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class LocalFileDataRepository : IDataRepository
    {
        private readonly string _folderPath;
        private readonly string _fileExtension;

        public LocalFileDataRepository(string folderPath, string fileExtension)
        {
            _folderPath = folderPath;
            _fileExtension = fileExtension;
        }

        public async UniTask<string> Load(string key)
        {
            string text = await File.ReadAllTextAsync(GetFullPathFor(key));

            await UniTask.CompletedTask;

            return text;
        }

        public async UniTask Save(string key, string data)
        {
            await File.WriteAllTextAsync(GetFullPathFor(key), data);

            await UniTask.CompletedTask;
        }

        public async UniTask Remove(string key)
        {
            File.Delete(GetFullPathFor(key));

            await UniTask.CompletedTask;
        }

        public async UniTask<bool> Exists(string key)
        {
            bool exists = File.Exists(GetFullPathFor(key));

            await UniTask.CompletedTask;

            return exists;
        }

        private string GetFullPathFor(string key)
        {
            return $"{Path.Combine(_folderPath, key)}.{_fileExtension}";
        }
    }
}