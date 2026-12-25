using MdMyEditor.Models;

namespace MdMyEditor.Services;

public interface ISettingsService
{
    AppSettings Load();
    void Save(AppSettings settings);
}
