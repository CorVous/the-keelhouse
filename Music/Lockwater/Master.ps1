# Run from this directory with the original FL Studio renders in Studio.
Set-Location -LiteralPath $PSScriptRoot
$ErrorActionPreference='Stop'
function Write-LockwaterMaster([string]$source,[string]$output,[string]$graph) {
  ffmpeg -loglevel error -n -i $source -af $graph -c:a pcm_s24le $output
  if($LASTEXITCODE){throw "Master error $output"}
}
$mono='pan=mono|c0=0.5*c0+0.5*c1,'
Write-LockwaterMaster 'Studio/Take 2.wav' 'Tow Song - Both Banks.wav' 'atrim=end=62,afade=t=out:st=59.5:d=2.5,aresample=176400,volume=8.5dB,alimiter=limit=0.807:attack=5:release=85:level=false:latency=true,aresample=44100'
Write-LockwaterMaster 'Studio/Stage.wav' 'Theatre/Tow song.wav' ($mono+'atrim=end=14.48,afade=t=out:st=14.04:d=0.34,aresample=176400,volume=16.2dB,alimiter=limit=0.724:attack=5:release=80:level=false:latency=true,aresample=44100')
Write-LockwaterMaster 'Studio/Hide.wav' 'Theatre/Hide.wav' ($mono+'atrim=end=1,afade=t=out:st=0.74:d=0.25,volume=6dB')
ffmpeg -v error -n -i 'Tow Song - Both Banks.wav' -c:a libmp3lame -b:a 256k -metadata title='Tow Song - Both Banks' -metadata album='The Keelhouse' 'Tow Song - Both Banks.mp3'
if($LASTEXITCODE){throw 'Preview failed'}
$filters='[0:a]volume=0.44[m];[1:a]asplit=8'+((0..7|ForEach-Object {"[h$_]"}) -join '')+';'
foreach($i in 0..7){
   $pitch = if($i%4 -eq 0){'asetrate=36162,aresample=44100,'}else{''}
   $filters+="[h$i]"+$pitch+"adelay="+(360+1800*$i)+":all=1[d$i];"
}
$filters+='[m]'+((0..7|ForEach-Object {"[d$_]"}) -join '')+'amix=inputs=9:normalize=0:weights=''1 0.48 0.48 0.48 0.48 0.48 0.48 0.48 0.48'',volume=4dB,alimiter=limit=0.81:level=false:latency=true[out]'
ffmpeg -loglevel error -n -i 'Theatre/Tow song.wav' -i 'Theatre/Hide.wav' -filter_complex $filters -map '[out]' -c:a pcm_s16le 'The Long Fish - timing preview.wav'
if($LASTEXITCODE){throw 'Stage preview failed'}
