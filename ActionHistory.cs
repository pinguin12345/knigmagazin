using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace Shoes
{
    internal sealed class HistoryEntry
    {
        public string Entity { get; set; }
        public int EntityId { get; set; }
        public string Description { get; set; }
        public Action Undo { get; set; }
        public Action Redo { get; set; }
    }

    internal static class ActionHistory
    {
        private const int MaxDepth = 10;
        private static readonly List<HistoryEntry> UndoStack = new List<HistoryEntry>();
        private static readonly List<HistoryEntry> RedoStack = new List<HistoryEntry>();

        public static bool CanUndo => UndoStack.Count > 0;
        public static bool CanRedo => RedoStack.Count > 0;

        public static void Push(HistoryEntry entry)
        {
            UndoStack.Add(entry);
            if (UndoStack.Count > MaxDepth)
                UndoStack.RemoveAt(0);
            RedoStack.Clear();
        }

        public static string UndoLast(SqlConnection conn)
        {
            if (UndoStack.Count == 0) return null;

            HistoryEntry entry = UndoStack[UndoStack.Count - 1];
            UndoStack.RemoveAt(UndoStack.Count - 1);
            try
            {
                entry.Undo();
            }
            catch
            {
                UndoStack.Add(entry);
                throw;
            }
            RedoStack.Add(entry);
            if (RedoStack.Count > MaxDepth)
                RedoStack.RemoveAt(0);

            ActionJournal.Log(conn, AppSession.CurrentUser, "Отмена", entry.Entity, entry.EntityId, entry.Description);
            return entry.Description;
        }

        public static string RedoLast(SqlConnection conn)
        {
            if (RedoStack.Count == 0) return null;

            HistoryEntry entry = RedoStack[RedoStack.Count - 1];
            RedoStack.RemoveAt(RedoStack.Count - 1);
            try
            {
                entry.Redo();
            }
            catch
            {
                RedoStack.Add(entry);
                throw;
            }
            UndoStack.Add(entry);
            if (UndoStack.Count > MaxDepth)
                UndoStack.RemoveAt(0);

            ActionJournal.Log(conn, AppSession.CurrentUser, "Повтор", entry.Entity, entry.EntityId, entry.Description);
            return entry.Description;
        }
    }

    internal static class PhotoStore
    {
        private static string DirectoryPath =>
            Path.Combine(Application.StartupPath, "resources", "img");

        public static byte[] Read(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename)) return null;
            try
            {
                string path = Path.Combine(DirectoryPath, filename);
                return File.Exists(path) ? File.ReadAllBytes(path) : null;
            }
            catch
            {
                return null;
            }
        }

        public static void Write(string filename, byte[] bytes)
        {
            if (string.IsNullOrWhiteSpace(filename) || bytes == null) return;
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                File.WriteAllBytes(Path.Combine(DirectoryPath, filename), bytes);
            }
            catch
            {
            }
        }

        public static void Delete(string filename)
        {
            if (string.IsNullOrWhiteSpace(filename)) return;
            try
            {
                string path = Path.Combine(DirectoryPath, filename);
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }
    }
}
