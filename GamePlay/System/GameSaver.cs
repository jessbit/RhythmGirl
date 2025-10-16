 using System;
 using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
 
[Serializable]
public class GameSaver 
{
   public enum Mode{ Binary, JSON, PlayerPrefs }

   public  Mode mode = Mode.Binary;
   public string fileName = "save";
   public string binaryFileExtension = "data";

   [SerializeField]protected static readonly int TotalSlots = 1;

   public void Save(GameData data, int index)
   {
       switch (mode)
       {
           default:
           case Mode.Binary:
               SaveBinary(data, index);
               break;
           case Mode.JSON:
               SaveJSON(data, index);
               break;
           case Mode.PlayerPrefs:
               SavePlayerPrefs(data, index);
               break;
       }
   }
   public GameData Load(int index)
   {
       switch (mode)
       {
           default:
           case Mode.Binary:
               return LoadBinary(index);
           case Mode.JSON:
               return LoadJSON(index);
           case Mode.PlayerPrefs:
               return LoadPlayerPrefs(index);
       }
   }
   public void Delete(int index)
   {
       switch (mode)
       {
           default:
           case Mode.Binary:
           case Mode.JSON:
               DeleteFile(index);
               break;
           case Mode.PlayerPrefs:
               DeletePlayerPrefs(index);
               break;
       }
   }

   public GameData[] LoadList()
   {
       var list = new GameData[TotalSlots];
       for (int i = 0; i < TotalSlots; i++)
       {
           var data = Load(i);

           if (data != null)
           {
               list[i] = data;
           }
       }

       return list;
   }

   protected void SaveBinary(GameData data, int index)
   {
       var path = GetFilePath(index);
       var formatter = new BinaryFormatter();
       var stream = new FileStream(path, FileMode.Create);
       formatter.Serialize(stream, data);
       stream.Close();
   }

   protected GameData LoadBinary(int index)
   {
       var path = GetFilePath(index);
       if (File.Exists(path))
       {
           var formatter = new BinaryFormatter();
           var stream = new FileStream(path, FileMode.Open);
           var data = formatter.Deserialize(stream);
           stream.Close();
           return data as GameData;
       }

       return null;
   }

   protected void SaveJSON(GameData data, int index)
   {
       var json = data.ToJSON();
       var path = GetFilePath(index);
       File.WriteAllText(path,json);
   }
   protected GameData LoadJSON(int index)
   {
       var path = GetFilePath(index);
       if (File.Exists(path))
       {
            var json = File.ReadAllText(path);
            return GameData.FromJson(json);
       }
       return null;
   }
   protected void DeleteFile(int index)
   {
       var path = GetFilePath(index);

       if (File.Exists(path))
       {
           File.Delete(path);
       }
   }
   protected void SavePlayerPrefs(GameData data, int index)
   {
       var json = data.ToJSON();
       var key = index.ToString();
       PlayerPrefs.SetString(key, json);
   }
   protected GameData LoadPlayerPrefs(int index)
   {
       var key = index.ToString();
       if (PlayerPrefs.HasKey(key))
       {
           var json = PlayerPrefs.GetString(key);
           return GameData.FromJson(json);
       }
       return null;
   }
   protected void DeletePlayerPrefs(int index)
   {
       var key = index.ToString();

       if (PlayerPrefs.HasKey(key))
       {
           PlayerPrefs.DeleteKey(key);
       }
   }
   protected string GetFilePath(int index)
   {
       var extension = mode == Mode.JSON ? "json" : binaryFileExtension;
       return Application.persistentDataPath + $"/{fileName}_{index}.{extension}";
   }
}
