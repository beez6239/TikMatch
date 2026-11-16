
using TikMatchEnums;

namespace TikMatchFileManager;

public interface IFileManager
{
    public Task<bool> SaveFile(string Path, FileType type);
    public Task<object> GetFile(string Path);
    public Task<bool> DeleteFile(string Path);
}