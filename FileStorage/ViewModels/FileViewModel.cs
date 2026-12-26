using FileStorage.Models;

namespace FileStorage.ViewModels
{
    public class FileViewModel
    {
        IEnumerable<Folder> folders { get; set; }
        IEnumerable<UsersFile> files { get; set; }
    }
}
