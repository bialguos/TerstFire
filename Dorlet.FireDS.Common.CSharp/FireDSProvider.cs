using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Dorlet.FireDS.Common
{
    public class FireDSProvider
    {
        private static List<SupportedFireDS> _SupportedFireList;
        private static Dictionary<FireDSType, SupportedFireDS> _supportedFireDictionary;

        private FireDSProvider()
        {
        }

        public struct SupportedFireDS
        {
            public string Description;
            public FireDSType Type;
            public string AssemblyName;
            public string AssemblyFolder;
            public string InstanceName;
        }

        public class Myobject
        {
            public object obj;
            public FireDSType Type;
        }

        private static Dictionary<FireDSType, SupportedFireDS> SupportedFireDictionary
        {
            get
            {
                if (_supportedFireDictionary == null)
                {
                    SupportedFireDSList();
                }
                return _supportedFireDictionary;
            }
        }

        public static List<SupportedFireDS> SupportedFireDSList()
        {
            if (_SupportedFireList == null)
            {
                _supportedFireDictionary = new Dictionary<FireDSType, SupportedFireDS>();
                _SupportedFireList = SupportedFireDSListAll();

                foreach (SupportedFireDS sm in _SupportedFireList)
                {
                    _supportedFireDictionary.Add(sm.Type, sm);
                }
            }
            return _SupportedFireList;
        }

        private static List<SupportedFireDS> SupportedFireDSListAll()
        {
            List<SupportedFireDS> list = new List<SupportedFireDS>();
            SupportedFireDS supportedFires;

            supportedFires = new SupportedFireDS();
            supportedFires.Description = "*Emulator";
            supportedFires.Type = FireDSType.Emulador;
            supportedFires.AssemblyName = "Dorlet.FireDs.Emulator";
            supportedFires.InstanceName = "Emulator";
            list.Add(supportedFires);

            supportedFires.Description = "*Aguilera";
            supportedFires.Type = FireDSType.cdAguilera;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "Aguilera15";
            supportedFires.Type = FireDSType.cdAguilera15;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "Algorinet";
            supportedFires.Type = FireDSType.cdAlgorinet;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Bosch";
            supportedFires.Type = FireDSType.cdBosch;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "BoschOPC";
            supportedFires.Type = FireDSType.cdBoschOPC;
            supportedFires.AssemblyName = "Dorlet.FireDS.BoschOPC";
            supportedFires.InstanceName = "BoschOPC";
            list.Add(supportedFires);

            supportedFires.Description = "Cerberus";
            supportedFires.Type = FireDSType.cdCerberus;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Honeywell";
            supportedFires.Type = FireDSType.cdHoneywell;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Kilsen";
            supportedFires.Type = FireDSType.cdKilsen;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Notifier";
            supportedFires.Type = FireDSType.cdNotifier;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "Notifier ID3000";
            supportedFires.Type = FireDSType.cdNotifier328;
            supportedFires.AssemblyName = "Dorlet.FireDS.Notifier3000";
            supportedFires.InstanceName = "Notifier";
            list.Add(supportedFires);

            supportedFires.Description = "Notifier AFP400";
            supportedFires.Type = FireDSType.cdNotifierAFP400;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Notifier AM6000";
            supportedFires.Type = FireDSType.cdNotifierAM6000;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Notifier ID1000";
            supportedFires.Type = FireDSType.cdNotifierID1000;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Notifier Nueva";
            supportedFires.Type = FireDSType.cdNotifierNueva;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "*Zettler";
            supportedFires.Type = FireDSType.cdZettler;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "ZitonZCP2";
            supportedFires.Type = FireDSType.cdZitonZCP2;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "Esser";
            supportedFires.Type = FireDSType.cdEsser;
            supportedFires.AssemblyName = "";
            supportedFires.InstanceName = "";
            list.Add(supportedFires);

            supportedFires.Description = "KilsenIP";
            supportedFires.Type = FireDSType.cdKilsenIP;
            supportedFires.AssemblyName = "Dorlet.FireDS.KilsenIP";
            supportedFires.InstanceName = "ComunicacionKilsen";
            list.Add(supportedFires);

            supportedFires.Description = "DetNov CAD 150";
            supportedFires.Type = FireDSType.cdDetNov;
            supportedFires.AssemblyName = "Dorlet.FireDS.DetNov";
            supportedFires.InstanceName = "DetNov";
            list.Add(supportedFires);

            supportedFires.Description = "*Siemens OPC";
            supportedFires.Type = FireDSType.cdSiemensFS720;
            supportedFires.AssemblyName = "Dorlet.FireDS.Siemens720";
            supportedFires.InstanceName = "Siemens720";
            list.Add(supportedFires);

            supportedFires.Description = "Advantronic";
            supportedFires.Type = FireDSType.cdAdvantronic;
            supportedFires.AssemblyName = "Dorlet.FireDS.Advantronic";
            supportedFires.InstanceName = "Advant";
            list.Add(supportedFires);

            supportedFires.Description = "Advantronic Master";
            supportedFires.Type = FireDSType.cdAdvantronicMaster;
            supportedFires.AssemblyName = "Dorlet.FireDS.Advantronic";
            supportedFires.InstanceName = "Advant";
            list.Add(supportedFires);

            supportedFires.Description = "INIM Max";
            supportedFires.Type = FireDSType.cdINIMMax;
            supportedFires.AssemblyName = "Dorlet.FireDS.INIM";
            supportedFires.InstanceName = "INIM";
            list.Add(supportedFires);

            supportedFires.Description = "INIM Compact";
            supportedFires.Type = FireDSType.cdINIMCompact;
            supportedFires.AssemblyName = "Dorlet.FireDS.INIM";
            supportedFires.InstanceName = "INIM";
            list.Add(supportedFires);

            supportedFires.Description = "DetNov CAD 250";
            supportedFires.Type = FireDSType.cdDetNov250;
            supportedFires.AssemblyName = "Dorlet.FireDS.DetNov";
            supportedFires.InstanceName = "DetNov";
            list.Add(supportedFires);

            List<SupportedFireDS> list1 = new List<SupportedFireDS>();
            foreach (SupportedFireDS vItem in list)
            {
                if (!vItem.Description.Contains("*"))
                {
                    list1.Add(vItem);
                }
            }

            list1.Sort((x, y) => x.Description.CompareTo(y.Description));

            return list1;
        }

        public static IFireDS CreateInstance(FireDSType type)
        {
            IFireDS obj = null;

            if (SupportedFireDictionary.ContainsKey(type))
            {
                SupportedFireDS sm = SupportedFireDictionary[type];
                obj = (IFireDS)LoadComponent(sm.AssemblyName, sm.InstanceName);

                switch (sm.AssemblyName)
                {
                    case "Dorlet.FireDS.Advantronic":
                    case "Dorlet.FireDS.INIM":
                    case "Dorlet.FireDS.DetNov":
                        obj.type = type;
                        break;
                }
            }
            else
            {
                obj = (IFireDS)LoadComponent("Dorlet.FireDS.Estandar", "FireDSEstandar");
                obj.type = type;
            }

            return obj;
        }

        private static object LoadComponent(string pAssemblyName, string pIntanceName)
        {
            Assembly vAssembly;
            object vObj;

            try
            {
                System.Diagnostics.Debug.WriteLine("Loading Assenbly " + pAssemblyName);
                vAssembly = Assembly.Load(pAssemblyName);
                if (vAssembly == null)
                {
                    System.Diagnostics.Debug.WriteLine("Error Assembly " + pAssemblyName);
                    throw new Exception("Error Assenbly " + pAssemblyName);
                }
                System.Diagnostics.Debug.WriteLine("Creating Instance " + pAssemblyName + "." + pIntanceName);

                vObj = vAssembly.CreateInstance(pAssemblyName + "." + pIntanceName, false);
                if (vObj == null)
                {
                    throw new Exception("Error Instance " + pAssemblyName + "." + pIntanceName);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Excepción: " + ex.ToString());
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine("Excepción interna: " + ex.InnerException.ToString());
                }
                throw;
            }

            return vObj;
        }
    }
}
