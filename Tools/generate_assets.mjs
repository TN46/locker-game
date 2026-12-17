import fs from 'fs';
import path from 'path';
import zlib from 'zlib';

const PROJECT_ROOT = path.resolve(import.meta.dirname, '..');
const MODELS_DIR = path.join(PROJECT_ROOT, 'Assets', 'Models', 'MysteryRoom');
const TEXTURES_DIR = path.join(PROJECT_ROOT, 'Assets', 'Textures', 'MysteryRoom');
const ICONS_DIR = path.join(PROJECT_ROOT, 'Assets', 'UI', 'Icons');

for (const dir of [MODELS_DIR, TEXTURES_DIR, ICONS_DIR]) {
  fs.mkdirSync(dir, { recursive: true });
}

// ---------------------------------------------------------------------------
// Minimal OBJ Builder (supports multiple sub-materials via usemtl)
// ---------------------------------------------------------------------------
class ObjBuilder {
  constructor(name) {
    this.name = name;
    this.v = [];
    this.vt = [];
    this.vn = [];
    this.groups = new Map(); // materialName -> array of face strings
  }

  ensureGroup(mat) {
    if (!this.groups.has(mat)) this.groups.set(mat, []);
    return this.groups.get(mat);
  }

  addVertex(x, y, z) {
    this.v.push([x, y, z]);
    return this.v.length;
  }

  addUV(u, v) {
    this.vt.push([u, v]);
    return this.vt.length;
  }

  addNormal(nx, ny, nz) {
    const len = Math.hypot(nx, ny, nz) || 1;
    this.vn.push([nx / len, ny / len, nz / len]);
    return this.vn.length;
  }

  addFace(mat, indices) {
    // indices: array of [vi, ti, ni]
    const g = this.ensureGroup(mat);
    const parts = indices.map(([vi, ti, ni]) => `${vi}/${ti}/${ni}`);
    g.push(`f ${parts.join(' ')}`);
  }

  addQuad(mat, p0, p1, p2, p3, uvScale = 1) {
    const ux = p1[0] - p0[0], uy = p1[1] - p0[1], uz = p1[2] - p0[2];
    const vx = p3[0] - p0[0], vy = p3[1] - p0[1], vz = p3[2] - p0[2];
    const nx = uy * vz - uz * vy;
    const ny = uz * vx - ux * vz;
    const nz = ux * vy - uy * vx;
    const ni = this.addNormal(nx, ny, nz);

    const w = Math.hypot(ux, uy, uz) * uvScale;
    const h = Math.hypot(vx, vy, vz) * uvScale;
    const t0 = this.addUV(0, 0);
    const t1 = this.addUV(w, 0);
    const t2 = this.addUV(w, h);
    const t3 = this.addUV(0, h);

    const v0 = this.addVertex(...p0);
    const v1 = this.addVertex(...p1);
    const v2 = this.addVertex(...p2);
    const v3 = this.addVertex(...p3);

    this.addFace(mat, [[v0, t0, ni], [v1, t1, ni], [v2, t2, ni]]);
    this.addFace(mat, [[v0, t0, ni], [v2, t2, ni], [v3, t3, ni]]);
  }

  addBox(mat, cx, cy, cz, sx, sy, sz, rotX = 0, rotY = 0, rotZ = 0, uvScale = 1) {
    const hx = sx * 0.5, hy = sy * 0.5, hz = sz * 0.5;
    const xf = (x, y, z) => {
      // Rotate Z, X, Y then translate
      let x1 = x, y1 = y, z1 = z;
      if (rotZ) {
        const c = Math.cos(rotZ), s = Math.sin(rotZ);
        [x1, y1] = [x1 * c - y1 * s, x1 * s + y1 * c];
      }
      if (rotX) {
        const c = Math.cos(rotX), s = Math.sin(rotX);
        [y1, z1] = [y1 * c - z1 * s, y1 * s + z1 * c];
      }
      if (rotY) {
        const c = Math.cos(rotY), s = Math.sin(rotY);
        [x1, z1] = [x1 * c + z1 * s, -x1 * s + z1 * c];
      }
      return [x1 + cx, y1 + cy, z1 + cz];
    };

    const p000 = xf(-hx, -hy, -hz);
    const p100 = xf(hx, -hy, -hz);
    const p110 = xf(hx, hy, -hz);
    const p010 = xf(-hx, hy, -hz);
    const p001 = xf(-hx, -hy, hz);
    const p101 = xf(hx, -hy, hz);
    const p111 = xf(hx, hy, hz);
    const p011 = xf(-hx, hy, hz);

    this.addQuad(mat, p001, p101, p111, p011, uvScale); // +Z
    this.addQuad(mat, p100, p000, p010, p110, uvScale); // -Z
    this.addQuad(mat, p101, p100, p110, p111, uvScale); // +X
    this.addQuad(mat, p000, p001, p011, p010, uvScale); // -X
    this.addQuad(mat, p011, p111, p110, p010, uvScale); // +Y
    this.addQuad(mat, p000, p100, p101, p001, uvScale); // -Y
  }

  // Profile: array of [r, y] from bottom to top, revolved around Y axis
  addLathe(mat, profile, segments = 24, offsetX = 0, offsetY = 0, offsetZ = 0, closedCap = true) {
    const ringCount = profile.length;
    const verts = [];
    const uvs = [];
    const norms = [];

    // Compute 2D profile normals
    const profNormals = profile.map((_, i) => {
      const prev = profile[Math.max(0, i - 1)];
      const next = profile[Math.min(ringCount - 1, i + 1)];
      const dr = next[0] - prev[0];
      const dy = next[1] - prev[1];
      // Outward normal in (r, y) is (dy, -dr)
      const len = Math.hypot(dy, -dr) || 1;
      return [dy / len, -dr / len];
    });

    for (let i = 0; i < ringCount; i++) {
      const [r, y] = profile[i];
      const [nr, ny] = profNormals[i];
      const rowV = [];
      const rowT = [];
      const rowN = [];
      for (let s = 0; s <= segments; s++) {
        const theta = (s / segments) * Math.PI * 2;
        const c = Math.cos(theta), sn = Math.sin(theta);
        rowV.push(this.addVertex(offsetX + r * c, offsetY + y, offsetZ + r * sn));
        rowT.push(this.addUV(s / segments, i / Math.max(1, ringCount - 1)));
        rowN.push(this.addNormal(nr * c, ny, nr * sn));
      }
      verts.push(rowV);
      uvs.push(rowT);
      norms.push(rowN);
    }

    for (let i = 0; i < ringCount - 1; i++) {
      for (let s = 0; s < segments; s++) {
        const a = [verts[i][s], uvs[i][s], norms[i][s]];
        const b = [verts[i][s + 1], uvs[i][s + 1], norms[i][s + 1]];
        const c = [verts[i + 1][s + 1], uvs[i + 1][s + 1], norms[i + 1][s + 1]];
        const d = [verts[i + 1][s], uvs[i + 1][s], norms[i + 1][s]];
        this.addFace(mat, [a, d, c]);
        this.addFace(mat, [a, c, b]);
      }
    }

    if (closedCap) {
      if (profile[0][0] > 0.0005) {
        const botCenter = this.addVertex(offsetX, offsetY + profile[0][1], offsetZ);
        const botUV = this.addUV(0.5, 0.5);
        const botN = this.addNormal(0, -1, 0);
        for (let s = 0; s < segments; s++) {
          this.addFace(mat, [
            [botCenter, botUV, botN],
            [verts[0][s], uvs[0][s], botN],
            [verts[0][s + 1], uvs[0][s + 1], botN],
          ]);
        }
      }
      const last = ringCount - 1;
      if (profile[last][0] > 0.0005) {
        const topCenter = this.addVertex(offsetX, offsetY + profile[last][1], offsetZ);
        const topUV = this.addUV(0.5, 0.5);
        const topN = this.addNormal(0, 1, 0);
        for (let s = 0; s < segments; s++) {
          this.addFace(mat, [
            [topCenter, topUV, topN],
            [verts[last][s + 1], uvs[last][s + 1], topN],
            [verts[last][s], uvs[last][s], topN],
          ]);
        }
      }
    }
  }

  addCylinderZ(mat, cx, cy, zStart, zEnd, radius, segments = 18) {
    const ring0 = [], ring1 = [];
    const uv0 = [], uv1 = [];
    const norms = [];
    for (let s = 0; s <= segments; s++) {
      const a = (s / segments) * Math.PI * 2;
      const c = Math.cos(a), sn = Math.sin(a);
      ring0.push(this.addVertex(cx + radius * c, cy + radius * sn, zStart));
      ring1.push(this.addVertex(cx + radius * c, cy + radius * sn, zEnd));
      uv0.push(this.addUV(s / segments, 0));
      uv1.push(this.addUV(s / segments, 1));
      norms.push(this.addNormal(c, sn, 0));
    }
    for (let s = 0; s < segments; s++) {
      this.addFace(mat, [
        [ring0[s], uv0[s], norms[s]],
        [ring0[s + 1], uv0[s + 1], norms[s + 1]],
        [ring1[s + 1], uv1[s + 1], norms[s + 1]],
      ]);
      this.addFace(mat, [
        [ring0[s], uv0[s], norms[s]],
        [ring1[s + 1], uv1[s + 1], norms[s + 1]],
        [ring1[s], uv1[s], norms[s]],
      ]);
    }
    // End caps
    const c0 = this.addVertex(cx, cy, zStart);
    const c1 = this.addVertex(cx, cy, zEnd);
    const cu = this.addUV(0.5, 0.5);
    const n0 = this.addNormal(0, 0, -1);
    const n1 = this.addNormal(0, 0, 1);
    for (let s = 0; s < segments; s++) {
      this.addFace(mat, [[c0, cu, n0], [ring0[s + 1], uv0[s + 1], n0], [ring0[s], uv0[s], n0]]);
      this.addFace(mat, [[c1, cu, n1], [ring1[s], uv1[s], n1], [ring1[s + 1], uv1[s + 1], n1]]);
    }
  }

