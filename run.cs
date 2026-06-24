using System;
using System.Diagnostics;
using System.IO;
using System.Management;

namespace ServiceLauncher
{
    class Program
    {
        static void Main(string[] args)
        {
            // Menentukan direktori asli tempat executable dijalankan secara portable
            string launchDir = GetLaunchDir();

            if (!string.IsNullOrEmpty(launchDir))
            {
                Directory.SetCurrentDirectory(launchDir);
            }
            else
            {
                Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Memulai Layanan Ngrok dan MeshCentral");
            Console.WriteLine("==========================================");

            // Memeriksa dan mengonfigurasi authtoken Ngrok jika belum terpasang
            EnsureNgrokAuthtoken();

            // 1. Menjalankan Ngrok di jendela CMD baru
            Console.WriteLine("Menjalankan Ngrok...");
            try
            {
                ProcessStartInfo ngrokInfo = new ProcessStartInfo();
                ngrokInfo.FileName = "cmd.exe";
                ngrokInfo.Arguments = "/c start \"Ngrok Service\" ngrok.exe http 443";
                ngrokInfo.UseShellExecute = false;
                Process.Start(ngrokInfo);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal menjalankan Ngrok: " + ex.Message);
            }

            // 2. Memberikan jeda waktu agar Ngrok terhubung dan mendapatkan domain
            Console.WriteLine("Menunggu Ngrok untuk terhubung (5 detik)...");
            System.Threading.Thread.Sleep(5000);

            // 3. Menjalankan MeshCentral di jendela CMD utama
            Console.WriteLine("Menjalankan MeshCentral...");
            try
            {
                ProcessStartInfo meshInfo = new ProcessStartInfo();
                meshInfo.FileName = "node";
                meshInfo.Arguments = "node_modules/meshcentral";
                meshInfo.UseShellExecute = false; // Berjalan di jendela konsol yang sama

                using (Process meshProcess = Process.Start(meshInfo))
                {
                    if (meshProcess != null)
                    {
                        meshProcess.WaitForExit();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Gagal menjalankan MeshCentral: " + ex.Message);
            }

            Console.WriteLine("Press any key to continue . . . ");
            Console.ReadKey(true);
        }

        static void EnsureNgrokAuthtoken()
        {
            bool hasAuthtoken = false;

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            // Jalur konfigurasi default untuk Ngrok v3 dan v2 di Windows
            string configPathV3 = Path.Combine(localAppData, "ngrok", "ngrok.yml");
            string configPathV2 = Path.Combine(userProfile, ".ngrok2", "ngrok.yml");

            if (CheckAuthtokenInFile(configPathV3) || CheckAuthtokenInFile(configPathV2))
            {
                hasAuthtoken = true;
            }

            if (!hasAuthtoken)
            {
                Console.WriteLine("Ngrok authtoken belum terkonfigurasi.");
                Console.Write("Silakan paste authtoken Ngrok Anda: ");
                
                string input = Console.ReadLine();
                string token = input != null ? input.Trim() : null;

                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        ProcessStartInfo configInfo = new ProcessStartInfo();
                        configInfo.FileName = "ngrok.exe";
                        configInfo.Arguments = "config add-authtoken " + token;
                        configInfo.UseShellExecute = false;
                        configInfo.CreateNoWindow = true;
                        configInfo.RedirectStandardOutput = true;
                        configInfo.RedirectStandardError = true;

                        using (Process proc = Process.Start(configInfo))
                        {
                            if (proc != null)
                            {
                                proc.WaitForExit();
                                string output = proc.StandardOutput.ReadToEnd();
                                string error = proc.StandardError.ReadToEnd();
                                
                                if (!string.IsNullOrEmpty(output))
                                {
                                    Console.WriteLine(output.Trim());
                                }
                                if (!string.IsNullOrEmpty(error))
                                {
                                    Console.WriteLine(error.Trim());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Gagal mengonfigurasi authtoken: " + ex.Message);
                    }
                }
                else
                {
                    Console.WriteLine("Authtoken tidak dimasukkan. Melanjutkan proses...");
                }
            }
        }

        static bool CheckAuthtokenInFile(string path)
        {
            if (!File.Exists(path)) return false;
            try
            {
                string[] lines = File.ReadAllLines(path);
                foreach (string line in lines)
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("authtoken:") && trimmed.Length > "authtoken:".Length)
                    {
                        string tokenVal = trimmed.Substring("authtoken:".Length).Trim();
                        if (!string.IsNullOrEmpty(tokenVal))
                        {
                            return true;
                        }
                    }
                }
            }
            catch
            {
                // Mengabaikan error jika file tidak dapat diakses
            }
            return false;
        }

        static string GetLaunchDir()
        {
            try
            {
                int currentPid = Process.GetCurrentProcess().Id;
                string res = "";

                while (currentPid != 0)
                {
                    string query = string.Format("SELECT ParentProcessId, ExecutablePath FROM Win32_Process WHERE ProcessId = {0}", currentPid);
                    using (var searcher = new ManagementObjectSearcher(query))
                    using (var results = searcher.Get())
                    {
                        bool found = false;
                        foreach (ManagementObject process in results)
                        {
                            found = true;
                            object execPathObj = process["ExecutablePath"];
                            object parentPidObj = process["ParentProcessId"];

                            string val = execPathObj != null ? execPathObj.ToString() : "";
                            int parentPid = parentPidObj != null ? Convert.ToInt32(parentPidObj) : 0;

                            if (!string.IsNullOrEmpty(val))
                            {
                                string lowerVal = val.ToLower();
                                if (!lowerVal.EndsWith("powershell.exe") &&
                                    !lowerVal.EndsWith("cmd.exe") &&
                                    !lowerVal.EndsWith("wextract.exe") &&
                                    !lowerVal.EndsWith("explorer.exe") &&
                                    !lowerVal.Contains(@"\temp\") &&
                                    !lowerVal.StartsWith(@"c:\windows"))
                                {
                                    res = val;
                                    currentPid = 0; // Menghentikan loop terluar
                                    break;
                                }
                            }
                            currentPid = parentPid;
                        }

                        if (!found)
                        {
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(res))
                {
                    return Path.GetDirectoryName(res);
                }
            }
            catch
            {
                // Fallback jika terjadi kendala pada akses WMI
            }
            return null;
        }
    }
}