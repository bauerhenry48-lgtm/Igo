#define SwitchDev

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

using System;
using System.Runtime.InteropServices;

using System.Security.Cryptography;
namespace OYC.AutuSave
{
    public class Swtich_SaveData
    {

        public enum ResultType
        {
            Success,
            Error_No_Space,
            Error_UserID_Invalid,
            Error_Mount_Fail,
            Error_CreateFile_AlreadyExists,
            Error_OpenFile_Fail,
            Error_WriteFile_Fail,
            Error_PathNotFound,
            Error_Read_Fail,
            Error_CheckSum_of_SavedData,
        }

        private static bool initflag = false;
        static private nn.account.Uid userId;
        public nn.fs.FileHandle fileHandle = new nn.fs.FileHandle();
        static public bool isFullMemory = false;
        public string fileName = "";
        private int slot = -1;
        private string filePath;

        public delegate void event_Result(int slot, ResultType stats);
        static public event_Result event_result;

        const string c_mountName = "rabilabi";
        string mountName
        {
            get
            {
                return c_mountName + slot;
            }
        }
        private static Dictionary<int, Swtich_SaveData> saveSlots = new Dictionary<int, Swtich_SaveData>();

        public Swtich_SaveData(int slot)
        {
            this.slot = slot;
            fileName = "Slot_" + slot;
            if (saveSlots.ContainsKey(slot))
            {
                saveSlots[slot] = this;
            }
            else
            {
                saveSlots.Add(slot, this);
            }
            filePath = string.Format("{0}:/{1}", mountName, fileName);
        }

        public static Swtich_SaveData GetSlot(int slot, bool newFlag = false)
        {
            if (saveSlots.ContainsKey(slot))
            {
                return saveSlots[slot];
            }
            else
            {
                if (newFlag)
                {
                    return new Swtich_SaveData(slot);
                }
                else
                {
                    return null;
                    //throw new Exception("There is nothing registered in list of Swtich_SaveData."); //20171109
                }
            }
        }

        static public void CheckUser()
        {
#if UNITY_EDITOR && !SwitchDev
#elif UNITY_SWITCH
            if (initflag == true || userId.IsValid()) return;
            initflag = true;
            nn.account.Account.Initialize();
            #region open user Selection window

            #endregion
            #region New 7-1
            nn.Result result;

            bool fGet = false;

            int nCount = 0;
            nn.account.Account.GetUserCount(ref nCount);
            if (nCount == 1)
            {
                nn.account.Uid[] ids = new nn.account.Uid[1];
                result = nn.account.Account.ListAllUsers(ref nCount, ids);

                if (result.IsSuccess())
                {
                    userId = ids[0];
                    fGet = true;
                }
            }

            if (fGet == false)
            {
                while (true)
                {
                    result = nn.account.Account.ShowUserSelector(ref userId);
                    if (!result.IsSuccess())
                    {
                        continue;
                    }
                    break;
                }
            }
            nn.account.UserHandle uhandle = new nn.account.UserHandle();
            nn.account.Account.OpenUser(ref uhandle, userId);

            result = nn.fs.SaveData.Ensure(userId);
            if (nn.fs.SaveData.ResultUsableSpaceNotEnoughForSaveData.Includes(result))
            {
                isFullMemory = true;
                //result.abortUnlessSuccess();
            }
            else
            {
                isFullMemory = false;
            }
            //result.abortUnlessSuccess();
            #endregion 7-1
            //nn.Result result = nn.fs.SaveData.Mount(mountName, userId);
            //result.abortUnlessSuccess();
#endif
        }

        static public bool CheckSavedataSpaceEnough()
        {
#if UNITY_EDITOR && !SwitchDev
        return false;
#elif UNITY_SWITCH
            CheckUser();
            nn.Result result = nn.fs.SaveData.Ensure(userId);
            if (nn.fs.SaveData.ResultUsableSpaceNotEnoughForSaveData.Includes(result))
            {
                isFullMemory = true;
                //result.abortUnlessSuccess();
            }
            else
            {
                isFullMemory = false;
            }
            return !isFullMemory;
#else
        return true;
#endif
        }

        private ResultType readBytes(ref byte[] data)
        {
#if UNITY_EDITOR && !SwitchDev
        return readBytesWindow(ref data);
#elif UNITY_SWITCH
            #region


            if (isFullMemory) return ResultType.Success;
            nn.Result result = nn.fs.SaveData.Mount(mountName, userId);

            if (!result.IsSuccess())
            {
                return ResultType.Error_Mount_Fail;
            }

            nn.fs.EntryType entryType = 0;

            result = nn.fs.FileSystem.GetEntryType(ref entryType, filePath);

            if (nn.fs.FileSystem.ResultPathNotFound.Includes(result))
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_PathNotFound;
            }

