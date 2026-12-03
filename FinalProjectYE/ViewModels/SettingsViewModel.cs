using System.Collections.Generic;
using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace FinalProjectYE.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    public List<string> Themes { get; set; }

    private string selectedTheme;

    public string SelectedTheme
    {
        get
        {
            return selectedTheme;
        }

        set
        {
            if (selectedTheme != value)
            {
                selectedTheme = value;

                OnPropertyChanged();

                ChangeTheme();
            }
        }
    }

    public SettingsViewModel()
    {
        Themes = new List<string>
        {
            "Default",
            "Light",
            "Dark"
        };

        SelectedTheme = "Default";
    }

    private void ChangeTheme()
    {
        if (Application.Current == null)
        {
            return;
        }

        if (SelectedTheme == "Light")
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
        else if (SelectedTheme == "Dark")
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Unspecified;
        }
    }
}
