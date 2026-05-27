using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeDirectory.models
{
    [Serializable]
    public class AppSettings
    {
        public string LastSavedFile { get; set; }
        public DateTime LastSavedTime { get; set; }
        public bool AutoSave { get; set; } = true;
        public int AutoSaveInterval { get; set; } = 5; 
        public string DefaultSaveFormat { get; set; } = "json";
        public List<string> RecentFiles { get; set; } = new List<string>();
        public bool ShowInactive { get; set; } = false;
        public string LastDepartment { get; set; } = "Все";
        public WindowSettings Window { get; set; } = new WindowSettings();
    }

    public class WindowSettings
    {
        public int Width { get; set; } = 1024;
        public int Height { get; set; } = 768;
        public bool IsMaximized { get; set; } = false;
    }
    
        
    }

