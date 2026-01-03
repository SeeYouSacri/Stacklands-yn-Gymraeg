using HarmonyLib;
using System;
using System.Collections;
using UnityEngine;

namespace SaveTranslationNS{
    public class InfernityTestingMod : Mod
    {
        public override void Ready()
        {
            files.SaveTranslation("stacklandLocalization",files.array2string(LocResources.Default.LocTable));
        }
    }

    public class files
    {
        public static string array2string(string[][] array)
            {
            string sout = "";
            foreach (string[] a in array)
            {
                foreach (string ar in a)
                {
                    sout += ar;
                    sout += "\t";
                }
                sout += "\n";
            }
            return sout;
            }

        public static bool SaveTranslation(string name, string content)
        {
            var path = Path.Combine(PlatformHelper.CurrentSavesDirectory, "SaveTranslation");
            FileHelper.MakeOrCreatePath(path);
            path = Path.Combine(path,name + ".tsv");
            try
            {
                File.WriteAllText(path, content);
            }
            catch (Exception arg)
            {
                Debug.Log($"Exception while writing file for Translation '{name}'. {arg}");
                return false;
            }
            return true;
        }
    }
}
