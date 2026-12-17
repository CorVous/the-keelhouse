Add-Type -AssemblyName System.Drawing
$base=Join-Path (Get-Location) 'Tools/Bluewater/Output'
$log=[System.Collections.Generic.List[string]]::new()
$log.Add("Pass`tTime`tView`tSamples`tBright`tLargestStep`tMeanStep")
foreach($phase in 'Before','Saved'){
    foreach($time in 'High','Night','Sunset','Last','Dawn','Afternoon'){
        if($phase -eq 'Before' -and $time -notin 'High','Night'){continue}
        foreach($n in 'Reach','Surface','Deep','Gate','Beach','Salt'){
            $pic=[System.Drawing.Bitmap]::FromFile((Join-Path $base "$phase/$time/$n.jpg"))
            $steps=0; $peak=0; $white=0; $total=0
            try{
                for($x=32;$x -lt 1248;$x+=8){
                    $prev=$pic.GetPixel($x,348)
                    for($y=350;$y -lt 380;$y+=2){
                        $rgb=$pic.GetPixel($x,$y)
                        if($rgb.R -gt 85 -and $rgb.G -gt 103 -and $rgb.B -gt 106){$white++}
                        $change=[Math]::Max([Math]::Abs([int]$rgb.R-$prev.R),[Math]::Max([Math]::Abs([int]$rgb.G-$prev.G),[Math]::Abs([int]$rgb.B-$prev.B)))
                        $steps+=$change; $peak=[Math]::Max([int]$peak,[int]$change); $total++
                        $prev=$rgb
                    }
                }
            }finally{$pic.Dispose()}
            $log.Add("$phase`t$time`t$n`t$total`t$white`t$peak`t$([Math]::Round($steps/$total,3))")
        }
    }
}
$log | Set-Content -LiteralPath (Join-Path $base 'Horizon.tsv') -Encoding utf8NoBOM
$log
