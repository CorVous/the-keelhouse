# Tools of the central shore

At the Exchange, follow the aisle post opposite each order plate. Look for heavy sail shears, a float in a net sling, a balance for jam fruit and the long tea sieve. Twenty-five stalls have this second upright in the survey. The seven without a matching support stay clear.

At Lockwater, compare the five tools on the pattern cupboards. A saw hangs in the empty middle space, while the dividers fit the narrow end of another rack. Three submerged washboards lean against the wash house wall. Both vats have a low outlet beneath the rollers. At the living banks, six seed coolers have insulated doors and gauges. Six collection racks carry a throw ring and boat hook.

Run `python -B Tools/ShoreLife/life.py` and `python -B Tools/ShoreLife/audit.py` from Nightjar with NumPy and the saved SurfaceReview and Visit survey outputs available. The generator uses UpperVisit geometry and binary layout, Emblems trade order and FoundVisit stall spacing. Use the existing Hardware vertex material with Life.bin. The 31 groups contain 37,900 triangles in total. All fittings are static. No scripts, new materials or collision are needed.

Sites.tsv lists 47 camera poses. Offline checks found no coplanar candidates within the new groups, confirmed contact with the intended original mesh at every site and checked each camera centre ray to 94 percent of its target distance against the saved near meshes. These tests do not check the complete field of view, later additions or in-world movement.
