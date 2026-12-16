var parts=Part.All();
if(args.Contains("--lamps")){
    Directory.CreateDirectory("Output");
    File.WriteAllLines("Output/Lamps.tsv",Lamp.Find(parts).Select(b=>$"{b.Name}\t{b.Center.X:F3}\t{b.Center.Y:F3}\t{b.Center.Z:F3}\t{b.Size.X:F3}\t{b.Size.Y:F3}\t{b.Size.Z:F3}"));
    return;
}
Console.WriteLine($"{parts.Length} parts, {parts.Sum(p=>p.Points.Length)} vertices, {parts.Sum(p=>p.Faces.Length)} triangles");
Console.WriteLine(string.Join(" ",parts.SelectMany(p=>p.Points).GroupBy(v=>v.Color>>24).OrderByDescending(g=>g.Count()).Take(6).Select(g=>$"{g.Key}={g.Count()}")));
var charts=parts.SelectMany(p=>p.Groups.Select(g=>new Chart(p,g))).ToArray();
Console.WriteLine($"{charts.Length} charts. {charts.Sum(c=>c.Width*c.Height):F2} m2. {charts.Where(c=>c.Curved).Sum(c=>c.Width*c.Height):F2} m2 curved.");
int height=Chart.Pack(charts,Bake.Size,12);
if(height>Bake.Size)throw new Exception("Chart overflow");
foreach(var chart in charts)chart.Map(Bake.Size);
Console.WriteLine($"Packed at {Bake.Size} x {height}");
new Bake(parts).Run(charts,parts,args.Contains("--sample"));
