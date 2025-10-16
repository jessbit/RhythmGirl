// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// //using OfficeOpenXml;
// using System.IO;
// using System;

// public class ReadExcel
// {
//     static bool isRead;
//     // static Dictionary<string, Item> items = new Dictionary<string, Item>();
//     // static Dictionary<string,int> storage = new Dictionary<string,int>();
//     public static void Read()
//     {
//         if (isRead) return;
//         ExcelWorksheet itemsSheet;
//         //string fileName = "Excel/Items.xlsx";
//         string root = Application.streamingAssetsPath/*.Replace("/", "\\")*/;
//         string path = Path.Combine(root, fileName);
//         var fileInfo = new FileInfo(path);
//         ExcelPackage package;
//         try
//         {
//             package = new ExcelPackage(fileInfo);
//         }
//         catch (Exception ex)
//         {
//             Debug.LogError($"Failed to load Excel: {ex.Message}\n{ex.StackTrace}");
//         }
//         package = new ExcelPackage(fileInfo);
//         var workbook = package.Workbook;

//         itemsSheet = workbook.Worksheets[1];

//         for (int row = 2;row <= itemsSheet.Dimension.End.Row; row++)
//         {
//             string[] inputs = new string[7]; 
//             for(int col = 1;col<= itemsSheet.Dimension.End.Column; col++)
//             {
//                 inputs[col] = itemsSheet.Cells[row, col].Text;
//             }

//             // Item temp = Factory.CreateItem(inputs, Factory.typeList[inputs[6]]);
//             // if (!items.ContainsKey(temp.itemID)) items.Add(temp.itemID,temp);
//         }
//         itemsSheet = workbook.Worksheets[2];
//         for (int row = 2; row <= itemsSheet.Dimension.End.Row; row++)
//         {
//             var inputs = new string[3];
//             for (int col = 1; col <= itemsSheet.Dimension.End.Column; col++)
//             {
//                 inputs[col] = itemsSheet.Cells[row, col].Text;
//             }
//             storage.Add(inputs[1], int.Parse(inputs[2]));
//         }
//         isRead = true;
//     }
//     // public static Dictionary<string, Item> ReadItems()
//     // {
//     //     return items;
//     // }
//     // public static Dictionary<string, int> ReadStorage()
//     // {
//     //     return storage;
//     // }
// }