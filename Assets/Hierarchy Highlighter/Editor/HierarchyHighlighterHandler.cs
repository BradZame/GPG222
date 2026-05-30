using UnityEditor;
using System.IO;
using System.Diagnostics;


namespace Hierarchy.Highlighter
{
    public class HierarchyHighlighterHandler : AssetPostprocessor
    {

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
        {
            const string NotesExtension = ".highlights.json";
            for (int i = 0; i < moved.Length; i++)
            {
                string oldPath = movedFrom[i];
                string newPath = moved[i];

                string oldSettings = Path.Combine(Path.GetDirectoryName(oldPath), "." + Path.GetFileNameWithoutExtension(oldPath) + NotesExtension);
                string newSettings = Path.Combine(Path.GetDirectoryName(newPath), "." + Path.GetFileNameWithoutExtension(newPath) + NotesExtension);

                if (File.Exists(oldSettings))
                {
                    File.Move(oldSettings, newSettings);
                    AssetDatabase.Refresh();
                }
            }

            foreach (var path in deleted)
            {
                string settingsPath = Path.Combine(Path.GetDirectoryName(path), "." + Path.GetFileName(path) + NotesExtension);
                if (File.Exists(settingsPath))
                {
                    File.Delete(settingsPath);
                    AssetDatabase.Refresh();
                }
            }
        }
    }
}