  addTorusXY(mat, cx, cy, cz, majorR, minorR, majSeg = 24, minSeg = 12) {
    const gridV = [], gridT = [], gridN = [];
    for (let i = 0; i <= majSeg; i++) {
      const u = (i / majSeg) * Math.PI * 2;
      const cu = Math.cos(u), su = Math.sin(u);
      const rowV = [], rowT = [], rowN = [];
      for (let j = 0; j <= minSeg; j++) {
        const v = (j / minSeg) * Math.PI * 2;
        const cv = Math.cos(v), sv = Math.sin(v);
        const x = (majorR + minorR * cv) * cu;
        const y = (majorR + minorR * cv) * su;
        const z = minorR * sv;
        rowV.push(this.addVertex(cx + x, cy + y, cz + z));
        rowT.push(this.addUV(i / majSeg, j / minSeg));
        rowN.push(this.addNormal(cv * cu, cv * su, sv));
      }
      gridV.push(rowV);
      gridT.push(rowT);
      gridN.push(rowN);
    }
    for (let i = 0; i < majSeg; i++) {
      for (let j = 0; j < minSeg; j++) {
        const a = [gridV[i][j], gridT[i][j], gridN[i][j]];
        const b = [gridV[i + 1][j], gridT[i + 1][j], gridN[i + 1][j]];
        const c = [gridV[i + 1][j + 1], gridT[i + 1][j + 1], gridN[i + 1][j + 1]];
        const d = [gridV[i][j + 1], gridT[i][j + 1], gridN[i][j + 1]];
        this.addFace(mat, [a, b, c]);
        this.addFace(mat, [a, c, d]);
      }
    }
  }

  save() {
    const lines = [`# Generated Mystery Room Asset: ${this.name}`, `o ${this.name}`];
    for (const [x, y, z] of this.v) lines.push(`v ${x.toFixed(5)} ${y.toFixed(5)} ${z.toFixed(5)}`);
    for (const [u, v] of this.vt) lines.push(`vt ${u.toFixed(5)} ${v.toFixed(5)}`);
    for (const [nx, ny, nz] of this.vn) lines.push(`vn ${nx.toFixed(5)} ${ny.toFixed(5)} ${nz.toFixed(5)}`);
    for (const [mat, faces] of this.groups.entries()) {
      lines.push(`g ${this.name}_${mat}`);
      lines.push(`usemtl ${mat}`);
      for (const f of faces) lines.push(f);
    }
    const outPath = path.join(MODELS_DIR, `${this.name}.obj`);
    fs.writeFileSync(outPath, lines.join('\n') + '\n', 'utf8');
    console.log(`Generated ${outPath} (${this.v.length} verts)`);
  }
}

// ---------------------------------------------------------------------------
// 1. WoodenTable (beveled tabletop, apron rails, 4 tapered turned legs)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('WoodenTable');
  // Tabletop (main slab + beveled underside lip)
  m.addBox('WoodPrimary', 0, 0.76, 0, 1.50, 0.055, 0.90);
  m.addBox('WoodTrim', 0, 0.728, 0, 1.44, 0.018, 0.84);
  // Apron rails
  m.addBox('WoodTrim', 0, 0.675, 0.36, 1.24, 0.085, 0.03);
  m.addBox('WoodTrim', 0, 0.675, -0.36, 1.24, 0.085, 0.03);
  m.addBox('WoodTrim', 0.61, 0.675, 0, 0.03, 0.085, 0.70);
  m.addBox('WoodTrim', -0.61, 0.675, 0, 0.03, 0.085, 0.70);
  // 4 Turned tapered legs
  const legProfile = [
    [0.024, 0.00], [0.028, 0.05], [0.022, 0.08], [0.034, 0.35],
    [0.042, 0.60], [0.044, 0.72]
  ];
  for (const [lx, lz] of [[-0.62, -0.36], [0.62, -0.36], [-0.62, 0.36], [0.62, 0.36]]) {
    m.addLathe('WoodPrimary', legProfile, 14, lx, 0, lz);
    m.addLathe('BrassAccent', [[0.026, 0.0], [0.026, 0.035]], 14, lx, 0, lz);
  }
  m.save();
}

// ---------------------------------------------------------------------------
// 2. FlowerVase (lathed ceramic amphora + decorative stems & blossoms)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('FlowerVase');
  const vaseProfile = [
    [0.058, 0.000], [0.064, 0.015], [0.055, 0.035], [0.095, 0.110],
    [0.105, 0.175], [0.072, 0.240], [0.044, 0.285], [0.048, 0.320],
    [0.064, 0.340], [0.056, 0.345], [0.038, 0.320], [0.036, 0.240]
  ];
  m.addLathe('CeramicVase', vaseProfile, 28, 0, 0, 0, true);
  // Decorative gold neck band
  m.addLathe('BrassAccent', [[0.049, 0.280], [0.049, 0.295]], 24, 0, 0, 0, false);
  // 3 flower stems + petals
  const stemConfigs = [
    { rx: 0.12, rz: 0.08, h: 0.48, x: 0.01, z: 0.01 },
    { rx: -0.15, rz: 0.14, h: 0.45, x: -0.015, z: 0.01 },
    { rx: 0.06, rz: -0.16, h: 0.51, x: 0.0, z: -0.015 },
  ];
  stemConfigs.forEach((st, idx) => {
    m.addBox('FoliageStem', st.x, 0.34 + st.h * 0.22, st.z, 0.012, st.h * 0.45, 0.012, st.rx, 0, st.rz);
    const tipX = st.x - Math.sin(st.rz) * (st.h * 0.40);
    const tipY = 0.34 + st.h * 0.43;
    const tipZ = st.z + Math.sin(st.rx) * (st.h * 0.40);
    // Blossom petals
    const petalMat = idx % 2 === 0 ? 'FlowerPetalA' : 'FlowerPetalB';
    for (let p = 0; p < 5; p++) {
      const ang = (p / 5) * Math.PI * 2;
      m.addBox(petalMat, tipX + Math.cos(ang) * 0.025, tipY + 0.01, tipZ + Math.sin(ang) * 0.025, 0.032, 0.014, 0.022, 0.35, ang, 0);
    }
    m.addLathe('FlowerCenter', [[0.014, 0], [0.018, 0.012], [0.008, 0.022]], 10, tipX, tipY, tipZ);
    // Leaves
    m.addBox('FoliageStem', st.x + 0.02, 0.38, st.z, 0.045, 0.008, 0.022, 0.2, 0.4 * idx, 0.4);
  });
  m.save();
}

// ---------------------------------------------------------------------------
// 3. CeramicCup (lathed mug + curved handle + coaster)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('CeramicCup');
  // Coaster beneath cup
  m.addLathe('WoodTrim', [[0.062, 0.0], [0.065, 0.008], [0.060, 0.010]], 20, 0, 0, 0);
  // Cup body (hollow top)
  const cupProf = [
    [0.036, 0.010], [0.044, 0.022], [0.048, 0.065], [0.050, 0.112],
    [0.048, 0.115], [0.044, 0.112], [0.041, 0.035], [0.001, 0.025]
  ];
  m.addLathe('CeramicCup', cupProf, 24, 0, 0, 0, true);
  // Coffee surface inside
  m.addLathe('CoffeeLiquid', [[0.001, 0.095], [0.043, 0.095]], 20, 0, 0, 0, false);
  // Handle (curved segments on +X)
  m.addBox('CeramicCup', 0.064, 0.088, 0, 0.032, 0.014, 0.014, 0, 0, -0.25);
  m.addBox('CeramicCup', 0.078, 0.066, 0, 0.014, 0.044, 0.014, 0, 0, 0);
  m.addBox('CeramicCup', 0.064, 0.044, 0, 0.032, 0.014, 0.014, 0, 0, 0.25);
  m.save();
}

// ---------------------------------------------------------------------------
// 4. Bookshelf (tall wooden bookcase with crown, 4 shelves, recessed back)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('Bookshelf');
  // Side panels
  m.addBox('WoodPrimary', -0.62, 1.05, 0, 0.045, 2.10, 0.38);
  m.addBox('WoodPrimary', 0.62, 1.05, 0, 0.045, 2.10, 0.38);
  // Back panel
  m.addBox('WoodDark', 0, 1.05, -0.175, 1.24, 2.06, 0.025);
  // Bottom plinth + crown molding
  m.addBox('WoodTrim', 0, 0.05, 0.01, 1.30, 0.10, 0.40);
  m.addBox('WoodTrim', 0, 2.11, 0.02, 1.34, 0.07, 0.43);
  // 5 Horizontal shelves
  for (const sy of [0.12, 0.58, 1.04, 1.50, 2.04]) {
    m.addBox('WoodPrimary', 0, sy, 0.005, 1.20, 0.035, 0.36);
  }
  m.save();
}

// ---------------------------------------------------------------------------
// 5. Book (hardcover book with spine ridge & recessed page block)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('Book');
  // Spine + covers
  m.addBox('BookCover', 0, 0.12, -0.082, 0.046, 0.24, 0.016);
  m.addBox('BookCover', -0.020, 0.12, 0, 0.007, 0.24, 0.165);
  m.addBox('BookCover', 0.020, 0.12, 0, 0.007, 0.24, 0.165);
  // Recessed pages
  m.addBox('BookPages', 0, 0.12, 0.004, 0.032, 0.226, 0.152);
  // Gold spine bands
  m.addBox('BrassAccent', 0, 0.18, -0.091, 0.042, 0.012, 0.005);
  m.addBox('BrassAccent', 0, 0.06, -0.091, 0.042, 0.012, 0.005);
  m.save();
}

// ---------------------------------------------------------------------------
// 6. CeilingFanHub & CeilingFanBlades (separate blades mesh for rotation)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('CeilingFanHub');
  // Ceiling canopy + downrod + motor housing + light glass
  const hubProf = [
    [0.08, 0.00], [0.09, -0.03], [0.035, -0.05], [0.020, -0.07],
    [0.020, -0.34], [0.11, -0.37], [0.145, -0.43], [0.140, -0.49],
    [0.090, -0.52]
  ];
  m.addLathe('BrassAccent', hubProf, 24, 0, 0, 0, true);
  m.addLathe('LampShade', [[0.085, -0.52], [0.095, -0.57], [0.065, -0.62], [0.001, -0.64]], 20, 0, 0, 0, true);
  m.save();
}

