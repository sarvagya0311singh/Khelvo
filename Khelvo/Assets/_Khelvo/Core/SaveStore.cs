using System;
using System.IO;
using UnityEngine;

namespace Khelvo.Core
{
    /// <summary>
    /// Reads and writes small save files. Each file holds a version number and the data as JSON.
    /// The previous good copy is kept as a backup. A damaged file is set aside, never thrown as an error.
    /// </summary>
    public sealed class SaveStore
    {
        private const string BackupEnding = ".bak";
        private const string TemporaryEnding = ".tmp";
        private const string DamagedEnding = ".damaged";

        private readonly string folder;

        public SaveStore(string folder) => this.folder = folder;

        /// <summary>
        /// Loads the newest good copy. <paramref name="upgrade"/> receives an old version number and its
        /// JSON, and returns the JSON for the next version. It is called once per version step.
        /// </summary>
        public bool TryLoad<T>(string key, int version, out T data, Func<T, bool> isValid = null,
            Func<int, string, string> upgrade = null) where T : class
        {
            string path = PathFor(key);
            return TryRead(path, version, isValid, upgrade, out data)
                || TryRead(path + BackupEnding, version, isValid, upgrade, out data);
        }

        /// <summary>Returns false if the phone could not write the file, for example when storage is full.</summary>
        public bool Write<T>(string key, int version, T data) where T : class
        {
            string path = PathFor(key);
            try
            {
                Directory.CreateDirectory(folder);
                var envelope = new Envelope { version = version, data = JsonUtility.ToJson(data) };
                File.WriteAllText(path + TemporaryEnding, JsonUtility.ToJson(envelope));

                // If the app dies between these steps, the backup is still there to load.
                if (File.Exists(path))
                {
                    File.Delete(path + BackupEnding);
                    File.Move(path, path + BackupEnding);
                }

                File.Move(path + TemporaryEnding, path);
                return true;
            }
            catch (Exception exception) when (IsFileProblem(exception))
            {
                Debug.LogWarning($"Could not write save '{key}': {exception.Message}");
                return false;
            }
        }

        public void Delete(string key)
        {
            string path = PathFor(key);
            try
            {
                File.Delete(path + BackupEnding);
                File.Delete(path);
            }
            catch (DirectoryNotFoundException)
            {
                // Nothing has been saved yet.
            }
            catch (Exception exception) when (IsFileProblem(exception))
            {
                Debug.LogWarning($"Could not delete save '{key}': {exception.Message}");
            }
        }

        public string PathFor(string key) => Path.Combine(folder, key + ".json");

        private static bool TryRead<T>(string path, int version, Func<T, bool> isValid,
            Func<int, string, string> upgrade, out T data) where T : class
        {
            data = null;
            try
            {
                if (!File.Exists(path))
                {
                    return false;
                }

                var envelope = JsonUtility.FromJson<Envelope>(File.ReadAllText(path));
                if (envelope == null || envelope.version < 1 || envelope.version > version
                    || string.IsNullOrEmpty(envelope.data))
                {
                    throw new InvalidDataException("The file has no usable version or data.");
                }

                string json = envelope.data;
                for (int from = envelope.version; from < version; from++)
                {
                    json = upgrade != null
                        ? upgrade(from, json)
                        : throw new InvalidDataException($"There is no upgrade from version {from}.");
                }

                T loaded = JsonUtility.FromJson<T>(json);
                if (loaded == null || (isValid != null && !isValid(loaded)))
                {
                    throw new InvalidDataException("The saved values are not valid.");
                }

                data = loaded;
                return true;
            }
            catch (Exception exception)
            {
                // Any problem here means "no save", because a bad file must never stop the app.
                Debug.LogWarning($"Ignored damaged save '{Path.GetFileName(path)}': {exception.Message}");
                SetAside(path);
                return false;
            }
        }

        private static void SetAside(string path)
        {
            try
            {
                File.Delete(path + DamagedEnding);
                File.Move(path, path + DamagedEnding);
            }
            catch (Exception exception) when (IsFileProblem(exception))
            {
                Debug.LogWarning($"Could not set aside '{Path.GetFileName(path)}': {exception.Message}");
            }
        }

        private static bool IsFileProblem(Exception exception) =>
            exception is IOException || exception is UnauthorizedAccessException;

        [Serializable]
        private sealed class Envelope
        {
            public int version;
            public string data;
        }
    }
}
