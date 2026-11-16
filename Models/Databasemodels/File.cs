
using TikMatchEnums;

namespace FileModels;

public class SystemFile
{
   public Guid FileId {get;set;}
   public FileType Type {get;set;} 
   public Guid TypeId {get;set;}
   public string FilePath {get;set;} = string.Empty;
   public DateTime SavedAt {get;set;}

}