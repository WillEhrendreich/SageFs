/* grug school: the script the study pages need, taken from the VADemo cave school's grug.js and cut to what this
   site's pages use. Nothing here reads the network except the two scripts the site itself generates (the search
   index and the quiz bank). A page without script still reads, and every question still has its answer behind
   "try first, then show answer". */
(() => {
  const $ = (s, r = document) => r.querySelector(s), $$ = (s, r = document) => [...r.querySelectorAll(s)];
  const esc = s => String(s).replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));
  const reEsc = s => s.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
  // Generated pages live at different depths (docs/, tools/, skills/). The generator writes the climb back to the
  // site root on <body>; search uses it for the index and for every result, so a reader finds the same thing from
  // a subdirectory page as from the front door.
  const ROOT = document.body.dataset.root || '';
  // A committed answer or an opened reveal ends the try that earned a "pick an option first" hint. One clear for
  // every path keeps the hint from sitting beside the feedback that already answered the question.
  const clearHints = host => {
    $$('.qa-prompt', host).forEach(h => { h.hidden = true; });
    const one = $('.qa-prompt', host); if (one) one.hidden = true;
  };
  const store = {
    get: (k, d) => { try { return JSON.parse(localStorage.getItem(k)) ?? d; } catch { return d; } },
    set: (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); } catch { /* private window: it just will not remember */ } },
  };

  // ── navigation: the sidebar is written once for the school, not copied into every page. The mount is replaced
  // before any listener is attached, so the buttons in the injected tree get their handlers below. ──
  const markCurrentNav = page => $$('nav a[data-page]').forEach(a => {
    if (a.dataset.page !== page) return;
    a.setAttribute('aria-current', 'page');
    const group = a.closest('details');
    if (group) group.setAttribute('open', '');
  });
  const sideMount = document.getElementById('side-mount');
  if (sideMount && window.GRUG_NAV) {
    sideMount.outerHTML = window.GRUG_NAV;
    markCurrentNav(document.body.dataset.page || '');
  }

  // ── the foot carries the previous and next links, written once for the school like the sidebar. Each page marks
  // its own mount with its name; this finds that name in the school's foot bytes and fills the mount. The index has
  // no mount, so it takes nothing from the list. ──
  const footMount = document.getElementById('next-mount');
  if (footMount && window.GRUG_FEET) {
    const hit = window.GRUG_FEET.find(p => p[0] === document.body.dataset.page);
    if (hit) footMount.innerHTML = hit[1];
  }

  // One voice ships now: the grug lesson is the page. The old toggle held the same lesson twice under two labels and
  // a persisted key, which meant a reader's choice on the front door silently changed every topic they visited. No
  // voice state is read or written any more; the page renders its lesson once and that is what the reader sees.

  // ── in-page grill: the answer and its reason are feedback on an attempt, not a free preview. The pop quiz
  // has its own guard. A grill question's reveal is gated by the prediction below, so the reader says what they
  // think before the canonical answer opens, the same rule a walk step follows.
  const guardReveal = q => {
    const det = $('.qa', q);
    if (!det) return;
    const hint = document.createElement('p');
    hint.className = 'qa-prompt'; hint.hidden = true;
    hint.textContent = 'pick an option or type an answer before you open this.';
    det.parentNode.insertBefore(hint, det);
    let tried = q.classList.contains('answered');
    const triedNow = () => { if (!tried) { tried = true; hint.hidden = true; } };
    $$('.opt', q).forEach(o => o.addEventListener('click', triedNow));
    const typed = $('.exact input', q);
    if (typed) typed.addEventListener('input', () => { if (typed.value.trim()) triedNow(); });
    const summary = $('summary', det);
    if (summary) summary.addEventListener('click', e => {
      if (tried) return;
      e.preventDefault(); hint.hidden = false;
    });
    det.addEventListener('toggle', () => { if (det.open && !tried) { det.open = false; hint.hidden = false; } });
  };

  // A walk prediction is a guess said before the answer opens. Typing a guess or saying "i said it" is the attempt;
  // the guess is stored beside the Leitner answers, so a reader can see what they said next to what grug said.
  const guardPrediction = (host, det, key) => {
    // The answer box holds the canonical answer in its first <p> and the explanation after it. Compare against
    // only that paragraph; reading the whole box glued the answer to the why paragraph in the learner's feedback.
    const answer = ($('.rec > p', det)?.textContent || $('.rec', det)?.textContent || '').trim();
    const input = document.createElement('input');
    input.type = 'text'; input.className = 'predict-input'; input.autocomplete = 'off';
    input.setAttribute('aria-label', 'your prediction'); input.placeholder = 'say your prediction';
    const commit = document.createElement('button');
    commit.type = 'button'; commit.className = 'pill-btn predict-commit'; commit.textContent = 'i said it';
    const hint = document.createElement('p');
    hint.className = 'qa-prompt'; hint.hidden = true;
    hint.textContent = 'say your prediction first, then open the answer.';
    // A walk step already sits in its own .predict frame, so the controls go straight in and keep their walk order.
    // Its only sibling is the .qa reveal, so anchor on that: without one the inserts would land after the answer
    // and a reader would meet "say it, then open" before the input. A grill question has no frame: give the controls
    // one and put it ahead of the options or the exact form, so a reader meets "say it first" before those controls.
    const before = $('.opts', host) || $('.exact', host) || $('.qa', host);
    if (host.classList.contains('predict')) {
      host.insertBefore(input, before); host.insertBefore(commit, before); host.insertBefore(hint, before);
    } else {
      const frame = document.createElement('div'); frame.className = 'predict';
      frame.append(input, commit, hint);
      host.insertBefore(frame, before);
    }
    let tried = false;
    const markTried = () => { tried = true; hint.hidden = true; det.dataset.predicted = 'true'; };
    const guess = () => input.value.trim();
    const rememberGuess = () => {
      const m = mem();
      m[key] = { ...(m[key] || {}), predict: guess(), answer, at: Date.now() };
      store.set('grug.q', m);
      const rec = $('.rec', det);
      if (rec && guess() && !$('.predict-compare', rec)) {
        const cmp = document.createElement('p'); cmp.className = 'predict-compare';
        cmp.textContent = 'you said: ' + guess() + '. grug said: ' + answer + '.';
        rec.append(cmp);
      }
    };
    // Restore a committed prediction after the theme reload so "you said / grug said" survives it.
    const saved = ((store.get('grug.q', {}) || {})[key] || {}).predict;
    if (saved) {
      input.value = saved; markTried();
      const rec = $('.rec', det);
      if (rec && !$('.predict-compare', rec)) {
        const cmp = document.createElement('p'); cmp.className = 'predict-compare';
        cmp.textContent = 'you said: ' + saved + '. grug said: ' + answer + '.';
        rec.append(cmp);
      }
    }
    input.addEventListener('input', () => { if (guess()) markTried(); });
    // A wrong try already sent the reader back to the prediction. Once they say it, open the answer and its reason;
    // a right try has no answer owed, so it keeps the same reveal a later tap earns.
    commit.addEventListener('click', () => {
      if (!guess()) { input.focus(); hint.hidden = false; return; }
      markTried(); rememberGuess();
      if (host.classList.contains('wrong')) { det.dataset.settled = 'true'; det.open = true; }
    });
    const summary = $('summary', det);
    if (summary) summary.addEventListener('click', e => {
      if (!tried) { e.preventDefault(); hint.hidden = false; }
    });
    det.addEventListener('toggle', () => {
      // A settled answer opens its reveal as feedback on a try. That opening is not an attempt to peek, so the
      // prediction gate must not slam it shut; the guard still holds for a hand-opened summary.
      if (det.open && !tried && !det.dataset.settled) { det.open = false; hint.hidden = false; return; }
      if (det.open) rememberGuess();
    });
  };
  // The store is shared by every page, so a page-local index would give the same slot to the first walk step on
  // five different walk pages. The page name from the body keeps each page's predictions apart.
  const walkKey = i => (document.body.dataset.page || '') + '/walk:' + i;
  $$('.walk .predict').forEach((host, i) => {
    const det = $('.qa', host); if (det) guardPrediction(host, det, walkKey(i));
  });
  // Every grill question gets the same gate. The guess lands under a question-scoped key beside the Leitner
  // record, so a prediction never overwrites what the answer runner remembers.
  $$('section.round .q').forEach(q => {
    const det = $('.qa', q);
    if (det) guardPrediction(q, det, q.dataset.q + '/predict');
  });

  // ── theme: night (the cave) or day. The head already applied the saved one before first paint. ──
  const root = document.documentElement;
  // The diagram painter is installed later, when a page has a mermaid fence. It repaints in place when the theme
  // changes, so a reader keeps their place; until then this is a no-op.
  let repaintDiagrams = () => {};
  // The toggle says where a click leads and carries the state a screen reader needs. Keep both in step with the
  // applied theme, both on load and on every click, so the words and the pressed state never drift apart.
  const applyTheme = t => {
    const day = t === 'day';
    root.dataset.theme = day ? 'day' : 'night';
    const button = $('#theme');
    if (button) {
      button.setAttribute('aria-pressed', day ? 'true' : 'false');
      button.setAttribute('aria-label', day ? 'switch to night theme' : 'switch to day theme');
    }
  };
  applyTheme(store.get('grug.theme', 'night'));
  $('#theme')?.addEventListener('click', () => {
    const t = root.dataset.theme === 'day' ? 'night' : 'day';
    store.set('grug.theme', t);
    applyTheme(t);
    // A drawn diagram carries the colours it was drawn with. Repaint it in place so the reader keeps their place,
    // their answer record and their walk. No page reload.
    repaintDiagrams();
  });

  // ── diagrams: a ```mermaid fence is rendered as `pre.mermaid`; each gets a figure, and Mermaid draws them ──
  // Mermaid is 3.5 MB, so it loads only on a page that has a diagram. An italic paragraph right after a diagram is
  // its caption.
  // A diagram wider than its box scrolls sideways. The cue is added and removed from the widths as they stand now:
  // mermaid draws after the page loads, the reader may resize the window, and the land diagram scrolls in its own
  // container. A box whose scrollWidth stays inside its clientWidth adds no cue. Past that gate, take the larger of
  // scrollWidth, the viewBox width and the drawn width: the drawing can be wider than the viewBox the stylesheet
  // starts from, and the box can overflow even when neither of those two measures does.
  const cueWideDiagrams = () => $$('figure.diagram').forEach(fig => {
    const boxes = $$('pre, .diagram-scroll', fig);
    if (!boxes.length) return;
    const cap = $('figcaption', fig);
    const cueText = cap && $('.scroll-cue-text', cap);
    const wide = boxes.some(box => {
      if (box.scrollWidth <= box.clientWidth) return false;
      const svg = $('svg', box);
      const viewBox = svg && svg.getAttribute && svg.getAttribute('viewBox');
      const drawn = viewBox ? parseFloat(String(viewBox).trim().split(/[\s,]+/)[2]) : NaN;
      const rendered = svg && svg.getBoundingClientRect ? svg.getBoundingClientRect().width : NaN;
      const widths = [box.scrollWidth, drawn, rendered].filter(Number.isFinite);
      return widths.length === 0 || Math.max(...widths) > box.clientWidth;
    });
    if (wide) {
      if (cap) {
        // A band map already carries the "not drawn" note as its caption. Add the cue inside that caption as a
        // styled span rather than making the figure a second, competing figcaption. A caption that is already the
        // cue needs no span of its own.
        if (!cap.classList.contains('scroll-cue') && !cueText) {
          const span = document.createElement('span');
          span.className = 'scroll-cue-text'; span.textContent = ' scroll sideways to see the whole diagram';
          cap.prepend(span);
        }
      } else {
        const fresh = document.createElement('figcaption');
        fresh.className = 'scroll-cue'; fresh.textContent = 'scroll sideways to see the whole diagram';
        fig.prepend(fresh);
      }
    } else if (cueText) {
      cueText.remove();
    } else if (cap && cap.classList.contains('scroll-cue')) {
      cap.remove();
    }
  });
  cueWideDiagrams();
  let resizeCue = null;
  window.addEventListener('resize', () => {
    if (resizeCue !== null) clearTimeout(resizeCue);
    resizeCue = setTimeout(() => { resizeCue = null; cueWideDiagrams(); }, 150);
  });
  const fences = $$('pre.mermaid');
  if (fences.length) {
    fences.forEach(pre => {
      // Keep the fence's own text. Mermaid replaces it with an SVG, so a theme repaint needs the source back.
      pre.dataset.mermaidSrc = pre.textContent;
      const fig = document.createElement('figure'); fig.className = 'diagram';
      const next = pre.nextElementSibling;
      pre.replaceWith(fig); fig.append(pre);
      if (next && next.tagName === 'P' && next.children.length === 1 && next.firstElementChild.tagName === 'EM' && next.textContent.trim() === next.firstElementChild.textContent.trim()) {
        // Keep the note's links and put it ahead of the drawing: on a phone the drawing scrolls sideways, and a
        // reader should meet the note before scrolling the whole width.
        const cap = document.createElement('figcaption'); cap.innerHTML = next.innerHTML.trim(); fig.prepend(cap); next.remove();
      }
    });
    const paint = () => {
      const css = n => getComputedStyle(root).getPropertyValue(n).trim();
      const day = root.dataset.theme === 'day';
      // Put each fence back to its source before another run: mermaid marks drawn fences and would skip them.
      fences.forEach(pre => {
        pre.removeAttribute('data-processed');
        pre.textContent = pre.dataset.mermaidSrc || '';
      });
      mermaid.initialize({
        startOnLoad: false, securityLevel: 'strict', theme: 'base', fontFamily: 'Public Sans, system-ui, sans-serif',
        useMaxWidth: false,
        themeVariables: {
          darkMode: !day, background: css('--cave-2'), primaryColor: css('--rock-2'), primaryTextColor: css('--bone'), primaryBorderColor: css('--ember'),
          lineColor: css('--bone-2'), secondaryColor: css('--rock'), tertiaryColor: css('--cave-2'), noteBkgColor: css('--rock'), noteTextColor: css('--bone'),
          noteBorderColor: css('--ember'), actorBkg: css('--rock-2'), actorBorder: css('--ember'), actorTextColor: css('--bone'), signalColor: css('--bone-2'),
          signalTextColor: css('--bone'), labelBoxBkgColor: css('--rock'), labelBoxBorderColor: css('--line'), labelTextColor: css('--bone'),
          loopTextColor: css('--bone'), activationBkgColor: css('--rock'), sequenceNumberColor: '#1a1208', edgeLabelBackground: css('--cave-2'),
          clusterBkg: css('--rock'), clusterBorder: css('--line'), titleColor: css('--bone'), nodeTextColor: css('--bone'),
        },
        flowchart: { curve: 'basis', htmlLabels: true, padding: 12, useMaxWidth: false }, sequence: { mirrorActors: false, wrap: true },
      });
      mermaid.run({ querySelector: '.mermaid' }).then(cueWideDiagrams).catch(e => console.warn('a diagram did not draw:', e));
    };
    repaintDiagrams = () => { if (typeof mermaid !== 'undefined') paint(); };
    const s = document.createElement('script'); s.src = 'mermaid.min.js';
    s.onload = paint;
    document.head.append(s);
  }

  // ── the sidebar folds away on a phone ──
  $('#menu')?.addEventListener('click', () => {
    const side = $('.side'), menu = $('#menu');
    const open = side?.classList.toggle('open') ?? false;
    menu?.setAttribute('aria-expanded', open ? 'true' : 'false');
  });

  // ── headings get anchors, and the page gets its "on this page" list ──
  const heads = $$('main h2, main h3');
  heads.forEach(h => {
    if (!h.id) h.id = (h.textContent || '').toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '').slice(0, 60);
    const a = document.createElement('a');
    a.className = 'anchor'; a.href = '#' + h.id; a.textContent = '#'; a.setAttribute('aria-label', 'link to this part');
    h.append(a);
  });
  // A runbook repeats its labels under every step. The TOC names the step or the heading above it so the repeated
  // links tell apart. The label is its own function so a test can read what a heading would get.
  const tocLabelOf = h => {
    let text = h.firstChild.textContent;
    if (['Do this', 'You should see', 'If it is red', 'Why'].includes((text || '').trim())) {
      let node = h.nextElementSibling, detail = '';
      while (node && !/^H[23]$/.test(node.tagName)) {
        const step = $('.step h4', node) || (node.matches('h4') ? node : null);
        if (step) { detail = (step.textContent || '').trim(); break; }
        node = node.nextElementSibling;
      }
      if (detail) text = text.trim() + ': ' + detail;
      else {
        let parent = h.previousElementSibling;
        while (parent && parent.tagName !== 'H2') parent = parent.previousElementSibling;
        const name = parent?.firstChild?.textContent?.trim();
        if (name) text = name + ' › ' + text.trim();
      }
    }
    return text;
  };
  const buildToc = (heads, toc) => {
    if (!toc || !heads.length) { $('.toc')?.remove(); $('.frame')?.classList.add('no-toc'); return; }
    heads.forEach(h => {
      const li = document.createElement('li'); li.className = h.tagName.toLowerCase();
      const a = document.createElement('a'); a.href = '#' + h.id;
      a.textContent = tocLabelOf(h);
      li.append(a); toc.append(li);
    });
    const links = $$('a', toc);
    const spy = new IntersectionObserver(
      es => es.forEach(e => { if (e.isIntersecting) links.forEach(l => l.classList.toggle('on', l.hash === '#' + e.target.id)); }),
      { rootMargin: '-10% 0px -80% 0px' });
    heads.forEach(h => spy.observe(h));
  };
  buildToc(heads, $('#toc-list'));

  // ── what this person has already learned ──
  const page = document.body.dataset.page;
  const done = new Set(store.get('grug.done', []));
  const paintDone = () => $$('.side nav a').forEach(a => a.classList.toggle('done', done.has(a.dataset.page)));
  paintDone();
  const mark = $('#mark-done');
  if (mark) {
    const paint = () => mark.textContent = done.has(page) ? '✓ grug knows this one (click to undo)' : 'grug knows this one now';
    paint();
    mark.addEventListener('click', () => {
      done.has(page) ? done.delete(page) : done.add(page);
      store.set('grug.done', [...done]); paint(); paintDone();
    });
  }
  $('#reset')?.addEventListener('click', () => {
    if (confirm('forget every answer and every tick? grug keeps your theme and where you walked.')) {
      // Only the answer record, the ticks and the rung they build. Theme and walk position belong to the reader.
      ['grug.q', 'grug.done', 'grug.rung'].forEach(k => localStorage.removeItem(k));
      location.reload();
    }
  });

  // ── questions: tap an option or type the answer, grug says right or wrong at once, and remembers ──
  // A Leitner ladder: a right answer moves the question one box up and away for longer, a wrong one drops it to
  // box 0 and due now. The ladder is the VADemo pop quiz's. A miss the reader opens again stays due now until a
  // fresh try gets it right, so the pop quiz brings it back while the reader is still here.
  const boxDays = [0, 1, 2, 4, 8, 16];
  const DAY = 86400000;
  const mem = () => store.get('grug.q', {});
  const retriedThisSession = new Set();
  const remember = (key, ok, level, retried = retriedThisSession.has(key), transfer = false) => {
    const m = mem(), now = Date.now(), prev = m[key] || { box: 0 };
    const box = ok && !retried ? Math.min(5, prev.box + 1) : 0;
    m[key] = { ...prev, box, due: now + boxDays[box] * DAY,
               last: ok ? (retried ? 'retry' : 'got') : 'missed', level, transfer, at: now };
    store.set('grug.q', m);
    // The mark is spent by a correct recall. The answer that learner just gave stays a retry, due now, so it is
    // brought back; the next correct recall in this same session can then stand as evidence of relearning.
    if (ok) retriedThisSession.delete(key);
  };

  // "try again" does not wipe the miss. It counts the retry as its own event and leaves the item in the relearn
  // queue. The answer given straight after seeing the key is stored as a retry, so it cannot stand as proof.
  const recordRetry = key => {
    const m = mem(), prev = m[key] || { box: 0 }, now = Date.now();
    m[key] = { ...prev, retries: (prev.retries || 0) + 1, last: 'retry', due: now, at: now };
    store.set('grug.q', m);
    retriedThisSession.add(key);
  };

  // A top rung needs transfer: a question that asks what a change does or whether a claim holds, rather than one
  // that asks for a single word. The renderer decides that from the prompt at build time and writes the flag on
  // the question itself: data-transfer on a grill question or a pop quiz card, and transfer on a bank item. The
  // page script carries no phrase list of its own, so a genuine counterfactual cannot be missed here after it was
  // recognised there.
  const transferOf = q => !!(q && q.dataset && q.dataset.transfer === 'true');

  // The exact judge, widened only where a reader cannot mean the difference: case, runs of whitespace, and the
  // spaces people put around a colon or a comma. "Started node 2 : second" matches "Started node 2: second".
  // This mirrors Quiz.normalizeAnswer, exposed on the seam as `normalized` and called by `same`. Only ASCII A-Z
  // folds to lower case; only space, tab, CR, LF, FF and VT count as whitespace; only `:.,;!?` lose their
  // surrounding space. Unicode letters and whitespace stay as written. Keep the two in step.
  const asciiLower = s => s.replace(/[A-Z]/g, c => String.fromCharCode(c.charCodeAt(0) + 32));
  const normalized = s =>
    asciiLower(String(s))
      .replace(/[ \t\r\n\f\v]+/g, ' ')
      .replace(/[ \t\r\n\f\v]*([:.,;!?])[ \t\r\n\f\v]*/g, '$1')
      .replace(/^[ \t\r\n\f\v]+|[ \t\r\n\f\v]+$/g, '');
  const same = (a, b) => normalized(a) === normalized(b);

  // Where the learner stands. One right answer at a high difficulty is only a hint. Two distinct questions right
  // at a rung and every rung below it prove the rung, and the top rung needs one transfer answer among the two.
  // An answer given after the key was shown is stored as a retry and cannot stand as proof. Until the rung is
  // proved the badge names what was demonstrated.
  const evidence = () => {
    const m = mem(), counts = { 1: 0, 2: 0, 3: 0, 4: 0, 5: 0, 6: 0 };
    const transfer = { 5: 0, 6: 0 };
    let highest = 0;
    for (const k in m) {
      const e = m[k];
      if (e && e.last === 'got' && e.level >= 1 && e.level <= 6) {
        counts[e.level] += 1;
        highest = Math.max(highest, e.level);
        if ((e.level === 5 || e.level === 6) && e.transfer) transfer[e.level] += 1;
      }
    }
    const at = counts[6] >= 2 ? 6 : counts[5] >= 2 ? 5 : 0;
    let rung = 0;
    for (let lvl = 1; lvl <= 6; lvl++) {
      if (counts[lvl] < 2) break;
      if (lvl === at && at >= 5 && transfer[at] < 1) break;
      rung = lvl;
    }
    // A miss after a rung was proved drops the count, but the rung was earned and stays on record. Keep the highest
    // rung ever proved in localStorage and name a key to re-answer, so the badge says what happened. The rung broke
    // at the first level whose count fell below two; point at a missed question on that level. Re-answering a missed
    // question on a higher rung would leave the broken level short and never earn the rung back.
    const held = store.get('grug.rung', 0) || 0;
    const proved = Math.max(held, rung);
    if (proved > held) store.set('grug.rung', proved);
    let reanswer = '';
    const missed = Object.keys(m).filter(k => {
      const e = m[k];
      return e && e.level >= 1 && e.level <= 6 && e.last !== 'got';
    });
    if (proved > rung) {
      let broken = 0;
      for (let lvl = 1; lvl <= proved; lvl++) if (counts[lvl] < 2) { broken = lvl; break; }
      const atBroken = missed.filter(k => m[k].level === broken);
      const ordered = (atBroken.length ? atBroken : missed)
        .sort((a, b) => (m[b].level - m[a].level) || a.localeCompare(b));
      reanswer = ordered[0] || '';
    }
    return { rung, highest, counts, transfer, at, proved, reanswer, missed };
  };
  // The title map ships once as quiz-titles.js, loaded from the page head. Read that first and fall back to the
  // quiz bank, which the pop quiz page does load. A badge used to repeat the whole map on every page.
  const titleMap = () => window.GRUG_TITLES || {};
  const quizTitleOf = id => {
    if (!id) return null;
    const found = titleMap()[id];
    if (found && found.title) return { title: found.title, level: found.level, transfer: !!found.transfer, id };
    const bank = window.GRUG_QUIZ;
    if (!bank) return null;
    const b = bank.find(q => q && q.id === id);
    return b ? { title: b.qtitle || b.title, level: b.level, transfer: !!b.transfer, id: b.id } : null;
  };
  // The first transfer question at a level that can still restore a held rung: a missed one first, then any
  // unanswered one from the build-time map or the pop-quiz bank. Never name a recall question as a transfer one.
  // Every answer carries the question's key, so the hint can link straight to it rather than make a reader hunt.
  const transferQuestionAt = (level, missed) => {
    const missedTransfer = (missed || []).find(k => {
      const b = quizTitleOf(k);
      return b && b.level === level && b.transfer;
    });
    if (missedTransfer) return quizTitleOf(missedTransfer);
    const titles = titleMap();
    const found = Object.keys(titles).find(k => titles[k].transfer && titles[k].level === level);
    if (found) return { title: titles[found].title, level, id: found };
    const bank = window.GRUG_QUIZ;
    if (bank) {
      const b = bank.find(q => q && q.transfer && q.level === level);
      if (b) return { title: b.qtitle || b.title, level, id: b.id };
    }
    return null;
  };
  // A key is "slug/questionId", and the renderer names each question's anchor by its id on the slug's page. A hint
  // with such a key becomes a link; a hint the renderer could not key stays plain text.
  const keyOfHref = key => {
    if (!key) return null;
    const at = key.indexOf('/');
    return at < 0 ? null : key.slice(0, at) + '.html#' + key.slice(at + 1);
  };
  // The keyed question behind the hint the badge is about to show, using the same branches as rungLabel.
  const rungHintLink = ev => {
    const { rung, counts, transfer, proved, reanswer, missed } = ev;
    if (proved <= rung) {
      // The non-held transfer nudge still needs a target: a learner with two right answers at a top rung but no
      // transfer answer is told to find one, so name the question and link to it.
      const at = ev.at;
      if (at >= 5 && transfer[at] < 1 && counts[at] >= 2) {
        const q = transferQuestionAt(at, missed);
        const href = q && q.id ? keyOfHref(q.id) : null;
        return href ? { href, title: q.title } : null;
      }
      return null;
    }
    let q = null;
    if (proved >= 5 && transfer[proved] < 1 && counts[proved] >= 2) q = transferQuestionAt(proved, missed);
    else if (reanswer) q = quizTitleOf(reanswer);
    if (!q || !q.id) return null;
    const href = keyOfHref(q.id);
    return href ? { href, title: q.title } : null;
  };
  const rungLabel = (rung, highest, counts, at, transfer, proved = rung, reanswer = '', missed = []) => {
    if (proved > rung) {
      // A held top rung can break on transfer alone: two right answers still stand at the proved level, with no
      // predict-the-effect answer among them. Name that gap first, before a message that sends the reader back to
      // lower rungs which are still proved.
      if (proved >= 5 && transfer[proved] < 1 && counts[proved] >= 2) {
        const question = transferQuestionAt(proved, missed);
        return question
          ? `you reached rung ${proved}; answer "${question.title}" (level ${proved}), a predict-the-effect question, to hold it.`
          : `you reached rung ${proved}; answer one of the predict-the-effect questions to hold it.`;
      }
      if (!reanswer) return `you reached rung ${proved}; get two right at each rung below to hold it`;
      const b = quizTitleOf(reanswer);
      return b
        ? `you reached rung ${proved}; re-answer "${b.title}" (level ${b.level}) to hold it`
        : `you reached rung ${proved}; re-answer ${reanswer} to hold it`;
    }
    if (rung > 0 && rung === at) {
      const rungs = rung === 1 ? '1' : `1-${rung}`;
      const proof = transfer[at] > 0
        ? `, including ${transfer[at] === 1 ? 'a' : transfer[at]} predict-the-effect answer${transfer[at] === 1 ? '' : 's'} at ${at}`
        : '';
      return `rung ${rung} earned: two right at rungs ${rungs}${proof}`;
    }
    // The transfer nudge only holds when every lower rung already has two right. The award loop stops at a lower
    // gap, where no transfer answer can claim this rung.
    let lowerProved = true;
    for (let lvl = 1; lvl < at; lvl++) if (counts[lvl] < 2) { lowerProved = false; break; }
    if (at >= 5 && transfer[at] < 1 && rung >= at - 1 && lowerProved) {
      const question = transferQuestionAt(at, missed);
      return question
        ? `two level-${at} answers right. answer "${question.title}" (level ${at}), a predict-the-effect question, to claim rung ${at}.`
        : `two level-${at} answers right. answer one of the predict-the-effect questions to claim rung ${at}.`;
    }
    if (rung > 0 && rung < at)
      return `you stand on rung ${rung} of 6. two level-${at} answers right; get two right at each rung below to claim ${at}.`;
    return highest > 0
      ? `highest level answered correctly: ${highest}. get two right at that level and the ones below to claim a rung.`
      : 'no rung proved yet. answer a question and grug will place you on the ladder.';
  };
  const rungOf = () => evidence().rung;
  const paintRung = () => {
    const ev = evidence();
    const { rung, highest, counts, at, transfer, proved, reanswer, missed } = ev;
    const text = rungLabel(rung, highest, counts, at, transfer, proved, reanswer, missed);
    const link = rungHintLink(ev);
    $$('[data-rung]').forEach(el => {
      el.dataset.level = String(rung);
      if (link) {
        // Wrap the name the hint already prints, so the words stay and only the link is new. Escape the plain
        // stretches because they reach the page as markup; a hint with no key stays text and needs no escaping.
        const needle = '"' + link.title + '"';
        const where = text.indexOf(needle);
        if (where >= 0) {
          el.innerHTML = esc(text.slice(0, where)) + '"<a href="' + esc(link.href) + '">' + esc(link.title) + '</a>"' + esc(text.slice(where + needle.length));
          return;
        }
      }
      el.textContent = text;
    });
  };
  paintRung();
  window.addEventListener('grug-answered', paintRung);

  const paintScore = () => $$('section.round[data-topic]').forEach(sec => {
    const m = mem(), qs = $$('.q', sec), got = qs.filter(q => m[q.dataset.q]?.last === 'got').length;
    const el = $('.grill-score', sec);
    if (el) el.textContent = got === qs.length ? `grug proud. junior know all ${qs.length}.` : `grug know ${got} of ${qs.length} so far.`;
  });

  const settle = (q, ok, shown) => {
    q.classList.toggle('right', ok); q.classList.toggle('wrong', !ok); q.classList.add('answered');
    // The answer is committed here. Clear the try hint now, on the pop quiz and the grill alike; the gated branch
    // below puts the prediction hint back only while the reader still owes a guess.
    clearHints(q);
    const fb = $('.fb', q); fb.hidden = false;
    // A prediction-gated question keeps its answer shut until the reader says a guess. Tapping an option without
    // one is still a try, but printing the answer here would give the guess away and make the later comparison
    // meaningless. Point back to the prediction instead. The pop quiz has no gate: there a try may show the answer.
    const det = $('details.qa', q);
    const gated = !!$('.predict', q);
    const predicted = !!(det && det.dataset.predicted === 'true');
    fb.innerHTML =
      ok ? '<b>right.</b> grug nod.'
      : gated ? (predicted
          ? `<b>wrong.</b> answer is <b>${esc(shown)}</b>. grug ask again later.`
          : '<b>wrong.</b> say your prediction to see the answer and why.')
      : (() => {
          // The pop quiz has no prediction gate. A first miss earns another try, not the answer; naming it on the
          // first click turns recall into copying. The grill's gated path above keeps its committed-try feedback.
          const misses = Number(q.dataset.misses || '0') + 1;
          q.dataset.misses = String(misses);
          return misses >= 2
            ? `<b>wrong.</b> answer is <b>${esc(shown)}</b>. grug ask again later.`
            : '<b>wrong.</b> think again. grug ask again later.';
        })();
    const live = $('.sr-only', q); if (live) live.textContent = fb.textContent;
    $$('.opt', q).forEach(b => { b.disabled = true; });
    const input = $('.exact input', q); if (input) input.disabled = true;
    const btn = $('.exact button', q); if (btn) btn.disabled = true;
    const again = document.createElement('button');
    again.type = 'button'; again.className = 'pill-btn again'; again.textContent = 'try again';
    again.addEventListener('click', () => {
      recordRetry(q.dataset.q);
      q.classList.remove('right', 'wrong', 'answered'); fb.hidden = true; again.remove();
      // The "say a prediction first" hint belongs to the try that earned it. A fresh try clears it, or the page
      // shows two contradictory messages: the answer feedback and a stale "pick an option first".
      clearHints(q);
      $$('.opt', q).forEach(b => { b.disabled = false; b.classList.remove('is-right', 'is-wrong'); });
      if (input) { input.disabled = false; input.value = ''; input.focus(); }
      if (btn) btn.disabled = false;
    });
    fb.append(' ', again);
    // A gated answer opens its reveal only after a prediction was said. Tapping an option without one still records
    // the try and shows the feedback, but the canonical answer stays shut and the hint points back to the prediction.
    // The pop quiz has no gate, so an answer there settles the card and clears the guard for good.
    if (det) {
      const pending = $('.qa-prompt', q);
      if (predicted || !gated) {
        det.dataset.settled = 'true';
        if (predicted) det.open = true;
        if (pending) pending.hidden = true;
      }
      else { if (pending) pending.hidden = false; }
      again.addEventListener('click', () => { det.open = false; });
    }
    remember(q.dataset.q, ok, +q.dataset.level || 1, retriedThisSession.has(q.dataset.q), transferOf(q));
    paintScore(); window.dispatchEvent(new Event('grug-answered'));
  };

  const shownFor = q => q.dataset.kind === 'choice'
    ? `${q.dataset.answer}. ${$$('.opt', q)[+q.dataset.answer - 1]?.textContent ?? ''}`
    : q.dataset.answer;

  document.addEventListener('click', e => {
    const b = e.target.closest('.q .opt'); if (!b || b.disabled) return;
    const q = b.closest('.q'), ok = b.dataset.i === q.dataset.answer;
    const det = $('.qa', q), predicted = !!(det && det.dataset.predicted === 'true');
    b.classList.add(ok ? 'is-right' : 'is-wrong');
    // A wrong try shows the right option only after the reader has said a prediction. Painting it green before that
    // gives away the answer the guess was meant to test, and the feedback has to send the reader back to the guess.
    if (!ok && predicted) $$('.opt', q)[+q.dataset.answer - 1]?.classList.add('is-right');
    settle(q, ok, shownFor(q));
  });
  document.addEventListener('submit', e => {
    const f = e.target.closest('.q .exact'); if (!f) return;
    e.preventDefault();
    const q = f.closest('.q'), given = $('input', f).value;
    if (!given.trim()) return;
    settle(q, same(given, q.dataset.answer), shownFor(q));
  });
  paintScore();
  // The same reload also wipes per-question feedback. The outcome already sits in the shared store, so paint it
  // back onto each answered question without recording another attempt or moving it in the Leitner boxes.
  $$('section.round .q').forEach(q => {
    const rec = mem()[q.dataset.q];
    if (!rec || !['got', 'missed', 'retry'].includes(rec.last)) return;
    const ok = rec.last === 'got';
    q.classList.add('answered');
    q.classList.toggle('right', ok); q.classList.toggle('wrong', !ok);
    const fb = $('.fb', q);
    if (fb) { fb.hidden = false; fb.innerHTML = ok ? '<b>right.</b> grug nod.' : `<b>wrong.</b> answer is <b>${esc(shownFor(q))}</b>. grug ask again later.`; }
    $$('.opt', q).forEach(b => { b.disabled = true; });
    const input = $('.exact input', q); if (input) input.disabled = true;
    const btn = $('.exact button', q); if (btn) btn.disabled = true;
    const det = $('details.qa', q); if (det) { det.dataset.settled = 'true'; det.open = true; }
    clearHints(q);
  });

  // ── walkthroughs: one step at a time, predict first, then open the answer ──
  // A theme toggle on a page with a diagram reloads it so the drawing can take the new colours. Keep the step and
  // the set of steps seen in the shared store, keyed by page and walk, so a reload lands the reader back here.
  const walkStateKey = wi => (document.body.dataset.page || '') + '/walk-state:' + wi;
  // One read of the store, so a reload lands on the same step and with the same set of steps seen as before it.
  const savedWalkOf = (key, count) => {
    const saved = (store.get('grug.walk', {}))[key];
    const at = saved && Number.isInteger(saved.at) ? Math.max(0, Math.min(count - 1, saved.at)) : 0;
    const seen = new Set(saved && Array.isArray(saved.seen) ? saved.seen : [0]);
    seen.add(at);
    return { at, seen: [...seen] };
  };
  $$('.walk').forEach((w, wi) => {
    const steps = $$(':scope > .step', w); if (!steps.length) return;
    w.classList.add('js');
    const key = walkStateKey(wi), restored = savedWalkOf(key, steps.length);
    let at = restored.at; const seen = new Set(restored.seen);
    const saveWalk = () => store.set('grug.walk', { ...(store.get('grug.walk', {})), [key]: { at, seen: [...seen] } });
    const bar = document.createElement('div'); bar.className = 'bar';
    bar.innerHTML = '<b></b><span class="dots"></span>';
    const foot = document.createElement('div'); foot.className = 'foot';
    foot.innerHTML = '<button class="pill-btn prev" type="button">‹ back</button><span class="meter"></span><button class="pill-btn next-step" type="button">next ›</button>';
    w.prepend(bar); w.append(foot);
    const dots = $('.dots', bar);
    steps.forEach((s, i) => {
      const d = document.createElement('button'); d.type = 'button'; d.title = 'step ' + (i + 1);
      d.setAttribute('aria-label', 'go to step ' + (i + 1)); d.addEventListener('click', () => go(i)); dots.append(d);
    });
    const go = i => {
      at = Math.max(0, Math.min(steps.length - 1, i)); seen.add(at);
      steps.forEach((s, k) => s.classList.toggle('here', k === at));
      [...dots.children].forEach((d, k) => {
        d.classList.toggle('here', k === at); d.classList.toggle('seen', seen.has(k) && k !== at);
        if (k === at) d.setAttribute('aria-current', 'step'); else d.removeAttribute('aria-current');
      });
      $('b', bar).textContent = w.dataset.title || 'walk through it, say your guess before you open';
      $('.meter', foot).setAttribute('aria-live', 'polite');
      $('.meter', foot).textContent = `step ${at + 1} of ${steps.length}`;
      $('.prev', foot).disabled = at === 0; $('.next-step', foot).disabled = at === steps.length - 1;
      saveWalk();
    };
    $('.prev', foot).addEventListener('click', () => go(at - 1));
    $('.next-step', foot).addEventListener('click', () => go(at + 1));
    w.tabIndex = 0;
    w.addEventListener('keydown', e => {
      if (e.target.closest('input,textarea,summary')) return;
      if (e.key === 'ArrowRight') { go(at + 1); e.preventDefault(); }
      if (e.key === 'ArrowLeft') { go(at - 1); e.preventDefault(); }
    });
    go(at);
  });

  // ── the pop quiz page: every question from every topic, the missed ones back sooner ──
  let quizFns = null;
  const pop = $('#pop');
  if (pop && window.GRUG_QUIZ) {
    // The static preview note only describes the no-script cards. Once the bank takes over, those cards are gone, so
    // the note must go with them rather than claiming a preview the reader can no longer see.
    const previewNote = $('.pop-preview-note');
    if (previewNote) previewNote.hidden = true;
    const bank = window.GRUG_QUIZ, topics = [...new Map(bank.map(b => [b.topic, b.title]))];
    const levels = [...new Set(bank.map(b => b.level))].sort((a, b) => a - b);
    pop.innerHTML = `<p class="rung" data-rung></p><div class="stats"></div><div class="controls">
      <label>from <select id="pq-topic"><option value="">every topic</option>${topics.map(([s, t]) => `<option value="${esc(s)}">${esc(t)}</option>`).join('')}</select></label>
      <label>at <select id="pq-level"><option value="">every level</option>${levels.map(l => `<option value="${l}">level ${l}</option>`).join('')}</select></label>
      <label>show <select id="pq-mode"><option value="due">what is due or new</option><option value="missed">only what I missed</option><option value="any">anything at all</option></select></label>
      <button class="pill-btn" id="pq-next" type="button">next question</button></div><div class="card-q" id="pq-card"></div>`;
    const card = $('#pq-card');
    const pick = () => {
      const m = mem(), now = Date.now(), t = $('#pq-topic').value, lvl = $('#pq-level').value, mode = $('#pq-mode').value;
      let pool = bank.filter(b => (!t || b.topic === t) && (!lvl || b.level === +lvl));
      if (mode === 'due') pool = pool.filter(b => !m[b.id] || m[b.id].due <= now);
      if (mode === 'missed') pool = pool.filter(b => m[b.id] && m[b.id].last !== 'got');
      if (!pool.length) return null;
      // new and missed ones first, then a little shuffling so it is never the same order. A retry is a miss the
      // reader has not recalled yet, so it keeps its place at the front of the relearn queue.
      const w = b => { const s = m[b.id]; return (s ? (s.last === 'missed' || s.last === 'retry' ? 3 : 0.5) : 2.5) + Math.random() * 2 + (7 - b.level) * 0.15; };
      return pool.sort((a, b) => w(b) - w(a))[0];
    };
    const stats = () => {
      const m = mem(), now = Date.now();
      const seen = bank.filter(b => m[b.id]).length, got = bank.filter(b => m[b.id]?.last === 'got').length, due = bank.filter(b => !m[b.id] || m[b.id].due <= now).length;
      $('.stats', pop).innerHTML = `<div class="stat"><b>${bank.length}</b>${bank.length === 1 ? 'question' : 'questions'} in the cave</div><div class="stat"><b>${seen}</b>asked so far</div><div class="stat"><b>${got}</b>last time: right</div><div class="stat"><b>${due}</b>due or new now</div>`;
    };
    const input = b => b.kind === 'choice'
      ? `<ol class="opts">${b.options.map((o, i) => `<li><button type="button" class="opt" data-i="${i + 1}">${esc(o)}</button></li>`).join('')}</ol>`
      : `<form class="exact"><input type="text" autocomplete="off" autocapitalize="off" spellcheck="false" aria-label="your answer" placeholder="your answer"><button type="submit" class="pill-btn">check</button></form>`;
    const show = () => {
      stats(); const b = pick();
      if (!b) { card.innerHTML = '<p><b>nothing is due.</b> grug is proud. change "show" to "anything at all" to keep going, or come back tomorrow.</p>'; return; }
      card.innerHTML = `<div class="q" data-q="${esc(b.id)}" data-level="${b.level}" data-kind="${b.kind}" data-answer="${esc(b.answer)}" data-transfer="${b.transfer ? 'true' : 'false'}">
        <div class="qt"><span class="tag lv ${b.colour}">level ${b.level} of 6</span> ${esc(b.prompt)}</div>${input(b)}<div class="fb" hidden></div>
        <p class="qa-prompt" hidden>pick an option or type an answer first. grug wants to see a try.</p>
        <details class="qa"><summary>try first, then show answer</summary><div class="rec"><p>${esc(b.shown)}</p>${b.why || ''}</div></details></div>
        <p class="meta">from <a href="${esc(b.topic)}.html#grill">${esc(b.title)}</a></p>`;
      // The canonical answer stays shut until the learner has tried. Typing a letter or tapping an option opens
      // it; a reader with no script still gets the native details the markup carries.
      const det = $('.qa', card), hint = $('.qa-prompt', card);
      let tried = false;
      const triedNow = () => { if (!tried) { tried = true; clearHints(card); } };
      $$('.opt', card).forEach(o => o.addEventListener('click', triedNow));
      const typed = $('.exact input', card);
      if (typed) typed.addEventListener('input', () => { if (typed.value.trim()) triedNow(); });
      $('summary', det).addEventListener('click', e => {
        if (tried) { clearHints(card); return; }
        e.preventDefault();
        hint.hidden = false;
      });
      det.addEventListener('toggle', () => {
        // An open reveal is a committed try. Clear the guard before the gate check, so a late toggle cannot leave
        // "pick an option first" printed under an answer the reader already gave. A settled card keeps its answer
        // open even when the option's own listener did not run, as when the answer came from the shared grill path.
        if (det.open) clearHints(card);
        if (det.open && !tried && det.dataset.settled !== 'true') { det.open = false; hint.hidden = false; }
      });
    };
    ['pq-topic', 'pq-level', 'pq-mode'].forEach(id => $('#' + id).addEventListener('change', show));
    $('#pq-next').addEventListener('click', show);
    window.addEventListener('grug-answered', stats);
    quizFns = { levels, pick, show, stats };
    show(); paintRung();
  }

  // ── search every topic: the index loads the first time the box is used ──
  // The same tier rule the index oracle reads in F#. Words are letters and digits; case and punctuation never decide
  // a match. Tier 0 names the heading, tier 1 the whole phrase, tier 2 every word, tier 3 any one word.
  const searchNorm = s => String(s || '').toLowerCase().replace(/[^\p{L}\p{N}]+/gu, ' ').trim();
  const searchTerms = q => searchNorm(q).split(' ').filter(Boolean);
  const searchTierOf = (terms, heading, title, text) => {
    const phrase = terms.join(' ');
    if (!phrase) return -1;
    const head = searchNorm(heading), ttl = searchNorm(title);
    const hay = searchNorm(text) + ' ' + head + ' ' + ttl;
    if (head === phrase || ttl === phrase) return 0;
    if (hay.includes(phrase)) return 1;
    if (terms.every(w => hay.includes(w))) return 2;
    if (terms.some(w => hay.includes(w))) return 3;
    return -1;
  };
  const searchTierName = t => ({ 0: 'exact heading', 1: 'phrase in text', 2: 'all words', 3: 'any word' })[t] || 'none';

  // ── the resources page: the rows are already in the document, so the box only hides what does not match ──
  const filterResources = () => {
    const input = $('[data-resource-filter]');
    if (!input) return;
    const terms = searchTerms(input.value), rows = $$('[data-resource-row]');
    let shown = 0;
    for (const row of rows) {
      const text = searchNorm(row.textContent);
      const hit = terms.length === 0 || terms.every(w => text.includes(w));
      row.hidden = !hit;
      if (hit) shown += 1;
    }
    const count = $('[data-resource-count]');
    if (count) count.textContent = shown + ' of ' + rows.length + ' resource(s) shown';
    const none = $('[data-resource-none]');
    if (none) none.hidden = shown > 0;
  };
  const resourceBox = $('[data-resource-filter]');
  if (resourceBox) resourceBox.addEventListener('input', filterResources);

  const box = $('#q'), out = $('#results');
  if (box && out) {
    let at = -1, loading = null, kind = 'all', indexFailed = false;
    const closeSearch = () => { out.hidden = true; box.setAttribute('aria-expanded', 'false'); box.removeAttribute('aria-activedescendant'); };
    const openSearch = () => box.setAttribute('aria-expanded', 'true');
    // The index ranks teaching pages ahead of generated chapters; this keeps that rule when the word score ties.
    const rank = k => ({ topic: 0, doc: 1, page: 2, chapter: 3 })[k] ?? 2;
    const load = () => loading ??= new Promise(ok => {
      if (window.GRUG_INDEX) return ok();
      const s = document.createElement('script'); s.src = ROOT + 'search-index.js'; s.onload = ok;
      s.onerror = () => { indexFailed = true; ok(); }; document.head.append(s);
    });
    const run = () => {
      const terms = searchTerms(box.value);
      out.replaceChildren(); at = -1; box.removeAttribute('aria-activedescendant');
      if (!terms.length) { closeSearch(); return; }
      if (!window.GRUG_INDEX) {
        // A failed index gets a sentence and a way out. Closing the panel silently taught readers that search is dead.
        if (indexFailed) {
          out.replaceChildren();
          const li = document.createElement('li'), back = document.createElement('a');
          li.className = 'hit-error'; back.href = ROOT + 'index.html'; back.textContent = 'the school entrance';
          li.append('grug cannot load search here. Try ', back, '.'); out.append(li); out.hidden = false; openSearch();
        } else closeSearch();
        return;
      }
      const hits = [], seen = new Set();
      for (const e of window.GRUG_INDEX) for (const sec of e.sec) {
        if (kind !== 'all' && e.k !== kind) continue;
        // One fragment has one row in the results, even when a doc repeats the same words under another id.
        const key = e.s + '|' + searchNorm(sec.x);
        if (seen.has(key)) continue;
        seen.add(key);
        const tier = searchTierOf(terms, sec.h, e.t, sec.x);
        if (tier < 0) continue;
        const hay = searchNorm(sec.x + ' ' + sec.h + ' ' + e.t);
        const head = searchNorm(sec.h + ' ' + e.t);
        hits.push({ e, sec, tier, s: terms.reduce((n, w) => n + (head.includes(w) ? 10 : 0) + (hay.split(w).length - 1), 0) });
      }
      hits.sort((a, b) => a.tier - b.tier || rank(a.e.k) - rank(b.e.k) || b.s - a.s);
      const shown = hits.slice(0, 12);
      for (const [index, { e, sec, tier }] of shown.entries()) {
        const li = document.createElement('li'), a = document.createElement('a');
        a.id = 'search-option-' + index; a.setAttribute('role', 'option'); a.setAttribute('aria-selected', 'false');
        a.href = ROOT + (e.u || e.s + '.html') + (sec.i ? '#' + sec.i : '');
        const i = sec.x.toLowerCase().indexOf(terms[0]), snip = sec.x.slice(Math.max(0, i - 50), Math.max(0, i) + 110);
        const mark = new RegExp('(' + terms.map(reEsc).join('|') + ')', 'ig');
        a.innerHTML = `<span class="hit-tier">${esc(searchTierName(tier))}</span>`
          + `${esc(e.t)} › <b>${esc(sec.h)}</b><small>…${esc(snip).replace(mark, '<mark>$1</mark>')}…</small>`;
        li.append(a); out.append(li);
      }
      if (!hits.length) out.innerHTML = '<li>grug find nothing. try shorter word.</li>';
      else {
        const cap = document.createElement('li');
        cap.className = 'hit-cap';
        cap.textContent = shown.length + ' of ' + hits.length + ' hit(s) shown, best tier: ' + searchTierName(hits[0].tier);
        out.append(cap);
      }
      out.hidden = false; openSearch();
    };
    const kinds = $('#q-kinds');
    if (kinds) kinds.addEventListener('click', ev => {
      const picked = ev.target.closest('button[data-kind]');
      if (!picked) return;
      kind = picked.dataset.kind;
      $$('button', kinds).forEach(button => {
        button.classList.toggle('on', button === picked);
        button.setAttribute('aria-pressed', button === picked ? 'true' : 'false');
      });
      if (box.value.trim()) run();
    });
    box.addEventListener('focus', load);
    box.addEventListener('input', () => {
      // The index is a large static file loaded on the first search. Say so in the results panel instead of leaving
      // the first keystroke looking dead while the browser fetches it.
      if (!window.GRUG_INDEX && !indexFailed) {
        out.replaceChildren();
        const note = document.createElement('li');
        note.className = 'hit-loading';
        note.textContent = 'loading the search index, first search only ...';
        out.append(note);
        out.hidden = false; openSearch();
      }
      load().then(run);
    });
    box.addEventListener('keydown', e => {
      const items = $$('a', out);
      if (e.key === 'ArrowDown') { at = Math.min(items.length - 1, at + 1); e.preventDefault(); }
      else if (e.key === 'ArrowUp') { at = Math.max(0, at - 1); e.preventDefault(); }
      else if (e.key === 'Enter' && items[Math.max(at, 0)]) { items[Math.max(at, 0)].click(); return; }
      else if (e.key === 'Escape') { closeSearch(); box.blur(); return; }
      items.forEach((a, i) => { a.classList.toggle('on', i === at); a.setAttribute('aria-selected', i === at ? 'true' : 'false'); });
      box.setAttribute('aria-activedescendant', at >= 0 && items[at] ? items[at].id : '');
    });
    document.addEventListener('keydown', e => {
      if (e.key === '/' && !/INPUT|TEXTAREA|SELECT/.test(document.activeElement.tagName)) { e.preventDefault(); box.focus(); box.select(); }
    });
    document.addEventListener('click', e => { if (!e.target.closest('.search')) closeSearch(); });
  }

  // The pop quiz writes its card after the script starts, so paint the rung once more when the page is built.
  paintRung();

  // The engine's JS harness sets this flag before loading the script. It opens the same functions the page calls so
  // a test can read what they compute; a page never sets it, so the browser gets no extra global.
  if (window.GRUG_TEST_HOOK) {
    window.GRUG_ENGINE = {
      same, normalized, evidence, rungLabel, remember, recordRetry, transferOf, cueWideDiagrams, boxDays,
      transferQuestionAt, quizTitleOf, keyOfHref, rungHintLink, paintRung, walkStateKey, savedWalkOf,
      themeOf: () => root.dataset.theme, markCurrentNav, tocLabelOf, guardReveal, guardPrediction, quizFns,
      searchNorm, searchTerms, searchTierOf, searchTierName, filterResources,
    };
  }
})();