            result = nn.fs.File.Open(ref fileHandle, filePath, nn.fs.OpenFileMode.Read);
            if (!result.IsSuccess())
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_OpenFile_Fail;
            }

            long fileSize = 0;
            result = nn.fs.File.GetSize(ref fileSize, fileHandle);
            data = new byte[fileSize];

            result = nn.fs.File.Read(fileHandle, 0, data, fileSize);
            if (!result.IsSuccess())
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_Read_Fail;
            }

            nn.fs.File.Close(fileHandle);
            if (data.equalsEnd(data.getCheckMD5()) == false)
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_CheckSum_of_SavedData;
            }

            nn.fs.FileSystem.Unmount(mountName);

            #endregion
            return ResultType.Success;
#else
            return readBytesWindow(ref data);
#endif
        }

        private ResultType writeBytes(byte[] data)
        {
#if UNITY_EDITOR && !SwitchDev
        return writeBytesWindow(data);
#elif UNITY_SWITCH
            if (isFullMemory) return ResultType.Success;
            data.copyEnd(data.getCheckMD5());
            nn.Result result = nn.fs.SaveData.Ensure(userId);
            if (nn.fs.SaveData.ResultUsableSpaceNotEnoughForSaveData.Includes(result))
                return ResultType.Error_No_Space;
            if (!userId.IsValid())
                return ResultType.Error_UserID_Invalid;

            result = nn.fs.SaveData.Mount(mountName, userId);
            if (!result.IsSuccess())
            {
                return ResultType.Error_Mount_Fail;
            }

            nn.fs.EntryType entryType = 0;
            if (nn.fs.FileSystem.ResultPathNotFound.Includes(nn.fs.FileSystem.GetEntryType(ref entryType, filePath)) == false)
            {
                nn.fs.File.Delete(filePath);
            }

            result = nn.fs.File.Create(filePath, data.Length);
            if (!result.IsSuccess())
            {
                if (nn.fs.FileSystem.ResultPathAlreadyExists.Includes(result) == false)
                {
                    nn.fs.FileSystem.Unmount(mountName);
                    return ResultType.Error_CreateFile_AlreadyExists;
                }
            }

            result = nn.fs.File.Open(ref fileHandle, filePath, nn.fs.OpenFileMode.Write);
            if (!result.IsSuccess())
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_OpenFile_Fail;
            }

            result = nn.fs.File.Write(fileHandle, 0, data, data.Length, nn.fs.WriteOption.Flush);
            if (!result.IsSuccess())
            {
                nn.fs.FileSystem.Unmount(mountName);
                return ResultType.Error_WriteFile_Fail;
            }

            nn.fs.File.Close(fileHandle);
            result = nn.fs.FileSystem.Commit(mountName);
            nn.fs.FileSystem.Unmount(mountName);
            return ResultType.Success;
#else
            return writeBytesWindow(data);
