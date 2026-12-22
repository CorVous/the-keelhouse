"""Refresh the local to-do board from the feedback ledger. Run from Nightjar."""
from pathlib import Path
import csv, re, json, datetime, sys
T=Path(__file__).resolve().parent
notes=dict(re.findall(r'^\| \[([A-E]\d\d)\].*?\| [^|]+ \| (.+?) \|$',(T/'Progress.md').read_text(encoding='utf-8-sig'),re.M))
tasks=list(csv.DictReader((T/'Tasks.tsv').read_text(encoding='utf-8-sig').splitlines(),delimiter='\t'))
assert len(notes)==len(tasks)==43
modes=json.loads((T/'Stages.json').read_text(encoding='utf-8-sig'))
assert len({key for stage in modes for key in stage['ids']})==sum(len(stage['ids']) for stage in modes)==43
byid={r['id']:r for r in tasks}
assert set(notes)==set(byid)=={k for group in modes for k in group['ids']}
# Keep evidence linked from the active work. Omit links on a partial checkout.
proof={
 'B14':[('Crane route','Evidence/Lattice/LatticeDAreas.tsv'),('Crane timing','Evidence/Lattice/LatticeTiming.txt'),('Stalls','Evidence/Lattice/AlignedIntervals.tsv'),('Three runs','Evidence/Lattice/Baseline.tsv'),('Repeat check','Evidence/Selvage/ReverseHomes.tsv'),('Pier experiment','Evidence/Bollard/BollardWater/Summary.tsv'),('Reserved views','Evidence/Bollard/BollardWaterHold/Summary.tsv'),('Before and after','Evidence/Stillwater/TwoRuns.tsv'),('First use','Evidence/Lattice/FirstWaits.tsv'),('Source size','Evidence/Sources2b4ad62b/Size.txt')],
 'B03':[('Crane comparison','Evidence/Lattice/Sky/CraneComparison.jpg'),('Walk results','Evidence/Lattice/SkyCourse/FullRoute.tsv'),('Prior jumps','Evidence/Lattice/SkyCourse/Leaders.tsv'),('216 comparisons','Evidence/Selvage/Pairs.tsv'),('Seven retests','Evidence/Selvage/PriorRegressions.tsv'),('Before','Evidence/Selvage/Stock/805_321_-1far.jpg'),('After','Evidence/Selvage/Saved/805_321_-1far.jpg'),('144 poses','Evidence/Warp/Pairs.tsv'),('Whole view regressions','Evidence/Warp/Regressions.tsv'),('Final cutoffs','Evidence/Warp/Sight/Overview.tsv'),('Raft switches','Evidence/Net/NetLinesSwitches.tsv'),('Underwater','Evidence/Net/NetSwim/G0_1S0D9b.jpg'),('Station roofs','Evidence/Sounder/Roofs.tsv'),('850 steps','Evidence/Rib/SavedRoute.tsv'),('205 silhouettes','Evidence/Rib/SavedShapes.tsv')],
 'D07':[('Aboard','Evidence/Weir/Saved/Pilot.jpg'),('Checks','Evidence/Weir/Saved/Walk.tsv'),('Fairways','Evidence/Weir/Saved/Traffic.tsv'),('Crab bank','Evidence/Sounder/Marsh/Mud.jpg'),('Red Fen','Evidence/Sounder/Marsh/Beds.jpg')],
 'E01':[('48 new views','Evidence/Lattice/Wide/Trips.tsv'),('Crane geometry','Evidence/Lattice/Saved/Corners.tsv'),('Cutoff experiment','Evidence/Lattice/Probe/Probe.tsv'),('District checks','Evidence/Lattice/Sky/Transitions.tsv'),('Shoreline geometry','Evidence/Selvage/Saved/Corners.tsv'),('Visibility','Evidence/Selvage/Saved/Trace.tsv'),('Held approaches','Evidence/Warp/WarpAfterHold/Trips.tsv'),('Edge tests','Evidence/Warp/WarpAfter/Edge.tsv'),('Rejected water change','Evidence/Bollard/BollardWaterSurvey/Frames.tsv'),('Rail original','Evidence/Bollard/BollardWaterSurvey/Rail2_7Standard.jpg'),('Rail experiment','Evidence/Bollard/BollardWaterSurvey/Rail2_7Middle.jpg'),('Water controls','Evidence/Stillwater/Guard.tsv'),('146 poses','Evidence/Stillwater/Compare.tsv'),('Shell lines','Evidence/Net/NetLines/Source.tsv'),('Visibility controls','Evidence/Net/NetSwim/Steps.tsv'),('Triangle checks','Evidence/Rib/Saved/Corners.tsv'),('Held-out test','Evidence/Sounder/Order.tsv'),('Camera checks','Evidence/Shoal/Cues/README.md')]
}
out=['# The Keelhouse · Work board','',f"Updated {datetime.datetime.now().astimezone().strftime('%d %b %Y · %H:%M %Z')} · Local changes only",'', '[Detailed checks](README.md) · [Feedback ledger](Progress.md) · [Full acceptance criteria](Tasks.tsv)','']
out.extend([' · '.join(f"**{len(stage['ids'])}** {stage['name'].lower()}" for stage in modes),'','Ready for playtesting means the local checks are recorded. Visitor, headset and multiplayer checks can still be open.',''])
data=[]
archive=[]
proof['B03'].insert(0,('21 model groups','Evidence/Fluted/Stock/Steps.tsv'))
proof['B03'][:0]=[('Walk comparison','Evidence/Fluted/Course/FullRoute.tsv'),('Remaining jumps','Evidence/Fluted/Course/Leaders.tsv'),('Bath audit','Evidence/Fluted/BathAudit/Matched.tsv'),('Original distances','Evidence/Fluted/Comparison.tsv'),('District checks','Evidence/Fluted/Transitions.tsv'),('Fan thresholds','Evidence/Fluted/ReachViews.tsv'),('Lift after','Evidence/Fluted/Course/RShore72Auto.jpg')]
proof['E01'][:0]=[('Chamber checks','Evidence/Fluted/Chamber/Trips.tsv'),('Fitting test','Evidence/Fluted/Trial/Reach/Trace.tsv'),('Before and after','Evidence/Fluted/EdgeFix.tsv'),('District causes','Evidence/Fluted/Reach/Trace.tsv'),('Fan cameras','Evidence/Fluted/Reach/Steps.tsv')]
proof['B14'][:0]=[('Latest route','Evidence/Fluted/FlutedDAreas.tsv'),('Timing','Evidence/Fluted/FlutedTiming.txt'),('Three runs','Evidence/Fluted/Baseline.tsv'),('Stalls','Evidence/Fluted/AlignedIntervals.tsv'),('First waits','Evidence/Fluted/FirstWaits.tsv')]
proof['B03'][:0]=[('Corrected walk','Evidence/Mirror/Walk.tsv'),('Pieces','Evidence/Mirror/Prism/Causes.tsv'),('Steps to check','Evidence/Mirror/Leaders.tsv')]
proof['B14'][:0]=[('Corrected timing','Evidence/Mirror/MirrorTiming.txt'),('Locations','Evidence/Mirror/MirrorDAreas.tsv'),('Slow turns','Evidence/Mirror/Distributions.tsv'),('Timing comparison','Evidence/Mirror/Baseline.tsv')]
proof['E01'][:0]=[('Original batches','Evidence/Mirror/Stock.tsv'),('Rebuilt batches','Evidence/Mirror/Aligned.tsv'),('Independent route','Evidence/Mirror/MirrorControlMoves.tsv')]
proof['B03'][:0]=[('Approach walk','Evidence/Yard/Course/Review.tsv'),('All 850 steps','Evidence/Yard/Course/FullRoute.tsv'),('Remaining jumps','Evidence/Yard/Course/Leaders.tsv'),('Before at Lockwater','Evidence/Yard/Course/OriginalWRoad24Auto.jpg'),('After at Lockwater','Evidence/Yard/Course/UpdatedWRoad24Auto.jpg')]
proof['B14'][:0]=[('Latest desktop test','Evidence/Yard/YardTiming.txt'),('124 locations','Evidence/Yard/YardDAreas.tsv'),('Long turns','Evidence/Yard/Distributions.tsv'),('Compare runs','Evidence/Yard/Baseline.tsv')]
proof['E01'][:0]=[('Reserved controls','Evidence/Yard/Summary.tsv'),('Six angles','Evidence/Yard/Comparison.tsv'),('Changed distances','Evidence/Yard/Course/Bounds.tsv'),('Checked renderers','Evidence/Yard/Walk/Audit.tsv')]
proof['B03'][:0]=[('Remaining steps','Evidence/Sill/Course/Focus.tsv'),('All 850 steps','Evidence/Sill/Course/FullRoute.tsv'),('Remaining groups','Evidence/Sill/Course/Leaders.tsv'),('High chart before','Evidence/Sill/Old/G2703L2D9a.jpg'),('High chart after','Evidence/Sill/New/G2703L2D9a.jpg')]
proof['E01'][:0]=[('92 groups','Evidence/Sill/Family.tsv'),('Reserved views','Evidence/Sill/Summary.tsv'),('Regressions','Evidence/Sill/Regressions.tsv'),('All views','Evidence/Sill/Pairs.tsv'),('Renderer checks','Evidence/Sill/Walk/Audit.tsv')]
proof['B14'][:0]=[('Latest desktop run','Evidence/Sill/SillTiming.txt'),('124 locations','Evidence/Sill/SillDAreas.tsv'),('Compare runs','Evidence/Sill/Baseline.tsv'),('Slow turns','Evidence/Sill/Distributions.tsv'),('First waits','Evidence/Sill/FirstWaits.tsv')]
proof['B14'] += [('Range experiment','Evidence/Sill/Cost/Summary.tsv'),('Visible groups','Evidence/Sill/Cost/Sight.tsv')]
proof['B03'][:0]=[('13 flagged steps','Evidence/Loom/Course/Focus.tsv'),('District switches','Evidence/Loom/DistrictSummary.tsv'),('Before and after','Evidence/Loom/Course/Review.tsv'),('All 850 steps','Evidence/Loom/Course/FullRoute.tsv'),('Stair before switch','Evidence/Loom/Course/UpdatedWStair38Prior.jpg'),('Stair after switch','Evidence/Loom/Course/UpdatedWStair38Auto.jpg'),('Upper approach','Evidence/Loom/EdgesNew/Q318D5S0b.jpg')]
proof['E01'][:0]=[('74 groups','Evidence/Loom/Family.tsv'),('Reserved views','Evidence/Loom/Summary.tsv'),('Regressions','Evidence/Loom/Regressions.tsv'),('Districts','Evidence/Loom/Boundaries.tsv'),('Removed cutoffs','Evidence/Loom/Retired.tsv')]
proof['B14'][:0]=[('Latest timing','Evidence/Loom/LoomTiming.txt'),('124 locations','Evidence/Loom/LoomDAreas.tsv'),('Compare runs','Evidence/Loom/Baseline.tsv'),('Slow turns','Evidence/Loom/Distributions.tsv'),('First waits','Evidence/Loom/FirstWaits.tsv')]
proof['B03'][:0]=[('Route changes','Evidence/Clothwork/Course/Review.tsv'),('Remaining steps','Evidence/Clothwork/Course/Focus.tsv'),('15 districts','Evidence/Clothwork/DistrictSummary.tsv'),('Stair near','Evidence/Clothwork/Course/UpdatedWStair38Prior.jpg'),('Stair far','Evidence/Clothwork/Course/UpdatedWStair38Auto.jpg'),('All 850 steps','Evidence/Clothwork/Course/FullRoute.tsv'),('Component checks','Evidence/Clothwork/Trace/Leaders.tsv')]
proof['E01'][:0]=[('Three versions','Evidence/Clothwork/Tradeoffs.tsv'),('74 groups','Evidence/Clothwork/Family.tsv'),('Regressions','Evidence/Clothwork/Regressions.tsv'),('Individual draws','Evidence/Clothwork/Batch.tsv'),('District views','Evidence/Clothwork/Boundaries.tsv'),('All model pairs','Evidence/Clothwork/Pairs.tsv')]
proof['B14'][:0]=[('Latest timing','Evidence/Clothwork/ClothworkTiming.txt'),('124 locations','Evidence/Clothwork/ClothworkDAreas.tsv'),('Compare runs','Evidence/Clothwork/Baseline.tsv'),('Slow turns','Evidence/Clothwork/Distributions.tsv'),('First waits','Evidence/Clothwork/FirstWaits.tsv')]
proof['B03'][:0]=[('Walkway near','Evidence/Lintel/New/G2363L0D2a.jpg'),('Walkway far','Evidence/Lintel/New/G2363L0D2b.jpg'),('Previous far','Evidence/Lintel/Old/G2363L0D2b.jpg'),('850 steps','Evidence/Lintel/Course/FullRoute.tsv'),('12 flags','Evidence/Lintel/Course/Focus.tsv'),('Districts','Evidence/Lintel/DistrictSummary.tsv')]
proof['E01'][:0]=[('46 groups','Evidence/Lintel/Summary.tsv'),('Worse pairs','Evidence/Lintel/Increases.tsv'),('All model pairs','Evidence/Lintel/All.tsv'),('District pairs','Evidence/Lintel/Boundaries.tsv'),('Batch changes','Evidence/Lintel/Batch.tsv')]
proof['B14'][:0]=[('Local geometry','Evidence/Lintel/Cost.tsv'),('Latest timing','Evidence/Lintel/LintelTiming.txt'),('124 locations','Evidence/Lintel/LintelDAreas.tsv'),('Compare runs','Evidence/Lintel/Baseline.tsv'),('Slow turns','Evidence/Lintel/Distributions.tsv'),('First waits','Evidence/Lintel/FirstWaits.tsv')]
proof['B03'][:0]=[('Long-range profiles','Evidence/Breakwater/Family.tsv'),('Full','Evidence/Breakwater/BreakCheck/G60Q497D9R875a.jpg'),('Reduced','Evidence/Breakwater/BreakCheck/G60Q497D9R875b.jpg'),('Water trace','Evidence/Breakwater/BreakTrace/Trace.tsv')]
proof['E01'][:0]=[('360 comparisons','Evidence/Breakwater/Matched.tsv'),('Repetitions','Evidence/Breakwater/Repeatability.tsv'),('Water controls','Evidence/Breakwater/BreakTrace/Controls.tsv')]
proof['B14'][:0]=[('18 slow views','Evidence/Breakwater/SlowViews.tsv'),('Temporary omissions','Evidence/Breakwater/Summary.tsv'),('District meshes','Evidence/Breakwater/BreakTurns/Inventory.tsv')]
proof['B03'][:0]=[('Skyline angles','Evidence/Offing/Additional.tsv'),('Crossings','Evidence/Offing/Verify/Controller.tsv'),('850 steps','Evidence/Offing/Course/FullRoute.tsv'),('Rain','Evidence/Offing/Verify/Rain.jpg')]
proof['E01'][:0]=[('18 profiles','Evidence/Offing/Verify/Skyline.tsv'),('Walking regressions','Evidence/Offing/Course/Review.tsv'),('All locations','Evidence/Offing/Verify/SkylineViews.tsv')]
proof['B14'][:0]=[('Timing','Evidence/Offing/OffingTiming.txt'),('124 locations','Evidence/Offing/OffingDAreas.tsv'),('Three runs','Evidence/Offing/Baseline.tsv'),('Slow turns','Evidence/Offing/Distributions.tsv'),('First waits','Evidence/Offing/FirstWaits.tsv')]
proof['B03'][:0]=[('Sling before','Evidence/Basin/CheckOverBefore.jpg'),('Sling after','Evidence/Basin/CheckOverFixed.jpg'),('High views','Evidence/Basin/CheckPixels.tsv'),('Other approaches','Evidence/Basin/FurtherPixels.tsv')]
proof['E01'][:0]=[('Water seams','Evidence/Basin/WaterCuts.tsv'),('Held out','Evidence/Basin/FurtherPixels.tsv'),('Two models','Evidence/Basin/RoofOver.tsv')]
proof['B14'][:0]=[('Timing','Evidence/Basin/BasinTiming.txt'),('124 locations','Evidence/Basin/BasinDAreas.tsv'),('Prior run','Evidence/Basin/Compare.tsv'),('Slow turns','Evidence/Basin/Distributions.tsv')]
proof['B03'][:0]=[('850 steps','Evidence/Prism/FullRoute.tsv'),('Crane view','Evidence/Prism/Walk/RQuay35Auto.jpg'),('Flags','Evidence/Prism/Review.tsv'),('Sign view','Evidence/Prism/Walk/RYera23Auto.jpg')]
proof['E01'][:0]=[('36 signs','Evidence/Prism/Check/Check.tsv'),('Isolated cranes','Evidence/Prism/Frames/Check.tsv'),('Footprints','Evidence/Prism/Footprints.tsv'),('Masks','Evidence/Prism/Walk/Mask.tsv')]
proof['B14'][:0]=[('Timing','Evidence/Prism/PrismTiming.txt'),('124 locations','Evidence/Prism/PrismDAreas.tsv'),('Prior run','Evidence/Prism/Delta.tsv'),('Slow turns','Evidence/Prism/Distributions.tsv')]
proof['B03'][:0]=[('850 steps','Evidence/Cove/FullRoute.tsv'),('Quay','Evidence/Cove/Walk/RQuay8Auto.jpg'),('Deep water','Evidence/Cove/Angles/Deep2933L0b.jpg'),('Flags','Evidence/Cove/Review.tsv')]
proof['E01'][:0]=[('108 views','Evidence/Cove/Angles/Angles.tsv'),('All switches','Evidence/Cove/Groups.tsv'),('Pilot','Evidence/Cove/Pilot/Pilot.tsv')]
proof['B14'][:0]=[('Timing','Evidence/Cove/CoveTiming.txt'),('124 locations','Evidence/Cove/CoveDAreas.tsv'),('Prior run','Evidence/Cove/Delta.tsv'),('Slow turns','Evidence/Cove/Distributions.tsv'),('Alternating','Evidence/Cove/Paired.tsv')]
proof['B03'][:0]=[('Dives','Evidence/PileDive/Directions.tsv'),('850 steps','Evidence/PileDive/FullRoute.tsv'),('Flags','Evidence/PileDive/Review.tsv')]
proof['E01'][:0]=[('Bank controls','Evidence/PileDive/Pilot/Pilot.tsv'),('Both cuts','Evidence/PileDive/Angles/Dives.tsv'),('All silhouettes','Evidence/PileDive/Groups.tsv')]
proof['B14'][:0]=[('Timing','Evidence/PileDive/PileDiveTiming.txt'),('124 locations','Evidence/PileDive/PileDiveDAreas.tsv'),('Prior run','Evidence/PileDive/Delta.tsv'),('Slow turns','Evidence/PileDive/Distributions.tsv')]
proof['B03'][:0]=[('Dive views','Evidence/BelowDeck/Final/Summary.tsv'),('Bank 20','Evidence/BelowDeck/Final/Dives/BiasOne2932K0a.jpg'),('Flags','Evidence/BelowDeck/Final/Review.tsv'),('Profiles','Evidence/BelowDeck/Probe/Probe.tsv')]
proof['E01'][:0]=[('Swim pace','Evidence/BelowDeck/Final/Pace.tsv'),('Checks','Evidence/BelowDeck/Final/Check/Controller.tsv'),('Meshes','Evidence/BelowDeck/Final/Check/Geometry.tsv'),('480 samples','Evidence/BelowDeck/Final/Dives/Dives.tsv'),('850 steps','Evidence/BelowDeck/Final/FullRoute.tsv')]
proof['B14'][:0]=[('Timing','Evidence/BelowDeck/BelowDeckTiming.txt'),('124 locations','Evidence/BelowDeck/BelowDeckDAreas.tsv'),('Prior run','Evidence/BelowDeck/Delta.tsv'),('Slow turns','Evidence/BelowDeck/Distributions.tsv')]
proof['B03'][:0]=[('Vela','Evidence/Vela/Reach/Summary.tsv'),('Approach','Evidence/Vela/Walk/WYera13Auto.jpg'),('Flags','Evidence/Vela/Review.tsv'),('Switch clearance','Evidence/Vela/Reach/Clearance.tsv')]
proof['E01'][:0]=[('Reserved','Evidence/Vela/Reach/Reserved.tsv'),('First revision','Evidence/Vela/Final/Summary.tsv'),('850 steps','Evidence/Vela/FullRoute.tsv'),('Pilot','Evidence/Vela/Pilot/Trial.tsv')]
proof['B14'][:0]=[('Course','Evidence/Vela/VelaTiming.txt'),('Repeat','Evidence/VelaRepeat/VelaRepeatTiming.txt'),('Recurring','Evidence/Vela/Recurring.tsv'),('Slow turns','Evidence/Vela/Distributions.tsv')]
proof['B14'][:0]=[('Recurring sites','Evidence/Vela/Recurring.tsv'),('Draw order','Evidence/Soundings/Compare/Summary.tsv'),('Depth','Evidence/Soundings/DepthHold/Contrast.tsv')]
proof['E01'][:0]=[('Order control','Evidence/Soundings/Order/Summary.tsv'),('Reserved views','Evidence/Soundings/Compare/Pixels.tsv'),('Depth controls','Evidence/Soundings/DepthHold/Summary.tsv')]
proof['B03'][:0]=[('Steam Yard','Evidence/Steam/Review.tsv'),('Ramp before','Evidence/Steam/Grade/Ramp-1L2.jpg'),('Ramp after','Evidence/Steam/Rise/Ramp-1L2.jpg'),('Full walk','Evidence/Steam/FullRoute.tsv'),('Cost','Evidence/Steam/RiseCost.tsv')]
proof['B14'][:0]=[('Steam timing','Evidence/Steam/SteamTiming.txt'),('124 areas','Evidence/Steam/SteamDAreas.tsv'),('Intervals','Evidence/Steam/AlignedIntervals.tsv')]
proof['E01'][:0]=[('13 crossings','Evidence/Steam/RiseReview.tsv'),('Offsets','Evidence/Steam/Offsets.tsv'),('Six reserves','Evidence/Steam/RiseTotals.tsv'),('Rejected window','Evidence/Steam/DeckTotals.tsv')]
proof['B03'][:0]=[('Six walk fixes','Evidence/Stern/Review.tsv'),('Remaining angles','Evidence/Stern/ColorFlags.tsv'),('Shelf replay','Evidence/Stern/Proof/ShelfA.jpg'),('850 steps','Evidence/Stern/FullRoute.tsv'),('Shelf before','Evidence/Stern/Pilot/Color/2629L0D1b.jpg'),('Silhouettes','Evidence/Stern/GroupChanges.tsv')]
proof['B14'][:0]=[('Stern timing','Evidence/Stern/SternTiming.txt'),('124 areas','Evidence/Stern/SternDAreas.tsv'),('First waits','Evidence/Stern/FirstWaits.tsv')]
proof['E01'][:0]=[('58 groups','Evidence/Stern/Totals.tsv'),('448 views','Evidence/Stern/Proof/Color.tsv'),('Old camera poses','Evidence/Stern/Proof/Replay.tsv'),('Observed limits','Evidence/Stern/ColorTotals.tsv')]
proof['B03'][:0]=[('Ranges','Evidence/Swell/Ranges.tsv'),('Underwater','Evidence/Swell/Banks.tsv'),('850 steps','Evidence/Swell/FullRoute.tsv')]
proof['B14'][:0]=[('Swell timing','Evidence/Swell/SwellTiming.txt'),('124 areas','Evidence/Swell/SwellDAreas.tsv'),('First waits','Evidence/Swell/FirstWaits.tsv')]
proof['E01'][:0]=[('524 pairs','Evidence/Swell/ColorTotals.tsv'),('640 swims','Evidence/Swell/Water/Curves.tsv'),('Offset views','Evidence/Swell/Water/Angles.tsv')]
proof['B03'][:0]=[('Chart checks','Evidence/FarSide/Final/Summary.tsv'),('Harbour','Evidence/FarSide/Final/2714L630D5a.jpg'),('850 moves','Evidence/FarSide/Moves.tsv')]
proof['E01'][:0]=[('Pilot','Evidence/FarSide/Sample/Summary.tsv'),('Missed sites','Evidence/FarSide/Panel/Summary.tsv'),('All directions','Evidence/FarSide/Final/Color.tsv')]
proof['B14'][:0]=[('Chart timing','Evidence/FarSide/FarSideTiming.txt'),('124 areas','Evidence/FarSide/FarSideDAreas.tsv'),('First waits','Evidence/FarSide/FirstWaits.tsv')]
proof['B14'][:0]=[('Camera counts','Evidence/Loft/Across/Route.tsv'),('Market cost','Evidence/Loft/Seams/Cost.tsv'),('Other cameras','Evidence/Loft/Held/Cost.tsv')]
proof['E01'][:0]=[('Isolated districts','Evidence/Loft/Held/Singles.tsv'),('Visual changes','Evidence/Loft/Held/Frames.tsv'),('Rail original','Evidence/Loft/Held/Rail2_2Normal.jpg'),('Rejected reduction','Evidence/Loft/Held/Rail2_2Early.jpg')]
proof['E01'][:0]=[('Route coverage','RouteChecks.md')]
proof.setdefault('A03',[])[:0]=[('Delayed arrivals','Evidence/Uneven/Reserve.tsv')]
proof.setdefault('A05',[])[:0]=[('Orchard','Evidence/Footfall/North.jpg'),('Installed paths','Evidence/Footfall/Rest.tsv')]
proof.setdefault('A07',[])[:0]=[('Lateral checks','Evidence/Footfall/EdgeOther.tsv')]
proof['A07'][:0]=[('Tow rail','Evidence/Splice/Saved/Tow.jpg'),('Seed landing','Evidence/Splice/Saved/West.jpg'),('Nursery','Evidence/Splice/Saved/Bed.jpg'),('Reserved tests','Evidence/Splice/HoldSaved/Cross.tsv')]
proof.setdefault('B01',[])[:0]=[('Rust','Evidence/TransitSky/SavedAllRust0.png'),('Ice','Evidence/TransitSky/SavedAllIce37.png'),('Sky isolation','Evidence/TransitSky/SavedEdgeAll.tsv')]
proof.setdefault('B02',[])[:0]=[('Depth pairs','Evidence/DepthStudy/Pairs.tsv'),('Oak','Evidence/DepthStudy/PilotFine/Table.tsv')]
proof.setdefault('B02',[])[:0]=[('22 panels','Evidence/PlankSides/RangeRecheck/Sides.tsv')]
proof.setdefault('B14',[])[:0]=[('First','Evidence/OakSides/OakSidesTiming.txt'),('Repeat','Evidence/OakRepeat/OakRepeatTiming.txt'),('Pauses','Evidence/OakRepeat/Pauses.tsv')]
proof.setdefault('B02',[])[:0]=[('Tide Marks','Evidence/TideMarks/Finish/Angles.tsv')]
proof.setdefault('B14',[])[:0]=[('Pier levels','Evidence/Tiers/Pier/Cost.tsv')]
proof.setdefault('B03',[])[:0]=[('Three profiles','Evidence/Widen/Summary.tsv'),('Saved rail','Evidence/Widen/Saved/WBend3Auto.jpg'),('Lace stair reserve','Evidence/Widen/Next.md')]
proof.setdefault('B14',[])[:0]=[('Rail route','Evidence/EdgeWalk/EdgeWalkDAreas.tsv'),('Seven controls','Evidence/Widen/Cost/Median.tsv')]
proof.setdefault('E01',[])[:0]=[('First walk workflow','../../Concepts/Keelhouse/First walk.md')]
proof.setdefault('B03',[])[:0]=[('Lace views','Evidence/Lace/Summary.tsv'),('Bridge walk','Evidence/Lace/Walk.tsv'),('On the bridge','Evidence/Lace/Final/Return/RCloth7Auto.jpg')]
proof.setdefault('B14',[])[:0]=[('Lace route','Evidence/LaceWalk/LaceWalkDAreas.tsv'),('Matched turns','Evidence/Lace/Timing.tsv')]
proof.setdefault('E01',[])[:0]=[('B01–04 checks','ViewChecks.md')]
proof['E01'][:0]=[('B05–13 checks','FittingChecks.md')]
proof['B14'][1:1]=[('Reserved turns','Evidence/Impulse/HeldHull/Costs.tsv'),('202 views','Evidence/Impulse/HeldHull/Images.tsv')]
proof['B03'][:0]=[('Canal walk','Evidence/Spans/Walk.tsv'),('Bounds','Evidence/Spans/Clearance.tsv'),('120 switches','Evidence/Spans/CanalFinal/Views.tsv')]
proof['B14'][:0]=[('Canal timing','Evidence/CanalWalk/CanalWalkDAreas.tsv'),('First waits','Evidence/CanalWalk/FirstWaits.tsv'),('Reserve cost','Evidence/Spans/CanalCostReserve/Costs.tsv')]
proof['E01'][:0]=[('Sound and discovery','MotionChecks.md')]
proof['B03'][:0]=[('Fan and pier walk','Evidence/Petal/Walk.tsv'),('Edge clearance','Evidence/Petal/Clearance.tsv'),('312 switches','Evidence/Petal/PetalFinal/Views.tsv')]
proof['B14'][:0]=[('Desktop course','Evidence/PetalWalk/PetalWalkDAreas.tsv'),('First waits','Evidence/PetalWalk/FirstWaits.tsv'),('Other turns','Evidence/Petal/PetalCostReserve/Costs.tsv')]
proof['E01'][:0]=[('Reusable brief','../../Concepts/World building brief.md'),('Reserved views','Evidence/Petal/Reserve.md'),('Unseen angles','Evidence/Petal/PetalReserve/Views.tsv')]
proof['B03'][:0]=[('Before and after','Evidence/Platform/Bridge.html'),('Walk comparison','Evidence/Platform/Walk.tsv'),('131 groups','Evidence/Platform/Clearance.tsv')]
proof['B14'][:0]=[('Desktop course','Evidence/PlatformWalk/PlatformWalkDAreas.tsv'),('First waits','Evidence/PlatformWalk/FirstWaits.tsv'),('Five misses and Bank','Evidence/Platform/PetalPairs/Costs.tsv')]
proof['E01'][:0]=[('First installation','Evidence/Platform/FirstInstall/Views.tsv'),('Reserved stations','Evidence/Platform/PlatformReserve/Views.tsv')]
proof['B03'][:0]=[('district trials','Evidence/Laneway/README.md')]
proof['B03'][:0]=[('installed transitions','Evidence/Laneway/Installed.md')]
proof['B14'][:0]=[('Truss route','Evidence/TrussWalk/TrussWalkTiming.txt'),('paired sites','Evidence/TrussWalk/Paired.tsv'),('rotated starts','Evidence/TrussReturn.tsv')]
proof['B03'][:0]=[('return span','Evidence/Laneway/Return.md')]
proof['B14'][:0]=[('first course','Evidence/AbutWalk/AbutWalkTiming.txt'),('repeat','Evidence/AbutRepeat/AbutRepeatTiming.txt'),('turns at Harp','Evidence/HarpRepeat/Turns.tsv')]
proof['B14'][:0]=[('Windows package','Evidence/Bundlec4e6611e/Windows.txt')]
proof['E01'][:0]=[('Reading benches','Evidence/Laneway/Benches.md')]
proof['B14'][:0]=[('Aisle timing','Evidence/AisleWalk/AisleWalkTiming.txt'),('Aisle pairs','Evidence/AisleWalk/Paired.tsv')]
proof['B14'][:0]=[('Frame pacing','Evidence/AislePacing/README.md')]
proof['B14'][:0]=[('Spatial sections','Evidence/ShelterView/README.md'),('Slow sites','Evidence/ShorePacing/BySite.tsv'),('Stress waits','Evidence/ShorePacing/Stalls.tsv')]
proof['B14'][:0]=[('Grove mist','Evidence/Drift/README.md'),('Latest timing','Evidence/VeilWalk/VeilWalkTiming.txt'),('Eleven runs','Evidence/VeilPacing/BySite.tsv')]
proof['B03'][:0]=[('Nursery profiles','Evidence/Samphire/Installed.md'),('1,700 steps','Evidence/Samphire/Return/VersusPlatform.tsv'),('Quay 8','Evidence/Samphire/Return/High/WQuay8Auto.jpg')]
proof['E01'][:0]=[('Coverage by tier','Evidence/Samphire/Final/Observed.tsv'),('Last rail','Evidence/Samphire/Return/Rail.tsv'),('District handoffs','Evidence/Samphire/Final/Gate.tsv')]
proof['B14'][:0]=[('Nursery timing','Evidence/SamphireWalk/SamphireWalkTiming.txt'),('Slow sites','Evidence/SamphirePacing/BySite.tsv'),('Waits','Evidence/SamphirePacing/Stalls.tsv')]
proof['B14'][:0]=[('Small parts trial','Evidence/Caliper/README.md')]
proof.setdefault('B04', [])[:0]=[('Shell guard','Evidence/Operculum/Installed.md'),('Bridge','Evidence/Operculum/Installed/LowWideWalk1B108Actual.jpg')]
proof['B14'][:0]=[('Full timing','Evidence/OperculumWalk/OperculumWalkTiming.txt'),('Slow turns','Evidence/OperculumPacing/BySite.tsv'),('Waits','Evidence/OperculumPacing/Stalls.tsv')]
proof['E01'][:0]=[('Approaches','Evidence/Operculum/Installed/Appearance.tsv'),('Controller','Evidence/Operculum/Installed/Lag.tsv')]
proof.setdefault('A06',[])[:0]=[('Nacre bend','Evidence/Camber/Installed.md'),('Walk results','Evidence/Camber/BendSaved/Walks.tsv')]
proof.setdefault('B06',[])[:0]=[('Bridge grade','Evidence/Camber/Installed.md'),('Tail Walk','Evidence/Camber/README.md'),('Inner rail','Evidence/Camber/BendSaved/AfterInner.jpg')]
proof['B14'][:0]=[('Course','Evidence/BendWalk/BendWalkTiming.txt'),('Misses','Evidence/BendPacing/BySite.tsv'),('Material trial','Evidence/Smelter/README.md')]
proof['E01'][:0]=[('Eight walks','Evidence/Camber/CamberAfter/Floors.tsv'),('Reserved views','Evidence/Camber/Summary.tsv')]
proof['B14'][:0]=[('Package','Evidence/Bundlefef7dfc0/README.md'),('Course','Evidence/SextantWalk/SextantWalkTiming.txt'),('Stalls','Evidence/SextantPacing/Stalls.tsv')]
proof['E01'][:0]=[('Full resolution','Evidence/Bundlefef7dfc0/Exposure/Results.tsv'),('Five districts','Evidence/Bundlefef7dfc0/Visibility.tsv')]
proof['B04'][:0]=[('Windows controller','Evidence/Bundlefef7dfc0/Candidate/Serialized.tsv')]
proof['B03'][:0]=[('Watch','Evidence/Bundlefef7dfc0/Exposure/Q450A1R902Full.jpg')]
proof['B03'][:0]=[('North return gap','Evidence/Bundlefef7dfc0/Return/README.md')]
proof['E01'][:0]=[('Span family','Evidence/Bundlefef7dfc0/Return/SpanRoster.tsv')]
proof['B03'][:0]=[('Span trial and coverage', 'Evidence/Cape/README.md')]
proof['E01'][:0]=[('Independent approaches', 'Evidence/Cape/Coverage.tsv'),('Temporary route timing', 'Evidence/CapeTrialWalk/CapeTrialWalkTiming.txt')]
proof['B03'][:0]=[('Paired spans', 'Evidence/SpanReach/README.md')]
proof['E01'][:0]=[('116 crossings', 'Evidence/SpanReach/Coverage.tsv')]
proof['B14'][:0]=[('14 alternating checks', 'Evidence/SpanReach/PairedSummary.tsv')]
proof['B03'][:0]=[('Compiled distances', 'Evidence/SpanReach/Installed.md')]
proof['E01'][:0]=[('Installed comparison', 'Evidence/SpanReach/InstalledComparison.tsv')]
proof['B14'][:0]=[('Installed course', 'Evidence/SpanReachWalk/SpanReachWalkTiming.txt'),('Frame waits', 'Evidence/SpanReachPacing/Stalls.tsv')]
proof['B03'].insert(1,('Market bearing', 'Evidence/SpanReach/Bearing/README.md'))
proof['B14'][:0]=[('Dive replay', 'Evidence/DivingReplay/README.md'),('Surface area', 'Evidence/FlakeArea/README.md')]
proof['E01'][:0]=[('Complete levels', 'Evidence/BridgeTiers/README.md')]
proof['B03'][:0]=[('Weather sheds', 'Evidence/QuayLens/README.md')]
proof['B14'][:0]=[('Two courses', 'Evidence/QuayLens/Timing.md')]
proof['E01'][:0]=[('Three directions', 'Evidence/QuayLens/QuayCompare/Checks.tsv')]
for stage in modes:
 ids=stage['ids']
 out.extend([f"## {stage['name']} · {len(ids)}", '', '| VOD | Work | Evidence and next check |','| --- | --- | --- |'])
 for key in ids:
  r=byid[key]
  links=[]
  for cue in r['vod'].split(', '):
   h,m,s=map(int,cue.split(':'))
   links.append([cue,f'https://www.twitch.tv/videos/2962663559?t={h}h{m}m{s}s'])
  evidence=[f'[{caption}]({path.replace(" ", "%20")})' for caption,path in proof.get(key,()) if (T/path).is_file()]
  detail=' · '.join([notes[key]]+evidence[:3])
  if len(evidence)>3:
   archive.extend([f"### {key} · {r['task']}",'',' · '.join(evidence[3:]),''])
  out.append(f"| [{key}]({links[0][1]}) | {r['task']}<br><em>{r['site']}</em> | {detail} |")
  data.append(dict(id=key,t=r['task'],s=r['site'],note=notes[key],p=r['acceptance'],stage=stage['name'],c=links))
 out.append('')
