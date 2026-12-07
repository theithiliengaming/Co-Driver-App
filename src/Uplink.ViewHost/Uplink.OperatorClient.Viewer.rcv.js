/*
 * Uplink viewer core: parsing and geometry, with no DOM in sight.
 *
 * Split out of index.html so it can be tested with `node --test`. The rest of the viewer is a
 * drawing surface; everything that can be wrong about a number lives here.
 *
 * Loaded as a classic script (not an ES module) on purpose: ES modules from a file:// URL hit CORS,
 * and the point of this viewer is that it opens by double-clicking with no server and no build step.
 */
'use strict';

const RCV = (() => {

  /**
   * Parse one or more run files. Concatenating the text of several hour files is fine - each carries
   * its own '#' header and the column header repeats, both of which are skipped.
   *
   * Malformed lines are counted, not thrown on: a run whose tail was cut by a crash has to load up
   * to the last whole line. That is the same contract the C# reader honours.
   */
  function parseCsv(text) {
    const meta = { run: null, hour: null, rate: null, unit: null, decimals: null,
                   decoder: null, zone: null };
    const samples = [];
    let malformed = 0;
    let columns = null;

    for (const raw of text.split('\n')) {
      // trimEnd, not a single \r strip. A file with doubled carriage returns - which a text editor
      // or a naive writer produces easily - leaves a \r that JS regex treats as a line terminator,
      // so . will not consume it. The zone pattern below then failed to match and the name fell
      // through to the key=value scanner, which split it on whitespace: Stanton_2b Daymar became
      // Stanton_2b. A container silently renamed is worse than one that is missing.
      const line = raw.trimEnd();
      if (line.length === 0) continue;

      if (line[0] === '#') {
        readMeta(line, meta);
        continue;
      }
      if (line.startsWith('utc,')) {
        columns = line.split(',').map(s => s.trim());
        continue;
      }
      const sample = parseSample(line, columns);
      if (sample) samples.push(sample);
      else malformed++;
    }

    samples.sort((a, b) => a.t - b.t);
    return { meta, samples, malformed };
  }

  function readMeta(line, meta) {
    // "# zone=..." is a single value that may contain spaces, so it is read whole rather than
    // tokenised like the key=value header.
    const zone = line.match(/^#\s*zone=(.*)$/);
    if (zone) { meta.zone = zone[1].trim(); return; }

    for (const token of line.slice(1).trim().split(/\s+/)) {
      const eq = token.indexOf('=');
      if (eq <= 0) continue;
      const key = token.slice(0, eq);
      const value = token.slice(eq + 1);
      if (key in meta) meta[key] = value;
    }
  }

  const DEFAULT_COLUMNS = ['utc', 'gx', 'gy', 'gz', 'lx', 'ly', 'lz',
                           'pitch', 'yaw', 'roll', 'fov', 'focal', 'fstop', 'flags'];

  function parseSample(line, columns) {
    const cols = columns || DEFAULT_COLUMNS;
    const parts = line.split(',');
    if (parts.length !== cols.length) return null;

    const at = name => {
      const i = cols.indexOf(name);
      return i < 0 ? '' : parts[i].trim();
    };

    const t = Date.parse(at('utc'));
    if (!Number.isFinite(t)) return null;

    const num = name => {
      const s = at(name);
      if (s === '') return null;
      const v = Number(s);
      return Number.isFinite(v) ? v : null;
    };

    const triple = (a, b, c) => {
      const x = num(a), y = num(b), z = num(c);
      // An empty column means the line did not parse in the recorder. It must stay absent rather
      // than becoming the origin, or a failed frame draws a spike through zero.
      return (x === null || y === null || z === null) ? null : [x, y, z];
    };

    const flagsText = at('flags');
    return {
      t,
      global: triple('gx', 'gy', 'gz'),
      local: triple('lx', 'ly', 'lz'),
      pitch: num('pitch'), yaw: num('yaw'), roll: num('roll'),
      fov: num('fov'), focal: num('focal'), fstop: num('fstop'),
      flags: flagsText === '' ? 0 : (parseInt(flagsText, 16) || 0),
    };
  }

  const FLAG_NAMES = [
    [1 << 0, 'ZoneChanged'],
    [1 << 1, 'ParseIncomplete'],
    [1 << 2, 'FrameDropped'],
    [1 << 3, 'SourceInMetres'],
    [1 << 4, 'GridResearched'],
    [1 << 5, 'NoContainer'],
    [1 << 6, 'LayoutUnresolved'],
    [1 << 7, 'CoordinatesDisagree'],
    // Retired: written as read by a short-lived build, so the sign beside it is probably wrong. Bit 9 replaced it.
    [1 << 8, 'OrientationSignSuspect'],
    [1 << 9, 'OrientationSignCorrected'],
  ];

  function flagNames(flags) {
    const out = FLAG_NAMES.filter(([bit]) => (flags & bit) !== 0).map(([, name]) => name);
    return out.length ? out.join(' | ') : 'none';
  }

  /** Pull one coordinate series out of the samples, dropping the samples that lack it. */
  function series(samples, which) {
    const out = [];
    for (const s of samples) {
      const p = s[which];
      if (p) out.push({ t: s.t, p, sample: s });
    }
    return out;
  }

  function bounds(points) {
    if (points.length === 0) return null;
    const min = [Infinity, Infinity, Infinity];
    const max = [-Infinity, -Infinity, -Infinity];
    for (const { p } of points) {
      for (let i = 0; i < 3; i++) {
        if (p[i] < min[i]) min[i] = p[i];
        if (p[i] > max[i]) max[i] = p[i];
      }
    }
    const centre = [0, 1, 2].map(i => (min[i] + max[i]) / 2);
    const extent = [0, 1, 2].map(i => max[i] - min[i]);
    return { min, max, centre, extent, span: Math.max(...extent) };
  }

  function pathStats(points) {
    if (points.length === 0) return { count: 0, lengthKm: 0, durationS: 0, rateHz: 0, gapS: 0 };

    let lengthKm = 0;
    let gapS = 0;
    for (let i = 1; i < points.length; i++) {
      lengthKm += distance(points[i - 1].p, points[i].p);
      gapS = Math.max(gapS, (points[i].t - points[i - 1].t) / 1000);
    }
    const durationS = (points[points.length - 1].t - points[0].t) / 1000;
    return {
      count: points.length,
      lengthKm,
      durationS,
      rateHz: durationS > 0 ? (points.length - 1) / durationS : 0,
      gapS,
    };
  }

  function distance(a, b) {
    const dx = a[0] - b[0], dy = a[1] - b[1], dz = a[2] - b[2];
    return Math.hypot(dx, dy, dz);
  }

  /**
   * Fit a straight line through the points and report how far they stray from it.
   *
   * This is the acceptance test the whole viewer exists for: fly a straight line, and read whether
   * the recording is straight. "Looks straight on the radar" is not a measurement - a wobble of a
   * few metres over a kilometre is invisible at any sensible zoom, and a decode error of one digit
   * is a spike you cannot miss. Both need a number.
   *
   * Total least squares, i.e. the principal axis, rather than a regression of one coordinate on
   * another: the path has no independent variable and a regression would pick an arbitrary one and
   * report a different answer depending on the flight's orientation.
   *
   * The dominant eigenvector of the covariance matrix comes from power iteration - 64 passes over a
   * 3x3 matrix, which needs no library and converges long before that unless the points are
   * perfectly isotropic, in which case there is no line to speak of anyway.
   */
  function fitLine(points) {
    const n = points.length;
    if (n < 3) return null;

    const centroid = [0, 0, 0];
    for (const { p } of points) for (let i = 0; i < 3; i++) centroid[i] += p[i];
    for (let i = 0; i < 3; i++) centroid[i] /= n;

    const c = [[0, 0, 0], [0, 0, 0], [0, 0, 0]];
    for (const { p } of points) {
      const d = [p[0] - centroid[0], p[1] - centroid[1], p[2] - centroid[2]];
      for (let i = 0; i < 3; i++) for (let j = 0; j < 3; j++) c[i][j] += d[i] * d[j];
    }
    for (let i = 0; i < 3; i++) for (let j = 0; j < 3; j++) c[i][j] /= n;

    let v = [1, 1, 1];
    for (let iter = 0; iter < 64; iter++) {
      const w = [
        c[0][0] * v[0] + c[0][1] * v[1] + c[0][2] * v[2],
        c[1][0] * v[0] + c[1][1] * v[1] + c[1][2] * v[2],
        c[2][0] * v[0] + c[2][1] * v[1] + c[2][2] * v[2],
      ];
      const len = Math.hypot(w[0], w[1], w[2]);
      if (len < 1e-300) break;          // degenerate: every point identical
      v = [w[0] / len, w[1] / len, w[2] / len];
    }

    let sumSq = 0, maxDev = 0, maxIndex = -1;
    const deviations = new Array(n);
    for (let k = 0; k < n; k++) {
      const p = points[k].p;
      const d = [p[0] - centroid[0], p[1] - centroid[1], p[2] - centroid[2]];
      const along = d[0] * v[0] + d[1] * v[1] + d[2] * v[2];
      const perp = Math.hypot(d[0] - along * v[0], d[1] - along * v[1], d[2] - along * v[2]);
      deviations[k] = perp;
      sumSq += perp * perp;
      if (perp > maxDev) { maxDev = perp; maxIndex = k; }
    }

    return {
      centroid,
      direction: v,
      rmsKm: Math.sqrt(sumSq / n),
      maxKm: maxDev,
      maxIndex,
      deviations,
    };
  }

  /**
   * Find samples that jump further than physics allows between consecutive frames.
   *
   * A single mis-decoded digit moves the position by orders of magnitude - the failures this project
   * has seen look like -18930368 becoming -13939353 - so a speed filter catches them even when the
   * value is well-formed. Reported rather than removed: the viewer's job is to show that the
   * recording has a problem, not to hide it.
   */
  function outliers(points, maxSpeedKmPerS = 5) {
    const found = [];
    for (let i = 1; i < points.length; i++) {
      const dt = (points[i].t - points[i - 1].t) / 1000;
      if (dt <= 0) continue;
      const speed = distance(points[i - 1].p, points[i].p) / dt;
      if (speed > maxSpeedKmPerS) found.push({ index: i, t: points[i].t, speedKmPerS: speed });
    }
    return found;
  }

  /**
   * Separate single mis-decoded samples from the path, so the aggregate numbers mean something.
   *
   * This is not the same job as {@link outliers}, and the difference is the whole point. `outliers`
   * flags a *transition* that is too fast; a spike shows up there twice, once going out and once
   * coming back, and a real manoeuvre shows up once. What a reader needs is the *sample* to
   * distrust, because one bad sample poisons every statistic computed over the run: a real 102 km
   * surface drive reported a path length of 1 800 280 km, because a single `9` decoded as `0` moved
   * one frame 900 000 km and back.
   *
   * A sample is a spike when both conditions hold:
   *
   *  1. Neither neighbour is reachable at `maxSpeedKmPerS` - it arrived too fast and left too fast.
   *  2. Skipping it shortens the path by most of the detour, i.e. the two legs through it are far
   *     longer than the direct hop from the previous sample to the next.
   *
   * Condition 2 is what makes this safe. Condition 1 alone would delete an entire quantum flight,
   * where every consecutive step legitimately exceeds any ship-scale speed limit - but there the
   * direct hop is just as long as the two legs, so nothing is flagged. It also survives the case
   * this run actually contained: a misread of only 0.9 km, far below the honest 62 km of drift the
   * container's own rotation produces, invisible to any absolute threshold, yet unmistakable as a
   * there-and-back detour inside 33 ms.
   *
   * Endpoints are never flagged: with one neighbour there is no detour to measure, and guessing
   * would risk discarding the first or last real sample of a run.
   *
   * The samples are returned, not deleted. Callers show the cleaned statistics *and* the count they
   * excluded - a run quietly repaired is a run nobody knows to re-record.
   */
  /**
   * How many times {@link spikes} rescans after removing what it found.
   *
   * Adjacent bad samples hide each other from a three-point window, and that is not hypothetical -
   * run_Daymar had #4174 and #4175 back to back, in different fields. With #4174 still present,
   * #4175's previous neighbour *is* the other bad sample, so the hop from it to #4176 looks as long
   * as the two legs through #4175 and the detour test says no. Remove #4174 and #4175 becomes
   * obvious. Two passes clear a pair, three clear a triple.
   *
   * Bounded rather than run to convergence on purpose: each pass makes the surviving path sparser,
   * and a filter allowed to keep going will eventually find something to remove in any recording.
   * Four passes cover every run of bad samples this project has seen and stop well short of that.
   */
  const MaxSpikePasses = 4;

  function spikes(points, maxSpeedKmPerS = 5, detourRatio = 0.5) {
    const flagged = new Set();
    // Indices into `points` that are still standing; the scan walks this rather than the array, so
    // a removed sample's neighbours become adjacent on the next pass.
    let live = points.map((_, i) => i);

    for (let pass = 0; pass < MaxSpikePasses; pass++) {
      const found = [];
      for (let k = 1; k < live.length - 1; k++) {
        const prev = points[live[k - 1]], cur = points[live[k]], next = points[live[k + 1]];
        const dtIn = (cur.t - prev.t) / 1000, dtOut = (next.t - cur.t) / 1000;
        if (dtIn <= 0 || dtOut <= 0) continue;

        const legIn = distance(prev.p, cur.p), legOut = distance(cur.p, next.p);
        if (legIn / dtIn <= maxSpeedKmPerS || legOut / dtOut <= maxSpeedKmPerS) continue;

        const direct = distance(prev.p, next.p);
        if (direct < detourRatio * (legIn + legOut)) found.push(live[k]);
      }
      if (found.length === 0) break;
      for (const i of found) flagged.add(i);
      live = live.filter(i => !flagged.has(i));
    }
    return [...flagged].sort((a, b) => a - b);
  }

  /**
   * The path with spikes removed, plus what was removed and why. Timestamps are kept as they are,
   * so the gap left by an excluded sample stays visible as a gap rather than being interpolated
   * over - the recording had a hole and the reader should be able to see it.
   */
  /**
   * Indices that sit far outside the middle of the path, whatever their speed.
   *
   * <p>The speed detector finds a sample the path jumps to and back from, which is what a single misread
   * digit looks like. It cannot see a <em>run</em> of bad samples: adjacent ones are close together, so no
   * step between them is remarkable and the whole cluster survives. Measured on a real match of six
   * recordings, cleaning by speed alone left a combined local span of 900 km for flights of one to sixteen
   * kilometres - and one racer's span did not move at all despite eight samples being dropped.</p>
   *
   * <p>A median absolute deviation rather than a standard deviation, for the reason this project already
   * applies it to container geometry: a misread is not a small error, so a mean and a spread are dragged by
   * the very thing being looked for. Per axis, because that is where the digit went wrong.</p>
   *
   * <p>Twelve is deliberately generous. On the repository's own flown runs it excludes nothing at all -
   * 78.4 km stays 78.4, 65.4 stays 65.4 - which is the half of the measurement that decides the multiplier.
   * Anything that rejects a real flight is worse than anything that keeps a bad sample, because the flight
   * is the thing somebody is trying to look at.</p>
   */
  function farFromTheMiddle(points, sigmas = 12, minStepKm = 0.001) {
    // Under a handful of samples there is no middle to speak of, and a median of four points would call one
    // of them an outlier. The speed check covers the small cases.
    if (points.length < 16) return [];

    // The middle of where the path went, not of when it was sampled. Measured over samples, a racer who sat
    // still for most of a recording - the winner waiting at the finish while the others came in - has a middle
    // made of one spot and a spread of nothing, and every point of the race they actually flew is then "far
    // from the middle". So a wait counts once: consecutive samples less than a metre apart are one place. A
    // cluster of misreads is still a cluster of places, which is what this check exists to see.
    const places = [];
    for (const point of points) {
      const last = places[places.length - 1];
      if (!last || distance(last.p, point.p) >= minStepKm) places.push(point);
    }
    if (places.length < 16) return [];

    const centre = [];
    const spread = [];
    for (let axis = 0; axis < 3; axis++) {
      const values = places.map(p => p.p[axis]).sort((a, b) => a - b);
      const median = values[values.length >> 1];
      const deviations = values.map(v => Math.abs(v - median)).sort((a, b) => a - b);
      centre.push(median);
      // Floored, or a perfectly still recording has a spread of zero and every sample is an outlier.
      spread.push(Math.max(deviations[deviations.length >> 1], 1e-9));
    }

    const out = [];
    for (let i = 0; i < points.length; i++) {
      for (let axis = 0; axis < 3; axis++) {
        if (Math.abs(points[i].p[axis] - centre[axis]) > sigmas * spread[axis]) { out.push(i); break; }
      }
    }
    return out;
  }

  /**
   * The path with mis-decoded samples taken out, and what was taken.
   *
   * Two passes, because they see different things: the speed check catches a sample the path jumps to and
   * back from, and the scale check catches a cluster that the speed between its own members makes look calm.
   */
  function clean(points, maxSpeedKmPerS = 5, { sigmas = 12 } = {}) {
    const bad = new Set(spikes(points, maxSpeedKmPerS));
    // On what the speed check left, so a cluster does not drag the median it is being judged against.
    const survivors = points.map((p, i) => ({ p, i })).filter(({ i }) => !bad.has(i));
    for (const k of farFromTheMiddle(survivors.map(s => s.p), sigmas)) bad.add(survivors[k].i);

    return {
      kept: points.filter((_, i) => !bad.has(i)),
      excluded: [...bad].sort((a, b) => a - b).map(i => ({ index: i, t: points[i].t, p: points[i].p })),
    };
  }

  /**
   * Mark which points of a live track are mis-decoded, in place, and say how many.
   *
   * <p>The live stream was never graded. A loaded run went through {@link clean} and a match through
   * {@link makeMatch}, and a live trail went straight to the canvas - so one misread digit in a lobby drew a line
   * out to nowhere and back, set the camera's bounds so the field collapsed to a dot, and left <em>Skip bad</em>
   * dead, because there was nothing for it to skip. Reported from a lobby as exactly that.</p>
   *
   * <p>{@link clean} itself, both passes, so a live trail is graded exactly as the recording it will become.
   * That was only safe once the scale pass measured the middle of where a path <em>went</em> rather than of when
   * it was sampled: a live trail almost always opens with a racer sitting on the grid, and measured over samples
   * that wait was the whole middle and the race after it was "far from it".</p>
   *
   * <p>The newest point has one neighbour and the speed pass cannot judge it, so a lone bad one may show for a
   * frame before the next arrives and catches it. Recomputed from scratch on every frame, because the trail is
   * capped and shifts, so the last frame's indices mean nothing - and it is cheap at the rates a live stream runs
   * at: a few passes over a few thousand points.</p>
   */
  function gradeTrack(entry, maxSpeedKmPerS = 5) {
    if (!entry || !Array.isArray(entry.points)) return 0;
    entry.excluded = new Set(clean(entry.points, maxSpeedKmPerS).excluded.map(e => e.index));
    return entry.excluded.size;
  }

  /**
   * Project a world point to the screen with a simple pinhole camera.
   *
   * Hand-rolled rather than pulled from a 3D library, and that is a deliberate choice: a radar is
   * points, trails, a grid and axes - no meshes, no materials, no lighting - so a mesh library would
   * add a CDN dependency and a version to track for geometry that fits on one screen. This also
   * keeps the viewer working with no network, which a CDN script tag would not.
   */
  /**
   * Where the camera is and which way its axes point.
   *
   * Split out of makeCamera so that the projection and everything that has to undo it are built from one
   * basis. Two copies of this arithmetic would be two answers to "which way is right", and the day they
   * disagreed the cursor would stop being where the mouse is.
   */
  function cameraFrame({ target, distance, yaw, pitch, fovDeg, width, height, worldUp, roll = 0 }) {
    const cy = Math.cos(yaw), sy = Math.sin(yaw);
    const cp = Math.cos(pitch), sp = Math.sin(pitch);

    // Which way is up, and it is not always +Y.
    //
    // It was, as a literal in three places here - which is right for a flight over a planet, where local
    // coordinates are centred on the body and +Y is out of it. A map declares its own ground plane, and
    // Security Post Kareah's is the plane with normal local +Z: drawn against a +Y up it is a *wall*,
    // with the station lying on its side and the whole race with it. The axis belongs to the scene, so it
    // is a parameter, and it is a parameter of the *camera* rather than a rotation applied to the data -
    // turning the points would mean turning the tracks, the trails, the run, the model, the grid and the
    // camera's target, six places that have to agree, where this is one.
    // Two axes across the ground, chosen to reproduce the old numbers exactly when U is +Y: there, A is +X
    // and B is +Z, so the orbit offset below is (cp·sy, sp, cp·cy) as it has always been. A different
    // choice would be just as correct and would silently move every saved yaw by ninety degrees.
    const { U, A, B } = cameraBasis(worldUp);

    // Orbit position around the target, in that basis.
    const flat = cp * sy, deep = cp * cy;
    const eye = [
      target[0] + distance * (flat * A[0] + deep * B[0] + sp * U[0]),
      target[1] + distance * (flat * A[1] + deep * B[1] + sp * U[1]),
      target[2] + distance * (flat * A[2] + deep * B[2] + sp * U[2]),
    ];

    // Right-handed basis looking from eye at target, with U as the up reference.
    const fwd = normalise([target[0] - eye[0], target[1] - eye[1], target[2] - eye[2]]);
    let right = cross(fwd, U);
    if (Math.hypot(...right) < 1e-6) right = A;           // looking straight down the axis
    right = normalise(right);
    let up = cross(right, fwd);

    // A turn of the picture about the line of sight. Only the globe uses it: looking straight down, yaw and
    // pitch say where the camera is and nothing says which way is up on the screen, so without it north is
    // always at the top and there is no way to turn the map. Positive turns the picture anticlockwise.
    if (roll) {
      const c = Math.cos(roll), s = Math.sin(roll);
      const r2 = [right[0] * c - up[0] * s, right[1] * c - up[1] * s, right[2] * c - up[2] * s];
      up = [up[0] * c + right[0] * s, up[1] * c + right[1] * s, up[2] * c + right[2] * s];
      right = r2;
    }

    // Focal length in pixels. The target always lands at the centre of the screen, which is what makes it
    // the orbit centre and not a pivot: everything below exists because the thing somebody is pointing at is
    // usually not in the middle.
    const f = (height / 2) / Math.tan((fovDeg * Math.PI / 180) / 2);

    return { eye, fwd, right, up, f, target, distance, width, height };
  }

  /**
   * The world point under a screen position, on the plane through the target.
   *
   * A screen position names a ray, not a point, so a depth has to be chosen. The plane through the target
   * perpendicular to the view is the one choice that needs no scene knowledge and is exact - and it is the
   * plane the camera is focused on, which is what "the thing I am pointing at" means when somebody is
   * looking at a field of markers.
   */
  function focalPointAt(spec, screenX, screenY) {
    const { target, right, up, f, distance, width, height } = cameraFrame(spec);
    const a = (screenX - width / 2) * distance / f;
    const b = (screenY - height / 2) * distance / f;
    return [
      target[0] + a * right[0] - b * up[0],
      target[1] + a * right[1] - b * up[1],
      target[2] + a * right[2] - b * up[2],
    ];
  }

  /**
   * Drag the world under the cursor: the point that was under it stays under it.
   *
   * Both ends are read on the same camera, so this is the difference between two focal points and nothing
   * else - no scale factor to get wrong, and correct at any zoom because the plane it works on is the one
   * the cursor was over.
   */
  function panBy(spec, fromX, fromY, toX, toY) {
    const before = focalPointAt(spec, fromX, fromY);
    const after = focalPointAt(spec, toX, toY);
    return {
      target: [
        spec.target[0] - (after[0] - before[0]),
        spec.target[1] - (after[1] - before[1]),
        spec.target[2] - (after[2] - before[2]),
      ],
    };
  }

  /**
   * Zoom about the cursor: the point under it does not move.
   *
   * Exact rather than approximate. Scaling the distance by k moves a focal point from P to target + k(P -
   * target), so putting it back is a translation of (1-k)(P - target) - which is why this needs no iteration
   * and no correction pass.
   */
  function zoomAt(spec, screenX, screenY, factor, { minDistance = 1e-6 } = {}) {
    const k = Number(factor) > 0 ? Number(factor) : 1;
    const pivot = focalPointAt(spec, screenX, screenY);
    const distance = Math.max(minDistance, spec.distance * k);
    // Recovered from the distance actually used, so a clamped zoom pans by the amount it really moved
    // rather than by the amount it was asked for.
    const applied = distance / spec.distance;
    return {
      distance,
      target: [
        spec.target[0] + (1 - applied) * (pivot[0] - spec.target[0]),
        spec.target[1] + (1 - applied) * (pivot[1] - spec.target[1]),
        spec.target[2] + (1 - applied) * (pivot[2] - spec.target[2]),
      ],
    };
  }

  /**
   * Turn the camera about the point under the cursor.
   *
   * <p>The camera orbits its target and the target is always at the centre of the screen, so turning alone
   * swings whatever somebody is pointing at off to one side. Rotating and then translating so that point
   * lands back under the cursor is what makes the pivot the cursor rather than the middle of the view.</p>
   *
   * <p>The correction is exact: translating the camera moves a world point across the screen by
   * f/z per unit, and z is read after the turn. Nothing here is iterative, and nothing has to be tuned.</p>
   */
  function orbitAbout(spec, screenX, screenY, deltaYaw, deltaPitch,
                      { maxPitch = 1.5 } = {}) {
    const pivot = focalPointAt(spec, screenX, screenY);

    const turned = {
      ...spec,
      yaw: spec.yaw + deltaYaw,
      pitch: Math.max(-maxPitch, Math.min(maxPitch, spec.pitch + deltaPitch)),
    };

    const frame = cameraFrame(turned);
    const projected = makeCamera(turned)(pivot);
    // Behind the camera after the turn: there is no screen position to correct towards, so the turn stands
    // and the pivot is given up rather than guessed at.
    if (!projected) return { yaw: turned.yaw, pitch: turned.pitch, target: spec.target };

    const z = projected.z;
    const dRight = -(screenX - projected.x) * z / frame.f;
    const dUp = (screenY - projected.y) * z / frame.f;

    return {
      yaw: turned.yaw,
      pitch: turned.pitch,
      target: [
        spec.target[0] + dRight * frame.right[0] + dUp * frame.up[0],
        spec.target[1] + dRight * frame.right[1] + dUp * frame.up[1],
        spec.target[2] + dRight * frame.right[2] + dUp * frame.up[2],
      ],
    };
  }

  // --- the globe ---------------------------------------------------------------------------------------
  //
  // On a body the camera's target is the body's centre and it looks straight down at the ground, the way a
  // globe is looked at. The orbit is about the body's own pole, so turning it reads as the planet turning.
  //
  // Why this exists: the free orbit zooms about the plane through its *target*, and over a planet the target
  // sits wherever the last framing left it - often the centre, 295 km below the racers. Zooming at a pair of
  // markers then pivots on empty space at the wrong depth, so sometimes two racers 100 m apart separate and
  // sometimes two 10 km apart stay one blob. Here every zoom and drag is about the ground under the cursor,
  // which is a sphere this page knows exactly.

  /**
   * The two ground axes and the up axis a camera with this up uses. One definition, shared with cameraFrame, so
   * the yaw and pitch this file reads back out of a direction are the ones that direction was built from.
   */
  function cameraBasis(worldUp) {
    const U = axis(worldUp);
    const seed = Math.abs(U[2]) < 0.9 ? [0, 0, 1] : [1, 0, 0];
    const A = normalise(cross(U, seed));
    const B = cross(A, U);
    return { U, A, B };
  }

  /** The yaw and pitch whose orbit offset points along `direction`. The inverse of cameraFrame's eye. */
  function orbitAngles(direction, worldUp) {
    const { U, A, B } = cameraBasis(worldUp);
    const d = normalise(direction);
    return {
      yaw: Math.atan2(dot(d, A), dot(d, B)),
      pitch: Math.asin(Math.max(-1, Math.min(1, dot(d, U)))),
    };
  }

  /** The unit vector from the target to the eye. */
  function orbitDirection(spec) {
    const frame = cameraFrame(spec);
    return normalise([frame.eye[0] - frame.target[0], frame.eye[1] - frame.target[1],
                      frame.eye[2] - frame.target[2]]);
  }

  /**
   * Where the ray through a screen position first meets a sphere, or null if it misses.
   *
   * The nearer of the two intersections, which is the ground somebody is pointing at rather than the far side
   * of the planet through it.
   */
  function rayHitsSphere(spec, screenX, screenY, centre, radius) {
    const frame = cameraFrame(spec);
    const sx = (screenX - frame.width / 2) / frame.f;
    const sy = -(screenY - frame.height / 2) / frame.f;
    const ray = normalise([
      frame.fwd[0] + sx * frame.right[0] + sy * frame.up[0],
      frame.fwd[1] + sx * frame.right[1] + sy * frame.up[1],
      frame.fwd[2] + sx * frame.right[2] + sy * frame.up[2],
    ]);
    const oc = [frame.eye[0] - centre[0], frame.eye[1] - centre[1], frame.eye[2] - centre[2]];
    const b = dot(oc, ray);
    const c = dot(oc, oc) - radius * radius;
    const disc = b * b - c;
    if (disc < 0) return null;
    const t = -b - Math.sqrt(disc);
    if (t <= 0) return null;
    return [frame.eye[0] + t * ray[0], frame.eye[1] + t * ray[1], frame.eye[2] + t * ray[2]];
  }

  /** Rotate `v` by the rotation that takes unit vector `from` to unit vector `to` (Rodrigues). */
  function rotateBetween(v, from, to) {
    const k = cross(from, to);
    const s = Math.hypot(k[0], k[1], k[2]);
    const c = dot(from, to);
    if (s < 1e-12) return v.slice();
    const u = [k[0] / s, k[1] / s, k[2] / s];
    const kv = cross(u, v);
    const kd = dot(u, v);
    return [
      v[0] * c + kv[0] * s + u[0] * kd * (1 - c),
      v[1] * c + kv[1] * s + u[1] * kd * (1 - c),
      v[2] * c + kv[2] * s + u[2] * kd * (1 - c),
    ];
  }

  /**
   * Drag the globe: the ground that was under the cursor stays under it.
   *
   * <p>Both cursor positions are cast onto the sphere and the camera is turned about the centre by the rotation
   * between the two points - the camera rather than the planet, because the data does not move. The camera keeps
   * its up axis, so the part of that rotation which would roll it is dropped; at the scales a drag covers that
   * is a fraction of a pixel. Off the globe there is nothing to grab, so the turn is proportional instead.</p>
   */
  function globeDrag(spec, fromX, fromY, toX, toY, centre, radius) {
    const grabbed = rayHitsSphere(spec, fromX, fromY, centre, radius);
    if (grabbed && rayHitsSphere(spec, toX, toY, centre, radius)) {
      const qa = normalise([grabbed[0] - centre[0], grabbed[1] - centre[1], grabbed[2] - centre[2]]);
      // The cursor sees qb and is meant to see qa: turn the rig by the rotation taking qb to qa. Repeated,
      // because dropping the roll leaves a residual that grows with the scale - measured at 31 px for a 160 px
      // drag with the whole planet on screen, and under a pixel after three passes.
      let s = spec;
      for (let pass = 0; pass < 4; pass++) {
        const b = rayHitsSphere(s, toX, toY, centre, radius);
        if (!b) break;
        const qb = normalise([b[0] - centre[0], b[1] - centre[1], b[2] - centre[2]]);
        s = { ...s, ...clampPitch(orbitAngles(rotateBetween(orbitDirection(s), qb, qa), s.worldUp)) };
        const now = makeCamera(s)(grabbed);
        if (now && Math.hypot(now.x - toX, now.y - toY) < 0.25) break;
      }
      return { yaw: s.yaw, pitch: s.pitch };
    }
    const perPixel = 2 / spec.height;
    return clampPitch({ yaw: spec.yaw - (toX - fromX) * perPixel, pitch: spec.pitch + (toY - fromY) * perPixel });
  }

  /** Short of the pole, where the orbit's yaw stops meaning anything. */
  function clampPitch(angles, maxPitch = 1.5) {
    return { yaw: angles.yaw, pitch: Math.max(-maxPitch, Math.min(maxPitch, angles.pitch)) };
  }

  /**
   * Zoom the globe about the ground under the cursor.
   *
   * <p>The height above the ground is scaled - not the distance from the centre, which would make the last few
   * hundred metres take the same wheel travel as the first thousand kilometres - and the point under the
   * camera moves the matching fraction of the way towards the point under the cursor. That is the flat-ground
   * zoom about a point, carried onto the sphere, and it is what keeps the place being zoomed into under the
   * mouse.</p>
   *
   * @returns {{ yaw, pitch, distance, altitude }}
   */
  function globeZoomAt(spec, screenX, screenY, factor, centre, radius,
                       { minAltitude = 0.01, maxAltitude = Infinity } = {}) {
    const altitude = Math.max(spec.distance - radius, minAltitude);
    const next = Math.max(minAltitude, Math.min(maxAltitude, altitude * (Number(factor) > 0 ? factor : 1)));
    const applied = next / altitude;
    let angles = { yaw: spec.yaw, pitch: spec.pitch };

    const hit = rayHitsSphere(spec, screenX, screenY, centre, radius);
    if (hit && applied < 1) {
      const d = orbitDirection(spec);
      const q = normalise([hit[0] - centre[0], hit[1] - centre[1], hit[2] - centre[2]]);
      const between = Math.acos(Math.max(-1, Math.min(1, dot(d, q))));
      if (between > 1e-9) {
        const k = cross(d, q);
        const s = Math.hypot(...k);
        if (s > 1e-12) {
          const turned = rotateAbout(d, [k[0] / s, k[1] / s, k[2] / s], between * (1 - applied));
          angles = clampPitch(orbitAngles(turned, spec.worldUp));
        }
      }
    }
    return { ...angles, distance: radius + next, altitude: next };
  }

  /** Rotate `v` about unit axis `u` by `angle` radians. */
  function rotateAbout(v, u, angle) {
    const c = Math.cos(angle), s = Math.sin(angle);
    const kv = cross(u, v);
    const kd = dot(u, v);
    return [
      v[0] * c + kv[0] * s + u[0] * kd * (1 - c),
      v[1] * c + kv[1] * s + u[1] * kd * (1 - c),
      v[2] * c + kv[2] * s + u[2] * kd * (1 - c),
    ];
  }

  /**
   * Which points of a sphere an eye can see - the near side of the horizon.
   *
   * <p>A point on the sphere is in view when (p − c)·(e − c) ≥ r²; behind the limb it is not. The wireframe has
   * no depth buffer to hide its far side, so without this a globe seen from low down has the whole of the other
   * hemisphere drawn as a knot of lines in the middle of the screen. From inside the sphere every point counts
   * as visible, which is how it was drawn before.</p>
   */
  function sphereFacing(eye, centre, radius) {
    const e = [eye[0] - centre[0], eye[1] - centre[1], eye[2] - centre[2]];
    if (dot(e, e) <= radius * radius) return () => true;
    const r2 = radius * radius * (1 - 1e-9);
    return p => dot([p[0] - centre[0], p[1] - centre[1], p[2] - centre[2]], e) >= r2;
  }

  /**
   * How much of the world the height of the screen covers at a range, and back.
   *
   * <p>The zoom slider is in this quantity because it is the one a person reads - "the screen is a kilometre
   * tall" - where a camera distance means nothing without the field of view beside it.</p>
   */
  function viewHeightAt(range, fovDeg) {
    return 2 * range * Math.tan((fovDeg * Math.PI / 180) / 2);
  }
  function rangeForViewHeight(height, fovDeg) {
    return height / (2 * Math.tan((fovDeg * Math.PI / 180) / 2));
  }

  /**
   * The zoom slider's position for a view height, 0 (widest) to 1 (closest), on a log scale - and back. Clamped
   * at both ends, so a camera outside the slider's range shows it at the end stop rather than off the rail.
   */
  function zoomToSlider(height, minHeight, maxHeight) {
    const t = (Math.log(maxHeight) - Math.log(Math.max(height, 1e-12))) / (Math.log(maxHeight) - Math.log(minHeight));
    return Math.max(0, Math.min(1, t));
  }
  function sliderToZoom(t, minHeight, maxHeight) {
    const c = Math.max(0, Math.min(1, Number(t) || 0));
    return Math.exp(Math.log(maxHeight) - c * (Math.log(maxHeight) - Math.log(minHeight)));
  }

  /** The marks on the zoom slider: every power of ten inside the range. */
  function zoomTicks(minHeight, maxHeight) {
    const ticks = [];
    for (let e = Math.ceil(Math.log10(minHeight)); e <= Math.floor(Math.log10(maxHeight)); e++) {
      const height = Math.pow(10, e);
      ticks.push({ height, at: zoomToSlider(height, minHeight, maxHeight) });
    }
    return ticks;
  }

  // --- the surface: latitude, longitude, north -----------------------------------------------------------
  //
  // About the pole +Z, the convention of Geodetic.ToGeographic on the C# side - latitude is atan2(z, |xy|) and
  // longitude atan2(y, x) - so a line drawn here at 30° is the line the navigation card calls 30°.

  const DEG = Math.PI / 180;

  /** Latitude and longitude in degrees of a point, about the pole +Z through `centre`. */
  function latLon(p, centre) {
    const x = p[0] - centre[0], y = p[1] - centre[1], z = p[2] - centre[2];
    return { lat: Math.atan2(z, Math.hypot(x, y)) / DEG, lon: Math.atan2(y, x) / DEG };
  }

  function onSphere(centre, radius, latDeg, lonDeg) {
    const la = latDeg * DEG, lo = lonDeg * DEG;
    return [centre[0] + radius * Math.cos(la) * Math.cos(lo),
            centre[1] + radius * Math.cos(la) * Math.sin(lo),
            centre[2] + radius * Math.sin(la)];
  }

  /** Spacings the surface grid uses, in degrees: each a whole number of the next one down, so every line of a
   *  coarser level is also a line of every finer one, and zooming in only ever adds lines. */
  const GRATICULE_STEPS = [30, 10, 5, 1, 0.5, 0.1, 0.05, 0.01, 0.005, 0.001, 0.0005, 0.0001, 0.00005, 0.00001];

  /** Is `value` a whole multiple of `step`, to the precision degrees carry here? */
  function onMultiple(value, step) {
    const k = value / step;
    return Math.abs(k - Math.round(k)) < 1e-6;
  }

  /**
   * The surface grid: lines of latitude and longitude about +Z on the sphere the racers are on, in levels that
   * fade in as the camera comes close.
   *
   * <p><b>One grid, not several.</b> Every level's spacing divides the coarser one's, so a line never moves or
   * vanishes as the zoom changes - a finer level only adds lines between the ones already drawn, and it fades in
   * from nothing as its lines open out to a readable spacing on screen. The version this replaces chose one
   * spacing per frame and drew it in a window round the middle, so a turn of the wheel swapped the whole grid for
   * a differently spaced one and its edge showed as a patch: "a separate grid, oriented differently, jumping as I
   * zoom".</p>
   *
   * <p><b>Anchored to the planet</b>, on whole multiples of each step, so somebody driving moves across it.</p>
   *
   * <p>Each level reaches as far as it can be read - the horizon, or about one and a half screens at its own
   * spacing, whichever is nearer - and its outer third fades out, so where it stops does not show.</p>
   *
   * @returns {Array<{ step: number, alpha: number, bands: Array<{ alpha: number, lines: number[][][] }> }>}
   *          coarse first
   */
  function surfaceGrid(spec, centre, radius, focus, { minPx = 6, fullPx = 40, maxReach = 90 } = {}) {
    const frame = cameraFrame(spec);
    const toFocus = Math.max(1e-9, Math.hypot(frame.eye[0] - focus[0], frame.eye[1] - focus[1], frame.eye[2] - focus[2]));
    const eyeR = Math.hypot(frame.eye[0] - centre[0], frame.eye[1] - centre[1], frame.eye[2] - centre[2]);
    const horizon = eyeR > radius ? Math.acos(radius / eyeR) : Math.PI;
    const screen = Math.hypot(frame.width, frame.height) / 2;
    const f = normalise([focus[0] - centre[0], focus[1] - centre[1], focus[2] - centre[2]]);

    const levels = [];
    let coarser = null;
    for (const step of GRATICULE_STEPS) {
      const px = step * DEG * radius * frame.f / toFocus;
      if (coarser !== null && px < minPx) break;
      const alpha = coarser === null ? 1 : Math.min(1, (px - minPx) / (fullPx - minPx));
      const reach = Math.max(1, Math.min(maxReach, Math.ceil(horizon / (step * DEG)) + 1,
                                         Math.ceil(1.5 * screen / Math.max(px, 1e-9)) + 2));
      levels.push({ step, alpha, bands: gridLevel(centre, radius, f, step, reach, coarser) });
      coarser = step;
    }
    return levels;
  }

  /** One level of the surface grid, split into bands that fade towards the edge of its reach. */
  function gridLevel(centre, radius, f, step, reach, coarser) {
    const at = { lat: Math.atan2(f[2], Math.hypot(f[0], f[1])) / DEG, lon: Math.atan2(f[1], f[0]) / DEG };
    const span = step * reach;
    const latLo = Math.max(-90 + step / 2, at.lat - span);
    const latHi = Math.min(90 - step / 2, at.lat + span);
    // Meridians crowd towards a pole, so the window widens with the latitude - up to the whole way round.
    const lonSpan = Math.min(180, span / Math.max(Math.cos(Math.min(Math.abs(at.lat) + span, 89.9) * DEG), 1e-3));
    const whole = lonSpan >= 180;
    const lonLo = whole ? -180 : at.lon - lonSpan;
    const lonHi = whole ? 180 : at.lon + lonSpan;
    const limit = Math.min(Math.PI, span * DEG);

    // Three bands by angle from the focus: inner two thirds whole, then fading.
    const bandAlpha = [1, 0.55, 0.22];
    const bands = bandAlpha.map(alpha => ({ alpha, lines: [] }));
    const bandOf = p => {
      const u = normalise([p[0] - centre[0], p[1] - centre[1], p[2] - centre[2]]);
      const angle = Math.acos(Math.max(-1, Math.min(1, dot(u, f))));
      const t = angle / limit;
      return t <= 0.67 ? 0 : t <= 0.85 ? 1 : t <= 1 ? 2 : -1;
    };
    const add = points => {
      let current = null, band = -2;
      for (const p of points) {
        const b = bandOf(p);
        if (b !== band) {
          if (current && current.length > 1 && band >= 0) bands[band].lines.push(current);
          // Share the boundary point so the line does not break where the band changes.
          current = current && current.length ? [current[current.length - 1], p] : [p];
          band = b;
        } else {
          current.push(p);
        }
      }
      if (current && current.length > 1 && band >= 0) bands[band].lines.push(current);
    };

    const samples = Math.max(24, Math.min(360, reach * 4));
    for (let k = Math.ceil(latLo / step); k * step <= latHi; k++) {
      const lat = k * step;
      if (coarser !== null && onMultiple(lat, coarser)) continue;
      const n = samples * (whole ? 2 : 1);
      const line = [];
      for (let i = 0; i <= n; i++) line.push(onSphere(centre, radius, lat, lonLo + (lonHi - lonLo) * i / n));
      add(line);
    }
    const lonEnd = whole ? lonHi - 1e-9 : lonHi;
    for (let k = Math.ceil(lonLo / step); k * step <= lonEnd; k++) {
      const lon = k * step;
      if (coarser !== null && onMultiple(lon, coarser)) continue;
      const line = [];
      for (let i = 0; i <= samples; i++) line.push(onSphere(centre, radius, latLo + (latHi - latLo) * i / samples, lon));
      add(line);
    }
    return bands;
  }

  /**
   * The compass bearing from one point on a body to another, radians clockwise from north - the great-circle
   * initial bearing about +Z, the formula SurfaceNavigation.Between uses on the C# side, so the compass and the
   * NAVIGATION card agree on which way a checkpoint is.
   */
  function bearing(from, to, centre) {
    const a = latLon(from, centre), b = latLon(to, centre);
    const p1 = a.lat * DEG, p2 = b.lat * DEG, dl = (b.lon - a.lon) * DEG;
    return Math.atan2(Math.sin(dl) * Math.cos(p2), Math.cos(p1) * Math.sin(p2) - Math.sin(p1) * Math.cos(p2) * Math.cos(dl));
  }

  /**
   * The lowest an orbit round a point may go and keep the camera above the ground: the elevation, raised from
   * `elevation` if need be, at which the eye is at least `margin` over a sphere of `ground`.
   *
   * <p>The eye's own height is what is checked, not the angle: the racer may be in a dip below the ground sphere,
   * and a camera at zero elevation beside them is then under it. Above their horizon nothing changes - a line
   * tangent to a sphere only climbs away from it - so it is looking up from below that this stops.</p>
   */
  function keepAboveGround(spec, centre, ground, margin = 0.002, maxPitch = 1.55) {
    let pitch = spec.pitch;
    for (let i = 0; i < 64; i++) {
      const eye = cameraFrame({ ...spec, pitch }).eye;
      if (Math.hypot(eye[0] - centre[0], eye[1] - centre[1], eye[2] - centre[2]) >= ground + margin) return pitch;
      if (pitch >= maxPitch) return maxPitch;
      pitch = Math.min(maxPitch, pitch + 0.02);
    }
    return pitch;
  }

  /**
   * Which way north is on the screen at a point on a body: radians clockwise from straight up, or null where
   * there is no north - at a pole, or with the point behind the camera.
   *
   * Read off the projection rather than worked out from the camera's angles, so whatever moved the camera - a
   * drag, a turn of the compass, following somebody - the compass says what the picture actually shows.
   */
  function northOnScreen(spec, point, centre) {
    const up = normalise([point[0] - centre[0], point[1] - centre[1], point[2] - centre[2]]);
    const pole = [0, 0, 1];
    const n = [pole[0] - dot(pole, up) * up[0], pole[1] - dot(pole, up) * up[1], pole[2] - dot(pole, up) * up[2]];
    if (Math.hypot(n[0], n[1], n[2]) < 1e-9) return null;
    const north = normalise(n);
    const eps = Math.max(1e-6, spec.distance * 1e-3);
    const project = makeCamera(spec);
    const a = project(point);
    const b = project([point[0] + north[0] * eps, point[1] + north[1] * eps, point[2] + north[2] * eps]);
    if (!a || !b) return null;
    if (Math.hypot(b.x - a.x, b.y - a.y) < 1e-9) return null;
    return Math.atan2(b.x - a.x, -(b.y - a.y));
  }

  /**
   * A heading - the compass bearing at the top of the screen - as the camera angles that show it.
   *
   * <p>Looking straight down on the globe the top of the screen is a turn of the picture (roll); following, it is
   * the way the camera faces, which is a yaw about the ground's up. Both are given here from the one number so the
   * compass means the same thing in either mode. With up out of the ground the orbit's ground axes are west and
   * north (see cameraBasis: A = up × +Z, B = A × up), which is where yaw = π − heading comes from; the roll's sign
   * is the one under which northOnScreen reads −heading, found by measuring it and pinned by a test.</p>
   */
  function followYaw(headingRad) { return Math.PI - headingRad; }
  function followHeading(yaw) { return Math.atan2(Math.sin(Math.PI - yaw), Math.cos(Math.PI - yaw)); }
  function globeRoll(headingRad) { return headingRad; }

  /**
   * A projector for line segments, which clips instead of giving up.
   *
   * <p><b>Why this exists.</b> `makeCamera`'s projector answers null for a point behind the camera, which is
   * the only honest answer for a point - and every caller drawing a line then dropped the whole segment if
   * either end came back null. For short segments that is invisible. The map's grid lines are 24 km long, so
   * moving the camera close and looking along the plane put one end behind it and **the line vanished
   * entirely**: the grid thinned out and shifted as the camera moved, which reads as a broken grid rather
   * than as clipping. `line()` in the page even said so - "clipping a segment properly is not worth it
   * here" - and it was true until something drew lines longer than the view.
   *
   * <p>Two clips, and both are needed. The <b>near plane</b> in world space, because a segment crossing
   * behind the camera has no 2D form at all. Then the <b>canvas rectangle</b> in screen space, because a
   * point just in front of the camera projects arbitrarily far out - at a metre from the eye a 12 km grid
   * line lands millions of pixels away, and canvas 2D loses precision past about 2^24. Clipping the line to
   * the rectangle is exact, so nothing about the picture changes except that it is drawn.
   *
   * <p>Writes into a caller-supplied four-element array and answers a boolean, rather than returning points.
   * The station is 3227 edges a frame: two objects per edge at 30 Hz is a hundred thousand allocations a
   * second for a picture that never changes.
   *
   * @param spec the same shape `makeCamera` takes
   * @returns {(a: number[], b: number[], out: number[]) => boolean}
   */
  function makeSegments(spec, { margin = 64, near = 1e-7 } = {}) {
    const { eye, fwd, right, up, f, width, height } = cameraFrame(spec);
    const minX = -margin, maxX = width + margin;
    const minY = -margin, maxY = height + margin;
    const hw = width / 2, hh = height / 2;

    return function segment(a, b, out) {
      let ax = a[0] - eye[0], ay = a[1] - eye[1], az = a[2] - eye[2];
      let bx = b[0] - eye[0], by = b[1] - eye[1], bz = b[2] - eye[2];

      let za = ax * fwd[0] + ay * fwd[1] + az * fwd[2];
      let zb = bx * fwd[0] + by * fwd[1] + bz * fwd[2];

      if (za < near && zb < near) return false;          // wholly behind

      if (za < near) {
        const t = (near - za) / (zb - za);
        ax += (bx - ax) * t; ay += (by - ay) * t; az += (bz - az) * t;
        za = near;
      } else if (zb < near) {
        const t = (near - zb) / (za - zb);
        bx += (ax - bx) * t; by += (ay - by) * t; bz += (az - bz) * t;
        zb = near;
      }

      let x0 = hw + f * (ax * right[0] + ay * right[1] + az * right[2]) / za;
      let y0 = hh - f * (ax * up[0] + ay * up[1] + az * up[2]) / za;
      let x1 = hw + f * (bx * right[0] + by * right[1] + bz * right[2]) / zb;
      let y1 = hh - f * (bx * up[0] + by * up[1] + bz * up[2]) / zb;

      // Liang-Barsky against the canvas rectangle. Written out rather than looped over an array of edges,
      // for the allocation reason above - four closures a call is the same waste as four objects.
      const dx = x1 - x0, dy = y1 - y0;
      let t0 = 0, t1 = 1;

      if (dx === 0) { if (x0 < minX || x0 > maxX) return false; }
      else {
        let ta = (minX - x0) / dx, tb = (maxX - x0) / dx;
        if (ta > tb) { const s = ta; ta = tb; tb = s; }
        if (ta > t0) t0 = ta;
        if (tb < t1) t1 = tb;
        if (t0 > t1) return false;
      }

      if (dy === 0) { if (y0 < minY || y0 > maxY) return false; }
      else {
        let ta = (minY - y0) / dy, tb = (maxY - y0) / dy;
        if (ta > tb) { const s = ta; ta = tb; tb = s; }
        if (ta > t0) t0 = ta;
        if (tb < t1) t1 = tb;
        if (t0 > t1) return false;
      }

      out[0] = x0 + dx * t0;
      out[1] = y0 + dy * t0;
      out[2] = x0 + dx * t1;
      out[3] = y0 + dy * t1;
      return true;
    };
  }

  function makeCamera(spec) {
    const { eye, fwd, right, up, f, width, height } = cameraFrame(spec);

    return function project(p) {
      const d = [p[0] - eye[0], p[1] - eye[1], p[2] - eye[2]];
      const z = dot(d, fwd);
      if (z <= 1e-9) return null;                          // behind the camera
      return {
        x: width / 2 + f * dot(d, right) / z,
        y: height / 2 - f * dot(d, up) / z,
        z,
      };
    };
  }

  function dot(a, b) { return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; }
  function cross(a, b) {
    return [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
  }
  function normalise(a) {
    const l = Math.hypot(a[0], a[1], a[2]);
    return l < 1e-12 ? [0, 0, 1] : [a[0] / l, a[1] / l, a[2] / l];
  }

  /**
   * A direction, defaulting to +Y.
   *
   * <p>Anything unusable falls back rather than throwing: this is on the drawing path, and a malformed map
   * that blanked the view would be a worse failure than one drawn the old way up. `normalise` already
   * answers `[0,0,1]` for a zero vector, which is a perfectly good axis and the wrong one, so the length
   * is checked here instead of relying on it.
   */
  function axis(v) {
    if (!Array.isArray(v) || v.length < 3) return [0, 1, 0];
    const l = Math.hypot(v[0], v[1], v[2]);
    if (!Number.isFinite(l) || l < 1e-9) return [0, 1, 0];
    return [v[0] / l, v[1] / l, v[2] / l];
  }

  /**
   * Is the container effectively unnamed?
   *
   * Two spellings exist in the wild: the recorder writes UNDECLARED, and runs made before that
   * change carry "(unknown)". Both mean the same thing and both must raise the same warning.
   */
  function isUndeclared(zone) {
    if (!zone) return true;
    const z = zone.trim().toLowerCase();
    return z === "" || z === "undeclared" || z === "(unknown)";
  }

  /** Metres for anything under a kilometre; a track is tens of metres wide and km reads as 0.000. */
  /**
   * A span for a scale mark: as few characters as the number needs - "10 m", "2.5 km", "20000 km". Not
   * formatDistance, which keeps four decimals of kilometre because it is reporting a measurement; a mark on a
   * rail is a round number and printing it as 1.0000 km makes the rail unreadable.
   */
  function formatSpan(km) {
    const abs = Math.abs(km);
    if (abs < 1) return `${+(km * 1000).toPrecision(3)} m`;
    if (abs < 10) return `${+km.toPrecision(2)} km`;
    return `${Math.round(km)} km`;
  }

  /**
   * A height over the ground for a label: whole metres under a kilometre, then kilometres - "↑ 812 m", "↑ 1.25 km",
   * and "↓" for below. Whole metres because the ground it is measured from is an estimate, not a survey.
   */
  function formatHeight(km) {
    const arrow = km < 0 ? '↓' : '↑';
    const abs = Math.abs(km);
    if (abs < 1) return `${arrow} ${Math.round(abs * 1000)} m`;
    return `${arrow} ${abs.toFixed(abs < 10 ? 2 : 1)} km`;
  }

  function formatDistance(km) {
    const abs = Math.abs(km);
    if (abs < 1) return `${(km * 1000).toFixed(abs < 0.01 ? 2 : 1)} m`;
    return `${km.toFixed(abs < 100 ? 4 : 2)} km`;
  }


  /**
   * Speed along the path, in metres per second, from consecutive samples.
   *
   * The straightness numbers describe the shape of the path; they say nothing about how fast anyone went
   * along it. This is the missing half.
   *
   * Central differences where possible, forward or backward at the ends. A one-sided difference is noisier by
   * a factor of about sqrt(2) and, more importantly, lags: it reports the speed of the interval that just
   * ended rather than the speed at the sample. Over a 33 ms frame that is half a frame of lag on every
   * reading.
   */
  function speeds(points) {
    const n = points.length;
    if (n < 2) return new Array(n).fill(0);

    const out = new Array(n);
    for (let i = 0; i < n; i++) {
      const a = points[Math.max(0, i - 1)];
      const b = points[Math.min(n - 1, i + 1)];
      const dt = (b.t - a.t) / 1000;
      // Coordinates are km, so the metres conversion is where the unit changes. Everything on the wire and in
      // the file is km; only what is shown to a person is metres per second.
      out[i] = dt > 0 ? (distance(a.p, b.p) * 1000) / dt : 0;
    }
    return out;
  }

  /** Speed at one index without computing the whole array - what the cursor readout needs. */
  function speedAt(points, index) {
    const n = points.length;
    if (n < 2) return 0;
    const a = points[Math.max(0, index - 1)];
    const b = points[Math.min(n - 1, index + 1)];
    const dt = (b.t - a.t) / 1000;
    return dt > 0 ? (distance(a.p, b.p) * 1000) / dt : 0;
  }

  function formatSpeed(mps) {
    if (!isFinite(mps)) return '—';
    // Metres per second alone. Both units were shown on the grounds that km/h is what a speedometer reads,
    // and on a label that follows a marker across a canvas two numbers for one quantity is more than anybody
    // reads - what the recording holds is m/s, so that is what it says.
    return `${mps.toFixed(1)} m/s`;
  }

  /**
   * The clock a match is read on: time from the start, not the time of day.
   *
   * <p>A wall clock answers a question nobody watching a replay is asking, and it is actively confusing - a
   * recording made at half past seven says half past seven while somebody is looking at lap one. Match time
   * is the number that means something, and it is the number a commentary refers to.</p>
   *
   * <p>Negative before the start, because recording begins when the countdown does: the run-up is part of
   * the recording and "-0:05.000" says so. <paramref name="zeroMs"/> is the instant the race began, which is
   * not in a run file - when nothing has said where it is, the recording's own first sample is used and the
   * clock simply never goes negative.</p>
   */
  function matchClock(atMs, zeroMs) {
    const t = Number(atMs), zero = Number(zeroMs);
    if (!Number.isFinite(t) || !Number.isFinite(zero)) return { text: '—', before: false };

    const delta = t - zero;
    const before = delta < 0;
    const ms = Math.abs(delta);

    const minutes = Math.floor(ms / 60000);
    const seconds = Math.floor((ms % 60000) / 1000);
    const thousandths = Math.floor(ms % 1000);

    return {
      text: `${before ? '-' : ''}${minutes}:${String(seconds).padStart(2, '0')}` +
            `.${String(thousandths).padStart(3, '0')}`,
      before,
    };
  }

  /**
   * What the phase box says during a countdown: seconds to the start, or GO once it has passed.
   *
   * <p><b>`nowMs` is the corrected clock, never `Date.now()` on its own.</b> The start is an instant on the
   * Core's synchronised clock and the browser reads this machine's, uncorrected - measured 418 ms out on the
   * machine this was written on, which is four tenths of a second of a start line drawn in the wrong place on
   * the one number meant to be read from across a room. The panel that serves the page knows the correction
   * and sends it; the page adds it to its own clock and passes the sum here.</p>
   *
   * <p>Null when there is nothing to count down to, so a caller can tell "no countdown" from "GO".</p>
   */
  function countdownText(startsAtUtcMicros, nowMs) {
    const start = Number(startsAtUtcMicros), now = Number(nowMs);
    if (!Number.isFinite(start) || start <= 0 || !Number.isFinite(now)) return null;
    const left = (start / 1000 - now) / 1000;
    return left > 0 ? left.toFixed(1) + ' s' : 'GO';
  }

  /**
   * Distinct colours for several tracks at once.
   *
   * Assigned by index into a fixed list rather than generated from the uuid: a hash gives stable colours but
   * cannot avoid picking two that are indistinguishable, and telling two racers apart is the entire point.
   * Chosen to stay separable on the dark background and to survive the common forms of colour blindness -
   * hue alone is not enough, so lightness varies too.
   */
  const TrackColours = [
    '#5ce1e6', '#ff7700', '#5fe0a0', '#ff5f6d',
    '#c792ea', '#ffac6d', '#4feaff', '#f78c6c',
  ];

  /**
   * A colour from the palette, for any index at all.
   *
   * Total on purpose. A caller that has no index - a racer nobody had assigned one to yet - used to index
   * the palette with NaN and get `undefined`, and resolveStyle's fallback then did the same thing a second
   * time, so the marker was drawn with whatever stroke the canvas happened to hold. Six racers replayed in
   * one colour, and nothing anywhere said so. A palette lookup should always answer with a colour.
   */
  function colourFor(index) {
    const n = Math.trunc(Number(index));
    if (!Number.isFinite(n)) return TrackColours[0];
    return TrackColours[((n % TrackColours.length) + TrackColours.length) % TrackColours.length];
  }

  /**
   * Several tracks in one view.
   *
   * A track is one racer's path: an id, a label, its points, and whatever has been measured about it. The
   * viewer used to hold exactly one, and every statistic was a top-level variable - which is why this is a
   * type rather than three parallel arrays.
   */
  function makeTrack(id, label, points, colourIndex) {
    const cleaned = clean(points);
    const stats = pathStats(cleaned.kept);
    const fit = fitLine(cleaned.kept);
    return {
      id,
      label,
      colour: colourFor(colourIndex),
      points,
      kept: cleaned.kept,
      excluded: cleaned.excluded,
      excludedSet: new Set(cleaned.excluded.map(e => e.index)),
      stats,
      rawStats: cleaned.excluded.length ? pathStats(points) : null,
      fit,
      jumps: outliers(cleaned.kept),
      visible: true,
    };
  }

  /**
   * Bounds covering every visible track, so one camera frames them all.
   *
   * Without this each track would be framed on its own and two racers a kilometre apart would both appear
   * centred - which looks like they are in the same place.
   */
  function boundsOfTracks(tracks) {
    const all = [];
    for (const track of tracks) {
      if (!track.visible) continue;
      for (const point of track.kept) all.push(point);
    }
    return all.length ? bounds(all) : null;
  }

  /**
   * Everything the camera should frame, or null when there is nothing to show.
   *
   * This is the decision `draw()` needs, extracted so it can be tested - and it exists because getting it
   * wrong is invisible. `draw()` used to gate on the *loaded run* having points and return early when it did
   * not, with the live-track drawing further down the same function. So a live session with no CSV loaded
   * produced a populated track list over a blank canvas: data arriving, nothing drawn. Neither the tests nor
   * the end-to-end script could see it, because `draw()` has no tests and the script only checked that
   * frames reached the browser.
   *
   * Both sources go into one set of bounds rather than being framed separately. A run near the origin and a
   * live racer ten kilometres away, each framed on its own, would both appear centred - which reads as being
   * in the same place.
   *
   * A live entry with an empty trail does not count: `applyFrame` can create the entry before the first
   * usable sample, and framing nothing would put the camera at the origin with an infinite span.
   */
  function viewBounds({ runPoints, liveTracks } = {}) {
    const all = [];

    if (Array.isArray(runPoints)) for (const point of runPoints) all.push(point);

    if (liveTracks && typeof liveTracks.values === 'function') {
      for (const entry of liveTracks.values()) {
        if (!entry || !Array.isArray(entry.points)) continue;
        for (const point of entry.points) all.push(point);
      }
    }

    return all.length ? bounds(all) : null;
  }

  /**
   * Fold a Core frame into a set of live tracks, keyed by racer uuid.
   *
   * Each frame carries every racer at one instant, so this appends one point per racer per frame and grows a
   * trail. Capped, because a viewer left open for an hour at 1 Hz would otherwise hold 3600 points per racer
   * and redraw all of them every frame.
   */
  function applyFrame(live, frame, maxPoints = 3600) {
    if (!frame || !Array.isArray(frame.racers)) return live;

    for (const racer of frame.racers) {
      let entry = live.get(racer.uuid);
      if (!entry) {
        entry = { id: racer.uuid, label: racer.uuid.slice(0, 8), points: [], speedMps: 0 };
        live.set(racer.uuid, entry);
      }
      const t = racer.tUtcMicros / 1000;   // micros on the wire, ms in the browser
      const p = [racer.x, racer.y, racer.z];

      // Ignored rather than appended if it is not newer: a backfill or a duplicate frame must not make the
      // trail double back on itself.
      const last = entry.points[entry.points.length - 1];
      if (last && t <= last.t) continue;

      entry.points.push({ t, p, sample: racer });
      if (entry.points.length > maxPoints) entry.points.shift();

      // The companion's own speed if it sent one - it computed it from 30 Hz samples, and the live stream at
      // 1 Hz cannot recover what happened between. Falling back to the difference between live points only
      // when it did not.
      entry.speedMps = typeof racer.speedMps === 'number'
        ? racer.speedMps
        : speedAt(entry.points, entry.points.length - 1);
      entry.container = racer.container ?? entry.container;
      entry.clock = racer.clock ?? entry.clock;
    }
    return live;
  }


  // --- how a racer is drawn ------------------------------------------------------------------------
  //
  // The Core decides this and every view of one race is sent the same document, so an audience
  // watching two streams sees one set of colours. Everything below is a pure function of that
  // document: the drawing itself is three lines in index.html, and none of it is testable there.

  /** Every shape a marker can be. Anything else falls back to a dot rather than not drawing. */
  const Shapes = ['dot', 'square', 'triangle', 'arrow', 'cross'];

  /**
   * The geometry of one marker, in screen coordinates.
   *
   * Returned as a description rather than drawn, so the shapes can be tested without a canvas - and
   * because a wrong marker is not something a test of "did it call fill()" would ever catch. A caller
   * hands this to drawMarker.
   *
   * `heading` is a screen-space angle in radians, 0 pointing right, and only the arrow uses it.
   */
  function markerPath(shape, x, y, size, heading = 0) {
    const s = Shapes.includes(shape) ? shape : 'dot';

    if (s === 'dot') return { kind: 'circle', x, y, r: size };

    if (s === 'square') {
      return { kind: 'poly', points: [[x - size, y - size], [x + size, y - size],
                                      [x + size, y + size], [x - size, y + size]] };
    }

    if (s === 'triangle') {
      // Point up, and slightly taller than wide so it does not read as a diamond at small sizes.
      const h = size * 1.2;
      return { kind: 'poly', points: [[x, y - h], [x + size, y + size * 0.8], [x - size, y + size * 0.8]] };
    }

    if (s === 'cross') {
      const d = size * 0.9;
      return { kind: 'lines', segments: [[[x - d, y - d], [x + d, y + d]],
                                         [[x - d, y + d], [x + d, y - d]]] };
    }

    // The arrow: a swept head pointed along `heading`, with the notch behind it so the eye reads a
    // direction rather than a triangle that happens to be rotated.
    const nose = size * 1.6;
    const tail = size * 1.0;
    const span = size * 1.0;
    const notch = size * 0.35;
    const points = [[nose, 0], [-tail, span], [-notch, 0], [-tail, -span]];
    const c = Math.cos(heading), sn = Math.sin(heading);
    return {
      kind: 'poly',
      points: points.map(([px, py]) => [x + px * c - py * sn, y + px * sn + py * c]),
    };
  }

  /**
   * Which way a track is pointing, on screen, in radians.
   *
   * Screen space rather than world yaw, and that is the whole point: the view is a projection a person
   * is orbiting, so an arrow rotated by the ship's yaw points somewhere unrelated to the path it is
   * visibly drawing. Two projected points and an atan2 always agree with the picture.
   *
   * Null when there is nothing to go on - a single point, or a racer that has not moved far enough for
   * the difference to mean anything. A caller keeps the last known heading rather than snapping to zero,
   * because a marker that flicks back to pointing right whenever somebody hovers is worse than one that
   * is a moment stale.
   */
  function screenHeading(projected) {
    for (let i = projected.length - 1; i > 0; i--) {
      const b = projected[i], a = projected[i - 1];
      if (!a || !b) continue;
      const dx = b.x - a.x, dy = b.y - a.y;
      if (Math.hypot(dx, dy) >= 0.75) return Math.atan2(dy, dx);
    }
    return null;
  }

  /**
   * A wireframe sphere as a set of world-space polylines.
   *
   * Lines and not a filled disc, because the tracks are what matters: a solid planet would hide
   * whichever half of the race is behind it, and this view has no depth buffer to sort that out with.
   *
   * `detail` is how many circles each way. Low reads as a cage, which is what is wanted; high is a ball
   * of lines that hides the tracks anyway.
   *
   * `pole` is the axis the latitude circles go round. +Y by default, which is how it has always been drawn;
   * a body's real pole is local +Z - it turns about Z, and that is what latitude means in Geodetic on the C#
   * side - so the page passes that, and a globe turned about its pole shows its own lines of latitude.
   */
  function sphereWireframe(centre, radius, detail = 16, pole = [0, 1, 0]) {
    // The two axes across the equator. For the default +Y they are +X and +Z exactly, which is the old drawing.
    const P = axis(pole);
    const E1 = normalise(cross(P, Math.abs(P[2]) < 0.9 ? [0, 0, 1] : [1, 0, 0]));
    const E2 = cross(E1, P);
    const at = (r, y, c, s) => [centre[0] + r * c * E1[0] + y * P[0] + r * s * E2[0],
                                centre[1] + r * c * E1[1] + y * P[1] + r * s * E2[1],
                                centre[2] + r * c * E1[2] + y * P[2] + r * s * E2[2]];
    const rings = Math.max(2, Math.round(detail / 2));
    const meridians = Math.max(3, Math.round(detail));
    const steps = Math.max(12, meridians * 2);
    const lines = [];

    // Latitude circles, skipping the poles where the circle has no radius.
    for (let i = 1; i < rings; i++) {
      const lat = -Math.PI / 2 + (Math.PI * i) / rings;
      const y = radius * Math.sin(lat);
      const r = radius * Math.cos(lat);
      const ring = [];
      for (let k = 0; k <= steps; k++) {
        const a = (2 * Math.PI * k) / steps;
        ring.push(at(r, y, Math.cos(a), Math.sin(a)));
      }
      lines.push(ring);
    }

    // Meridians, half-circles from pole to pole.
    for (let m = 0; m < meridians; m++) {
      const lon = (2 * Math.PI * m) / meridians;
      const cl = Math.cos(lon), sl = Math.sin(lon);
      const line = [];
      for (let k = 0; k <= steps; k++) {
        const lat = -Math.PI / 2 + (Math.PI * k) / steps;
        const y = radius * Math.sin(lat);
        const r = radius * Math.cos(lat);
        line.push(at(r, y, cl, sl));
      }
      lines.push(line);
    }
    return lines;
  }

  // --- maps -------------------------------------------------------------------------------------
  //
  // A map is a place a race can be run on: a centre, a sphere to frame on, a grid, some named points, and
  // up to three models. The models arrive as glTF binary, which is read here rather than with a library
  // because this page has no dependencies by design - and the subset needed is genuinely small.

  const GLB_MAGIC = 0x46546c67;          // 'glTF'
  const GLB_JSON = 0x4e4f534a;           // 'JSON'
  const GLB_BIN = 0x004e4942;            // 'BIN\0'
  const GL_FLOAT = 5126;
  const GL_UNSIGNED_BYTE = 5121;
  const GL_UNSIGNED_SHORT = 5123;
  const GL_UNSIGNED_INT = 5125;
  const GL_LINES = 1;
  const GL_TRIANGLES = 4;

  /**
   * Read a glTF binary file into named meshes of world-space-ready lines.
   *
   * <p>Only what a map needs, and <b>it refuses what it cannot read rather than drawing part of it</b>:
   * a model missing half its hull looks like a model, and this page has already paid for a check that
   * could not tell drawing from not drawing. Every refusal names the thing it found.
   *
   * <p>Edges come from the file's own LINES primitives where it has them. That is not decoration: the
   * triangles' edges are not the model's edges - the converter measured 5177 triangle edges against 3499
   * polygon ones, because every quad split into two triangles gains a diagonal that was never in the
   * source. Deriving them here would draw a diagonal across every panel of the hull.
   *
   * @param buffer an ArrayBuffer holding the whole file
   * @returns {{meshes: Array<{name: string, positions: Float32Array, edges: Uint32Array}>}}
   */
  function readGlb(buffer) {
    const bytes = new Uint8Array(buffer);
    const head = new DataView(buffer);
    if (buffer.byteLength < 12) throw new Error('not a glb: ' + buffer.byteLength + ' bytes');
    if (head.getUint32(0, true) !== GLB_MAGIC) throw new Error('not a glb: wrong magic');
    if (head.getUint32(4, true) !== 2) throw new Error('glb version ' + head.getUint32(4, true) + ', need 2');

    // The declared length, not the file's - a truncated download has the right header and the wrong end.
    const declared = head.getUint32(8, true);
    if (declared > buffer.byteLength) {
      throw new Error('glb says ' + declared + ' bytes, file has ' + buffer.byteLength);
    }

    let json = null;
    let bin = null;
    let at = 12;
    while (at + 8 <= declared) {
      const length = head.getUint32(at, true);
      const kind = head.getUint32(at + 4, true);
      const from = at + 8;
      if (from + length > declared) throw new Error('glb chunk runs past the end of the file');
      if (kind === GLB_JSON) json = JSON.parse(new TextDecoder().decode(bytes.subarray(from, from + length)));
      else if (kind === GLB_BIN) bin = { at: from, length };
      at = from + length;
    }

    if (!json) throw new Error('glb has no JSON chunk');
    if (!bin) throw new Error('glb has no BIN chunk');

    const views = json.bufferViews || [];
    const accessors = json.accessors || [];

    function read(index, want) {
      const accessor = accessors[index];
      if (!accessor) throw new Error('accessor ' + index + ' is not in the file');
      if (accessor.sparse) throw new Error('accessor ' + index + ' is sparse, which is not read here');
      const view = views[accessor.bufferView];
      if (!view) throw new Error('accessor ' + index + ' names buffer view ' + accessor.bufferView);
      if (view.byteStride) throw new Error('interleaved data is not read here (byteStride on a view)');

      const per = want === 'VEC3' ? 3 : 1;
      if (accessor.type !== want) throw new Error('accessor ' + index + ' is ' + accessor.type + ', need ' + want);

      const start = bin.at + (view.byteOffset || 0) + (accessor.byteOffset || 0);
      const count = accessor.count * per;

      if (accessor.componentType === GL_FLOAT) return new Float32Array(buffer, start, count);
      if (accessor.componentType === GL_UNSIGNED_INT) return new Uint32Array(buffer, start, count);
      if (accessor.componentType === GL_UNSIGNED_SHORT) return new Uint16Array(buffer, start, count);
      if (accessor.componentType === GL_UNSIGNED_BYTE) return new Uint8Array(buffer, start, count);
      throw new Error('component type ' + accessor.componentType + ' is not read here');
    }

    const meshes = (json.meshes || []).map((mesh, i) => {
      let positions = null;
      let from = -1;
      const edges = [];

      for (const primitive of mesh.primitives || []) {
        const which = primitive.attributes && primitive.attributes.POSITION;
        if (which === undefined) continue;
        // Compared by accessor index, not by the array: reading one twice gives two views over the same
        // bytes, so identity says nothing. What matters is that the indices below address one vertex space -
        // two accessors would mean an index meaning different things depending on which primitive it is in.
        if (from >= 0 && which !== from) {
          throw new Error("mesh '" + (mesh.name || i) + "' has more than one POSITION accessor");
        }
        if (from < 0) { from = which; positions = read(which, 'VEC3'); }

        if (primitive.mode === GL_LINES && primitive.indices !== undefined) {
          const idx = read(primitive.indices, 'SCALAR');
          for (let k = 0; k + 1 < idx.length; k += 2) edges.push(idx[k], idx[k + 1]);
        }
      }

      if (!positions) throw new Error("mesh '" + (mesh.name || i) + "' has no positions");

      // No LINES primitive: fall back to the triangles' edges and say so, because it is a different
      // picture. Better than nothing, and the caller can report it.
      let derived = false;
      if (edges.length === 0) {
        derived = true;
        for (const primitive of mesh.primitives || []) {
          if (primitive.mode !== GL_TRIANGLES || primitive.indices === undefined) continue;
          const idx = read(primitive.indices, 'SCALAR');
          for (let k = 0; k + 2 < idx.length; k += 3) {
            edges.push(idx[k], idx[k + 1], idx[k + 1], idx[k + 2], idx[k + 2], idx[k]);
          }
        }
      }

      return {
        name: mesh.name || String(i),
        positions,
        edges: new Uint32Array(edges),
        edgesDerived: derived,
      };
    });

    return { meshes };
  }

  /**
   * The transform from a model's own units into the map's local kilometres.
   *
   * <p>Three things in one, and the order matters: scale, then the rotation that puts the model's up axis
   * where the map says it points, then the offset. <b>The scale is not in the file</b> - a model's declared
   * unit is whatever its exporter defaulted to, and this one claims centimetres, which taken at its word is
   * a space station three centimetres across. It comes from measuring something in game.
   *
   * <p>The spin is separate from the up axis because a symmetric measurement cannot give it: a ring looks
   * the same however it is turned about its own axis, so that one number is set by eye.
   */
  function modelToLocal(model) {
    const scale = Number(model.scaleKmPerUnit);
    if (!Number.isFinite(scale) || scale <= 0) throw new Error('a model needs a positive scaleKmPerUnit');

    const at = model.positionKm || [0, 0, 0];
    const up = normalise(model.modelUpToLocal || [0, 1, 0]);

    // A basis with `up` as the model's +Y. The other two axes are arbitrary about that axis, which is
    // exactly what spinDeg then chooses - so any stable choice will do, as long as it is stable: picking
    // the reference from whichever component is smallest avoids the degenerate case near an axis.
    const seed = Math.abs(up[0]) < 0.9 ? [1, 0, 0] : [0, 1, 0];
    let right = normalise(cross(seed, up));
    let forward = cross(up, right);

    const spin = ((Number(model.spinDeg) || 0) * Math.PI) / 180;
    if (spin !== 0) {
      const c = Math.cos(spin), s = Math.sin(spin);
      const r2 = [right[0] * c + forward[0] * s, right[1] * c + forward[1] * s, right[2] * c + forward[2] * s];
      const f2 = [forward[0] * c - right[0] * s, forward[1] * c - right[1] * s, forward[2] * c - right[2] * s];
      right = r2;
      forward = f2;
    }

    return function place(x, y, z) {
      const mx = x * scale, my = y * scale, mz = z * scale;
      return [
        at[0] + right[0] * mx + up[0] * my + forward[0] * mz,
        at[1] + right[1] * mx + up[1] * my + forward[1] * mz,
        at[2] + right[2] * mx + up[2] * my + forward[2] * mz,
      ];
    };
  }

  function cross(a, b) {
    return [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
  }

  function normalise(v) {
    const n = Math.hypot(v[0], v[1], v[2]);
    if (!(n > 0)) throw new Error('a direction cannot be the zero vector');
    return [v[0] / n, v[1] / n, v[2] / n];
  }

  /**
   * One model's edges as world-space polylines, in the map's local kilometres.
   *
   * <p>Two-point polylines, one per edge, so they go through the same draw path as the sphere wireframe and
   * the tracks. Which meshes are drawn is the map's decision: this file holds a station and five pieces of
   * star-map furniture, and naming the one wanted is cheaper than every consumer learning to recognise a
   * billboard.
   */
  function modelLines(glb, model) {
    const place = modelToLocal(model);
    const wanted = (model.meshes || []).length > 0 ? new Set(model.meshes) : null;
    const lines = [];

    for (const mesh of glb.meshes) {
      if (wanted && !wanted.has(mesh.name)) continue;
      const p = mesh.positions;
      for (let k = 0; k + 1 < mesh.edges.length; k += 2) {
        const a = mesh.edges[k] * 3, b = mesh.edges[k + 1] * 3;
        lines.push([place(p[a], p[a + 1], p[a + 2]), place(p[b], p[b + 1], p[b + 2])]);
      }
    }
    return lines;
  }

  /**
   * The map's grid: a square lattice in the plane the map names, centred on the point it names.
   *
   * <p>Drawn to the map's own range rather than to a fixed count, so the grid and the sphere the view frames
   * on are the same size - a grid that stops short of the sphere reads as the edge of the world.
   */
  function gridLines(grid, rangeKm) {
    const step = Number(grid && grid.stepKm);
    if (!Number.isFinite(step) || step <= 0) return [];

    const up = normalise(grid.normalLocal || [0, 0, 1]);
    const at = grid.throughKm || [0, 0, 0];
    const seed = Math.abs(up[0]) < 0.9 ? [1, 0, 0] : [0, 1, 0];
    const a = normalise(cross(seed, up));
    const b = cross(up, a);

    const half = Math.max(1, Math.round(Number(rangeKm) / step));
    const span = half * step;
    const lines = [];

    function point(u, v) {
      return [at[0] + a[0] * u + b[0] * v, at[1] + a[1] * u + b[1] * v, at[2] + a[2] * u + b[2] * v];
    }

    for (let i = -half; i <= half; i++) {
      const t = i * step;
      lines.push([point(t, -span), point(t, span)]);
      lines.push([point(-span, t), point(span, t)]);
    }
    return lines;
  }

  /**
   * A map's boundary as world-space polylines.
   *
   * <p>A wireframe sphere, drawn about the map's centre - the same construction the body uses, and for the same
   * reason: there is no depth buffer here, so a solid shell would hide whichever half of the race is behind it.
   *
   * <p><b>Not the map's range.</b> The two are close enough to be confused and are different quantities: the
   * range is how much the view frames, so that two operators see one picture, and this is a limit somebody can
   * cross. Kareah's are 12 km and 10 km, and the boundary being the smaller is deliberate - one drawn at the edge
   * of the framing sits on the rim of the screen, where nobody can see which side of it they are on.
   *
   * <p>Coarser than the body's wireframe on purpose. A boundary has to read as one surface at a glance from
   * anywhere inside it; a dense cage of lines reads as a solid and hides the flight, which is the thing being
   * watched.
   *
   * @returns polylines, or an empty list when the map declares no boundary or one nothing can draw.
   */
  function boundaryLines(boundary, centreKm, detail = 12) {
    if (!boundary) return [];
    // Only the shapes this can actually draw. The reader refuses an unknown one, so reaching here with another
    // means somebody served a map past it - and a cube drawn as a ball would put its corners outside the area
    // and its faces inside it, with nothing about the picture saying so.
    if (String(boundary.type).toLowerCase() !== 'sphere') return [];

    const radius = Number(boundary.radiusKm);
    if (!Number.isFinite(radius) || radius <= 0) return [];

    return sphereWireframe(centreKm || [0, 0, 0], radius, detail);
  }

  /**
   * How one racer is drawn: their own setting, then their team's, then the palette.
   *
   * Mirrors PresentationRules.Resolve in the contract project, because the panel previews this and the
   * viewer draws it. Two implementations of a precedence rule is two answers to "why is that one blue" -
   * so this one is tested against the same cases as its C# twin.
   *
   * `fallbackIndex` keeps the old behaviour for anybody nobody has configured: a colour from the palette,
   * assigned on first sight, so a racer does not change colour when another joins.
   */
  function resolveStyle(presentation, uuid, fallbackIndex = 0, registeredName = null) {
    const doc = presentation || {};
    const racer = (doc.racers || []).find(r => r && r.uuid === uuid) || null;
    const team = racer && racer.teamUuid
      ? (doc.teams || []).find(t => t && t.uuid === racer.teamUuid) || null
      : null;

    const shape = (racer && racer.shape) || doc.defaultShape || 'dot';
    const colour = (racer && racer.colour) || (team && team.colour) || colourFor(fallbackIndex);

    let name = (racer && racer.name) || registeredName || '';
    if (!name) name = uuid.length > 8 ? uuid.slice(0, 8) : uuid;

    return {
      shape: String(shape).toLowerCase(),
      // Only ever a colour a page can use. The Core validates on the way in; this is the second half of
      // that, because a document could also arrive from a file somebody edited by hand.
      colour: isColour(colour) ? colour : colourFor(fallbackIndex),
      name,
      team: team ? team.name : null,
    };
  }

  /** #rgb or #rrggbb, and nothing else. The same allow-list the Core applies. */
  function isColour(value) {
    return typeof value === 'string' && /^#([0-9a-f]{3}|[0-9a-f]{6})$/i.test(value);
  }

  /**
   * The body a run is on, from the Core's map.
   *
   * <b>Not a string comparison.</b> A run header carries "Stanton_2b Daymar" while the current community
   * file spells the same body "Stanton2b" - so comparing internal names finds nothing, and nothing looks
   * exactly like a broken map. The readable half first, then the internal name with separators removed.
   * The same rule as ContainerCatalog.Find, deliberately.
   */
  function bodyFor(presentation, zoneLabel) {
    const bodies = (presentation && presentation.bodies) || [];
    if (!zoneLabel || bodies.length === 0) return null;

    const label = String(zoneLabel).trim();
    if (isUndeclared(label)) return null;

    const space = label.indexOf(' ');
    const internal = space < 0 ? label : label.slice(0, space);
    const readable = space < 0 ? label : label.slice(space + 1).trim();
    const squash = t => String(t || '').replace(/[_\s]/g, '').toLowerCase();

    // A map names its frame as the container file's object container - OOC_Stanton_2b_Daymar - which is a
    // third spelling of the same body: the readable name last, the internal name in the middle. Matched
    // exactly on either, because Stanton2 is a prefix of Stanton2b and a prefix match would find Crusader.
    const ooc = /^OOC_(.+)_([^_]+)$/i.exec(label);
    if (ooc) {
      const found = bodies.find(b => b.name && b.name.toLowerCase() === ooc[2].toLowerCase())
                 || bodies.find(b => squash(b.internalName) === squash(ooc[1]));
      if (found) return found;
    }

    return bodies.find(b => b.name && b.name.toLowerCase() === readable.toLowerCase())
        || bodies.find(b => squash(b.internalName) === squash(internal))
        || bodies.find(b => squash(b.internalName) === squash(label))
        || null;
  }

  /**
   * The tail of a trail, for the thickened trace.
   *
   * By time rather than by point count: the live stream is 1 Hz and a loaded run is 30 Hz, so a fixed
   * number of points would be eight minutes of one and eight seconds of the other.
   */
  function recentPoints(points, seconds, nowMs = null) {
    if (!Array.isArray(points) || points.length === 0 || !(seconds > 0)) return [];
    const end = nowMs === null ? points[points.length - 1].t : nowMs;
    const from = end - seconds * 1000;

    let i = points.length - 1;
    while (i > 0 && points[i - 1].t >= from) i--;
    return points.slice(i);
  }

  /*
   * ---------------------------------------------------------------------------------------------
   * Playback.
   *
   * A recording is played against **its own timestamps**, not one sample per animation frame, so a
   * flight replays at the speed it happened. That needs a clock of its own, and the reason it is
   * three functions here rather than a few lines in the page is a defect that shipped:
   *
   * The page used to compute `points[cursor].t + elapsed` fresh on every frame and advance the
   * cursor to whatever that reached. A display frame shorter than the gap between two samples
   * therefore advanced nothing - and then **threw its elapsed time away**, because the next frame
   * anchored on the same unmoved sample again. At 60 Hz against a 30 Hz recording that is 16.7 ms
   * against a 33.3 ms gap, forever: 1x playback did not move at all. Switching to 4x made each frame
   * 66 ms and it started working, which is precisely how it was reported - "play does nothing until
   * you toggle the speed".
   *
   * The fix is to carry the playback time forward instead of re-deriving it, which is what
   * `state.at` is. Pure and testable, and the page calls exactly these.
   * ---------------------------------------------------------------------------------------------
   */

  /**
   * Split an index range into the stretches a path line may be drawn through.
   *
   * <p>A mis-decoded sample is a position that was never visited - one wrong digit turned a 102 km
   * drive into 1 800 280 km - so a line drawn through it is a line to somewhere the ship never was
   * and back. Two of them near each other make a run unreadable, which is what makes reviewing a
   * batch of recordings painful.
   *
   * <p>Breaking the line rather than deleting the samples: the excluded ones are still ringed in red
   * where they landed, so the excursion is still visible and a decode error is still distinguishable
   * from a manoeuvre. What goes away is only the claim that the ship travelled there.
   */
  function pathRuns(from, to, excluded, skip = true) {
    const runs = [];
    if (!(to >= from)) return runs;
    if (!skip || !excluded || excluded.size === 0) return [[from, to]];

    let start = null;
    for (let i = from; i <= to; i++) {
      if (excluded.has(i)) {
        if (start !== null) { runs.push([start, i - 1]); start = null; }
        continue;
      }
      if (start === null) start = i;
    }
    if (start !== null) runs.push([start, to]);
    return runs;
  }

  /**
   * The points the camera should frame.
   *
   * <p>Separate from {@link pathRuns}, which decides what the *line* connects, because framing is the half
   * that actually made a recording unreviewable. A mis-decoded sample is usually not slightly wrong - one bad
   * digit turned a 102 km drive into 1 800 280 km - so a single one of them sets the bounds and the real path
   * collapses to a dot at the centre. Breaking the line was not enough on its own: the excursion still had to
   * fit on screen.
   *
   * <p>Reported from reviewing a batch of runs: "having them in view showing super big range and it is very
   * difficult to zoom in to see actual path".
   *
   * <p>Returns the original array when there is nothing to drop, so the common case allocates nothing.
   */
  function framedPoints(points, excluded, skip = true) {
    if (!Array.isArray(points)) return [];
    if (!skip || !excluded || excluded.size === 0) return points;
    return points.filter((_, i) => !excluded.has(i));
  }

  /** Begin playing from `cursor`, or from the start if it is already at the end. */
  function startPlayback(points, cursor = 0) {
    if (!Array.isArray(points) || points.length === 0) return { cursor: 0, at: 0, ended: true };
    // Pressing play at the end rewinds rather than doing nothing. A button that can be pressed and
    // produce no visible effect is a button that reads as broken.
    const from = cursor >= points.length - 1 ? 0 : Math.max(0, cursor);
    return { cursor: from, at: points[from].t, ended: false };
  }

  /** Jump to a sample - a scrub - re-anchoring the clock so playback resumes from there. */
  function seekPlayback(state, points, cursor) {
    if (!Array.isArray(points) || points.length === 0) return { cursor: 0, at: 0, ended: true };
    const at = Math.max(0, Math.min(points.length - 1, Math.round(cursor)));
    return { cursor: at, at: points[at].t, ended: false };
  }

  /**
   * Advance by `frameMs` of wall time at `speed`.
   *
   * The clock accumulates whether or not the cursor moves, which is the whole point. A gap in the
   * recording - the decoder dropped a stretch of unreadable frames - is crossed as soon as the clock
   * passes it rather than waited out in real time, because the cursor chases the clock and the clock
   * only ever counts wall time.
   */
  function advancePlayback(state, points, frameMs, speed) {
    if (!Array.isArray(points) || points.length === 0) return { cursor: 0, at: 0, ended: true };

    // A speed that is missing, zero or nonsense reads as 1x rather than as a frozen transport. The
    // select can legitimately hand back "" before anything has been chosen, and standing still is
    // indistinguishable from the defect above.
    const rate = Number(speed) > 0 ? Number(speed) : 1;
    const step = Number(frameMs) > 0 ? Number(frameMs) : 0;

    let cursor = Math.max(0, Math.min(points.length - 1, state ? state.cursor : 0));
    let at = state && Number.isFinite(state.at) ? state.at : points[cursor].t;

    at += step * rate;
    while (cursor < points.length - 1 && points[cursor + 1].t <= at) cursor++;

    const ended = cursor >= points.length - 1;
    return { cursor, at, ended };
  }

  /**
   * Turn several racers' recorded tracks into one match.
   *
   * A match is the unit somebody watches back: six racers on one clock, not six recordings that happened at
   * a similar time. So the series are kept per racer and the window is the union of them - one racer who
   * started their recording early must not hold the transport at a moment when nothing else exists, and one
   * who stopped late must not cut everybody off.
   *
   * `racers` is [{ uuid, name, points }], where each point is `{ t, p }` with t in milliseconds - the shape
   * `series` produces, because a match track and a loaded run's track are drawn by the same code.
   */
  function makeMatch(racers, { maxSpeedKmPerS = 5 } = {}) {
    const kept = (racers || [])
      .filter(r => r && Array.isArray(r.points) && r.points.length > 0)
      .map(r => {
        // Graded here, once, with the detector a loaded run already goes through. A misread digit puts a
        // sample a million kilometres out, and one of those is not a drawing problem: it sets the camera's
        // bounds and flattens the real path to a dot. The panel grades every sample it records; the view
        // has the same arithmetic and simply was not applying it to a match.
        const cleaned = clean(r.points, maxSpeedKmPerS);
        return {
          uuid: String(r.uuid || ''),
          name: r.name || String(r.uuid || '').slice(0, 8),
          // Both kept: `points` is what is drawn, `all` is what arrived. Switching the filter off draws
          // them as before, which is the same choice the loaded-run path offers.
          points: cleaned.kept.length > 0 ? cleaned.kept : r.points,
          all: r.points,
          excluded: cleaned.kept.length > 0 ? cleaned.excluded.length : 0,
          container: r.container || null,
        };
      });

    if (kept.length === 0) return null;

    // One container for the match, from whoever named one. Local coordinates from two bodies are not
    // comparable, so a match spanning two of them is not a thing that can be drawn together - and in
    // practice the Core declares the container when it prepares the race, which is what makes them agree.
    const container = kept.find(r => r.container)?.container || null;

    // The window spans what arrived, not what is drawn: a sample excluded from the path still happened, and
    // the transport must be able to sit on the moment it was recorded at.
    let from = Infinity;
    let to = -Infinity;
    for (const racer of kept) {
      from = Math.min(from, racer.all[0].t);
      to = Math.max(to, racer.all[racer.all.length - 1].t);
    }
    return { racers: kept, from, to, container, excluded: kept.reduce((n, r) => n + r.excluded, 0) };
  }

  /**
   * Where everybody is at one instant, in the shape the live drawing already takes.
   *
   * Returned as the same `uuid -> { id, label, points, speedMps }` map a frame from the Core produces, so a
   * replay draws through exactly the code a live race does - markers, trails, the thickened recent trace and
   * the labels - rather than through a second implementation that would look right until it did not.
   *
   * A racer whose recording has not started yet, or has already ended, simply has no point at this instant
   * and is not in the map. That is the truth about the match and it is what the view should show.
   */
  function matchAt(match, atMs, { skipMisdecoded = true } = {}) {
    const tracks = new Map();
    if (!match || !Array.isArray(match.racers)) return tracks;

    const at = Number(atMs);
    if (!Number.isFinite(at)) return tracks;

    for (const racer of match.racers) {
      const points = skipMisdecoded ? racer.points : (racer.all || racer.points);
      if (points.length === 0 || points[0].t > at) continue;   // not flying yet at this instant

      // The last sample at or before the instant.
      let last = 0;
      while (last < points.length - 1 && points[last + 1].t <= at) last++;

      tracks.set(racer.uuid, {
        id: racer.uuid,
        label: racer.name,
        // Everything flown so far, not a window of it. This used to be cut to the trace length before it
        // was handed over, so the thin full line and the thick recent one were drawn from the same few
        // seconds and read as one stroke - the whole trace looked broken while the thickened one worked.
        // The thickening is `recentPoints` applied by the view, exactly as it is on a live track.
        points: points.slice(0, last + 1),
        speedMps: speedAt(points, last),
        container: racer.container || null,
      });
    }
    return tracks;
  }

  /**
   * What the view tells the panel about a recording somebody loaded.
   *
   * The page computes it because the arithmetic is already here and tested here; the panel displays it
   * because a side panel on a broadcast surface is a side panel on the stream. Re-deriving the fit and
   * the spike detector in C# would be a second answer to "how straight was that run".
   */
  function summarise({ run, set, stats, fit, rawStats, excluded, jumps, malformed, missing,
                       incomplete, liveTracks, camera } = {}) {
    const meta = (run && run.meta) || {};
    return {
      run: meta.run || null,
      zone: meta.zone || null,
      set: set || null,
      samples: stats ? stats.count : 0,
      durationS: stats ? stats.durationS : 0,
      rateHz: stats ? stats.rateHz : 0,
      lengthKm: stats ? stats.lengthKm : 0,
      gapS: stats ? stats.gapS : 0,
      fitRmsKm: fit ? fit.rmsKm : null,
      fitMaxKm: fit ? fit.maxKm : null,
      malformed: malformed || 0,
      missingSeries: missing || 0,
      incomplete: incomplete || 0,
      excluded: excluded || 0,
      jumps: jumps || 0,
      rawLengthKm: rawStats ? rawStats.lengthKm : null,
      liveTracks: liveTracks || 0,
      camera: camera || null,
    };
  }

  // --- which places a screen may name ---------------------------------------------------------------

  /**
   * The map's points a screen may name, draw and offer as a heading: everything but a hidden point. A point from
   * before `show` existed has none, and was drawn - so it still is. One function, because three things on the page
   * list points and a hidden place leaking into any one of them is the whole secret.
   */
  function shownPoints(map) {
    const points = map && Array.isArray(map.points) ? map.points : [];
    return points.filter(p => !p.show || String(p.show).toLowerCase() === 'always');
  }

  /**
   * What a racer is shown of the hidden points: their areas, and nothing else - no name and no point, so nothing
   * that draws one can say which place it stands in for or where in the circle it is.
   */
  function hiddenAreas(map) {
    const points = map && Array.isArray(map.points) ? map.points : [];
    return points
      .filter(p => String(p.show || '').toLowerCase() === 'hidden' && p.area &&
                   Array.isArray(p.area.centreKm) && p.area.centreKm.length === 3 && p.area.radiusKm > 0)
      .map(p => ({ centreKm: p.area.centreKm.slice(), radiusKm: p.area.radiusKm }));
  }

  /**
   * A circle on a sphere: `steps` points `radiusKm` over the ground from `centreKm`, lying on the sphere of
   * `sphereRadius` about `sphereCentre`. Over the ground rather than straight, because an area is somewhere a racer
   * drives; on a 30 km circle of a 295 km body the two differ by a few metres.
   */
  function areaOutline(centreKm, radiusKm, sphereCentre, sphereRadius, steps = 72) {
    const sub = (a, b) => [a[0] - b[0], a[1] - b[1], a[2] - b[2]];
    const len = v => Math.hypot(v[0], v[1], v[2]) || 1;
    const norm = v => { const l = len(v); return [v[0] / l, v[1] / l, v[2] / l]; };
    const cross = (a, b) => [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
    const c = norm(sub(centreKm, sphereCentre));
    // Any direction not along c will do to start the frame; the circle does not depend on which.
    const seed = Math.abs(c[2]) < 0.9 ? [0, 0, 1] : [1, 0, 0];
    const u = norm(cross(c, seed));
    const v = cross(c, u);
    const a = radiusKm / sphereRadius;
    const out = [];
    for (let i = 0; i < steps; i++) {
      const t = (2 * Math.PI * i) / steps;
      const k = Math.sin(a);
      out.push([0, 1, 2].map(j => sphereCentre[j] + sphereRadius *
        (c[j] * Math.cos(a) + (u[j] * Math.cos(t) + v[j] * Math.sin(t)) * k)));
    }
    return out;
  }

  // --- race state: a rally's course and its standing ------------------------------------------------------
  //
  // Two events feed it, and only an official's panel sends the first: `rally`, the event's definition - groups,
  // teams, the course as map point ids - and `standing`, where each team's tracked person was at the last progress
  // beat. The live view draws people; this draws teams, on the course, ranked. Everything here is a pure function of
  // those two messages and the map, so the ranking and the secret are decided where a test can see them.

  /**
   * The hidden places drawn exactly: marker, name and all - but only on a view that has the rally, which only an
   * official's panel sends. Without it this is empty and the page draws the area alone, as it always has: the one
   * question that decides whether a racer's screen shows the secret is answered here and nowhere else.
   */
  function exactHiddenPoints(map, rally) {
    if (!rally || typeof rally !== 'object') return [];
    const points = map && Array.isArray(map.points) ? map.points : [];
    return points.filter(p => String(p.show || '').toLowerCase() === 'hidden' && isPoint(p.localKm));
  }

  function isPoint(v) {
    return Array.isArray(v) && v.length === 3 && v.every(Number.isFinite);
  }

  /**
   * The course's places in course order - start, checkpoints, finish - as the map has them, and the ids the map does
   * not have. A course names points of the rally's map; a different map on screen, or a map not loaded yet, leaves
   * ids unresolved, and those are reported rather than silently joined round, because a course line that skips a
   * checkpoint is a different course.
   */
  function coursePoints(map, course) {
    const byId = new Map();
    for (const p of (map && Array.isArray(map.points) ? map.points : [])) {
      if (p && p.id !== undefined && isPoint(p.localKm)) byId.set(String(p.id), p);
    }
    const points = [], missing = [];
    for (const id of Array.isArray(course) ? course : []) {
      const found = byId.get(String(id));
      if (!found) { missing.push(String(id)); continue; }
      points.push({ id: String(found.id), name: found.name || String(found.id), localKm: found.localKm.slice(),
                    hidden: String(found.show || '').toLowerCase() === 'hidden' });
    }
    return { points, missing };
  }

  /**
   * One leg of the course: the great circle from `a` to `b` about `centre`, the height moving evenly from one end's
   * to the other's - the line the Core measures progress along. A step a degree at most, so a leg across a
   * hemisphere is a curve and not a chord through the planet. With no centre - a station, open space - the straight
   * segment.
   */
  function courseArc(a, b, centre, maxStepDeg = 1) {
    if (!centre) return [a.slice(), b.slice()];
    const ra = [a[0] - centre[0], a[1] - centre[1], a[2] - centre[2]];
    const rb = [b[0] - centre[0], b[1] - centre[1], b[2] - centre[2]];
    const la = Math.hypot(...ra), lb = Math.hypot(...rb);
    if (!(la > 0) || !(lb > 0)) return [a.slice(), b.slice()];
    const ua = ra.map(v => v / la), ub = rb.map(v => v / lb);
    const angle = Math.acos(Math.max(-1, Math.min(1, dot(ua, ub))));
    const steps = Math.max(1, Math.ceil(angle / (maxStepDeg * Math.PI / 180)));
    // Nearly the same direction, or exactly opposite: no unique circle, and the chord is what there is.
    if (angle < 1e-9 || Math.PI - angle < 1e-9) return [a.slice(), b.slice()];
    const s = Math.sin(angle);
    const out = [];
    for (let i = 0; i <= steps; i++) {
      const t = i / steps;
      const wa = Math.sin((1 - t) * angle) / s, wb = Math.sin(t * angle) / s;
      const r = la + (lb - la) * t;
      out.push([0, 1, 2].map(j => centre[j] + r * (ua[j] * wa + ub[j] * wb)));
    }
    return out;
  }

  /** The whole course as one polyline, leg after leg, without repeating the place two legs share. */
  function coursePath(points, centre, maxStepDeg = 1) {
    const out = [];
    for (let i = 1; i < points.length; i++) {
      const leg = courseArc(points[i - 1].localKm, points[i].localKm, centre, maxStepDeg);
      for (let k = i === 1 ? 0 : 1; k < leg.length; k++) out.push(leg[k]);
    }
    return out;
  }

  /**
   * What a place id is called on this screen. A shown place by its name; a hidden one by its name only where the
   * exact point is drawn too (an official's view), and as "hidden checkpoint" otherwise - the id of a secret place is
   * usually its name in other letters. An id the map does not have is shown as it is: it is not a secret of this map.
   */
  function placeName(map, id, exact) {
    if (id === null || id === undefined || id === '') return '';
    const point = (map && Array.isArray(map.points) ? map.points : []).find(p => p && String(p.id) === String(id));
    if (!point) return String(id);
    if (String(point.show || '').toLowerCase() === 'hidden' && !exact) return 'hidden checkpoint';
    return point.name || String(id);
  }

  /**
   * The rows of the STANDING table: one per team the standing names, furthest along the course first.
   *
   * <p>Names, divisions and groups come from the rally when there is one and the standing's own ids otherwise, so a
   * standing that arrives before the rally still lists every team. A team with no distance - no current position, or
   * no course - sorts after every team with one: "nothing known" is not "at the start". Ties by name, so two teams
   * level do not swap places on every beat.
   *
   * <p>`#` is the place in what is shown: filtered to a group, the leader of that group is 1.
   */
  function standingRows(standing, rally, { group = 'all', division = 'all' } = {}) {
    const teams = new Map();
    const rallyTeams = rally && Array.isArray(rally.teams) ? rally.teams : [];
    rallyTeams.forEach((t, i) => { if (t && t.teamId !== undefined) teams.set(String(t.teamId), { team: t, index: i }); });
    const groups = new Map();
    for (const g of rally && Array.isArray(rally.groups) ? rally.groups : []) {
      if (g && g.groupId !== undefined) groups.set(String(g.groupId), g);
    }

    const rows = [];
    const said = standing && Array.isArray(standing.teams) ? standing.teams : [];
    said.forEach((s, i) => {
      if (!s || s.teamId === undefined || s.teamId === null) return;
      const id = String(s.teamId);
      const known = teams.get(id);
      const team = known ? known.team : null;
      const groupId = s.groupId || (team && team.groupId) || '';
      const g = groups.get(String(groupId));
      const num = v => (typeof v === 'number' && Number.isFinite(v) ? v : null);
      rows.push({
        teamId: id,
        name: (team && team.name) || id,
        colourIndex: known ? known.index : rallyTeams.length + i,
        groupId: String(groupId),
        groupName: g ? (g.name || String(groupId)) : String(groupId),
        division: (team && team.division) || '',
        handle: s.handle || (team && team.tracked) || '',
        uuid: s.uuid || null,
        p: isPoint(s.p) ? s.p.slice() : null,
        distanceKm: num(s.distanceKm),
        offCourseKm: num(s.offCourseKm),
        lastPlace: s.lastPlace || '',
        status: String(s.status || (team && team.state) || ''),
      });
    });

    const shown = rows.filter(r => (group === 'all' || r.groupId === group) &&
                                   (division === 'all' || r.division === division));
    shown.sort((a, b) => {
      if (a.distanceKm === null && b.distanceKm !== null) return 1;
      if (b.distanceKm === null && a.distanceKm !== null) return -1;
      if (a.distanceKm !== b.distanceKm) return b.distanceKm - a.distanceKm;
      return a.name < b.name ? -1 : a.name > b.name ? 1 : 0;
    });
    shown.forEach((r, i) => { r.rank = i + 1; });
    return shown;
  }

  /**
   * What the two filters offer: the rally's groups in the rally's order, then any group the standing names that the
   * rally does not; and every division a listed team is in. Only what is present - a filter with nothing behind it
   * is a control that does nothing.
   */
  function standingChoices(standing, rally) {
    const rows = standingRows(standing, rally);
    const present = new Set(rows.map(r => r.groupId).filter(Boolean));
    const groups = [];
    for (const g of rally && Array.isArray(rally.groups) ? rally.groups : []) {
      if (g && present.has(String(g.groupId))) {
        groups.push({ id: String(g.groupId), name: g.name || String(g.groupId) });
        present.delete(String(g.groupId));
      }
    }
    for (const id of [...present].sort()) groups.push({ id, name: id });
    const divisions = [...new Set(rows.map(r => r.division).filter(Boolean))].sort();
    return { groups, divisions };
  }

  /** How a team's status reads: running is good, out of the race is bad, anything else is worth a look. */
  function statusTone(word) {
    const w = String(word || '').toLowerCase();
    if (!w) return '';
    if (w === 'running' || w === 'finished') return 'ok';
    if (w === 'dnf' || w === 'dsq' || w === 'retired' || w === 'out') return 'bad';
    return 'warn';
  }

  /** Out of the race: drawn greyed with a cross, never as a live marker. */
  function isOut(word) { return statusTone(word) === 'bad'; }

  /**
   * A team's colour: the presentation's team, matched on its id and then its name, and the palette otherwise. The
   * same precedence a racer's label uses for its team, so a team is one colour on both views.
   */
  function teamColour(presentation, teamId, teamName, fallbackIndex = 0) {
    const teams = (presentation && presentation.teams) || [];
    const found = teams.find(t => t && t.uuid !== undefined && String(t.uuid) === String(teamId))
               || teams.find(t => t && teamName && t.name === teamName)
               || null;
    return found && isColour(found.colour) ? found.colour : colourFor(fallbackIndex);
  }

  /**
   * The race-control race a rally group runs as, out of a Core state's races - which is what says whether that
   * server is counting down, running or over.
   *
   * <p>The Core names it `match-` + the match id, and the match id is `{raceId}-{groupId}` when that is a usable id
   * (letters, digits and '-', up to 48) and a digest of both otherwise. The digest cannot be worked out here, so a
   * rally with long ids has no session state on this page - null, and the pill is left out rather than guessed.
   */
  function rallyGroupRace(races, raceId, groupId) {
    if (!raceId || !groupId) return null;
    const plain = String(raceId) + '-' + String(groupId);
    if (plain.length > 48 || !/^[A-Za-z0-9-]+$/.test(plain)) return null;
    const wanted = ('match-' + plain).toLowerCase();
    for (const race of Array.isArray(races) ? races : []) {
      if (race && String(race.groupId || '').toLowerCase() === wanted) return race;
    }
    return null;
  }

  /** A race phase as words: CountingDown reads "Counting down". */
  function phaseWord(phase) {
    const text = String(phase || '').replace(/([a-z])([A-Z])/g, '$1 $2');
    return text ? text[0] + text.slice(1).toLowerCase() : '';
  }

  return {
    exactHiddenPoints, coursePoints, courseArc, coursePath, placeName, standingRows, standingChoices,
    statusTone, isOut, teamColour, rallyGroupRace, phaseWord,
    shownPoints, hiddenAreas, areaOutline,
    parseCsv, parseSample, flagNames, isUndeclared, series, bounds, pathStats, distance, spikes, clean,
    speeds, speedAt, formatSpeed, colourFor, TrackColours, makeTrack, boundsOfTracks, applyFrame,
    farFromTheMiddle, gradeTrack,
    viewBounds,
    fitLine, outliers, makeCamera, makeSegments, cameraFrame, focalPointAt, panBy, zoomAt, orbitAbout,
    formatDistance,
    cameraBasis, orbitAngles, rayHitsSphere, globeDrag, globeZoomAt, sphereFacing, viewHeightAt,
    rangeForViewHeight, zoomToSlider, sliderToZoom, zoomTicks, formatSpan, formatHeight,
    latLon, onSphere, surfaceGrid, bearing, keepAboveGround, northOnScreen, followYaw, followHeading, globeRoll,
    Shapes, markerPath, screenHeading, sphereWireframe, resolveStyle, isColour, bodyFor, recentPoints,
    readGlb, modelToLocal, modelLines, gridLines, boundaryLines,
    startPlayback, seekPlayback, advancePlayback, pathRuns, framedPoints,
    makeMatch, matchAt, matchClock, countdownText,
    summarise,
  };
})();

if (typeof module !== 'undefined' && module.exports) module.exports = RCV;
