
using Android.Telephony;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using USR.Mobile.Interface;
using Android.Provider;
using Android.Content;

namespace USR.Mobile.Services
{
    public class ServiceImei : IServiceImei
    {

        public string GetDeviceIdentifier()
        {
            try
            {
                var context = Android.App.Application.Context;
                var deviceId = Settings.Secure.GetString(context.ContentResolver, Settings.Secure.AndroidId);
                return deviceId;
            }
            catch
            {
                return null;
            }
        }

        public string GetImei()
        {
            try
            {
                var context = Android.App.Application.Context;
                var manager = (TelephonyManager)context.GetSystemService(Android.Content.Context.TelephonyService);
                if (Android.OS.Build.VERSION.SdkInt >= Android.OS.BuildVersionCodes.O)
                {
                    return manager.Imei;
                }
                else
                {
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }
        public string GetSerialNumber()
        {
            try
            {
                
                var context = Android.App.Application.Context;

                TelephonyManager manager = (TelephonyManager)context.GetSystemService(Android.Content.Context.TelephonyService);

                return manager.DeviceId;
                
                return "";  
            }
            catch
            {
                return null;
            }
        }
        public string DeviceSoftwareVersion()
        {
            try
            {
                
                var context = Android.App.Application.Context;

                TelephonyManager manager = (TelephonyManager)context.GetSystemService(Android.Content.Context.TelephonyService);

                return manager.DeviceSoftwareVersion;
                
                return "";
            }
            catch
            {
                return null;
            }
        }

        public string SimSerialNumber()
        {
            try
            {
                
                var context = Android.App.Application.Context;

                TelephonyManager manager = (TelephonyManager)context.GetSystemService(Android.Content.Context.TelephonyService);

                return manager.SimSerialNumber;
                

                return "";
            }
            catch
            {
                return null;
            }
        }


    }
}

