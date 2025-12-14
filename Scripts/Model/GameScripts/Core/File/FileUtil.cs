using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class FileUtil
{
    /// <summary>
    /// 文件是否存在
    /// </summary>
    /// <param name="filePath"></param>
    public static bool IsExistFile(string filePath)
    {
        return File.Exists(filePath);
    }
    /// <summary>
    /// 目录是否存在
    /// </summary>
    /// <param name="directoryPath"></param>
    /// <returns></returns>
    public static bool IsExistDirectory(string directoryPath)
    {
        return Directory.Exists(directoryPath);
    }

    /// <summary>
    /// 创建一个目录
    /// </summary>
    /// <param name="directoryPath"></param>
    /// <returns></returns>
    public static void CreateDirectory(string directoryPath)
    {
        try
        {
            if (!IsExistDirectory(directoryPath))
            {
                string parentPath = Directory.GetParent(directoryPath).FullName;
                if(!string.IsNullOrEmpty(parentPath) && !IsExistDirectory(parentPath))
                {
                    CreateDirectory(parentPath);
                }
                Directory.CreateDirectory(directoryPath);
            }
        }
        catch(Exception ex)
        {
            Debug.LogException(ex);
        }
    }

    public static string GetProjectRelativePath(string tar)
    {
        return tar.Replace(Application.dataPath,"Assets");
    }

    public static bool WriteAllText(string path, string content)
    {
        try
        {
            FileInfo fileInfo = new FileInfo(path);
            CreateDirectory(fileInfo.Directory.FullName);
            File.WriteAllText(path, content);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
        }
        return false;
    }

    public static string ReadAllText(string path)
    {
        return File.ReadAllText(path);
    }

    #region 获取一个文件的长度
    /// <summary> 
    /// 获取一个文件的长度,单位为Byte 
    /// </summary> 
    /// <param name="filePath">文件的绝对路径</param>         
    public static int GetFileSize(string filePath)
    {
        //创建一个文件对象 
        FileInfo fi = new FileInfo(filePath);
        //获取文件的大小 
        return (int)fi.Length;
    }
    #endregion 

    #region 将文件读取到缓冲区中
    /// <summary> 
    /// 将文件读取到缓冲区中 
    /// </summary> 
    /// <param name="filePath">文件的绝对路径</param> 
    public static byte[] FileToBytes(string filePath)
    {
        //创建一个文件流 
        FileInfo fi = new FileInfo(filePath);
        //获取文件的大小  
        int fileSize = (int)fi.Length;
        //创建一个临时缓冲区 
        byte[] buffer = new byte[fileSize];

        FileStream fs = fi.Open(FileMode.Open);
        try
        {
            //将文件流读入缓冲区 
            fs.Read(buffer, 0, fileSize);
            return buffer;
        }
        catch (IOException ex)
        {
            Debug.LogError(ex);
            throw ex;
        }
        finally
        {
            //关闭文件流 
            fs.Close();
        }
    }

    public static async Task<byte[]> FileToBytesAsync(string filePath)
    {
        //创建一个文件流 
        FileInfo fi = new FileInfo(filePath);
        //获取文件的大小  
        int fileSize = (int)fi.Length;
        //创建一个临时缓冲区 
        byte[] buffer = new byte[fileSize];

        FileStream fs = fi.Open(FileMode.Open);
        try
        {
            //将文件流读入缓冲区 
            await fs.ReadAsync(buffer, 0, fileSize);
            return buffer;
        }
        catch (IOException ex)
        {
            Debug.LogError(ex);
            throw ex;
        }
        finally
        {
            //关闭文件流 
            fs.Close();
        }
    }

    #endregion

    #region 将缓冲区中写到文件
    /// <summary> 
    /// 将缓冲区中写到文件
    /// </summary> 
    /// <param name="filePath">文件的绝对路径</param> 
    public static void BytesToFile(byte[] bytes, string filePath)
    {
        FileStream fs = new FileStream(filePath, FileMode.OpenOrCreate);
        try
        {
            //将文件流读入缓冲区 
            fs.Write(bytes, 0, bytes.Length);
        }
        catch (IOException ex)
        {Debug.LogError(ex);
            throw ex;
        }
        finally
        {
            //关闭文件流 
            fs.Flush();
            fs.Close();
        }
    }
    #endregion
}
