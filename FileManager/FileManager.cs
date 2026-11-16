using TikMatchEnums;

namespace TikMatchFileManager;

public class FileManager : IFileManager
{
    public async Task<bool> SaveFile(string Path, FileType type)
    {
       if(string.IsNullOrEmpty(Path)) throw new ArgumentNullException(nameof(Path));
       return false;
    }
    public async Task<bool> DeleteFile(string Path)
    {
       if(string.IsNullOrEmpty(Path)) throw new ArgumentNullException(nameof(Path));
       return false;
    }

    public async Task<object> GetFile(string Path)
    {
       if(string.IsNullOrEmpty(Path)) throw new ArgumentNullException(nameof(Path));
       return false;
    }
}
