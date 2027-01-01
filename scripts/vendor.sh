#!/bin/bash
# Refaz public/vendor: o three.js em um arquivo só, para as cenas 3D que rodam no quadro isolado, sem internet.
set -euo pipefail; cd "$(dirname "$0")/.."
echo 'export * from "three"' > .v3.mjs
npx esbuild .v3.mjs --bundle --format=esm --minify --legal-comments=inline --outfile=public/vendor/three.js
npx esbuild node_modules/three/examples/jsm/controls/OrbitControls.js --bundle --external:three --format=esm --minify --outfile=public/vendor/orbita.js
rm -f .v3.mjs; cp node_modules/three/LICENSE public/vendor/LICENSE-three.txt
