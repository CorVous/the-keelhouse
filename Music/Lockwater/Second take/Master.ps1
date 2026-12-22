# Run after rendering Both Banks.flp and The Long Fish.flp to their matching WAV files.
Set-Location -LiteralPath $PSScriptRoot
$ErrorActionPreference='Stop'
function Write-LockwaterMaster([string]$source,[string]$output,[string]$graph) {
  ffmpeg -loglevel error -n -i $source -af $graph -c:a pcm_s24le $output
  if($LASTEXITCODE){throw "Master error $output"}
}
$mono='pan=mono|c0=0.5*c0+0.5*c1,'
Write-LockwaterMaster 'Both Banks.wav' 'Tow Song - Both Banks II.wav' 'atrim=end=62,afade=t=out:st=59.5:d=2.5,aresample=176400,volume=9.45dB,alimiter=limit=0.807:attack=5:release=85:level=false:latency=true,aresample=44100'
Write-LockwaterMaster 'The Long Fish.wav' 'Tow song.wav' ($mono+'atrim=end=14.48,afade=t=out:st=14.04:d=0.34,aresample=176400,volume=17.55dB,alimiter=limit=0.724:attack=5:release=80:level=false:latency=true,aresample=44100')
ffmpeg -v error -n -i 'Tow Song - Both Banks II.wav' -c:a libmp3lame -b:a 256k -metadata title='Tow Song - Both Banks II' -metadata album='The Keelhouse' 'Tow Song - Both Banks II.mp3'
if($LASTEXITCODE){throw 'Preview failed'}
ffmpeg -loglevel error -n -i '../Theatre/Hide.wav' -af 'volume=-3.5dB' -c:a pcm_s24le 'Mallet.wav'
$filters='[0:a]volume=0.44[m];[1:a]asplit=8'+((0..7|ForEach-Object {"[h$_]"}) -join '')+';'
foreach($i in 0..7){
   $pitch = if($i%4 -eq 0){'asetrate=36162,aresample=44100,'}else{''}
   $filters+="[h$i]"+$pitch+"adelay="+(360+1800*$i)+":all=1[d$i];"
}
$filters+='[m]'+((0..7|ForEach-Object {"[d$_]"}) -join '')+'amix=inputs=9:normalize=0:weights=''1 0.48 0.48 0.48 0.48 0.48 0.48 0.48 0.48'',volume=4dB,alimiter=limit=0.81:level=false:latency=true[out]'
ffmpeg -loglevel error -n -i 'Tow song.wav' -i 'Mallet.wav' -filter_complex $filters -map '[out]' -c:a pcm_s16le 'The Long Fish - timing preview.wav'
if($LASTEXITCODE){throw 'Stage preview failed'}
ffmpeg -v error -n -i '../Tow Song - Both Banks.wav' -i 'Tow Song - Both Banks II.wav' -filter_complex '[0:a]atrim=end=14.4,afade=t=out:st=14.1:d=0.3,apad=pad_dur=0.6[a];[1:a]atrim=end=14.4,afade=t=out:st=14.1:d=0.3[b];[a][b]concat=n=2:v=0:a=1[out]' -map '[out]' -b:a 256k 'Opening comparison.mp3'
