/* grugschool runnable lab — the browser half of GrugSchool.Lab.
 *
 * This is a toy world, not Molina. It runs no VMM, no gate and no machine. It drives a deterministic switch over a
 * handful of frames, lets an oracle grade one promise, and shows a planted defect turning the gate RED. The hash here
 * is FNV-1a (32 bits), not the SHA-256 ledger the real tool writes; the page says so.
 *
 * The pure model is written out in lab-model.md beside this script, so a reader can audit both halves. On load the
 * page recomputes the engine's embedded expectations and shows GREEN only if the browser's figures still match them.
 * That check catches an edited script; it does not establish that the engine's derivation was right. Read the shipped
 * model and the saved output the page cites before trusting a GREEN.
 */
(() => {
  const $ = (s, r = document) => r.querySelector(s);
  const $$ = (s, r = document) => [...r.querySelectorAll(s)];

  const mix32 = (input) => {
    let h = input >>> 0;
    h = Math.imul(h ^ (h >>> 16), 0x7feb352d) >>> 0;
    h = Math.imul(h ^ (h >>> 15), 0x846ca68b) >>> 0;
    return (h ^ (h >>> 16)) >>> 0;
  };
  const seal = (text) => {
    let h = 0x811c9dc5 >>> 0;
    for (let i = 0; i < text.length; i++) h = Math.imul(h ^ text.charCodeAt(i), 0x01000193) >>> 0;
    return h.toString(16).padStart(8, '0');
  };
  const fate = (seed, frame, drop, delay) => {
    const h = mix32((seed ^ Math.imul(frame, 0x9e3779b1)) >>> 0);
    const draw = h % 100;
    return draw < drop ? 'X' : draw < drop + delay ? '~' : '.';
  };
  const traceOf = (s) => {
    let out = '';
    for (let frame = 0; frame < s.frames; frame++) out += fate(s.seed >>> 0, frame, s.dropPercent, s.delayPercent);
    return out;
  };
  const acksOf = (trace, withDefect) => {
    let out = '';
    for (const code of trace) out += code === '.' ? '.' : withDefect ? 'a' : '.';
    return out;
  };
  const badAcks = (trace, acks) => {
    let n = 0;
    for (let i = 0; i < trace.length; i++) if (acks[i] === 'a' && trace[i] !== '.') n++;
    return n;
  };
  const verdictOf = (bad) => (bad > 0 ? 'RED' : 'GREEN');
  const ledgerSeals = (s, trace, honest, defect) => {
    const first = seal(`${s.id}|${s.seed}|off|${trace}|${honest}|genesis`);
    const second = seal(`${s.id}|${s.seed}|on|${trace}|${defect}|${first}`);
    return [first, second];
  };
  const expectedFor = (s) => {
    const trace = traceOf(s);
    const honest = verdictOf(badAcks(trace, acksOf(trace, false)));
    const defect = verdictOf(badAcks(trace, acksOf(trace, true)));
    const [h, d] = ledgerSeals(s, trace, honest, defect);
    return { id: s.id, trace, honestVerdict: honest, defectVerdict: defect, honestSeal: h, defectSeal: d };
  };

  const configEl = $('#lab-config');
  const expectedEl = $('#lab-expected');
  if (!configEl || !expectedEl) return;
  const scenarios = JSON.parse(configEl.textContent);
  const expected = JSON.parse(expectedEl.textContent);

  // On-load self-check: the page's own code against the engine's derived table.
  const checks = expected.map((want) => {
    const scenario = scenarios.find((s) => s.id === want.id);
    const got = scenario && expectedFor(scenario);
    const match = got && got.trace === want.trace && got.honestVerdict === want.honestVerdict
      && got.defectVerdict === want.defectVerdict && got.honestSeal === want.honestSeal
      && got.defectSeal === want.defectSeal;
    return { id: want.id, match: !!match, got, want };
  });
  const self = $('#lab-selfcheck');
  if (self) {
    const ok = checks.every((c) => c.match);
    self.className = 'lab-selfcheck ' + (ok ? 'ok' : 'bad');
    self.textContent = ok
      ? 'self-check GREEN: the browser agrees with the engine table written into this page at build time.'
      : 'self-check RED: the browser disagrees with the engine table. ' + checks.filter((c) => !c.match).map((c) => c.id).join(', ');
  }

  const mount = $('#lab-scenario');
  const seedInput = $('#lab-seed');
  const dropInput = $('#lab-drop');
  const delayInput = $('#lab-delay');
  const defectInput = $('#lab-defect');
  const runBtn = $('#lab-run');
  const replayBtn = $('#lab-replay');
  const out = $('#lab-output');
  const ledgerOut = $('#lab-ledger');
  if (!mount || !seedInput || !dropInput || !delayInput || !defectInput || !runBtn || !out) return;

  let current = scenarios[0];
  let lastRun = null;

  const paintScenario = () => {
    mount.textContent = current.title;
    seedInput.value = String(current.seed);
    dropInput.value = String(current.dropPercent);
    delayInput.value = String(current.delayPercent);
    defectInput.checked = false;
    $('#lab-defect-name').textContent = current.defect;
  };

  const render = (withDefect) => {
    const s = {
      id: current.id,
      seed: parseInt(seedInput.value, 10) >>> 0,
      frames: current.frames,
      dropPercent: parseInt(dropInput.value, 10),
      delayPercent: parseInt(delayInput.value, 10),
      defect: current.defect
    };
    const trace = traceOf(s);
    const acks = acksOf(trace, withDefect);
    const bad = badAcks(trace, acks);
    const verdict = verdictOf(bad);
    const rows = trace.split('').map((code, i) => {
      const label = code === 'X' ? 'dropped' : code === '~' ? 'delayed' : 'delivered';
      const ack = acks[i] === 'a' ? 'acked' : 'silent';
      const broken = acks[i] === 'a' && code !== '.';
      return `<tr class="${broken ? 'broken' : ''}"><td>${i}</td><td>${label}</td><td>${ack}</td><td>${broken ? 'broken promise' : '—'}</td></tr>`;
    }).join('');
    out.innerHTML = `<table class="lab-trace"><thead><tr><th>frame</th><th>switch</th><th>client</th><th>oracle</th></tr></thead><tbody>${rows}</tbody></table>`
      + `<p class="lab-verdict ${verdict.toLowerCase()}">gate: <b>${verdict}</b> · ${bad} broken promise(s)</p>`;
    const [first, second] = ledgerSeals(s, trace, verdictOf(badAcks(trace, acksOf(trace, false))), verdictOf(badAcks(trace, acksOf(trace, true))));
    lastRun = { s, trace, bad, verdict, first, second };
    if (ledgerOut) ledgerOut.innerHTML = `<p><code>${s.id} seed ${s.seed} drop ${s.dropPercent}% delay ${s.delayPercent}% · ${trace}</code></p>`
      + `<p>seal (no defect): <code>${first}</code></p><p>seal (defect): <code>${second}</code> — chains from the first</p>`;
  };

  $$('#lab-tabs button').forEach((btn) => btn.addEventListener('click', () => {
    current = scenarios.find((s) => s.id === btn.dataset.id) || scenarios[0];
    paintScenario();
    out.innerHTML = '';
    if (ledgerOut) ledgerOut.innerHTML = '';
    lastRun = null;
    $$('#lab-tabs button').forEach((b) => b.classList.toggle('on', b === btn));
  }));
  runBtn.addEventListener('click', () => render(defectInput.checked));
  if (replayBtn) replayBtn.addEventListener('click', () => {
    if (!lastRun) { render(defectInput.checked); return; }
    const again = traceOf(lastRun.s);
    const same = again === lastRun.trace;
    const note = $('#lab-replay-note');
    if (note) {
      note.className = 'lab-replay ' + (same ? 'ok' : 'bad');
      note.textContent = same
        ? `replay of seed ${lastRun.s.seed}: identical trace and seal — the seed decides every draw.`
        : 'replay differed: the seed is not the only input.';
    }
    render(defectInput.checked);
  });

  paintScenario();
  if ($$('#lab-tabs button')[0]) $$('#lab-tabs button')[0].classList.add('on');

  // ── the recorded, low-level lab ─────────────────────────────────────────────────────────────────────────────────
  // Real numbers from a saved gate output. The same pure judgements as Lab.fs, recomputed here; a load-time
  // self-check compares them with the engine's expected table, so an edited script fails visibly.
  const measuredConfigEl = $('#lab-measured-config');
  const measuredExpectedEl = $('#lab-measured-expected');
  const measuredMount = $('#lab-measured');
  if (measuredConfigEl && measuredExpectedEl && measuredMount) {
    const measurements = JSON.parse(measuredConfigEl.textContent);
    const measuredExpected = JSON.parse(measuredExpectedEl.textContent);
    const closedForm = m => m.outer * (m.inner + 1);
    const countHolds = m => closedForm(m) === m.branches;
    const skidFits = m => m.skidMax <= m.margin;
    // One judge for the whole recorded half. A sabotage only chooses which clock the gate would trust and which figure
    // moves; failingCheck decides. No branch prints RED from the name of a button.
    const failingCheck = (clock, v) => {
      if (clock === 'instr' && v.drift !== 0) return 'instruction-count drift';
      // The shipped gate: msrExact * 2 < msrTotal (under half). 1000 tries, so 500 is the line.
      if (clock === 'msr' && v.msr * 2 < 1000) return 'KVM_SET_MSRS readback';
      if (!countHolds(v)) return 'closed-form branch count';
      if (!skidFits(v)) return 'COUNTREFUSED skid-overshoot';
      if (v.drift === 0) return 'instruction-count control';
      // The shipped gate: offExact * 100 < offTotal * 99 (under 99 percent).
      if (v.offset * 100 < 1000 * 99) return 'KVM_VCPU_TSC_OFFSET';
      if (!v.control) return 'the named control has no test';
      return '';
    };
    const judge = (m, sabotage) => {
      const v = Object.assign({}, m);
      let clock = 'branches';
      if (sabotage === 'instr') clock = 'instr';
      if (sabotage === 'msr') clock = 'msr';
      if (sabotage === 'margin') v.margin = Math.max(0, v.skidMax - 1);
      if (sabotage === 'defect') v.control = '';
      if (sabotage === 'unwatched') v.source = '';
      if (sabotage === 'offset') { clock = 'offset'; v.offset = 1; }
      const failed = failingCheck(clock, v);
      const result = { measurement: v };
      if (failed) {
        result.verdict = 'RED';
        result.check = sabotage === 'defect' ? m.control : failed;
      } else {
        result.verdict = 'GREEN';
        result.check = 'branch count, skid, control, TSC offset';
        if (sabotage === 'unwatched') {
          result.check = 'UNWATCHED: no check saw this defect';
          result.warning = 'green under a planted defect means the gate is broken, not the software';
        }
      }
      return result;
    };
    const judgeVerdict = (m, sabotage) => judge(m, sabotage).verdict;
    const measuredFor = m => ({
      id: m.id, closedForm: closedForm(m), countHolds: countHolds(m), skidFits: skidFits(m),
      clean: judgeVerdict(m, 'clean'), countInstructions: judgeVerdict(m, 'instr'),
      writeTscByMsr: judgeVerdict(m, 'msr'), shrinkMargin: judgeVerdict(m, 'margin'),
      plantNamedDefect: judgeVerdict(m, 'defect'), unwatchedDefect: judgeVerdict(m, 'unwatched'),
      unstableOffset: judgeVerdict(m, 'offset')
    });
    const measuredChecks = measuredExpected.map(want => {
      const m = measurements.find(x => x.id === want.id);
      const got = m && measuredFor(m);
      return !!got && got.closedForm === want.closedForm && got.countHolds === want.countHolds
        && got.skidFits === want.skidFits && got.clean === want.clean
        && got.countInstructions === want.countInstructions && got.writeTscByMsr === want.writeTscByMsr
        && got.shrinkMargin === want.shrinkMargin && got.plantNamedDefect === want.plantNamedDefect
        && got.unwatchedDefect === want.unwatchedDefect && got.unstableOffset === want.unstableOffset;
    });
    const measuredSelf = $('#lab-measured-selfcheck');
    if (measuredSelf) {
      const ok = measuredChecks.every(Boolean);
      measuredSelf.className = 'lab-selfcheck ' + (ok ? 'ok' : 'bad');
      measuredSelf.textContent = ok
        ? 'recorded measurement: self-check GREEN - the browser agrees with the engine table written at build time.'
        : 'recorded measurement: self-check RED - the browser disagrees with the engine table.';
    }
    let currentMeasurement = measurements[0];
    const tabsMount = $('#lab-measured-tabs');
    if (tabsMount) {
      tabsMount.innerHTML = measurements.map(m =>
        '<button type="button" data-id="' + m.id + '">' + m.title + '</button>').join('');
      $$('#lab-measured-tabs button').forEach(btn => btn.addEventListener('click', () => {
        currentMeasurement = measurements.find(m => m.id === btn.dataset.id) || measurements[0];
        $$('#lab-measured-tabs button').forEach(b => b.classList.toggle('on', b === btn));
        paintMeasured('clean');
      }));
      if ($$('#lab-measured-tabs button')[0]) $$('#lab-measured-tabs button')[0].classList.add('on');
    }
    const paintMeasured = (sabotage) => {
      const m = currentMeasurement;
      if (!m) return;
      const result = judge(m, sabotage);
      const v = result.measurement;
      const form = closedForm(v);
      const countLine = sabotage === 'instr'
        ? 'instruction counts drift by ' + v.drift + ' over the same run - they cannot be the clock'
        : 'conditional branches: ' + v.branches + ' - outer ' + v.outer + ' x (inner ' + v.inner + ' + 1) = ' + form;
      const marginFits = skidFits(v);
      // The clean path keeps time with KVM_VCPU_TSC_OFFSET. The MSR readback is only shown when the reader tries to
      // use it as the clock, so the clean view never displays a failing figure beside a green verdict.
      const clockLine = sabotage === 'msr'
        ? 'KVM_SET_MSRS readbacks held ' + v.msr + ' of 1000 - this clock does not hold'
        : sabotage === 'offset'
          ? 'KVM_VCPU_TSC_OFFSET readbacks held ' + v.offset + ' of 1000 - the clock the clean run uses no longer holds'
          : 'KVM_VCPU_TSC_OFFSET readbacks held ' + v.offset + ' of 1000 - this is the clock the clean run uses';
      const controlLine = sabotage === 'defect'
        ? 'the named control is removed, so there is no test to go red'
        : sabotage === 'unwatched'
          ? 'the evidence link is removed; no check in this gate looks at it'
          : 'clean copy: named control ' + v.control + ' passes';
      measuredMount.innerHTML = '<p>recorded in <a href="' + (v.source || 'none') + '">' + (v.source || 'no source named') + '</a></p>'
        + '<pre class="lab-measurement">' + countLine + '\nskid ' + v.skidMin + '-' + v.skidMax
        + ' against margin ' + v.margin + ': ' + (marginFits ? 'fits' : 'COUNTREFUSED skid-overshoot')
        + '\n' + clockLine + '\n' + controlLine + '</pre>'
        + '<p class="lab-verdict ' + result.verdict.toLowerCase() + '">gate: <b>' + result.verdict
        + '</b> - ' + sabotage + ' - check: ' + result.check + '</p>'
        + (result.warning ? '<p class="lab-warning">' + result.warning + '</p>' : '');
    };
    $$('#lab-measured-sabotage button').forEach(btn => btn.addEventListener('click', () => paintMeasured(btn.dataset.sabotage)));
    paintMeasured('clean');
  }

  // ── the property test ────────────────────────────────────────────────────────────────────────────────────────────
  // BigInt models the signed 64-bit multiply the real defect wrapped. The same rules are in PropertyLab in Lab.fs;
  // the expected table in the page is the engine's derivation and this recomputes it in the browser.
  const propertyExpectedEl = $('#lab-property-expected');
  const propertyMount = $('#lab-property');
  if (propertyExpectedEl && propertyMount) {
    const want = JSON.parse(propertyExpectedEl.textContent);
    const SCALE = 1000000n;
    const MAX = 9223372036854775807n;
    const buggy = a => BigInt.asIntN(64, a * SCALE);
    const saturating = a => (a > MAX / SCALE ? MAX : a * SCALE);
    const holds = (subject, a) => subject(a) >= 0n;
    const generate = (seed, count) => {
      const inputs = [];
      for (let i = 0; i < count; i++) inputs.push(BigInt(mix32((seed ^ Math.imul(i, 0x9e3779b1)) >>> 0)) * 10000n);
      return inputs;
    };
    const shrink = (subject, failing) => {
      let low = 1n, high = failing;
      while (low < high) {
        const mid = low + (high - low) / 2n;
        if (holds(subject, mid)) low = mid + 1n; else high = mid;
      }
      return low;
    };
    const run = (subject, seed, count) => {
      const inputs = generate(seed, count);
      const failing = inputs.find(a => !holds(subject, a));
      if (failing === undefined) return { tried: inputs.length, failing: 0n, shrunk: 0n, verdict: 'GREEN' };
      const smallest = shrink(subject, failing);
      return { tried: inputs.length, failing, shrunk: smallest, verdict: holds(subject, smallest) ? 'GREEN' : 'RED' };
    };
    const actual = run(buggy, 7, 64);
    const propertyCheck =
      Number(actual.tried) === want.tried && actual.failing === BigInt(want.failing)
      && actual.shrunk === BigInt(want.shrunk) && actual.verdict === want.verdict
      && buggy(actual.shrunk).toString() === want.buggy;
    const self = $('#lab-property-selfcheck');
    if (self) {
      self.className = 'lab-selfcheck ' + (propertyCheck ? 'ok' : 'bad');
      self.textContent = propertyCheck
        ? 'property self-check GREEN: the browser found the same counterexample and shrink as the engine table.'
        : 'property self-check RED: the browser disagrees with the engine table.';
    }
    let subject = buggy;
    const paint = () => {
      const r = run(subject, 7, 64);
      propertyMount.textContent =
        'inputs generated: ' + r.tried + '\n'
        + 'first counterexample: ' + r.failing.toString() + ' -> ' + subject(r.failing).toString() + '\n'
        + 'after shrinking: ' + r.shrunk.toString() + ' -> ' + subject(r.shrunk).toString() + ' (value at the shrunk input)\n'
        + 'verdict: ' + r.verdict + ' - ' + (subject === buggy ? 'the scaled wait wrapped negative' : 'the saturating fix holds');
    };
    $$('#lab-property-buttons button').forEach(btn => btn.addEventListener('click', () => {
      subject = btn.dataset.subject === 'fixed' ? saturating : buggy;
      $$('#lab-property-buttons button').forEach(b => b.classList.toggle('on', b === btn));
      paint();
    }));
    paint();
  }
})();
