using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.IO;
using System.Globalization;
public static class ResolvePixels {
 public static byte[] Load(string file){
  using (var img=new Bitmap(file)){
   if(img.Width!=1200||img.Height!=900)throw new Exception("Size");
   var l=img.LockBits(new Rectangle(0,0,img.Width,img.Height),ImageLockMode.ReadOnly,PixelFormat.Format24bppRgb);
   try{if(l.Stride!=3600)throw new Exception("Stride");var raw=new byte[l.Stride*img.Height];Marshal.Copy(l.Scan0,raw,0,raw.Length);return raw;}
   finally{img.UnlockBits(l);}
  }
 }
 public static void Check(string path){
  using(var sw=new StreamWriter(Path.Combine(path,"Delta.tsv"))){
   sw.WriteLine("view\tmean_abs_rgb\tchange_over_3_px\tchange_over_15_px\tmax_channel\tmagenta_px\tblack_px");
   foreach(var on in Directory.GetFiles(path,"*-On.png")){
    var key=Path.GetFileNameWithoutExtension(on);
    var raw=Load(on);var old=Load(on.Substring(0,on.Length-6)+"Off.png");
    long total=0;int noticeable=0,large=0,peak=0,magenta=0,black=0;
    for(int j=0;j<raw.Length;j+=3){
     int max=0;
     for(int k=j;k<j+3;k++){int d=Math.Abs((int)old[k]-raw[k]);max=Math.Max(max,d);total+=d;}
     if(max>3)noticeable++;if(max>15)large++;peak=Math.Max(peak,max);
     if(raw[j]>247&&raw[j+1]<10&&raw[j+2]>247)magenta++;
     if(Math.Max(Math.Max(raw[j],raw[j+1]),raw[j+2])==0)black++;
    }
    sw.WriteLine(string.Join("\t",key.Substring(0,key.Length-3),(total/(double)raw.Length).ToString("F5",CultureInfo.InvariantCulture),noticeable,large,peak,magenta,black));
   }
  }
 }
}