{
  const m = new ObjBuilder('CeilingFanBlades');
  for (let i = 0; i < 4; i++) {
    const angle = (i / 4) * Math.PI * 2;
    const c = Math.cos(angle), s = Math.sin(angle);
    // Blade bracket + angled blade
    const bx = c * 0.22, bz = s * 0.22;
    m.addBox('BrassAccent', bx, -0.43, bz, 0.18, 0.018, 0.06, 0.10, -angle, 0);
    const fx = c * 0.56, fz = s * 0.56;
    m.addBox('WoodDark', fx, -0.43, fz, 0.62, 0.014, 0.17, 0.12, -angle, 0);
  }
  m.save();
}

// ---------------------------------------------------------------------------
// 7. MysteryKey (ornate bow ring, collar, cylindrical shaft, bitting teeth)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('MysteryKey');
  // Ring bow
  m.addTorusXY('KeyMetal', 0, 0, -0.055, 0.026, 0.006, 20, 10);
  // Decorative inner cross/collar
  m.addBox('KeyMetal', 0, 0, -0.055, 0.044, 0.007, 0.007);
  m.addBox('KeyMetal', 0, 0, -0.055, 0.007, 0.044, 0.007);
  // Collar & shaft along +Z
  m.addCylinderZ('KeyMetal', 0, 0, -0.028, -0.016, 0.012, 14);
  m.addCylinderZ('KeyMetal', 0, 0, -0.018, 0.075, 0.0065, 14);
  // Tip cap + bitting teeth
  m.addCylinderZ('KeyMetal', 0, 0, 0.072, 0.082, 0.0075, 14);
  m.addBox('KeyMetal', 0, -0.014, 0.052, 0.005, 0.020, 0.012);
  m.addBox('KeyMetal', 0, -0.011, 0.066, 0.005, 0.014, 0.008);
  m.addBox('KeyMetal', 0, -0.016, 0.075, 0.005, 0.022, 0.007);
  m.save();
}

// ---------------------------------------------------------------------------
// 8. LockerBody & LockerDoor (realistic cabinet with interior + paneled door)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('LockerBody');
  // Outer cabinet: width 0.76, height 1.88, depth 0.56, open front (+Z)
  // Left, Right, Back, Top, Bottom, Middle interior shelf
  m.addBox('LockerSteel', -0.365, 0.94, 0, 0.035, 1.88, 0.56);
  m.addBox('LockerSteel', 0.365, 0.94, 0, 0.035, 1.88, 0.56);
  m.addBox('LockerSteel', 0, 0.94, -0.265, 0.76, 1.88, 0.03);
  m.addBox('LockerSteel', 0, 1.86, 0, 0.76, 0.04, 0.56);
  m.addBox('LockerSteel', 0, 0.04, 0, 0.76, 0.08, 0.56);
  // Interior shelves + back prize alcove detail
  m.addBox('LockerInterior', 0, 0.94, -0.02, 0.70, 0.025, 0.48);
  m.addBox('LockerInterior', 0, 1.42, -0.02, 0.70, 0.025, 0.48);
  // Plinth trim + top bezel
  m.addBox('LockerTrim', 0, 0.02, 0.27, 0.78, 0.04, 0.04);
  m.addBox('LockerTrim', 0, 1.87, 0.27, 0.78, 0.04, 0.04);
  // Hinge barrels on left edge (-X, +Z)
  m.addLathe('BrassAccent', [[0.015, 0], [0.015, 0.09]], 12, -0.37, 0.32, 0.275);
  m.addLathe('BrassAccent', [[0.015, 0], [0.015, 0.09]], 12, -0.37, 1.50, 0.275);
  m.save();
}

{
  // LockerDoor pivot at (0, 0, 0) = left hinge edge so rotating Y swings door open cleanly!
  // Door extends from x=0 to x=0.70, y=0.07 to y=1.83
  const m = new ObjBuilder('LockerDoor');
  // Main door slab
  m.addBox('LockerSteel', 0.35, 0.95, 0, 0.695, 1.75, 0.032);
  // Raised decorative frame panels (upper & lower)
  m.addBox('LockerTrim', 0.35, 1.36, 0.018, 0.56, 0.70, 0.012);
  m.addBox('LockerTrim', 0.35, 0.52, 0.018, 0.56, 0.70, 0.012);
  // Louvered vent slats near top and bottom
  for (let i = 0; i < 4; i++) {
    m.addBox('LockerInterior', 0.35, 1.62 - i * 0.032, 0.024, 0.34, 0.012, 0.010, -0.35, 0, 0);
    m.addBox('LockerInterior', 0.35, 0.28 + i * 0.032, 0.024, 0.34, 0.012, 0.010, -0.35, 0, 0);
  }
  // Vertical lever handle on right edge
  m.addBox('BrassAccent', 0.62, 0.95, 0.032, 0.045, 0.18, 0.016);
  m.addBox('BrassAccent', 0.62, 0.95, 0.056, 0.022, 0.12, 0.024);
  m.save();
}

// ---------------------------------------------------------------------------
// 9. KeyholePlate (beveled escutcheon + keyhole slot)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('KeyholePlate');
  m.addBox('BrassAccent', 0, 0, 0, 0.075, 0.115, 0.014);
  m.addLathe('BrassAccent', [[0.024, -0.008], [0.020, 0.010]], 16, 0, 0.015, 0.008);
  // Dark keyhole slot on +Z face
  m.addBox('LockerInterior', 0, -0.012, 0.009, 0.012, 0.036, 0.008);
  m.addCylinderZ('LockerInterior', 0, 0.012, 0.005, 0.013, 0.011, 12);
  m.save();
}

// ---------------------------------------------------------------------------
// 10. KeypadUnit (Stage 2 digital/mechanical keypad housing + buttons)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('KeypadUnit');
  // Housing
  m.addBox('LockerTrim', 0, 0, 0, 0.22, 0.30, 0.036);
  // LCD Screen recess
  m.addBox('ScreenBezel', 0, 0.095, 0.020, 0.17, 0.058, 0.010);
  // 12 tactile buttons (3 cols x 4 rows)
  for (let r = 0; r < 4; r++) {
    for (let c = 0; c < 3; c++) {
      const bx = (c - 1) * 0.052;
      const by = 0.025 - r * 0.044;
      m.addBox('BrassAccent', bx, by, 0.024, 0.036, 0.030, 0.014);
    }
  }
  m.save();
}

// ---------------------------------------------------------------------------
// 11. ClueNote (folded parchment card)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('ClueNote');
  m.addBox('PaperNote', 0, 0.003, 0, 0.16, 0.005, 0.20);
  // Slightly curled corner
  m.addBox('PaperNote', 0.055, 0.008, 0.075, 0.05, 0.004, 0.05, 0.15, 0.1, -0.22);
  m.save();
}

// ---------------------------------------------------------------------------
// 12. FloorLamp, FramedPicture, StepStool, Armchair, AreaRug
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('FloorLamp');
  m.addLathe('BrassAccent', [
    [0.16, 0.00], [0.15, 0.025], [0.05, 0.04], [0.022, 0.06],
    [0.018, 1.38], [0.035, 1.42]
  ], 20, 0, 0, 0, true);
  m.addLathe('LampShade', [
    [0.24, 1.32], [0.18, 1.56], [0.14, 1.60], [0.175, 1.55], [0.23, 1.32]
  ], 24, 0, 0, 0, true);
  m.save();
}

{
  const m = new ObjBuilder('FramedPicture');
  m.addBox('WoodDark', 0, 0, 0, 0.90, 0.66, 0.032);
  m.addBox('CanvasArt', 0, 0, 0.014, 0.78, 0.54, 0.012);
  m.save();
}

{
  const m = new ObjBuilder('StepStool');
  // Top platform + lower step + 4 splayed legs
  m.addBox('WoodPrimary', 0, 0.48, 0, 0.44, 0.035, 0.30);
  m.addBox('WoodPrimary', 0, 0.25, 0.14, 0.40, 0.03, 0.18);
  m.addBox('WoodTrim', -0.18, 0.24, -0.10, 0.04, 0.48, 0.04, -0.06, 0, -0.05);
  m.addBox('WoodTrim', 0.18, 0.24, -0.10, 0.04, 0.48, 0.04, -0.06, 0, 0.05);
  m.addBox('WoodTrim', -0.18, 0.24, 0.10, 0.04, 0.48, 0.04, 0.06, 0, -0.05);
  m.addBox('WoodTrim', 0.18, 0.24, 0.10, 0.04, 0.48, 0.04, 0.06, 0, 0.05);
  m.save();
}

{
  const m = new ObjBuilder('Armchair');
  // Base, seat cushion, backrest, 2 armrests, 4 legs
  m.addBox('FabricChair', 0, 0.34, 0.02, 0.76, 0.20, 0.72);
  m.addBox('FabricChair', 0, 0.68, -0.26, 0.74, 0.62, 0.18, -0.10, 0, 0);
  m.addBox('FabricChair', -0.34, 0.50, 0, 0.14, 0.34, 0.72);
  m.addBox('FabricChair', 0.34, 0.50, 0, 0.14, 0.34, 0.72);
  for (const [lx, lz] of [[-0.31, -0.28], [0.31, -0.28], [-0.31, 0.28], [0.31, 0.28]]) {
    m.addLathe('WoodDark', [[0.022, 0], [0.032, 0.24]], 10, lx, 0, lz);
  }
  m.save();
}

{
  const m = new ObjBuilder('AreaRug');
  m.addBox('RugBorder', 0, 0.005, 0, 3.20, 0.010, 2.20);
  m.addBox('RugCenter', 0, 0.008, 0, 2.90, 0.010, 1.90);
  m.save();
}

