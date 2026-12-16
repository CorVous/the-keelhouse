# Six grades

The weigh house branches west at North Point (525.5, 2.43, 3847). The crew grade the salt in six lots and use the same Lettersea numbers at the crossings and under the loft. The wire rings hang in order along the pump house. These are static objects.

The concept reference is the original Salt Harp painting. The draining tools borrow from [Le Guérandais](https://www.leguerandais.fr/en/salt-workers-tools). The stepped forms follow the [Science Museum Group hopper salt specimen](https://collection.sciencemuseumgroup.org.uk/objects/co8875/specimen-hopper-crystals-of-salt). The in-world practice and models are original. No new textures were imported.

Run `python -B Tools/Saltern/point.py` in Nightjar. The generator uses the Lark geometry and contact helpers and the existing Salt Harp path table. It produces 14 close meshes, six lighter variants and one collision layout. Each distant model remains visible down to zero screen height. The generator uses 67 contact boxes. The two stairs and floor share 190 sets of grain coordinates. The upper ornaments are above the route or mounted on existing posts.

`Fit.cs.txt` is the one-time import for cd7f3087. The Timber and Pairs snippets are the corresponding preview steps. The final scene has a single appended root. Run the Lark audit snippet with the Saltern output directory to check the installed contacts. Run `python -B Tools/Saltern/traffic.py` to check the new contact boxes against seven approach paths. This second check uses the existing Harp and Waders path tables with conservative world bounds for the new boxes. The other checks are in `verify.py` and compare scene and asset data at the installation revision. The 32-view gallery is in Concepts/Keelhouse/Six grades.
