using System.Configuration;

namespace Dorlet.FireDS.Test
{
    public class ConfigurationStations : ConfigurationSection
    {
        [ConfigurationProperty("", IsRequired = false, IsDefaultCollection = true)]
        public StationsCollection Stations
        {
            get { return (StationsCollection)this[""]; }
            set { this[""] = value; }
        }
    }

    public class StationsCollection : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new Station();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((Station)element).Id;
        }
    }

    public class Station : ConfigurationElement
    {
        [ConfigurationProperty("id", IsKey = false, IsRequired = true)]
        public string Id
        {
            get { return (string)this["id"]; }
            set { this["id"] = value; }
        }

        [ConfigurationProperty("ip", IsRequired = true)]
        public string IP
        {
            get { return (string)this["ip"]; }
            set { this["ip"] = value; }
        }

        [ConfigurationProperty("port", IsRequired = true)]
        public string Port
        {
            get { return (string)this["port"]; }
            set { this["port"] = value; }
        }

        [ConfigurationProperty("user", IsRequired = false)]
        public string User
        {
            get { return (string)this["user"]; }
            set { this["user"] = value; }
        }

        [ConfigurationProperty("password", IsRequired = false)]
        public string Password
        {
            get { return (string)this["password"]; }
            set { this["password"] = value; }
        }

        [ConfigurationProperty("central", IsRequired = false)]
        public string Central
        {
            get { return (string)this["central"]; }
            set { this["central"] = value; }
        }
    }
}
