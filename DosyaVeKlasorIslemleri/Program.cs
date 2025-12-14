using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DosyaVeKlasorIslemleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Tanımlama

            //using System.IO; kütüphanesi içerisindeki sınıf ve komutlardır
            //Dosya Ve klasörlere erişim, okuma, yazma gibi işlemleri yönetebildiğimiz alandır

            #endregion

            //string txtDosya = @"C:\Alp/leBron.txt";
            //string wordDosya = @"C:\Alp/leBron.docx";
            //string resimDosya = @"C:\Alp/frog.jpg";

            //string klasor = @"C:\Alp";
            //string testKlasor = @"C:\Murtaza";

            //string surucu = "C://";

            #region FileInfo

            ////Bilgisayar içerisindeki Dosyalar hakkında bilgi almamızı sağlayan sınıftır
            //FileInfo txt = new FileInfo(txtDosya);
            //FileInfo word = new FileInfo(wordDosya);
            //FileInfo resim = new FileInfo(resimDosya);
            //FileInfo test = new FileInfo("c://Alp/murtaza.txt");

            //Console.WriteLine("Dosya Var Mı?");
            //Console.WriteLine("txt = " + txt.Exists);
            //Console.WriteLine("word = " + word.Exists);
            //Console.WriteLine("resim = " + resim.Exists);
            //Console.WriteLine("test = " + test.Exists);

            //Console.WriteLine("Dosya İsimleri");
            //Console.WriteLine("txt = " + txt.Name);
            //Console.WriteLine("word = " + word.Name);
            //Console.WriteLine("resim = " + resim.Name);
            //Console.WriteLine("test = " + test.Name);

            //Console.WriteLine("Dosya Uzantıları?");
            //Console.WriteLine("txt = " + txt.Extension);
            //Console.WriteLine("word = " + word.Extension);
            //Console.WriteLine("resim = " + resim.Extension);
            //Console.WriteLine("test = " + test.Extension);

            //Console.WriteLine("Klasör Adları");
            //Console.WriteLine("txt = " + txt.DirectoryName);
            //Console.WriteLine("word = " + word.DirectoryName);
            //Console.WriteLine("resim = " + resim.DirectoryName);
            //Console.WriteLine("test = " + test.DirectoryName);

            //Console.WriteLine("Dosya Yolları");
            //Console.WriteLine("txt = " + txt.FullName);
            //Console.WriteLine("word = " + word.FullName);
            //Console.WriteLine("resim = " + resim.FullName);
            //Console.WriteLine("test = " + test.FullName);

            //Console.WriteLine("Dosya Boyutu (Byte)");
            //Console.WriteLine("txt = " + txt.Length);
            //Console.WriteLine("word = " + word.Length);
            //Console.WriteLine("resim = " + resim.Length);
            ////Console.WriteLine("test = " + test.Length);

            //Console.WriteLine("Oluşturma Tarihi");
            //Console.WriteLine("txt = " + txt.CreationTime);
            //Console.WriteLine("word = " + word.CreationTime);
            //Console.WriteLine("resim = " + resim.CreationTime);
            //Console.WriteLine("test = " + test.CreationTime);


            //Console.WriteLine("Son Erişim Tarihi");
            //Console.WriteLine("txt = " + txt.LastAccessTime);
            //Console.WriteLine("word = " + word.LastAccessTime);
            //Console.WriteLine("resim = " + resim.LastAccessTime);
            //Console.WriteLine("test = " + test.LastAccessTime);

            //Console.WriteLine("Son Yazma Tarihi");
            //Console.WriteLine("txt = " + txt.LastWriteTime);
            //Console.WriteLine("word = " + word.LastWriteTime);
            //Console.WriteLine("resim = " + resim.LastWriteTime);
            //Console.WriteLine("test = " + test.LastWriteTime);

            //Console.WriteLine("Son Yazma Tarihi UTC");
            //Console.WriteLine("txt = " + txt.LastWriteTimeUtc);
            //Console.WriteLine("word = " + word.LastWriteTimeUtc);
            //Console.WriteLine("resim = " + resim.LastWriteTimeUtc);
            //Console.WriteLine("test = " + test.LastWriteTimeUtc);

            //Console.WriteLine("Sadece Okunabilir mi ?");
            //Console.WriteLine("txt = " + txt.IsReadOnly);
            //Console.WriteLine("word = " + word.IsReadOnly);
            //Console.WriteLine("resim = " + resim.IsReadOnly);
            //Console.WriteLine("test = " + test.IsReadOnly);


            #endregion

            #region DirectoryInfo

            //DirectoryInfo klasorBilgi = new DirectoryInfo(klasor);
            //DirectoryInfo testKlasorBilgi = new DirectoryInfo(testKlasor);

            //Console.WriteLine("Klasör Var mı = " + klasorBilgi.Exists);
            //Console.WriteLine("Klasör Var mı = " + testKlasorBilgi.Exists);

            //Console.WriteLine("Klasör Adı =" + klasorBilgi.Name);
            //Console.WriteLine("Klasör Yolu =" + klasorBilgi.FullName);
            //Console.WriteLine("Üst Klasör =" + klasorBilgi.Parent);
            //Console.WriteLine("Kök Klasör = " + klasorBilgi.Root);
            //Console.WriteLine("Oluşturma Tarihi = " + klasorBilgi.CreationTime);

            #endregion

            #region Drive Info

            //DriveInfo SurucuBilgi = new DriveInfo(surucu);

            //Console.WriteLine("İsim = " + SurucuBilgi.Name);
            //Console.WriteLine("Birim Etiketi = " + SurucuBilgi.VolumeLabel);
            //Console.WriteLine("Format = " + SurucuBilgi.DriveFormat);
            //Console.WriteLine("Türü = " + SurucuBilgi.DriveType);
            //Console.WriteLine("Alan = " + SurucuBilgi.TotalSize);
            //Console.WriteLine("Boş Alan = " + SurucuBilgi.TotalFreeSpace);
            //Console.WriteLine("Kullanılabilir Alan = " + SurucuBilgi.AvailableFreeSpace);

            #endregion

            #region Klasörleri Listeleme

            //DirectoryInfo di = new DirectoryInfo(surucu);

            //DirectoryInfo[] klasorler = di.GetDirectories();

            //List<DirectoryInfo> klasorKoleksiyon = di.GetDirectories().ToList();

            //foreach (DirectoryInfo klasor1 in klasorKoleksiyon)
            //{
            //    Console.WriteLine(klasor1.Name);
            //}

            #endregion

            #region Dosyaları Listeleme

            //DirectoryInfo di = new DirectoryInfo(surucu);

            //List<FileInfo> dosyalar = di.GetFiles().ToList();

            //foreach (FileInfo item in dosyalar)
            //{
            //    Console.WriteLine(item.Name);
            //}

            #endregion

            #region Directory

            //Directory Static bir sınıftır. Nesnesi tanımlamaz

            //Klasör Oluşturma
            //Directory.CreateDirectory("C://Deneme");

            //Klasör Silme
            //Directory.Delete("C://Deneme");

            //Directory.Move("C://Deneme", "C:/Users/303/Desktop/Deneme123");
            //Directory.Move("C:/Users/303/Desktop/Deneme123", "C:/Users/303/Desktop/Deneme");
            //Directory.Move("C:/Deneme", "C:/Users/303/Desktop/Deneme(1)");


            #endregion

            #region File

            //string txtDosya = "C:/Users/303/Desktop/selamBenGeldim.txt";
            ////File.Create(txtDosya);
            //File.Delete(txtDosya);


            #endregion

            #region StreamWriter

            ////Directory.CreateDirectory("C://Alp/Deneme/");

            //StreamWriter yazici = new StreamWriter("C://Alp/Deneme/Murtaza.txt",true);
            //yazici.WriteLine("Merhaba Dünyalı şşşşş ıııı üüüüçççç");
            ////yazici.Flush();
            ////yazici.WriteLine("Merhaba Dünya");
            //yazici.Close();

            #endregion

            #region Stream Reader

            StreamReader okuyucu = new StreamReader("C://Alp/frog.jpg");
            ////Console.WriteLine(okuyucu.Read());
            ////Console.WriteLine(okuyucu.ReadLine());
            ////Console.WriteLine(okuyucu.ReadLine());
            ////Console.WriteLine(okuyucu.ReadLine());


            Console.WriteLine(okuyucu.ReadToEnd());

            #endregion

           

        }
    }
}