// ---------------------------------------------------------------------------
// 13. RoomShell (architectural walls, floor, ceiling, baseboards, crown molding, window frame)
// ---------------------------------------------------------------------------
{
  // Room interior: 7.0m wide (-3.5..3.5), 3.3m tall (0..3.3), 7.0m deep (-3.5..3.5)
  const m = new ObjBuilder('RoomShell');
  // Floor & Ceiling
  m.addBox('RoomFloor', 0, -0.05, 0, 7.2, 0.10, 7.2, 0, 0, 0, 0.5);
  m.addBox('RoomCeiling', 0, 3.35, 0, 7.2, 0.10, 7.2, 0, 0, 0, 0.5);
  // 4 Walls
  m.addBox('RoomWall', 0, 1.65, 3.55, 7.2, 3.3, 0.10, 0, 0, 0, 0.5);   // North (+Z)
  m.addBox('RoomWall', 0, 1.65, -3.55, 7.2, 3.3, 0.10, 0, 0, 0, 0.5);  // South (-Z)
  m.addBox('RoomWall', 3.55, 1.65, 0, 0.10, 3.3, 7.2, 0, 0, 0, 0.5);   // East (+X)
  m.addBox('RoomWall', -3.55, 1.65, 0, 0.10, 3.3, 7.2, 0, 0, 0, 0.5);  // West (-X)
  // Baseboards along all 4 walls
  m.addBox('RoomTrim', 0, 0.075, 3.485, 7.0, 0.15, 0.03);
  m.addBox('RoomTrim', 0, 0.075, -3.485, 7.0, 0.15, 0.03);
  m.addBox('RoomTrim', 3.485, 0.075, 0, 0.03, 0.15, 7.0);
  m.addBox('RoomTrim', -3.485, 0.075, 0, 0.03, 0.15, 7.0);
  // Crown molding along ceiling
  m.addBox('RoomTrim', 0, 3.24, 3.48, 7.0, 0.12, 0.04);
  m.addBox('RoomTrim', 0, 3.24, -3.48, 7.0, 0.12, 0.04);
  m.addBox('RoomTrim', 3.48, 3.24, 0, 0.04, 0.12, 7.0);
  m.addBox('RoomTrim', -3.48, 3.24, 0, 0.04, 0.12, 7.0);
  // Decorative window frame + glass pane on West wall (-X)
  m.addBox('RoomTrim', -3.48, 1.85, 0, 0.05, 1.45, 1.65);
  m.addBox('WindowGlass', -3.46, 1.85, 0, 0.02, 1.30, 1.50);
  m.addBox('RoomTrim', -3.45, 1.85, 0, 0.04, 1.32, 0.05);
  m.addBox('RoomTrim', -3.45, 1.85, 0, 0.04, 0.05, 1.52);
  // Closed exit door frame on South wall (-Z)
  m.addBox('RoomTrim', 0, 1.15, -3.47, 1.12, 2.30, 0.06);
  m.addBox('WoodDark', 0, 1.12, -3.45, 0.98, 2.22, 0.04);
  m.addBox('BrassAccent', 0.36, 1.02, -3.41, 0.05, 0.16, 0.04);
  m.save();
}

// ---------------------------------------------------------------------------
// PNG Writer (pure Node.js RGBA PNG generator for textures & icons)
// ---------------------------------------------------------------------------
const crcTable = new Uint32Array(256);
for (let n = 0; n < 256; n++) {
  let c = n;
  for (let k = 0; k < 8; k++) c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
  crcTable[n] = c >>> 0;
}
function crc32(buf) {
  let c = 0xffffffff;
  for (let i = 0; i < buf.length; i++) c = crcTable[(c ^ buf[i]) & 0xff] ^ (c >>> 8);
  return (c ^ 0xffffffff) >>> 0;
}
function pngChunk(type, data) {
  const len = Buffer.alloc(4);
  len.writeUInt32BE(data.length, 0);
  const typeBuf = Buffer.from(type, 'ascii');
  const crcBuf = Buffer.alloc(4);
  crcBuf.writeUInt32BE(crc32(Buffer.concat([typeBuf, data])), 0);
  return Buffer.concat([len, typeBuf, data, crcBuf]);
}
function savePng(outPath, w, h, rgba) {
  const sig = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(w, 0);
  ihdr.writeUInt32BE(h, 4);
  ihdr[8] = 8; // bit depth
  ihdr[9] = 6; // RGBA
  const raw = Buffer.alloc(h * (w * 4 + 1));
  for (let y = 0; y < h; y++) {
    raw[y * (w * 4 + 1)] = 0;
    rgba.copy(raw, y * (w * 4 + 1) + 1, y * w * 4, (y + 1) * w * 4);
  }
  const idat = zlib.deflateSync(raw);
  const png = Buffer.concat([sig, pngChunk('IHDR', ihdr), pngChunk('IDAT', idat), pngChunk('IEND', Buffer.alloc(0))]);
  fs.writeFileSync(outPath, png);
  console.log(`Generated ${outPath}`);
}

function makeCanvas(w, h, r = 0, g = 0, b = 0, a = 0) {
  const buf = Buffer.alloc(w * h * 4);
  for (let i = 0; i < w * h; i++) {
    buf[i * 4] = r; buf[i * 4 + 1] = g; buf[i * 4 + 2] = b; buf[i * 4 + 3] = a;
  }
  return {
    w, h, buf,
    blendPixel(x, y, r, g, b, a) {
      if (x < 0 || y < 0 || x >= w || y >= h || a <= 0) return;
      const idx = (Math.floor(y) * w + Math.floor(x)) * 4;
      const sa = a / 255;
      const da = buf[idx + 3] / 255;
      const outA = sa + da * (1 - sa);
      if (outA <= 0) return;
      buf[idx] = Math.round((r * sa + buf[idx] * da * (1 - sa)) / outA);
      buf[idx + 1] = Math.round((g * sa + buf[idx + 1] * da * (1 - sa)) / outA);
      buf[idx + 2] = Math.round((b * sa + buf[idx + 2] * da * (1 - sa)) / outA);
      buf[idx + 3] = Math.round(outA * 255);
    },
    fillCircle(cx, cy, rad, r, g, b, a = 255) {
      for (let y = Math.floor(cy - rad - 1); y <= Math.ceil(cy + rad + 1); y++) {
        for (let x = Math.floor(cx - rad - 1); x <= Math.ceil(cx + rad + 1); x++) {
          const d = Math.hypot(x - cx, y - cy);
          if (d <= rad + 0.5) {
            const aa = Math.max(0, Math.min(1, rad + 0.5 - d));
            this.blendPixel(x, y, r, g, b, Math.round(a * aa));
          }
        }
      }
    },
    fillRing(cx, cy, rOuter, rInner, r, g, b, a = 255) {
      for (let y = Math.floor(cy - rOuter - 1); y <= Math.ceil(cy + rOuter + 1); y++) {
        for (let x = Math.floor(cx - rOuter - 1); x <= Math.ceil(cx + rOuter + 1); x++) {
          const d = Math.hypot(x - cx, y - cy);
          if (d <= rOuter + 0.5 && d >= rInner - 0.5) {
            const aa = Math.min(Math.max(0, rOuter + 0.5 - d), Math.max(0, d - (rInner - 0.5)), 1);
            this.blendPixel(x, y, r, g, b, Math.round(a * aa));
          }
        }
      }
    },
    fillRect(x0, y0, rw, rh, r, g, b, a = 255) {
      for (let y = Math.floor(y0); y < Math.ceil(y0 + rh); y++) {
        for (let x = Math.floor(x0); x < Math.ceil(x0 + rw); x++) {
          this.blendPixel(x, y, r, g, b, a);
        }
      }
    }
  };
}

// Generate procedural tileable room textures (256x256)
function genWoodTexture(fileName, baseR, baseG, baseB, plankCount = 4) {
  const w = 256, h = 256;
  const c = makeCanvas(w, h, baseR, baseG, baseB, 255);
  const plankH = h / plankCount;
  for (let y = 0; y < h; y++) {
    const plankIdx = Math.floor(y / plankH);
    const py = y % plankH;
    const seam = (py < 2 || py > plankH - 2) ? 0.65 : 1.0;
    for (let x = 0; x < w; x++) {
      const grain = Math.sin(y * 0.45 + Math.sin(x * 0.05 + plankIdx * 2.1) * 3.0) * 10
        + Math.sin(x * 0.08 + plankIdx) * 6;
      const vSeam = ((x + plankIdx * 96) % 256 < 2) ? 0.70 : 1.0;
      const shade = seam * vSeam;
      const idx = (y * w + x) * 4;
      c.buf[idx] = Math.max(0, Math.min(255, Math.round((baseR + grain) * shade)));
      c.buf[idx + 1] = Math.max(0, Math.min(255, Math.round((baseG + grain * 0.8) * shade)));
      c.buf[idx + 2] = Math.max(0, Math.min(255, Math.round((baseB + grain * 0.6) * shade)));
      c.buf[idx + 3] = 255;
    }
  }
  savePng(path.join(TEXTURES_DIR, fileName), w, h, c.buf);
}

function genPlasterTexture(fileName, baseR, baseG, baseB) {
  const w = 256, h = 256;
  const c = makeCanvas(w, h, baseR, baseG, baseB, 255);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const n = Math.sin(x * 0.14) * Math.cos(y * 0.14) * 5 + Math.sin((x + y) * 0.31) * 3;
      const idx = (y * w + x) * 4;
      c.buf[idx] = Math.max(0, Math.min(255, Math.round(baseR + n)));
      c.buf[idx + 1] = Math.max(0, Math.min(255, Math.round(baseG + n)));
      c.buf[idx + 2] = Math.max(0, Math.min(255, Math.round(baseB + n)));
      c.buf[idx + 3] = 255;
    }
  }
  savePng(path.join(TEXTURES_DIR, fileName), w, h, c.buf);
}

function genSlateTileTexture(fileName, baseR, baseG, baseB) {
  const w = 256, h = 256;
  const c = makeCanvas(w, h, baseR, baseG, baseB, 255);
  for (let y = 0; y < h; y++) {
    for (let x = 0; x < w; x++) {
      const tx = x % 64, ty = y % 64;
      const grout = (tx < 2 || ty < 2) ? 0.68 : 1.0;
      const n = Math.sin(x * 0.2 + y * 0.15) * 6;
      const idx = (y * w + x) * 4;
      c.buf[idx] = Math.max(0, Math.min(255, Math.round((baseR + n) * grout)));
      c.buf[idx + 1] = Math.max(0, Math.min(255, Math.round((baseG + n) * grout)));
      c.buf[idx + 2] = Math.max(0, Math.min(255, Math.round((baseB + n) * grout)));
      c.buf[idx + 3] = 255;
    }
  }
  savePng(path.join(TEXTURES_DIR, fileName), w, h, c.buf);
}

