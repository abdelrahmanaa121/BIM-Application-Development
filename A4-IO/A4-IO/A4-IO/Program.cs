using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A4_IO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sol of T1");
            t1();
            Console.WriteLine("Sol of T2");
            t2();
            Console.WriteLine("Sol of T3");
            t3();
            Console.WriteLine("Sol of T4");
            t4();
            Console.WriteLine("Sol of T5");
            t5();
            Console.WriteLine("Sol of T6");
            t6();
            Console.WriteLine("Sol of T7");
            t7();
            Console.WriteLine("Sol of T8");
            t8();



        }
        #region MyRegion
        static void copydirectory(string sourcepath, string destinationpath)
        {
            //copy all files in directory
            // 1- create direc
            Directory.CreateDirectory(destinationpath);

            // 2-copy all
            foreach (var filepath in Directory.GetFiles(sourcepath))
            {
                string filename = Path.GetFileName(filepath); //get file name only
                string filedespath = Path.Combine(destinationpath, filename); //combine strings and return it in path format
                File.Copy(filepath, filedespath, overwrite: true); //copy & overwrite
            }
            //copy all sub-files in directory
            foreach (var folderpath in Directory.GetDirectories(sourcepath))
            {
                string foldername = Path.GetFileName(folderpath);
                string folderdespath = Path.Combine(destinationpath, foldername);
                copydirectory(folderpath, folderdespath);// Recursive call
            }
        }

        static long GetFolderSize(string path)
        {
            //intiate var size = 0
            long size = 0;
            //add all files size
            foreach (string file in Directory.GetFiles(path))
            {
                FileInfo fileInfo = new FileInfo(file);
                size += fileInfo.Length;
            }
            //add all sub folders size
            foreach (string dir in Directory.GetDirectories(path))
            {
                size += GetFolderSize(dir);
            }
            return size;
        }
        static void lastmodif(string path)
        {
            try
            {
                string[] files = Directory.GetFiles(path);
                //last edit for files
                foreach (string file in files)
                {
                    DateTime lastmod = File.GetLastWriteTime(file);
                    Console.WriteLine($"File : {file} | last modified : {lastmod}");
                }
                //last edit for sub-folders
                string[] subdir = Directory.GetDirectories(path);
                foreach (string dir in subdir)
                {
                    DateTime lastmod = File.GetLastWriteTime(dir);
                    Console.WriteLine($"subfolder : {dir} || last modified : {lastmod}");

                    //recursive
                    GetFolderSize(dir);
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine("Error" + ex);
            }
        }
        static void countrvt(string path, ref int projectcount, ref int familycount)
        {
            try
            {
                //contains all .rvt file paths in the current folder
                string[] projectfiles = Directory.GetFiles(path,"*.rvt"); //use * to match and .rvt for extension so togther means match any file that end with .rvt
                //sum arrray index by length
                projectcount += projectfiles.Length;
                //count .rfa families
                string[] familyfile = Directory.GetFiles(path, "*.rfa");
                familycount += familyfile.Length;
                //apply recursive
                string[] subdir = Directory.GetDirectories(path);
                foreach (string dir in subdir)
                {
                    countrvt(dir, ref projectcount, ref familycount);
                }

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error" + ex);
            }
        }
        
        
            

        #endregion
        static void t1()
        {
            //Get name and date/time
            Console.Write("Your name: ");
            string name = Console.ReadLine();
            var date = DateTime.Now.ToShortDateString();
            var time = DateTime.Now.ToShortTimeString();
            //get file path
            Console.WriteLine("Your file path:(example : GreetingMessage.txt) ");
            string path = Console.ReadLine();
            //create  lines
            string[] lines =
            {
                $"{date} - {time}","",
                $"Dear Eng.{name}",
                "You are doing great so far",
                "Keep it up..!"
            };
            //write to file
            File.WriteAllLines(path, lines);
            Console.WriteLine("File have been created..!");
            //open the file
            Process.Start(new ProcessStartInfo
            {
                FileName=path,
                UseShellExecute = true
            });
            
        }
        static void t2()
        {
            //step 1 : get path and create file

            /*
            - use Path.combine to auyomatic add "\\" & safe to join strings as path 
            - use Environment to give system info (proviede by system.IO)
            - Use GetFolder to return string as a path
            - Environment.SpecialFolder.Desktop works as Enum value direct to my desktop*/
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop),"hiddenfile.txt");

            //step 2 : handle errors and write file

            /*
                use try { ... } catch (Exception ex) { ... } :
                try { ... }: Code inside this block might cause errors.
                catch (Exception ex): If an error happens, the program won’t crash; instead, it runs this block.
                Exception ex: Captures error details.
             */
            try
            {
                //write file
                File.WriteAllText(path,"This is a hidden file created for task 2");
                //get file attributes, the apply hide attribute
                /*
                    FileAttributes is an enum representing file properties (Hidden, ReadOnly, etc.).
                    File.GetAttributes(path) to Read the current attributes of the file at path.
                 */
                var attr = File.GetAttributes(path);

                //apply attr
                /*
                    File.SetAttributes() sets attributes on a file.
                    attrs | FileAttributes.Hidden:
                    The | is a bitwise OR operator to keeps existing attributes (attrs) and adds the Hidden attribute.
                 */
                File.SetAttributes(path, attr | FileAttributes.Hidden);

                //print

                Console.WriteLine($"Hidden file created at {path}");

            }
            
            //if any error hapened, jump the code and print out ex
            /*
             ex is just a var name
             ex.Mesage built in method in c#
             */

            catch (Exception ex)
            {
                Console.WriteLine("Error 404" + ex.Message);
                
            }
            
        }
        static void t3()
        {
            //auto get desktop path
            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            //ask for current name and new name
            Console.Write("Enter the current file name (with extension): ");
            string oldfilename = Console.ReadLine();
            Console.Write("Enter the new file name (with extension): ");
            string newfilename = Console.ReadLine();
            //use try as above
            try
            {
                //create full path for both files new and old
                string oldpath = Path.Combine(path, oldfilename);
                string newpath = Path.Combine(path, newfilename);
                //to rename use move (same dirctory)
                File.Move(oldpath, newpath);
                //print
                Console.WriteLine("File renamed..!");
                Console.WriteLine("old path : " + oldpath);
                Console.WriteLine("new path : " + newpath);

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error 404 " + ex.Message);
            }
        }
        static void t4()
        {
            Console.Write("Write full path to delete the folder: ");
            string path = Console.ReadLine();
            //check path 
            if (String.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("no path provided");
                return;
            }
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Directory is not exist");
                return;
            }
            Console.WriteLine("Warning..This will permanently  delete the folder with all of its content");
            Console.WriteLine(path);
            Console.WriteLine("Delete? (Y/N)");
            string userchoise = Console.ReadLine();
            if (!String.Equals(userchoise,"Y",StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Cancelled..");
                return;
            }
            try
            {
                /*use directory.delete from system.IO lib
                pass ur path and confirm delete all by set recursive to true
                (if recurisve sets to false that means file will not delete cuz its not empty)
                 */
                Directory.Delete(path, recursive: true);
                Console.WriteLine("File has been deleted..");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine("Permission Denied"+ex);
                Console.WriteLine("Try runnig this program as admin ");
            }
            catch(IOException ex)
            {
                Console.WriteLine("An IO error" + ex);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error"+ex);
            }
        }
        static void t5()
        {
            try
            {
                //sourcepath
                Console.Write("Enter source file path: ");
                string sourcepath = Console.ReadLine();
                //check  path 
                if (String.IsNullOrWhiteSpace(sourcepath))
                {
                    Console.WriteLine("no path provided");
                    return;
                }
                if (!Directory.Exists(sourcepath))
                {
                    Console.WriteLine("Directory is not exist");
                    return;
                }
                //destinationpath
                Console.Write("Enter destination file path: ");
                string destinationpath = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(destinationpath))
                {
                    Console.WriteLine("no path provided");
                    return;
                }
                //copy by call method created
                //use recursive call (because recursion is the easiest way to copy folders)
                copydirectory(sourcepath, destinationpath);
                Console.WriteLine("Copy Done.");

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error..!" + ex);
            }
        }
        static void t6()
        {
            
            try
            {
                Console.Write("Enter the path: ");
                string path = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(path))
                {
                    Console.WriteLine("No path provided");
                    return;
                }
                if (!Directory.Exists(path))
                {
                    Console.WriteLine("Directory does not exist");
                    return;
                }

                //to calculate folder size we use Recursive as we did for copy (apply the same logic)
                //recursion is calling function/method inside it self
                long foldersizeinbytes = GetFolderSize(path);
                double foldersizeinMB = foldersizeinbytes / (1024.0 * 1024.0);
                Console.Write($"File size in MB = {foldersizeinMB:F3}"); //F means refer point format & 3 to print only 3 numbers after didgit

            }
            catch (Exception ex)
            {

                Console.WriteLine("Error" + ex);
            }
        }
        static void t7()
        {
            Console.Write("Enter path: ");
            string path = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine("Path not valid");
                return;
            }
            //print which folder is being scanned
            Console.WriteLine($"\n listing last modifaction time in : {path}");
            //use recursive
            lastmodif(path);
        }
        static void t8()
        {
            //Get path
            Console.Write("Enter folder path: ");
            string path = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            {
                Console.WriteLine("Path not valid");
                return;
            }
            int family_count = 0, project_count = 0;
            countrvt(path, ref project_count, ref family_count); //use by pass by ref not by value to avoid count reset
            //print
            Console.WriteLine("\n This Folder has: ");
            Console.WriteLine($"{project_count} Revit Projects ");
            Console.WriteLine($"{family_count} Revit families ");
        }




    }
}