if '--json-only' not in sys.argv:
 if archive:
  out.extend(['## More test evidence','',*archive])
 out[4]+=' · [All VOD timestamps](CueIndex.md) · [Host guide](ReturnVisit.md)'
 out.insert(6,'**After the world pass** · Make a separate narrated trailer with Cor’s 87.5-second recording. Clean the voice, space the lines around the images and music, and recut where needed. Keep Red Sail intact.\n')
 index=['# The Keelhouse · VOD index','','[Return to the work board](Board.md) · [Full work list](Tasks.tsv)','',
        'Find a moment in the group visit by time. Each timestamp opens the recording near the relevant comment. The same moment can inform more than one task.','',
        '| Time | Task | Status |','|---|---|---|']
 cues=sorted((stamp,row['id'],uri,row['t'],row['stage']) for row in data for stamp,uri in row['c'])
 for stamp,key,uri,title,stage in cues:
  index.append(f'| [{stamp}]({uri}) | {key} · {title} | {stage} |')
 (T/'CueIndex.md').write_text('\n'.join(index)+'\n',encoding='utf-8')
 (T/'Board.md').write_text('\n'.join(out)+'\n',encoding='utf-8')
if '--json' in sys.argv or '--json-only' in sys.argv:
 print(json.dumps(data,ensure_ascii=True))