genWoodTexture('tex_wood_oak.png', 138, 96, 58, 4);
genWoodTexture('tex_wood_mahogany.png', 96, 52, 36, 4);
genPlasterTexture('tex_plaster_cream.png', 222, 210, 188);
genPlasterTexture('tex_wall_olive.png', 70, 82, 68);
genSlateTileTexture('tex_slate_floor.png', 52, 60, 74);
genPlasterTexture('tex_wall_slate_teal.png', 72, 90, 108);

// Generate crisp 128x128 UI Icons
function genKeyIcon(fileName, r, g, b) {
  const c = makeCanvas(128, 128);
  c.fillRing(38, 64, 26, 15, r, g, b, 255);
  c.fillRect(60, 58, 48, 12, r, g, b, 255);
  c.fillRect(88, 70, 10, 16, r, g, b, 255);
  c.fillRect(102, 70, 8, 22, r, g, b, 255);
  savePng(path.join(ICONS_DIR, fileName), 128, 128, c.buf);
}
genKeyIcon('icon_key_gold.png', 235, 184, 72);
genKeyIcon('icon_key_silver.png', 196, 212, 232);
genKeyIcon('icon_key_brass.png', 208, 146, 78);

// Lock icon
{
  const c = makeCanvas(128, 128);
  c.fillRing(64, 46, 24, 15, 242, 236, 225, 255);
  c.fillRect(40, 46, 48, 20, 0, 0, 0, 0); // keep shackle upper
  c.fillRect(36, 54, 56, 48, 229, 179, 78, 255);
  c.fillCircle(64, 73, 7, 24, 28, 38, 255);
  c.fillRect(61, 75, 6, 14, 24, 28, 38, 255);
  savePng(path.join(ICONS_DIR, 'icon_lock.png'), 128, 128, c.buf);
}

// Star icon (simple 5-point star)
{
  const c = makeCanvas(128, 128);
  const cx = 64, cy = 66, rOut = 50, rIn = 21;
  for (let y = 0; y < 128; y++) {
    for (let x = 0; x < 128; x++) {
      const dx = x - cx, dy = y - cy;
      const dist = Math.hypot(dx, dy);
      if (dist > rOut) continue;
      let ang = Math.atan2(dy, dx) + Math.PI / 2;
      if (ang < 0) ang += Math.PI * 2;
      const sector = (ang % ((Math.PI * 2) / 5)) / ((Math.PI * 2) / 5);
      const t = Math.abs(sector - 0.5) * 2; // 1 at outer points, 0 at inner valley
      const maxR = rIn + (rOut - rIn) * Math.pow(t, 1.35);
      if (dist <= maxR) c.blendPixel(x, y, 235, 184, 72, 255);
    }
  }
  savePng(path.join(ICONS_DIR, 'icon_star.png'), 128, 128, c.buf);
}

// Joystick base & knob
{
  const bg = makeCanvas(256, 256);
  bg.fillCircle(128, 128, 120, 18, 22, 31, 130);
  bg.fillRing(128, 128, 120, 112, 229, 179, 78, 190);
  savePng(path.join(ICONS_DIR, 'icon_joystick_bg.png'), 256, 256, bg.buf);

  const knob = makeCanvas(128, 128);
  knob.fillCircle(64, 64, 54, 229, 179, 78, 220);
  knob.fillCircle(64, 64, 42, 242, 236, 225, 240);
  savePng(path.join(ICONS_DIR, 'icon_joystick_knob.png'), 128, 128, knob.buf);
}

// ---------------------------------------------------------------------------
// 14. Stage 5-10 Props (WallClock, WallSwitch, WallMirror, WireTerminalBox, IceBlock, Matchbox, Candle, CandleFlame, FinalReward)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('WallClock');
  // Outer wooden/brass circular casing oriented along +Z
  for (let i = 0; i < 24; i++) {
    const a = (i / 24) * Math.PI * 2;
    const x = Math.cos(a) * 0.42;
    const y = Math.sin(a) * 0.42;
    m.addBox('WoodDark', x, y, 0, 0.125, 0.06, 0.09, 0, 0, a + Math.PI / 2);
    const bx = Math.cos(a) * 0.37;
    const by = Math.sin(a) * 0.37;
    m.addBox('BrassAccent', bx, by, 0.02, 0.10, 0.025, 0.06, 0, 0, a + Math.PI / 2);
  }
  // White/cream dial backing plate
  m.addCylinderZ('PaperNote', 0, 0, -0.02, 0.015, 0.37, 24);
  // 12 Hour ticks
  for (let h = 0; h < 12; h++) {
    const a = (h / 12) * Math.PI * 2;
    const tx = -Math.sin(a) * 0.30;
    const ty = Math.cos(a) * 0.30;
    m.addBox('LockerInterior', tx, ty, 0.024, (h % 3 === 0) ? 0.022 : 0.012, (h % 3 === 0) ? 0.055 : 0.032, 0.012, 0, 0, a);
  }
  // Center pin
  m.addCylinderZ('BrassAccent', 0, 0, 0.015, 0.045, 0.022, 12);
  // Hour hand (08:35 -> 257.5 deg) & Minute hand (35 min -> 210 deg)
  const hourAngle = (8.5833 / 12) * Math.PI * 2;
  const minAngle = (35 / 60) * Math.PI * 2;
  m.addBox('LockerInterior', -Math.sin(hourAngle) * 0.095, Math.cos(hourAngle) * 0.095, 0.028, 0.024, 0.19, 0.012, 0, 0, hourAngle);
  m.addBox('LockerInterior', -Math.sin(minAngle) * 0.135, Math.cos(minAngle) * 0.135, 0.036, 0.016, 0.27, 0.010, 0, 0, minAngle);
  m.save();
}

{
  const m = new ObjBuilder('WallSwitch');
  m.addBox('LockerTrim', 0, 0, 0, 0.14, 0.22, 0.025);
  m.addBox('BrassAccent', 0, 0.04, 0.020, 0.055, 0.065, 0.025, 0.25, 0, 0);
  m.addBox('LockerInterior', 0, -0.055, 0.015, 0.03, 0.03, 0.012);
  m.save();
}

{
  const m = new ObjBuilder('WallMirror');
  // Ornate rectangular mirror frame + reflective inner glass
  m.addBox('WoodDark', 0, 0.72, 0, 1.36, 0.08, 0.06);
  m.addBox('WoodDark', 0, -0.72, 0, 1.36, 0.08, 0.06);
  m.addBox('WoodDark', -0.64, 0, 0, 0.08, 1.44, 0.06);
  m.addBox('WoodDark', 0.64, 0, 0, 0.08, 1.44, 0.06);
  m.addBox('BrassAccent', 0, 0.67, 0.018, 1.24, 0.025, 0.03);
  m.addBox('BrassAccent', 0, -0.67, 0.018, 1.24, 0.025, 0.03);
  m.addBox('MirrorGlass', 0, 0, -0.005, 1.20, 1.32, 0.02);
  m.save();
}

