
namespace ASPWorker
{
    public class FileData : IFileData
    {
        public async Task Create(string path)
        {
            using (var sw = new StreamWriter(path))
            {
                await Task.Delay(5000);
                await sw.WriteLineAsync("pato");
            }
        }
    }
}
