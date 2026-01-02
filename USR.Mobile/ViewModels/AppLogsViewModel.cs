using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using USR.Mobile.Models;
using MvvmHelpers;
using USR.Mobile.Database;

namespace USR.Mobile.ViewModels
{
    public partial class AppLogsViewModel : LocalBaseViewModel
    {

        public ObservableRangeCollection<LogEntry> applogs = new ObservableRangeCollection<LogEntry>();

        public AppLogsViewModel()
        {
            LoadLogs();
        }
        public void LoadLogs()
        {
            var logs = new ObservableRangeCollection<LogEntry>();
            var log = new LogEntry
            {
                Id = 1000,
                Message = "OKEY",
                Timestamp = DateTime.Now,
                StackTrace = "OKEY"
            };

            logs.Add(log);

            LoadedMobileApLogs.AddRange(logs);
        }
        //public async void LoadLogs()
        //{
        //    var logs = new ObservableRangeCollection<LogEntry>();
        //       var log = new LogEntry();
        //        log.Id = 1;
        //        log.Message ="OKEY";
        //        log.Timestamp = DateTime.Now;
        //        log.StackTrace = "OKEY";

        //    logs.Add(log);
        //    //var alllogs =App.Database.GetTableRows<LogEntry>("LogEntry").ToList();
        //    //foreach (var item in alllogs)
        //    //{
        //    //    var hhitem = (LogEntry)item;
        //    //        logs.Add(hhitem);
        //    //}

        //    LoadedMobileApLogs.AddRange(logs);
        //}



        public ObservableRangeCollection<LogEntry> LoadedMobileApLogs
        {
            get { return applogs; }
            set => SetProperty(ref applogs, value);
        }

    }
}

