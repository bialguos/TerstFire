using System;
using System.IO;

namespace Dorlet.FireDS.Test
{
    public class FileCreate
    {
        private object lockerWrite = new object();
        private string mfolderPath;
        private string mfileName;

        public FileCreate(string folderPath, string filename)
        {
            mfolderPath = folderPath;
            mfileName = filename;
        }

        public void WriteFile(string Panel, string NGN, string NNN, string Tipo, string Numb, string SubN, string CompoundDateDesc)
        {
            lock (lockerWrite)
            {
                try
                {
                    string fullPath = Path.Combine(mfolderPath, mfileName);
                    string Linea = Panel + "," +
                                   NGN + "," +
                                   NNN + "," +
                                   Tipo + "," +
                                   Numb + "," +
                                   SubN + "," +
                                   CompoundDateDesc;

                    using (StreamWriter lector = new StreamWriter(fullPath, true))
                    {
                        lector.WriteLine(Linea);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al escribir el archivo: {ex.Message}");
                }
            }
        }
    }
}
