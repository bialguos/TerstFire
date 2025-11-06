using System;
using System.Collections.Specialized;
using System.IO;
using System.Xml;

namespace Dorlet.FireDS.Test
{
    public class ConfigurationSettings
    {
        private static NameValueCollection AppSettings;
        private static string ConfigFile;
        private static string mAppPath;
        private static XmlDocument oXml;
        private static bool CnfgCargada;

        public static string AppPath
        {
            get
            {
                if (string.IsNullOrEmpty(mAppPath))
                {
                    mAppPath = AppDomain.CurrentDomain.BaseDirectory;
                }
                return mAppPath;
            }
        }

        static ConfigurationSettings()
        {
            AppSettings = new NameValueCollection();
            ConfigFile = Path.Combine(AppPath, "Dorlet.FireDS.Test.exe.config");
            oXml = new XmlDocument();
        }

        private static void LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    AppSettings.Clear();
                    oXml.Load(ConfigFile);

                    XmlNodeList oList = oXml.GetElementsByTagName("appSettings");

                    foreach (XmlNode oNode in oList)
                    {
                        foreach (XmlNode oKey in oNode.ChildNodes)
                        {
                            if (!oKey.Name.Equals("#comment"))
                            {
                                AppSettings.Add(oKey.Attributes["key"].Value, oKey.Attributes["value"].Value);
                            }
                        }
                    }
                }

                CnfgCargada = true;
            }
            catch (Exception)
            {
            }
        }

        public static string GetSetting(string StrKey, string StrDefault)
        {
            if (!CnfgCargada)
            {
                LoadConfig();
            }

            string Value = AppSettings[StrKey];

            if (Value == null)
            {
                return StrDefault;
            }
            else
            {
                return Value;
            }
        }

        public static void SetSetting(string StrKey, string StrValue)
        {
            XmlNode Node = oXml.SelectSingleNode("configuration/appSettings/add[@key='" + StrKey + "']");
            Node.Attributes["value"].Value = StrValue;
            oXml.Save(ConfigFile);

            LoadConfig();
        }
    }
}