#endif
        }

        private ResultType readBytesWindow(ref byte[] data)
        {
            string path = Application.persistentDataPath + "/" + fileName;
            if (Application.platform == RuntimePlatform.WindowsEditor)
            {
                path = Application.dataPath + "/" + fileName;
            }
            if (System.IO.File.Exists(path) == false) { return ResultType.Success; }

            data = System.IO.File.ReadAllBytes(path);
            if (data.equalsEnd(data.getCheckMD5()) == false)
            {
                return ResultType.Error_CheckSum_of_SavedData;
            }
            return ResultType.Success;
        }
        private ResultType writeBytesWindow(byte[] data)
        {
            string path = Application.persistentDataPath + "/" + fileName;
            if (Application.platform == RuntimePlatform.WindowsEditor)
            {
                path = Application.dataPath + "/" + fileName;
            }
            if (System.IO.File.Exists(path) == true) { System.IO.File.Delete(path); }
            data.copyEnd(data.getCheckMD5());
            System.IO.File.WriteAllBytes(path, data);
            return ResultType.Success;
        }

        public T Read<T>() where T : struct
        {
            byte[] bytearr = ReadBytes();
            if (bytearr != null)
                return bytearr._toStruct<T>();
            else
                return new T();
        }
        public bool isOperateSuccess;
        public byte[] ReadBytes()
        {
            return ReadBytes(ref isOperateSuccess);
        }
        public byte[] ReadBytes(ref bool isSuccess)
        {
            CheckUser();
            byte[] bytearr = null;
            ResultType r = readBytes(ref bytearr);

            if (event_result != null)
                event_result(slot, r);
            if (r == ResultType.Success)
            {
                isSuccess = true;
                return bytearr;
            }
            else
            {
                isSuccess = false;
                return null;
            }

        }
        public void Write<T>(T str) where T : struct
        {
            Write(str._toBytes<T>());
        }
        public void Write(byte[] barr)
        {

        }

        public void Write_Byte(byte[] barr)
        {
#if UNITY_EDITOR && !SwitchDev
#elif UNITY_SWITCH
            // Nintendo Switch Guideline 0080
            UnityEngine.Switch.Notification.EnterExitRequestHandlingSection();
#endif
            ResultType r = writeBytes(barr);
            if (event_result != null) event_result(slot, r);
#if UNITY_EDITOR && !SwitchDev
#elif UNITY_SWITCH
            // Nintendo Switch Guideline 0080
            UnityEngine.Switch.Notification.LeaveExitRequestHandlingSection();
#endif
        }

        public void Write(byte[] barr, ref bool isSuccess)
        {
#if UNITY_EDITOR && !SwitchDev
#elif UNITY_SWITCH
            // Nintendo Switch Guideline 0080
            UnityEngine.Switch.Notification.EnterExitRequestHandlingSection();
#endif
            //        CheckUser();
            ResultType r = writeBytes(barr);
            isSuccess = r == ResultType.Success;
            if (event_result != null) event_result(slot, r);
#if UNITY_EDITOR && !SwitchDev
#elif UNITY_SWITCH
            // Nintendo Switch Guideline 0080
            UnityEngine.Switch.Notification.LeaveExitRequestHandlingSection();
#endif
        }
        public void Delete()
        {
#if UNITY_EDITOR && !SwitchDev
        string path = Application.persistentDataPath + "/" + fileName;
        if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            path = Application.dataPath + "/" + fileName;
        }
        if (System.IO.File.Exists(path) == true) { System.IO.File.Delete(path); }
#elif UNITY_SWITCH
            CheckUser();
            if (nn.fs.SaveData.Mount(mountName, userId).IsSuccess())
            {
                nn.fs.EntryType entryType = 0;
                if (nn.fs.FileSystem.ResultPathNotFound.Includes(nn.fs.FileSystem.GetEntryType(ref entryType, filePath)) == false)
                {
                    nn.fs.File.Delete(filePath);

                }
                nn.fs.FileSystem.Unmount(mountName);
            }
#else
        string path = Application.persistentDataPath + "/" + fileName;
        if (Application.platform == RuntimePlatform.WindowsEditor)
        {
            path = Application.dataPath + "/" + fileName;
        }
        if (System.IO.File.Exists(path) == true) { System.IO.File.Delete(path); }
#endif
        }
    }

    public static class OYC_Utils
    {
        public static bool equalsEnd(this byte[] data, byte[] target)
        {
            for (int i = 0; i < target.Length; i++)
            {
                if (data[data.Length - target.Length + i] != target[i])
                {
                    return false;
                }
            }
            return true;
        }

        public static byte[] getCheckMD5(this byte[] data, int count = -1, int offset = 0)
        {
            if (count < 0)
            {
                count = data.Length - 16;
            }
            using (var md5 = MD5.Create())
            {
                return md5.ComputeHash(data, offset, count);
            }
        }

        public static void copyEnd(this byte[] data, byte[] target)
        {
            for (int i = 0; i < target.Length; i++)
            {
                data[data.Length - target.Length + i] = target[i];
            }
        }

        public static T _toStruct<T>(this byte[] receiveData) where T : struct
        {
            IntPtr p = Marshal.AllocHGlobal(receiveData.Length);
            Marshal.Copy(receiveData, 0, p, receiveData.Length);
            T t = (T)Marshal.PtrToStructure(p, typeof(T));
            Marshal.FreeHGlobal(p);
            return t;
        }

        public static byte[] _toBytes<T>(this T str) where T : struct
        {
            int size = Marshal.SizeOf(str);
            byte[] arr = new byte[size];

            IntPtr ptr = Marshal.AllocHGlobal(size);
            Marshal.StructureToPtr(str, ptr, true);
            Marshal.Copy(ptr, arr, 0, size);
            Marshal.FreeHGlobal(ptr);
            return arr;
        }
    }
}