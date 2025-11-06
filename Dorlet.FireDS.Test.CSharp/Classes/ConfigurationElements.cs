using System.Configuration;

namespace Dorlet.FireDS.Test
{
    public class ConfigurationElements : ConfigurationSection
    {
        [ConfigurationProperty("", IsRequired = false, IsDefaultCollection = true)]
        public ElementsCollection Elements
        {
            get { return (ElementsCollection)this[""]; }
            set { this[""] = value; }
        }
    }

    public class ElementsCollection : ConfigurationElementCollection
    {
        protected override ConfigurationElement CreateNewElement()
        {
            return new Element();
        }

        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((Element)element).Id;
        }
    }

    public class Element : ConfigurationElement
    {
        [ConfigurationProperty("id", IsKey = false, IsRequired = false)]
        public string Id
        {
            get { return (string)this["id"]; }
            set { this["id"] = value; }
        }

        [ConfigurationProperty("central", IsRequired = true)]
        public string Central
        {
            get { return (string)this["central"]; }
            set { this["central"] = value; }
        }

        [ConfigurationProperty("lazo", IsRequired = true)]
        public string Lazo
        {
            get { return (string)this["lazo"]; }
            set { this["lazo"] = value; }
        }

        [ConfigurationProperty("tipo", IsRequired = true)]
        public string TipoElemento
        {
            get { return (string)this["tipo"]; }
            set { this["tipo"] = value; }
        }

        [ConfigurationProperty("numI", IsRequired = true)]
        public string NumI
        {
            get { return (string)this["numI"]; }
            set { this["numI"] = value; }
        }

        [ConfigurationProperty("numF", IsRequired = true)]
        public string NumF
        {
            get { return (string)this["numF"]; }
            set { this["numF"] = value; }
        }
    }
}
