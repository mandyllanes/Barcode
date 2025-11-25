using Barcode.Application.Applications;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainConsole
{
    public class AppBuilder
    {
        private static AppBase instance;
        public static AppBase getInstance(String name)
        {
            if (instance == null)
            {
                instance = Builder(name);
            }
            return instance;
        }
        private static AppBase Builder(string name)
        {
            switch (name)
            {
                case "IMPORT":
                    return new AppImport();
                case "CALCULATE":
                    return new AppCalculate();
                case "TESTING":
                    return new AppTesting();
                default:
                    return new AppBase();
            }
        }
    }
}
