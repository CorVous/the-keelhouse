"""Export the current brief and test plan as a standalone Markdown prompt."""
from pathlib import Path
import re

concepts = Path(__file__).resolve().parents[2] / 'Concepts'
source = concepts / 'Keelhouse'
brief = (source / 'Creative brief.md').read_text(encoding='utf-8-sig')
checks = (source / 'First walk.md').read_text(encoding='utf-8-sig')
assert '## For the Keelhouse' in brief and '## Keelhouse example' in checks
creative = brief[brief.index('Take creative control.'):brief.index('## For the Keelhouse')].strip()
creative = creative.replace('[asset ledger](Asset%20ledger.md)', 'asset ledger')
walk = checks[checks.index('## On the first day'):checks.index('## Keelhouse example')].strip()
text = f"""# Build a world people can explore together

Use this as the starting brief for a new world. Carry decisions, evidence and exceptions forward in the project so the next session can pick up from the files.

## First session

Start a short work board in the project. Write down the premise, the target platform, the desktop test setup, a frame budget per location and a package size limit. Use my constraints where given. Mark assumptions clearly. Pick a first journey and name what you will keep unseen to check your work.

Block the whole world at its intended scale. Then take **one difficult journey all the way to playable quality before repeating the kit**. Use the rest of the blockout to check sightlines, time on foot and how the place fits together. Keep the creative risk high while changes are cheap.

Show me the world from far away, the route at walking height and something I can lean in to inspect. Tell me what you changed because of the walk and which parts still need someone to try them.

## Creative direction

{creative}

## What to build into the process

- Keep the world physically connected. Give distant landmarks an approach, an entrance and an onward route where appropriate. Use a consistent visual language for directions, controls and return trips. Make objects legible through shape, wear and context.
- Save small local Git checkpoints. Start the asset and credit ledger with the first external asset. Record the source, creator, licence, edits and where you used it. Keep a compact test scene with real production parts for fast checks.
- If you delegate, name the model and owner. Keep design and modelling with the creative lead or a designated Astra collaborator. Give each contributor the same scale, route, surface, sound and performance constraints. One person owns each joint between areas.
- Check where people look, stop, separate and reunite. Keep an exact cue or timestamp for feedback. Reproduce it, fix the common cause and look for the same problem wherever the part recurs. Record misses and regressions alongside improvements.

## Decide when a design is ready to copy

Give every reusable part a named owner and one row on the board. Keep it in the trial area until the first example works, the reserved example has been checked and the crowded view fits its budget. If the copy fails, change the source and regenerate the family. Keep the failing example for future runs. Continue exploring unrelated designs in parallel.

| When | What to do | What to save |
| --- | --- | --- |
| Before the first kit | Make a tiny playable test scene and a full-scale route. Include the cheapest supported graphics preset and an ordinary busy view. | Baseline capture, frame times, asset budget and a few slow or difficult turns. |
| Before the second copy | Assemble two parts at a bad angle, slope or seam. Look along the surface in motion. Pass it with a friend. Inspect the production version after batching and simplification. | A joint that works in both directions, a close view and a view from underneath. |
| When a family changes | Check every existing instance for contacts, gaps and switches. For long spans measure from the nearest edge. Walk past the whole assembly with neighbouring parts switching together. | Passing counts, missed or hidden examples, slowest view and a picture of the largest change. |
| At every playable milestone | Walk the connections again, repeat the first crowded turn and check a real local package. Ask someone unfamiliar to lead without hints. | A short route report, net budget remaining, one observation from a visitor and the last known good revision. |

Keep a reserve for the rest of the world. A route that already consumes the full frame budget in greybox needs a different design or rendering plan before dressing it. Compare expensive changes in alternating runs with the previous version. If a check takes longer than a working session, keep a short version that reproduces the fault and schedule the full one for milestones.

{walk}

## What counts as evidence

A mesh outline can stay nearly identical while a lit surface flashes. Compare both under the same lighting, then move past the change. If an object is behind a wall, mark that view as obscured and find a visible angle. Check a busy view on the lower graphics preset too. Measure on the target hardware whenever possible.

At handoff, separate measured results from impressions. State what is ready to try, what is unresolved and what you want a group to do first. Keep the current upload unchanged until I request publication.
"""
assert not re.search(r'\]\(|[A-Z]:[\\/]|Keelhouse|Nightjar',text)
out = concepts / 'World building brief.md'
out.write_text(text,encoding='utf-8')
print(out,len(text.split()),'words')