{
  const m = new ObjBuilder('WireTerminalBox');
  // Electronic workbench junction panel + battery block + 3 terminals
  m.addBox('LockerTrim', 0, 0.035, 0, 0.72, 0.07, 0.42);
  // Battery pack on right
  m.addBox('LockerSteel', 0.24, 0.13, 0, 0.18, 0.14, 0.24);
  m.addBox('BrassAccent', 0.20, 0.21, 0.05, 0.03, 0.03, 0.03);
  m.addBox('BrassAccent', 0.28, 0.21, -0.05, 0.03, 0.03, 0.03);
  // 3 terminal posts on left/front + 3 colored wire strips + LED dome
  const wireMats = ['WireGreen', 'WireRed', 'WireBlue'];
  for (let i = 0; i < 3; i++) {
    const x = -0.22 + i * 0.14;
    m.addBox('BrassAccent', x, 0.085, 0.10, 0.05, 0.035, 0.05);
    m.addBox('BrassAccent', x, 0.085, -0.10, 0.05, 0.035, 0.05);
    m.addBox(wireMats[i], x, 0.082, 0.0, 0.022, 0.018, 0.18);
  }
  m.addLathe('LedIndicator', [[0.022, 0.20], [0.022, 0.22], [0.012, 0.235], [0.001, 0.24]], 14, 0.24, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('IceBlock');
  // Faceted translucent crystal block sitting on table/pedestal
  m.addBox('IceCrystal', 0, 0.19, 0, 0.42, 0.38, 0.36);
  m.addBox('IceCrystal', 0.03, 0.22, 0.02, 0.36, 0.34, 0.32, 0.08, 0.22, -0.06);
  m.addBox('IceCrystal', -0.02, 0.16, -0.02, 0.38, 0.30, 0.30, -0.06, -0.18, 0.05);
  m.save();
}

{
  const m = new ObjBuilder('Matchbox');
  m.addBox('BookCover', 0, 0.015, 0, 0.085, 0.030, 0.13);
  m.addBox('PaperNote', 0, 0.015, 0.012, 0.075, 0.024, 0.12);
  m.addBox('LockerInterior', 0.044, 0.015, 0, 0.004, 0.022, 0.125);
  m.save();
}

{
  const m = new ObjBuilder('Candle');
  // Brass saucer + wax pillar + wick
  m.addLathe('BrassAccent', [[0.055, 0.0], [0.065, 0.012], [0.048, 0.018], [0.042, 0.008]], 20, 0, 0, 0);
  m.addLathe('PaperNote', [[0.036, 0.010], [0.037, 0.175], [0.031, 0.185], [0.012, 0.180]], 18, 0, 0, 0);
  m.addBox('LockerInterior', 0, 0.198, 0, 0.005, 0.024, 0.005);
  m.save();
}

{
  const m = new ObjBuilder('CandleFlame');
  m.addLathe('FlameGlow', [[0.001, 0.0], [0.015, 0.018], [0.013, 0.038], [0.004, 0.058], [0.001, 0.068]], 14, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('FinalReward');
  // Stepped pedestal + golden trophy chalice/crown
  m.addLathe('WoodDark', [[0.14, 0.0], [0.14, 0.04], [0.11, 0.04], [0.11, 0.07]], 20, 0, 0, 0);
  m.addLathe('KeyMetal', [
    [0.09, 0.07], [0.08, 0.09], [0.03, 0.12], [0.025, 0.20],
    [0.08, 0.24], [0.12, 0.34], [0.11, 0.36], [0.095, 0.34], [0.05, 0.26]
  ], 24, 0, 0, 0);
  m.save();
}

// Matchbox icon
{
  const c = makeCanvas(128, 128);
  c.fillRect(28, 34, 72, 60, 175, 58, 48, 255);
  c.fillRect(36, 44, 56, 40, 244, 235, 210, 255);
  c.fillCircle(64, 60, 12, 235, 130, 48, 255);
  c.fillCircle(64, 56, 7, 250, 215, 95, 255);
  savePng(path.join(ICONS_DIR, 'icon_matchbox.png'), 128, 128, c.buf);
}

// Trophy icon
{
  const c = makeCanvas(128, 128);
  c.fillRect(38, 28, 52, 42, 235, 184, 72, 255);
  c.fillCircle(64, 62, 22, 235, 184, 72, 255);
  c.fillRect(58, 76, 12, 24, 235, 184, 72, 255);
  c.fillRect(40, 96, 48, 12, 208, 146, 78, 255);
  savePng(path.join(ICONS_DIR, 'icon_trophy.png'), 128, 128, c.buf);
}

// ---------------------------------------------------------------------------
// 15. Coin Reward & Clue System Assets (GoldCoinPile = 50 coins, icon_coin, icon_clue_bulb)
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('GoldCoinPile');
  // Small dark velvet tray base inside locker shelf
  m.addBox('WoodDark', 0, 0.008, 0, 0.34, 0.016, 0.22);
  // 50 individual embossed gold coins (6 stacks x 7 = 42, plus 8 flat scattered coins = 50 exact coins)
  const stackPositions = [
    [-0.10, -0.05], [-0.02, -0.05], [0.06, -0.05],
    [-0.08,  0.03], [0.00,   0.03], [0.08,  0.03]
  ];
  for (const [sx, sz] of stackPositions) {
    for (let k = 0; k < 7; k++) {
      const cy = 0.016 + k * 0.009;
      const jx = sx + ((k % 2 === 0) ? 0.002 : -0.002);
      const jz = sz + ((k % 3 === 0) ? 0.002 : -0.001);
      m.addLathe('KeyMetal', [[0.026, 0.0], [0.026, 0.0075], [0.0, 0.0075]], 12, jx, cy, jz);
    }
  }
  const scattered = [
    [-0.13, 0.07], [-0.04, 0.08], [0.05, 0.075], [0.12, 0.06],
    [0.13, -0.02], [-0.14, 0.01], [0.12, -0.07], [-0.06, -0.08]
  ];
  for (const [cx, cz] of scattered) {
    m.addLathe('KeyMetal', [[0.026, 0.0], [0.026, 0.008], [0.0, 0.008]], 12, cx, 0.016, cz);
  }
  m.save();
}

// Gold Coin icon (glossy gold medallion with star/coin center)
{
  const c = makeCanvas(128, 128);
  c.fillCircle(64, 64, 54, 184, 122, 28, 255);
  c.fillCircle(64, 64, 48, 236, 184, 64, 255);
  c.fillCircle(64, 64, 38, 248, 214, 112, 255);
  c.fillRing(64, 64, 40, 35, 198, 138, 34, 255);
  c.fillRect(58, 38, 12, 52, 212, 152, 42, 255);
  c.fillCircle(52, 48, 10, 255, 246, 200, 140);
  savePng(path.join(ICONS_DIR, 'icon_coin.png'), 128, 128, c.buf);
}

// Clue Lightbulb icon
{
  const c = makeCanvas(128, 128);
  c.fillCircle(64, 52, 34, 250, 208, 86, 255);
  c.fillCircle(64, 50, 25, 255, 240, 165, 255);
  c.fillRect(50, 74, 28, 18, 218, 170, 62, 255);
  c.fillRect(48, 92, 32, 10, 142, 152, 168, 255);
  c.fillRect(52, 104, 24, 8, 112, 122, 138, 255);
  savePng(path.join(ICONS_DIR, 'icon_clue_bulb.png'), 128, 128, c.buf);
}

// ---------------------------------------------------------------------------
// 16. Stages 11-20 Props & Icons
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('Flashlight');
  m.addCylinderZ('LockerSteel', 0, 0, 0, 0.22, 0.024, 16);
  m.addCylinderZ('BrassAccent', 0, 0, 0.125, 0.04, 0.036, 16);
  m.addCylinderZ('PaperNote', 0, 0, 0.148, 0.01, 0.031, 16);
  m.save();
}

