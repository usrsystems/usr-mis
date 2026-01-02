using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace USRImageMoverWorker
{
    public class ImageWorkerSettings
    {
        public List<FolderMapping> Mappings { get; set; } = new();
        public int IntervalSeconds { get; set; } = 30;
        public int OnlyOlderThanSeconds { get; set; } = 60;
    }

    public class FolderMapping
    {
        public string SourcePath { get; set; } = "";
        public string DestinationPath { get; set; } = "";
    }
}
