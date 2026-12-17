"""Record read-only GPU counters for a bounded desktop timing run."""
from pathlib import Path
import subprocess

counters = "timestamp,temperature.gpu,clocks.current.graphics,clocks.current.memory,utilization.gpu,utilization.memory,power.draw,clocks_event_reasons.sw_power_cap,clocks_event_reasons.hw_thermal_slowdown,clocks_event_reasons.sw_thermal_slowdown"
dest = Path("Tools/Tenth/Output/Clocks.csv")
with dest.open("wb") as f:
    child = subprocess.Popen(["nvidia-smi", "--query-gpu=" + counters, "--format=csv,noheader,nounits", "-lms", "200"], stdout=f, creationflags=subprocess.CREATE_NO_WINDOW)
    try:
        child.wait(timeout=90)
    except subprocess.TimeoutExpired:
        child.terminate()
        child.wait()