{
  const m = new ObjBuilder('SmallStatue');
  m.addLathe('WoodDark', [[0.14, 0], [0.14, 0.08], [0.11, 0.11], [0.10, 0.14]], 18, 0, 0, 0);
  m.addLathe('KeyMetal', [[0.09, 0.14], [0.11, 0.24], [0.06, 0.34], [0.085, 0.44], [0.065, 0.54], [0.001, 0.58]], 18, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('MetalRelic');
  m.addBox('WoodDark', 0, 0.04, 0, 0.28, 0.08, 0.28);
  m.addLathe('LockerSteel', [[0.12, 0.08], [0.15, 0.22], [0.09, 0.34], [0.13, 0.44], [0.03, 0.50]], 16, 0, 0, 0);
  m.addBox('BrassAccent', 0, 0.32, 0, 0.30, 0.06, 0.06);
  m.save();
}

{
  const m = new ObjBuilder('ShadowWallFrame');
  m.addBox('WoodDark', 0, 0, -0.025, 2.90, 1.62, 0.045);
  m.addBox('PaperNote', 0, 0, 0.004, 2.70, 1.44, 0.015);

  // Subtle brass header/footer dividers for the 3 target zones
  for (const zx of [-0.80, 0.0, 0.80]) {
    m.addBox('BrassAccent', zx, 0.44, 0.014, 0.54, 0.014, 0.010);
    m.addBox('BrassAccent', zx, -0.52, 0.014, 0.54, 0.014, 0.010);
  }

  // Note: Frame is placed at rotY = 180deg, so local +X = World LEFT (-X) and local -X = World RIGHT (+X).
  // 1. WORLD LEFT (+0.80 local): Wooden Chair target outline (slate grey so pitch-black shadow overlaps visibly)
  const lx = 0.80;
  m.addBox('LockerSteel', lx - 0.16, -0.40, 0.015, 0.055, 0.18, 0.008);
  m.addBox('LockerSteel', lx + 0.16, -0.40, 0.015, 0.055, 0.18, 0.008);
  m.addBox('LockerSteel', lx, -0.26, 0.015, 0.42, 0.12, 0.008);
  m.addBox('LockerSteel', lx - 0.19, -0.10, 0.015, 0.06, 0.24, 0.008);
  m.addBox('LockerSteel', lx + 0.19, -0.10, 0.015, 0.06, 0.24, 0.008);
  m.addBox('LockerSteel', lx, 0.06, 0.015, 0.34, 0.42, 0.008);

  // 2. WORLD CENTER (0.0 local): Small Statue bust target outline
  const cx = 0.0;
  m.addBox('LockerSteel', cx, -0.43, 0.015, 0.28, 0.10, 0.008);
  m.addBox('LockerSteel', cx, -0.34, 0.015, 0.20, 0.08, 0.008);
  m.addBox('LockerSteel', cx, -0.16, 0.015, 0.24, 0.26, 0.008);
  m.addBox('LockerSteel', cx, 0.02, 0.015, 0.11, 0.11, 0.008);
  m.addBox('LockerSteel', cx, 0.16, 0.015, 0.17, 0.18, 0.008);
  m.addBox('LockerSteel', cx, 0.28, 0.015, 0.10, 0.07, 0.008);

  // 3. WORLD RIGHT (-0.80 local): Metal Relic cross outline
  const rx = -0.80;
  m.addBox('LockerSteel', rx, -0.43, 0.015, 0.34, 0.10, 0.008);
  m.addBox('LockerSteel', rx, -0.14, 0.015, 0.16, 0.48, 0.008);
  m.addBox('LockerSteel', rx, 0.04, 0.015, 0.44, 0.11, 0.008);
  m.addBox('LockerSteel', rx, 0.20, 0.015, 0.20, 0.14, 0.008);
  m.save();
}

// Dynamic live-projected shadow stencils matching each object's true silhouette
{
  const m = new ObjBuilder('ShadowStencil_Chair');
  m.addBox('LockerInterior', -0.16, -0.40, 0, 0.055, 0.18, 0.01);
  m.addBox('LockerInterior', 0.16, -0.40, 0, 0.055, 0.18, 0.01);
  m.addBox('LockerInterior', 0, -0.26, 0, 0.42, 0.12, 0.01);
  m.addBox('LockerInterior', -0.19, -0.10, 0, 0.06, 0.24, 0.01);
  m.addBox('LockerInterior', 0.19, -0.10, 0, 0.06, 0.24, 0.01);
  m.addBox('LockerInterior', 0, 0.06, 0, 0.34, 0.42, 0.01);
  m.save();
}

{
  const m = new ObjBuilder('ShadowStencil_Statue');
  m.addBox('LockerInterior', 0, -0.43, 0, 0.28, 0.10, 0.01);
  m.addBox('LockerInterior', 0, -0.34, 0, 0.20, 0.08, 0.01);
  m.addBox('LockerInterior', 0, -0.16, 0, 0.24, 0.26, 0.01);
  m.addBox('LockerInterior', 0, 0.02, 0, 0.11, 0.11, 0.01);
  m.addBox('LockerInterior', 0, 0.16, 0, 0.17, 0.18, 0.01);
  m.addBox('LockerInterior', 0, 0.28, 0, 0.10, 0.07, 0.01);
  m.save();
}

{
  const m = new ObjBuilder('ShadowStencil_Relic');
  m.addBox('LockerInterior', 0, -0.43, 0, 0.34, 0.10, 0.01);
  m.addBox('LockerInterior', 0, -0.14, 0, 0.16, 0.48, 0.01);
  m.addBox('LockerInterior', 0, 0.04, 0, 0.44, 0.11, 0.01);
  m.addBox('LockerInterior', 0, 0.20, 0, 0.20, 0.14, 0.01);
  m.save();
}

{
  const m = new ObjBuilder('PipeValve');
  m.addCylinderZ('LockerSteel', 0, 0, 0, 0.14, 0.04, 14);
  m.addBox('BookRed', 0, 0, 0.08, 0.26, 0.045, 0.035);
  m.addBox('BookRed', 0, 0, 0.08, 0.045, 0.26, 0.035);
  m.addLathe('BrassAccent', [[0.045, 0], [0.045, 0.04]], 12, 0, 0, 0.07);
  m.save();
}

{
  const m = new ObjBuilder('PipeNetwork');
  m.addBox('LockerSteel', 0, 1.30, 0, 2.60, 0.08, 0.08);
  m.addBox('LockerSteel', -1.25, 0.85, 0, 0.09, 0.96, 0.09);
  m.addBox('LockerSteel', -0.45, 1.50, 0, 0.08, 0.44, 0.08);
  m.addBox('LockerSteel', 0.45, 1.50, 0, 0.08, 0.44, 0.08);
  m.addBox('LockerSteel', 1.25, 1.15, 0, 0.09, 0.40, 0.09);
  m.save();
}

{
  const m = new ObjBuilder('WaterTank');
  // Base pedestal + 4 metal posts + clear glass frame
  m.addBox('LockerTrim', 0, 0.22, 0, 0.72, 0.44, 0.72);
  for (const [px, pz] of [[-0.32, -0.32], [0.32, -0.32], [-0.32, 0.32], [0.32, 0.32]]) {
    m.addBox('LockerSteel', px, 0.84, pz, 0.05, 0.82, 0.05);
  }
  m.addBox('LockerTrim', 0, 1.27, 0, 0.72, 0.05, 0.72);
  m.addBox('IceCrystal', 0, 0.84, 0, 0.62, 0.76, 0.62);
  m.save();
}

{
  const m = new ObjBuilder('LaserEmitter');
  m.addBox('LockerTrim', 0, 0.45, 0, 0.44, 0.90, 0.44);
  m.addBox('LockerSteel', 0, 0.98, 0, 0.26, 0.22, 0.42);
  m.addCylinderZ('BrassAccent', 0, 0.98, 0.22, 0.08, 0.075, 16);
  m.save();
}

{
  const m = new ObjBuilder('LaserMirrorStand');
  m.addBox('LockerTrim', 0, 0.44, 0, 0.34, 0.88, 0.34);
  m.addBox('BrassAccent', 0, 0.92, 0, 0.14, 0.12, 0.14);
  m.addBox('WoodDark', 0, 1.06, -0.02, 0.48, 0.42, 0.03);
  m.addBox('MirrorGlass', 0, 1.06, 0.005, 0.44, 0.38, 0.015);
  m.save();
}

{
  const m = new ObjBuilder('LaserReceiver');
  m.addBox('LockerTrim', 0, 0.46, 0, 0.42, 0.92, 0.42);
  m.addBox('LockerSteel', 0, 1.04, 0, 0.36, 0.32, 0.30);
  m.addCylinderZ('LedIndicator', 0, 1.04, 0.16, 0.05, 0.11, 18);
  m.save();
}

{
  const m = new ObjBuilder('ChessBoardSet');
  m.addBox('WoodDark', 0, 0.03, 0, 0.98, 0.06, 0.98);
  for (let r = 0; r < 8; r++) {
    for (let c = 0; c < 8; c++) {
      const x = (c - 3.5) * 0.11;
      const z = (r - 3.5) * 0.11;
      const mat = ((r + c) % 2 === 0) ? 'LockerInterior' : 'PaperNote';
      m.addBox(mat, x, 0.064, z, 0.106, 0.012, 0.106);
    }
  }
  m.save();
}

{
  const m = new ObjBuilder('ChessKnight');
  m.addLathe('PaperNote', [[0.038, 0], [0.036, 0.02], [0.026, 0.05], [0.028, 0.11], [0.020, 0.14]], 14, 0, 0, 0);
  m.addBox('PaperNote', 0, 0.16, 0.012, 0.032, 0.052, 0.052);
  m.save();
}

{
  const m = new ObjBuilder('ChessRook');
  m.addLathe('PaperNote', [[0.038, 0], [0.035, 0.02], [0.024, 0.13], [0.034, 0.16]], 14, 0, 0, 0);
  m.addBox('PaperNote', -0.022, 0.175, 0, 0.015, 0.02, 0.05);
  m.addBox('PaperNote', 0.022, 0.175, 0, 0.015, 0.02, 0.05);
  m.save();
}

{
  const m = new ObjBuilder('ChessBishop');
  m.addLathe('PaperNote', [[0.038, 0], [0.035, 0.02], [0.022, 0.13], [0.030, 0.165], [0.014, 0.195], [0.001, 0.21]], 14, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('SecretDrawer');
  m.addBox('WoodDark', 0, 0.25, 0, 0.64, 0.50, 0.44);
  m.addBox('WoodPrimary', 0, 0.36, 0.22, 0.56, 0.20, 0.03);
  m.addBox('BrassAccent', 0, 0.36, 0.245, 0.12, 0.028, 0.025);
  m.save();
}

{
  const m = new ObjBuilder('GrandPiano');
  m.addBox('WoodDark', 0, 0.72, -0.18, 1.56, 0.34, 0.74);
  m.addBox('WoodDark', -0.68, 0.35, -0.18, 0.10, 0.70, 0.58);
  m.addBox('WoodDark', 0.68, 0.35, -0.18, 0.10, 0.70, 0.58);
  m.addBox('WoodPrimary', 0, 0.56, 0.24, 1.48, 0.08, 0.32);
  // White key bed + black sharp accents
  for (let i = 0; i < 7; i++) {
    const kx = (i - 3) * 0.19;
    m.addBox('PaperNote', kx, 0.625, 0.26, 0.175, 0.04, 0.26);
    if (i !== 2 && i !== 6) {
      m.addBox('LockerInterior', kx + 0.095, 0.65, 0.18, 0.07, 0.04, 0.15);
    }
  }
  m.save();
}

{
  const m = new ObjBuilder('BalanceScaleBase');
  m.addBox('WoodDark', 0, 0.03, 0, 0.86, 0.06, 0.42);
  m.addLathe('BrassAccent', [[0.045, 0.06], [0.032, 0.55], [0.045, 0.62]], 16, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('BalanceBeam');
  m.addBox('BrassAccent', 0, 0, 0, 1.18, 0.045, 0.055);
  m.addBox('LockerSteel', -0.52, -0.22, 0, 0.36, 0.025, 0.32);
  m.addBox('LockerSteel', 0.52, -0.22, 0, 0.36, 0.025, 0.32);
  m.save();
}

{
  const m = new ObjBuilder('WeightIronBlock');
  m.addBox('LockerSteel', 0, 0.08, 0, 0.14, 0.16, 0.14);
  m.addBox('BrassAccent', 0, 0.175, 0, 0.06, 0.03, 0.06);
  m.save();
}

{
  const m = new ObjBuilder('WeightWoodBox');
  m.addBox('WoodPrimary', 0, 0.09, 0, 0.18, 0.18, 0.18);
  m.addBox('WoodDark', 0, 0.182, 0, 0.19, 0.015, 0.19);
  m.save();
}

{
  const m = new ObjBuilder('WeightStoneBlock');
  m.addBox('Stage3Wall', 0, 0.10, 0, 0.20, 0.20, 0.20);
  m.save();
}

{
  const m = new ObjBuilder('WeightMetalBall');
  m.addLathe('KeyMetal', [[0.001, 0], [0.065, 0.02], [0.095, 0.095], [0.065, 0.17], [0.001, 0.19]], 18, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('MazeBox');
  m.addBox('LockerTrim', 0, 0.03, 0, 1.14, 0.06, 1.14);
  m.addBox('LockerInterior', 0, 0.07, 0, 1.04, 0.02, 1.04);
  // Outer glass-frame walls
  m.addBox('LockerSteel', 0, 0.14, 0.54, 1.14, 0.16, 0.06);
  m.addBox('LockerSteel', 0, 0.14, -0.54, 1.14, 0.16, 0.06);
  m.addBox('LockerSteel', -0.54, 0.14, 0, 0.06, 0.16, 1.04);
  m.addBox('LockerSteel', 0.54, 0.14, 0, 0.06, 0.16, 1.04);
  // Inner maze baffle bars
  m.addBox('WoodPrimary', -0.18, 0.12, -0.16, 0.64, 0.08, 0.06);
  m.addBox('WoodPrimary', 0.18, 0.12, 0.16, 0.64, 0.08, 0.06);
  m.save();
}

{
  const m = new ObjBuilder('StoneWheel');
  m.addCylinderZ('WoodDark', 0, 0, 0, 0.12, 0.36, 20);
  m.addCylinderZ('BrassAccent', 0, 0, 0.055, 0.03, 0.26, 16);
  m.save();
}

{
  const m = new ObjBuilder('StoneArchDoor');
  m.addBox('WoodDark', 0, 1.12, 0, 1.72, 2.24, 0.22);
  m.addBox('BrassAccent', 0, 1.12, 0.115, 0.16, 1.80, 0.03);
  m.save();
}

{
  const m = new ObjBuilder('CctvMonitor');
  m.addBox('LockerTrim', 0, 0.22, 0, 0.54, 0.36, 0.08);
  m.addBox('LockerInterior', 0, 0.22, 0.042, 0.46, 0.28, 0.015);
  m.addBox('LockerSteel', 0, 0.03, -0.02, 0.20, 0.06, 0.16);
  m.save();
}

{
  const m = new ObjBuilder('SecurityDoor');
  m.addBox('LockerSteel', 0, 1.12, 0, 1.68, 2.24, 0.18);
  m.addBox('LockerTrim', 0, 1.12, 0.095, 1.44, 1.96, 0.03);
  m.save();
}

// Flashlight icon
{
  const c = makeCanvas(128, 128);
  c.fillRect(26, 52, 54, 24, 165, 175, 190, 255);
  c.fillRect(76, 44, 22, 40, 229, 179, 78, 255);
  c.fillCircle(104, 64, 14, 255, 242, 165, 210);
  savePng(path.join(ICONS_DIR, 'icon_flashlight.png'), 128, 128, c.buf);
}

// 20-Stage Master Badge icon
{
  const c = makeCanvas(128, 128);
  c.fillCircle(64, 64, 56, 208, 146, 42, 255);
  c.fillCircle(64, 64, 46, 245, 198, 78, 255);
  c.fillCircle(64, 64, 34, 34, 42, 58, 255);
  c.fillRing(64, 64, 48, 43, 255, 242, 180, 255);
  savePng(path.join(ICONS_DIR, 'icon_badge_20.png'), 128, 128, c.buf);
}

// ---------------------------------------------------------------------------
// 17. Stages 21-40 Custom Props & Icons
// ---------------------------------------------------------------------------
{
  const m = new ObjBuilder('FloorTile');
  m.addBox('LockerSteel', 0, 0.03, 0, 0.88, 0.06, 0.88);
  m.addBox('BrassAccent', 0, 0.062, 0, 0.72, 0.01, 0.72);
  m.save();
}

{
  const m = new ObjBuilder('TimeBomb');
  m.addBox('LockerTrim', 0, 0.12, 0, 0.64, 0.24, 0.42);
  m.addCylinderZ('BookRed', -0.18, 0.26, 0, 0.34, 0.06, 14);
  m.addCylinderZ('BookRed', -0.18, 0.26, 0.13, 0.34, 0.06, 14);
  m.addBox('LockerInterior', 0, 0.25, -0.02, 0.26, 0.04, 0.22);
  m.addBox('LedIndicator', 0.20, 0.26, 0, 0.10, 0.04, 0.10);
  m.save();
}

{
  const m = new ObjBuilder('ChemBottle');
  m.addLathe('KeyMetal', [
    [0.065, 0], [0.068, 0.08], [0.055, 0.14], [0.024, 0.19], [0.024, 0.26], [0.030, 0.27]
  ], 16, 0, 0, 0);
  m.addBox('WoodDark', 0, 0.28, 0, 0.04, 0.03, 0.04);
  m.save();
}

{
  const m = new ObjBuilder('MixingBeaker');
  m.addLathe('IceCrystal', [[0.11, 0], [0.11, 0.24], [0.12, 0.26]], 18, 0, 0, 0);
  m.addLathe('WoodDark', [[0.13, -0.02], [0.13, 0.01]], 18, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('SpeakerCabinet');
  m.addBox('WoodDark', 0, 0.36, 0, 0.42, 0.72, 0.36);
  m.addCylinderZ('LockerInterior', 0, 0.48, 0.18, 0.02, 0.12, 16);
  m.addCylinderZ('BrassAccent', 0, 0.22, 0.18, 0.02, 0.08, 16);
  m.save();
}

{
  const m = new ObjBuilder('ShadowCreature');
  m.addLathe('LockerInterior', [[0.18, 0], [0.22, 0.45], [0.14, 1.05], [0.20, 1.38], [0.11, 1.56], [0.001, 1.82]], 16, 0, 0, 0);
  m.addBox('LedIndicator', -0.045, 1.62, 0.10, 0.03, 0.025, 0.02);
  m.addBox('LedIndicator', 0.045, 1.62, 0.10, 0.03, 0.025, 0.02);
  m.save();
}

{
  const m = new ObjBuilder('TrainSeat');
  m.addBox('BookRed', 0, 0.24, 0, 1.10, 0.44, 0.54);
  m.addBox('BookRed', 0, 0.72, -0.22, 1.10, 0.62, 0.12);
  m.addBox('WoodDark', 0, 0.12, 0, 1.12, 0.24, 0.56);
  m.save();
}

{
  const m = new ObjBuilder('SuitcaseLuggage');
  m.addBox('WoodPrimary', 0, 0.14, 0, 0.56, 0.28, 0.38);
  m.addBox('BrassAccent', -0.16, 0.28, 0.19, 0.06, 0.05, 0.02);
  m.addBox('BrassAccent', 0.16, 0.28, 0.19, 0.06, 0.05, 0.02);
  m.addBox('WoodDark', 0, 0.30, 0, 0.16, 0.04, 0.04);
  m.save();
}

{
  const m = new ObjBuilder('BrakeConsole');
  m.addBox('LockerSteel', 0, 0.52, 0, 0.78, 1.04, 0.44);
  m.addBox('BookRed', -0.18, 1.10, 0.05, 0.08, 0.18, 0.08);
  m.addBox('BrassAccent', 0.18, 1.08, 0.05, 0.14, 0.10, 0.14);
  m.save();
}

{
  const m = new ObjBuilder('GuardianStatue');
  m.addBox('WoodDark', 0, 0.35, 0, 1.25, 0.70, 0.95);
  m.addLathe('LockerSteel', [[0.45, 0.70], [0.40, 1.35], [0.46, 1.75], [0.24, 2.05], [0.28, 2.38], [0.001, 2.58]], 18, 0, 0, 0);
  m.save();
}

{
  const m = new ObjBuilder('MetalCrate');
  m.addBox('LockerSteel', 0, 0.30, 0, 0.76, 0.60, 0.76);
  m.addBox('LockerTrim', 0, 0.30, 0, 0.78, 0.08, 0.78);
  m.addBox('BrassAccent', 0, 0.61, 0, 0.22, 0.04, 0.22);
  m.save();
}

{
  const m = new ObjBuilder('CraneGantry');
  m.addBox('BrassAccent', 0, 3.10, 0, 4.60, 0.16, 0.28);
  m.addBox('LockerTrim', -2.20, 1.55, 0, 0.20, 3.10, 0.28);
  m.addBox('LockerTrim', 2.20, 1.55, 0, 0.20, 3.10, 0.28);
  m.save();
}

{
  const m = new ObjBuilder('PrisonBed');
  m.addBox('LockerTrim', 0, 0.24, 0, 0.92, 0.12, 1.88);
  m.addBox('PaperNote', 0, 0.36, 0, 0.84, 0.14, 1.78);
  m.addBox('LockerSteel', -0.42, 0.45, -0.88, 0.08, 0.90, 0.08);
  m.addBox('LockerSteel', 0.42, 0.45, -0.88, 0.08, 0.90, 0.08);
  m.save();
}

{
  const m = new ObjBuilder('PrisonBars');
  for (let i = -3; i <= 3; i++) {
    m.addCylinderZ('LockerSteel', i * 0.28, 1.15, 0, 0.02, 0.03, 8);
    m.addBox('LockerSteel', i * 0.28, 1.15, 0, 0.04, 2.30, 0.04);
  }
  m.addBox('LockerTrim', 0, 2.28, 0, 2.0, 0.08, 0.08);
  m.addBox('LockerTrim', 0, 0.04, 0, 2.0, 0.08, 0.08);
  m.save();
}

{
  const m = new ObjBuilder('HoloCrystal');
  m.addLathe('IceCrystal', [[0.001, 0], [0.18, 0.16], [0.22, 0.36], [0.14, 0.56], [0.001, 0.68]], 8, 0, 0, 0);
  m.addBox('BrassAccent', 0, -0.02, 0, 0.32, 0.06, 0.32);
  m.save();
}

{
  const m = new ObjBuilder('EvidenceBoard');
  m.addBox('WoodDark', 0, 0, -0.02, 2.20, 1.32, 0.05);
  m.addBox('WoodPrimary', 0, 0, 0.01, 2.06, 1.18, 0.02);
  m.addBox('PaperNote', -0.62, 0.22, 0.025, 0.40, 0.46, 0.01);
  m.addBox('PaperNote', 0.0, 0.24, 0.025, 0.42, 0.42, 0.01);
  m.addBox('PaperNote', 0.62, 0.20, 0.025, 0.40, 0.46, 0.01);
  m.addBox('PaperNote', -0.35, -0.28, 0.025, 0.46, 0.32, 0.01);
  m.addBox('PaperNote', 0.38, -0.28, 0.025, 0.46, 0.32, 0.01);
  m.save();
}

{
  const m = new ObjBuilder('ArtifactPedestal');
  m.addBox('WoodDark', 0, 0.42, 0, 0.48, 0.84, 0.48);
  m.addBox('BrassAccent', 0, 0.86, 0, 0.54, 0.05, 0.54);
  m.save();
}

{
  const c = makeCanvas(128, 128);
  c.fillCircle(64, 64, 58, 188, 126, 26, 255);
  c.fillCircle(64, 64, 48, 250, 206, 84, 255);
  c.fillCircle(64, 64, 34, 24, 30, 48, 255);
  c.fillRing(64, 64, 52, 46, 255, 246, 195, 255);
  savePng(path.join(ICONS_DIR, 'icon_badge_40.png'), 128, 128, c.buf);
}

{
  const c = makeCanvas(128, 128);
  c.fillRect(20, 34, 88, 60, 48, 130, 210, 255);
  c.fillRect(28, 48, 22, 16, 235, 190, 72, 255);
  c.fillRect(58, 48, 42, 8, 230, 240, 255, 255);
  c.fillRect(58, 66, 32, 8, 190, 215, 245, 255);
  savePng(path.join(ICONS_DIR, 'icon_keycard.png'), 128, 128, c.buf);
}

{
  const c = makeCanvas(128, 128);
  c.fillCircle(64, 64, 44, 145, 80, 225, 255);
  c.fillCircle(64, 64, 32, 205, 155, 255, 255);
  c.fillCircle(64, 64, 16, 250, 220, 95, 255);
  savePng(path.join(ICONS_DIR, 'icon_artifact.png'), 128, 128, c.buf);
}
